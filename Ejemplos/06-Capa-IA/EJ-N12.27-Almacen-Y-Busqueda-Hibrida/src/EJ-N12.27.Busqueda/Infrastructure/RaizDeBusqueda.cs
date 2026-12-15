using Inspeccion.Busqueda.Application;
using CommunityToolkit.VectorData.PgVector;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>Lo que arma la raíz: el buscador, el modelo de los vectores, su colección y si va sólo por términos.</summary>
public sealed record BusquedaArmada(IBuscadorDeFragmentos Buscador, string Modelo, string Coleccion, bool SoloTerminos, string? Aviso);

/// <summary>
/// La raíz de composición de la búsqueda: el único archivo que nombra los generadores y los buscadores. El núcleo
/// (Application) sólo conoce <see cref="IBuscadorDeFragmentos"/>; IEmbeddingGenerator, VectorStoreCollection y el
/// conector quedan acá abajo, en Infrastructure.
/// </summary>
public static class RaizDeBusqueda
{
    public const string Memoria = "memoria";
    public const string PgVector = "pgvector";
    public const string FusionEnCodigo = "codigo";
    public const string FusionDelConector = "conector";

    public static (OpcionesDeEmbeddings Embeddings, OpcionesDeBusqueda Busqueda) LeerOpciones(IConfiguration configuracion) =>
        (configuracion.GetSection(OpcionesDeEmbeddings.Seccion).Get<OpcionesDeEmbeddings>() ?? new(),
         configuracion.GetSection(OpcionesDeBusqueda.Seccion).Get<OpcionesDeBusqueda>() ?? new());

    /// <summary>Lo que no alcanza en la configuración, en palabras; vacío si está bien.</summary>
    public static IReadOnlyList<string> Validar(OpcionesDeEmbeddings embeddings, OpcionesDeBusqueda busqueda)
    {
        var errores = new List<string>();
        if (busqueda.Almacen is not (Memoria or PgVector))
            errores.Add($"IA__Busqueda__Almacen tiene que ser «{Memoria}» o «{PgVector}» (vino «{busqueda.Almacen}»).");
        if (busqueda.Fusion is not (FusionEnCodigo or FusionDelConector))
            errores.Add($"IA__Busqueda__Fusion tiene que ser «{FusionEnCodigo}» o «{FusionDelConector}» (vino «{busqueda.Fusion}»).");
        if (busqueda.Almacen == PgVector && string.IsNullOrWhiteSpace(busqueda.Cadena))
            errores.Add("Con «pgvector», IA__Busqueda__Cadena es obligatoria: se da por variable de entorno, nunca en el repo.");
        if (busqueda.UmbralCoseno is < -1 or > 1)
            errores.Add("IA__Busqueda__UmbralCoseno es un coseno: va de -1 a 1.");
        if (string.IsNullOrWhiteSpace(embeddings.Endpoint) != string.IsNullOrWhiteSpace(embeddings.Modelo))
            errores.Add("IA__Embeddings__Endpoint e IA__Embeddings__Modelo van juntas: las dos o ninguna (sin ninguna, sólo términos).");
        if (!string.IsNullOrWhiteSpace(embeddings.Endpoint) && !Uri.TryCreate(embeddings.Endpoint, UriKind.Absolute, out _))
            errores.Add("IA__Embeddings__Endpoint tiene que ser una dirección completa (http://…).");
        return errores;
    }

    /// <summary>
    /// El generador de vectores: el del guion (NO calidad) si se pide; el servidor Ollama local si hay dirección y modelo;
    /// ninguno si no (sólo términos). Con <paramref name="http"/>, las pruebas le dan otro HttpClient.
    /// </summary>
    public static IEmbeddingGenerator<string, Embedding<float>>? CrearGenerador(OpcionesDeEmbeddings embeddings, bool guion, HttpClient? http = null)
    {
        if (guion) return new GeneradorGuionado();
        if (string.IsNullOrWhiteSpace(embeddings.Endpoint) || string.IsNullOrWhiteSpace(embeddings.Modelo)) return null;
        // En CPU, indexar el corpus de una vez puede pasar los 100 s que espera un HttpClient por omisión.
        http ??= new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        http.BaseAddress ??= new Uri(embeddings.Endpoint);
        return new OllamaApiClient(http, embeddings.Modelo, null!);
    }

