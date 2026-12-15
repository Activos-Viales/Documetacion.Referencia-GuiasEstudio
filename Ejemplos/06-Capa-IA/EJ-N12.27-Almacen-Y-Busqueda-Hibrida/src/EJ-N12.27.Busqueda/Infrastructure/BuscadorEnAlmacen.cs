using System.Text.RegularExpressions;
using Inspeccion.Busqueda.Application;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Inspeccion.Busqueda.Infrastructure;

/// <summary>
/// El mismo puerto, con los vectores en un almacén (Microsoft.Extensions.VectorData). No es la respuesta del caso: el
/// corpus es chico y sale de la aplicación, así que va en memoria. Está para ver el cambio de adaptador sin tocar el
/// núcleo, y qué cambia cuando el criterio se da vuelta (lo cargan las personas, crece, hay varias instancias).
///
/// Lo caro (los vectores) persiste en el almacén; lo barato (el índice por términos) se rehace al arrancar con el texto
/// que el almacén guarda, leído con <c>GetAsync</c> y un filtro, sin vector.
///
/// Dos maneras de fusionar, según IA__Busqueda__Fusion:
/// - «codigo» (por omisión): el almacén da la lista por coseno con <c>SearchAsync</c>, con el nivel en el <c>Filter</c>
///   (el permiso va antes de puntuar), y la fusión es <see cref="FusionRrf"/>. Anda con cualquier conector.
/// - «conector»: <c>HybridSearchAsync</c> sobre <see cref="RegistroDeFragmento.Texto"/>. Sólo con una colección que
///   implemente <see cref="IKeywordHybridSearchable{TRecord}"/>; si no, no arranca. El orden es el del motor, que
///   ordena el texto completo con su propia función: puede no coincidir con el del código.
/// En las dos, lo que entra en la respuesta tiene evidencia (<see cref="Evidencia"/>), y si el servicio de vectores no
/// responde, la búsqueda sigue por términos y lo dice.
/// </summary>
public sealed partial class BuscadorEnAlmacen : IBuscadorDeFragmentos
{
    /// <summary>Cuántos registros se leen, como mucho, al arrancar. El manual tiene 24 fragmentos.</summary>
    public const int TopeDeLectura = 10_000;

    private readonly VectorStoreCollection<string, RegistroDeFragmento>? _coleccion;
    private readonly ListaPorTerminos _terminos;
    private readonly int _cantidad;
    private readonly IEmbeddingGenerator<string, Embedding<float>>? _generador;
    private readonly double _umbralCoseno;
    private readonly FusionRrf _fusion;
    private readonly bool _fusionDelConector;

    private BuscadorEnAlmacen(
        VectorStoreCollection<string, RegistroDeFragmento>? coleccion, IReadOnlyList<Fragmento> guardados,
        IEmbeddingGenerator<string, Embedding<float>>? generador, double umbralCoseno, FusionRrf fusion,
        bool fusionDelConector, string? aviso)
    {
        _coleccion = coleccion;
        _terminos = new ListaPorTerminos(guardados);
        _cantidad = Math.Max(1, guardados.Count);
        _generador = generador;
        _umbralCoseno = umbralCoseno;
        _fusion = fusion;
        _fusionDelConector = fusionDelConector;
        Aviso = aviso;
    }

    /// <summary>Por qué arrancó sólo con términos; null si tiene vectores.</summary>
    public string? Aviso { get; }

    public bool SoloTerminos => _coleccion is null;

    /// <summary>De dónde salió el texto del índice por términos: «almacén» o «corpus» (cuando no hay vectores).</summary>
    public string OrigenDelIndice => _coleccion is null ? "corpus" : "almacén";

