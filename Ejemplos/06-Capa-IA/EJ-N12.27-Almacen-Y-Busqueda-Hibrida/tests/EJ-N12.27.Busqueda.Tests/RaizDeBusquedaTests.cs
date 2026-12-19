using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Inspeccion.Busqueda.Tests;

/// <summary>Lo que arma la raíz y lo que no deja arrancar. Sin red: el generador es el guion o uno de prueba.</summary>
public class RaizDeBusquedaTests
{
    private static readonly IReadOnlyList<Fragmento> Corpus = CorpusDelManual.Leer();

    [Test]
    public async Task ConElGuion_ArmaEnMemoria_ConLaColeccionDelGuion()
    {
        var armada = await RaizDeBusqueda.CrearAsync(new(), new(), Corpus, RaizDeBusqueda.CrearGenerador(new(), guion: true));

        Assert.That(armada.Buscador, Is.InstanceOf<BuscadorEnMemoria>());
        Assert.That(armada.SoloTerminos, Is.False);
        Assert.That(armada.Modelo, Is.EqualTo("guion"));
        Assert.That(armada.Coleccion, Is.EqualTo("fragmentos_guion_1024"));
    }

    [Test]
    public void LaDimensionDistinta_NoArranca()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            RaizDeBusqueda.CrearAsync(new(), new(), Corpus, new GeneradorGuionado(dimensiones: 768)));

        Assert.That(ex!.Message, Does.Contain("768").And.Contain("1024").And.Contain("No arranca"));
    }

    [Test]
    public async Task SinModeloConfigurado_SoloTerminos()
    {
        var generador = RaizDeBusqueda.CrearGenerador(new(), guion: false);
        var armada = await RaizDeBusqueda.CrearAsync(new(), new(), Corpus, generador);

        Assert.That(generador, Is.Null);
        Assert.That(armada.SoloTerminos, Is.True);
        Assert.That(armada.Aviso, Does.Contain("sin modelo"));
        var r = await armada.Buscador.BuscarAsync("¿Qué dice el manual sobre la fisura FL-3?", 1, 3);
        Assert.That(r.Fusion.Select(p => p.Id), Does.Contain("FL-3"));
    }

    [Test]
    public async Task ElGeneradorCaidoAlArrancar_SoloTerminos_YLoDice()
    {
        var caido = new GeneradorDeEjes(("fisura", 1)) { Caido = true };

        var armada = await RaizDeBusqueda.CrearAsync(new(), new(), Corpus, caido);

        Assert.That(armada.SoloTerminos, Is.True);
        Assert.That(armada.Aviso, Does.Contain("no respondió"));
    }

    [Test]
    public void LaFusionDelConector_SobreMemoria_FallaAlArrancar()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            RaizDeBusqueda.CrearAsync(new(), new() { Fusion = "conector" }, Corpus, new GeneradorGuionado()));

        Assert.That(ex!.Message, Does.Contain("conector").And.Contain("No arranca"));
    }

    [TestCase("otro", "codigo", null, null, null, "IA__Busqueda__Almacen")]
    [TestCase("memoria", "promedio", null, null, null, "IA__Busqueda__Fusion")]
    [TestCase("pgvector", "codigo", null, null, null, "IA__Busqueda__Cadena")]
    [TestCase("memoria", "codigo", null, "http://localhost:11434", null, "van juntas")]
    [TestCase("memoria", "codigo", null, "localhost", "qwen3-embedding:0.6b", "dirección completa")]
    public void LaConfiguracionQueNoAlcanza_SeDiceEnPalabras(string almacen, string fusion, string? cadena, string? endpoint, string? modelo, string esperado)
    {
        var errores = RaizDeBusqueda.Validar(new() { Endpoint = endpoint, Modelo = modelo }, new() { Almacen = almacen, Fusion = fusion, Cadena = cadena });

        Assert.That(string.Join(" ", errores), Does.Contain(esperado));
    }

    [Test]
    public void LasVariables_SonLasDelPrefijoIA()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            // Lo mismo que IA__Embeddings__Modelo=… en el entorno: «__» es «:».
            ["IA:Embeddings:Endpoint"] = "http://localhost:11434",
            ["IA:Embeddings:Modelo"] = "qwen3-embedding:0.6b",
            ["IA:Busqueda:Almacen"] = "pgvector",
            ["IA:Busqueda:Cadena"] = "Host=almacen",
            ["IA:Busqueda:Fusion"] = "conector",
            ["IA:Busqueda:UmbralCoseno"] = "0.42",
        }).Build();

        var (embeddings, busqueda) = RaizDeBusqueda.LeerOpciones(config);

        Assert.That((embeddings.Endpoint, embeddings.Modelo), Is.EqualTo(("http://localhost:11434", "qwen3-embedding:0.6b")));
        Assert.That((busqueda.Almacen, busqueda.Cadena, busqueda.Fusion, busqueda.UmbralCoseno), Is.EqualTo(("pgvector", "Host=almacen", "conector", 0.42)));
        Assert.That(RaizDeBusqueda.CrearGenerador(embeddings, guion: false), Is.Not.Null, "con dirección y modelo hay generador (no se llama)");
    }

    [Test]
    public void SinVariables_MemoriaYFusionEnElCodigo()
    {
        var o = new OpcionesDeBusqueda();

        Assert.That((o.Almacen, o.Fusion), Is.EqualTo(("memoria", "codigo")));
    }

    [Test]
    public void UnaColeccionPorModeloYDimension()
    {
        Assert.That(RegistroDeFragmento.NombreDeColeccion("qwen3-embedding:0.6b"), Is.EqualTo("fragmentos_qwen3_embedding_0_6b_1024"));
        Assert.That(RegistroDeFragmento.NombreDeColeccion("guion"), Is.EqualTo("fragmentos_guion_1024"));
        Assert.That(RegistroDeFragmento.NombreDeColeccion("bge-m3:567m", 1024), Is.Not.EqualTo(RegistroDeFragmento.NombreDeColeccion("qwen3-embedding:0.6b")));
        Assert.That(RegistroDeFragmento.NombreDeColeccion("guion", 768), Is.EqualTo("fragmentos_guion_768"));
    }
}