    /// <summary>Un vector de otro largo que la colección no es una caída del servicio: no se arranca.</summary>
    public static void ExigirDimension(int largo)
    {
        if (largo != RegistroDeFragmento.Dimensiones)
            throw new InvalidOperationException(
                $"El generador da vectores de {largo}; la colección espera {RegistroDeFragmento.Dimensiones} (RegistroDeFragmento.Dimensiones). No arranca.");
    }

    /// <summary>
    /// Pide un vector de prueba y compara su largo con <see cref="RegistroDeFragmento.Dimensiones"/>. Devuelve el largo,
    /// o null si el servicio no respondió (entonces la búsqueda sigue por términos). Si el largo difiere, lanza.
    /// </summary>
    public static async Task<int?> ComprobarDimensionAsync(IEmbeddingGenerator<string, Embedding<float>> generador, CancellationToken cancellationToken = default)
    {
        float[] vector;
        try
        {
            vector = (await generador.GenerateAsync(["vector de prueba"], cancellationToken: cancellationToken))[0].Vector.ToArray();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
        ExigirDimension(vector.Length);
        return vector.Length;
    }

    /// <summary>
    /// Arma la búsqueda que pide la configuración. Lo que no se puede armar falla al arrancar, con un mensaje: nunca
    /// degrada en silencio. La única degradación prevista es la del servicio de vectores caído: sigue por términos, y lo dice.
    /// </summary>
    public static async Task<BusquedaArmada> CrearAsync(
        OpcionesDeEmbeddings embeddings, OpcionesDeBusqueda busqueda, IReadOnlyList<Fragmento> corpus,
        IEmbeddingGenerator<string, Embedding<float>>? generador, CancellationToken cancellationToken = default)
    {
        var errores = Validar(embeddings, busqueda);
        if (errores.Count > 0) throw new InvalidOperationException(string.Join(" ", errores));

        string? aviso = null;
        if (generador is not null && await ComprobarDimensionAsync(generador, cancellationToken) is null)
        {
            aviso = "el generador no respondió al arrancar: sólo términos";
            generador = null;
        }

        var modelo = generador is null
            ? "ninguno"
            : generador.GetService<EmbeddingGeneratorMetadata>()?.DefaultModelId ?? embeddings.Modelo ?? "sin-nombre";
        var coleccion = generador is null ? "(ninguna: sólo términos)" : RegistroDeFragmento.NombreDeColeccion(modelo);

        switch (busqueda.Almacen, busqueda.Fusion)
        {
            case (Memoria, FusionEnCodigo):
                var enMemoria = await BuscadorEnMemoria.CrearAsync(corpus, generador, busqueda.UmbralCoseno, new FusionRrf(), cancellationToken);
                return new BusquedaArmada(enMemoria, modelo, coleccion, enMemoria.SoloTerminos, aviso ?? enMemoria.Aviso);

            case (Memoria, FusionDelConector):
                throw new InvalidOperationException(
                    "IA__Busqueda__Fusion=conector pide un almacén con búsqueda híbrida; «memoria» fusiona en el código. No arranca.");

            case (PgVector, _):
                // La cadena llega por variable de entorno (IA__Busqueda__Cadena); Validar ya exigió que esté.
                var almacen = new PostgresVectorStore(busqueda.Cadena!);
                var enAlmacen = await BuscadorEnAlmacen.CrearAsync(
                    almacen, RegistroDeFragmento.NombreDeColeccion(modelo), corpus, generador, busqueda.UmbralCoseno,
                    fusionDelConector: busqueda.Fusion == FusionDelConector, new FusionRrf(), cancellationToken);
                return new BusquedaArmada(enAlmacen, modelo, coleccion, enAlmacen.SoloTerminos, aviso ?? enAlmacen.Aviso);

            default:
                throw new InvalidOperationException(
                    $"IA__Busqueda__Almacen={busqueda.Almacen} / IA__Busqueda__Fusion={busqueda.Fusion}: combinación sin buscador. No arranca.");
        }
    }
}