    /// <summary>
    /// Abre la colección <paramref name="coleccion"/> del <paramref name="almacen"/>, la pone al día con el corpus (sólo
    /// pide vectores de lo nuevo o cambiado, y borra lo que ya no está) y arma el índice por términos con el texto que
    /// quedó guardado. Falla al arrancar, con un mensaje, si se pide la fusión del conector y la colección no tiene
    /// búsqueda híbrida, o si el generador da vectores de otro largo. Sin generador, o si no responde, arranca sólo con
    /// términos (desde el corpus) y lo dice.
    /// </summary>
    public static async Task<BuscadorEnAlmacen> CrearAsync(
        VectorStore almacen, string coleccion, IReadOnlyList<Fragmento> corpus,
        IEmbeddingGenerator<string, Embedding<float>>? generador, double umbralCoseno, bool fusionDelConector,
        FusionRrf? fusion = null, CancellationToken cancellationToken = default)
    {
        fusion ??= new FusionRrf();
        var col = almacen.GetCollection<string, RegistroDeFragmento>(coleccion);

        // Lo que no se puede armar falla antes de todo, sin red: pedir la híbrida a quien no la tiene no degrada en silencio.
        if (fusionDelConector && col is not IKeywordHybridSearchable<RegistroDeFragmento>)
            throw new InvalidOperationException(
                $"IA__Busqueda__Fusion=conector pide búsqueda híbrida, y la colección {col.GetType().Name} no implementa " +
                "IKeywordHybridSearchable. No arranca: usá IA__Busqueda__Fusion=codigo.");

        if (generador is null)
            return new BuscadorEnAlmacen(null, corpus, null, umbralCoseno, fusion, fusionDelConector,
                "sin modelo de embeddings configurado: sólo términos (el almacén no se usa)");

        // El vector de prueba: si el largo difiere, lanza; si el servicio no responde, sólo términos.
        if (await RaizDeBusqueda.ComprobarDimensionAsync(generador, cancellationToken) is null)
            return new BuscadorEnAlmacen(null, corpus, null, umbralCoseno, fusion, fusionDelConector,
                "el generador no respondió al arrancar: sólo términos (el almacén no se usa)");

        await col.EnsureCollectionExistsAsync(cancellationToken);

        var guardados = await LeerAsync(col, cancellationToken);
        var sobran = guardados.Keys.Except(corpus.Select(f => f.Id), StringComparer.Ordinal).ToList();
        if (sobran.Count > 0) await col.DeleteAsync(sobran, cancellationToken);

        var faltan = corpus.Where(f => !guardados.TryGetValue(f.Id, out var g) || g != f).ToList();
        if (faltan.Count > 0)
        {
            GeneratedEmbeddings<Embedding<float>> generados;
            try
            {
                generados = await generador.GenerateAsync(faltan.Select(f => f.Indexable), cancellationToken: cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new BuscadorEnAlmacen(null, corpus, null, umbralCoseno, fusion, fusionDelConector,
                    $"el generador falló al indexar ({ex.GetType().Name}): sólo términos (el almacén no se usa)");
            }

            var registros = new List<RegistroDeFragmento>(faltan.Count);
            for (var i = 0; i < faltan.Count; i++)
            {
                var vector = generados[i].Vector;
                RaizDeBusqueda.ExigirDimension(vector.Length);
                registros.Add(RegistroDeFragmento.Desde(faltan[i], vector));
            }
            await col.UpsertAsync(registros, cancellationToken);
        }

        // El índice por términos, con el texto que el almacén guarda (no con el corpus).
        var paraIndice = (await LeerAsync(col, cancellationToken)).Values.OrderBy(f => f.Id, StringComparer.Ordinal).ToList();
        return new BuscadorEnAlmacen(col, paraIndice, generador, umbralCoseno, fusion, fusionDelConector, null);
    }

    private static async Task<Dictionary<string, Fragmento>> LeerAsync(
        VectorStoreCollection<string, RegistroDeFragmento> col, CancellationToken cancellationToken)
    {
        var leidos = new Dictionary<string, Fragmento>(StringComparer.Ordinal);
        // Todos los niveles (1 y 2), sin vector: el filtro es obligatorio en GetAsync.
        await foreach (var r in col.GetAsync(r => r.Nivel > 0, TopeDeLectura, cancellationToken: cancellationToken))
            leidos[r.Id] = r.AFragmento();
        return leidos;
    }

    public async Task<ResultadoDeBusqueda> BuscarAsync(string pregunta, int nivel, int k, CancellationToken cancellationToken = default)
    {
        var porTerminos = _terminos.Ordenar(pregunta, nivel);
        if (_coleccion is null || _generador is null)
            return Evidencia.Fusionar(porTerminos, [], _umbralCoseno, _fusion, k, soloTerminos: true, Aviso);

        ReadOnlyMemory<float> deLaPregunta;
        try
        {
            deLaPregunta = (await _generador.GenerateAsync([pregunta], cancellationToken: cancellationToken))[0].Vector;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Evidencia.Fusionar(porTerminos, [], _umbralCoseno, _fusion, k, soloTerminos: true,
                $"el generador no respondió ({ex.GetType().Name}): sólo términos");
        }

        // El permiso, antes de puntuar: el nivel va en el filtro del almacén. Se piden todos los permitidos, para medir.
        var porCoseno = await Ordenar(_coleccion.SearchAsync(deLaPregunta, _cantidad,
            new VectorSearchOptions<RegistroDeFragmento> { Filter = r => r.Nivel <= nivel }, cancellationToken));

        if (!_fusionDelConector)
            return Evidencia.Fusionar(porTerminos, porCoseno, _umbralCoseno, _fusion, k, soloTerminos: false);

        var hibrida = await Ordenar(((IKeywordHybridSearchable<RegistroDeFragmento>)_coleccion).HybridSearchAsync(
            deLaPregunta, PalabrasClave(pregunta), _cantidad,
            new HybridSearchOptions<RegistroDeFragmento> { Filter = r => r.Nivel <= nivel, AdditionalProperty = r => r.Texto },
            cancellationToken));

        // La híbrida siempre tiene un primer puesto: entra sólo lo que tiene evidencia en alguna de las dos listas.
        var (terminos, coseno) = Evidencia.Exigir(porTerminos, porCoseno, _umbralCoseno);
        var conEvidencia = terminos.Concat(coseno).Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
        var fusion = hibrida.Where(p => conEvidencia.Contains(p.Id)).Take(k).ToList();
        return new ResultadoDeBusqueda(fusion, terminos, porCoseno, SoloTerminos: false);
    }

    /// <summary>
    /// Las palabras de la pregunta que la lista por términos no descarta, con sus tildes (el motor no las quita). El
    /// conector de PostgreSQL las junta con espacios en <c>plainto_tsquery</c>, que pide todas a la vez (Y, no O).
    /// </summary>
    public static string[] PalabrasClave(string pregunta) =>
        PalabraConTildes().Matches(pregunta.ToLowerInvariant())
            .Select(m => m.Value)
            .Where(p => ListaPorTerminos.Terminos(p).Any())
            .Distinct(StringComparer.Ordinal)
            .ToArray();

    /// <summary>De mayor a menor puntaje; un empate, por id, para que la salida no dependa del orden del motor.</summary>
    private static async Task<List<Puntuado>> Ordenar(IAsyncEnumerable<VectorSearchResult<RegistroDeFragmento>> resultados)
    {
        var lista = new List<Puntuado>();
        await foreach (var r in resultados) lista.Add(new Puntuado(r.Record.Id, r.Score ?? 0));
        return lista.OrderByDescending(p => p.Puntaje).ThenBy(p => p.Id, StringComparer.Ordinal).ToList();
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+(?:-[\p{L}\p{N}]+)*")]
    private static partial Regex PalabraConTildes();
}
