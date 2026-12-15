using Inspeccion.Busqueda.Application;
using Microsoft.Extensions.AI;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// La respuesta del caso: el corpus sale de la aplicación, es chico y cambia con cada despliegue, así que vive en la
/// memoria del proceso. Todo pasa acá: la lista por términos, el coseno a mano, la evidencia y la fusión por puesto.
/// No es el conector InMemory (de prototipos): es código propio.
///
/// Garantías, con pruebas sin modelo: el permiso va antes de puntuar, en las dos listas; sin evidencia, vacío; si el
/// servicio de vectores no responde (al indexar o en una pregunta), sigue por términos.
/// </summary>
public sealed class BuscadorEnMemoria : IBuscadorDeFragmentos
{
    private readonly IReadOnlyList<Fragmento> _corpus;
    private readonly ListaPorTerminos _terminos;
    private readonly IEmbeddingGenerator<string, Embedding<float>>? _generador;
    private readonly IReadOnlyDictionary<string, float[]>? _vectores;
    private readonly double _umbralCoseno;
    private readonly FusionRrf _fusion;

    private BuscadorEnMemoria(
        IReadOnlyList<Fragmento> corpus, IEmbeddingGenerator<string, Embedding<float>>? generador,
        IReadOnlyDictionary<string, float[]>? vectores, double umbralCoseno, FusionRrf fusion, string? aviso)
    {
        _corpus = corpus;
        _terminos = new ListaPorTerminos(corpus);
        _generador = generador;
        _vectores = vectores;
        _umbralCoseno = umbralCoseno;
        _fusion = fusion;
        Aviso = aviso;
    }

    /// <summary>Por qué arrancó sólo con términos (sin generador, o el generador falló al indexar); null si tiene vectores.</summary>
    public string? Aviso { get; }

    public bool SoloTerminos => _vectores is null;

    /// <summary>
    /// Indexa el corpus: los vectores de todos los fragmentos se calculan una vez, al arrancar. Sin generador, o si el
    /// generador falla, el buscador arranca sólo con términos y lo dice en <see cref="Aviso"/>. Un vector de otro largo
    /// que <see cref="RegistroDeFragmento.Dimensiones"/> no es una caída: no se arranca.
    /// </summary>
    public static async Task<BuscadorEnMemoria> CrearAsync(
        IReadOnlyList<Fragmento> corpus, IEmbeddingGenerator<string, Embedding<float>>? generador,
        double umbralCoseno, FusionRrf? fusion = null, CancellationToken cancellationToken = default)
    {
        fusion ??= new FusionRrf();
        if (generador is null)
            return new BuscadorEnMemoria(corpus, null, null, umbralCoseno, fusion, "sin modelo de embeddings configurado: sólo términos");

        GeneratedEmbeddings<Embedding<float>> generados;
        try
        {
            generados = await generador.GenerateAsync(corpus.Select(f => f.Indexable), cancellationToken: cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new BuscadorEnMemoria(corpus, null, null, umbralCoseno, fusion,
                $"el generador falló al indexar ({ex.GetType().Name}): sólo términos");
        }

        var vectores = new Dictionary<string, float[]>(StringComparer.Ordinal);
        for (var i = 0; i < corpus.Count; i++)
        {
            var vector = generados[i].Vector.ToArray();
            RaizDeBusqueda.ExigirDimension(vector.Length);
            vectores[corpus[i].Id] = vector;
        }
        return new BuscadorEnMemoria(corpus, generador, vectores, umbralCoseno, fusion, null);
    }

    public async Task<ResultadoDeBusqueda> BuscarAsync(string pregunta, int nivel, int k, CancellationToken cancellationToken = default)
    {
        // El permiso, antes de puntuar: la lista por términos filtra por nivel adentro, y el coseno se calcula sólo
        // sobre lo permitido.
        var porTerminos = _terminos.Ordenar(pregunta, nivel);
        if (_vectores is null || _generador is null)
            return Evidencia.Fusionar(porTerminos, [], _umbralCoseno, _fusion, k, soloTerminos: true, Aviso);

        float[] deLaPregunta;
        try
        {
            deLaPregunta = (await _generador.GenerateAsync([pregunta], cancellationToken: cancellationToken))[0].Vector.ToArray();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Evidencia.Fusionar(porTerminos, [], _umbralCoseno, _fusion, k, soloTerminos: true,
                $"el generador no respondió ({ex.GetType().Name}): sólo términos");
        }

        var porCoseno = _corpus
            .Where(f => f.Nivel <= nivel)
            .Select(f => new Puntuado(f.Id, Coseno(deLaPregunta, _vectores[f.Id])))
            .OrderByDescending(p => p.Puntaje)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList();

        return Evidencia.Fusionar(porTerminos, porCoseno, _umbralCoseno, _fusion, k, soloTerminos: false);
    }

    /// <summary>El coseno, a mano: producto escalar sobre el producto de las normas (0 si un vector es nulo).</summary>
    public static double Coseno(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        if (a.Length != b.Length) throw new ArgumentException($"Vectores de largo distinto: {a.Length} y {b.Length}.");
        double punto = 0, na = 0, nb = 0;
        for (var i = 0; i < a.Length; i++)
        {
            punto += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }
        return na == 0 || nb == 0 ? 0 : punto / (Math.Sqrt(na) * Math.Sqrt(nb));
    }
}
