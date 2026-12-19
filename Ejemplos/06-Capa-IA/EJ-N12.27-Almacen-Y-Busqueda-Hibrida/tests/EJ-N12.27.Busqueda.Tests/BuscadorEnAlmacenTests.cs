using CommunityToolkit.VectorData.InMemory;
using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.AI;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// El contrato, con el buscador en un almacén: el conector en memoria de CommunityToolkit, sin servidor. La lista por
/// coseno la da SearchAsync con el nivel en el filtro, y la fusión es la del código (IA__Busqueda__Fusion=codigo).
/// </summary>
[TestFixture]
public class ContratoEnAlmacenTests : ContratoDelBuscador
{
    protected override async Task<IBuscadorDeFragmentos> CrearAsync(
        IReadOnlyList<Fragmento> corpus, IEmbeddingGenerator<string, Embedding<float>> generador, double umbralCoseno) =>
        await BuscadorEnAlmacen.CrearAsync(new InMemoryVectorStore(), RegistroDeFragmento.NombreDeColeccion("ejes"),
            corpus, generador, umbralCoseno, fusionDelConector: false);
}

/// <summary>Lo propio del buscador en almacén, sin servidor.</summary>
public class BuscadorEnAlmacenTests
{
    private static GeneradorDeEjes Ejes() => new(("fisura", 1), ("bache", 2));

    private static readonly IReadOnlyList<Fragmento> Corpus =
    [
        new("FL-3", "FL-3 · Fisura longitudinal", "Fisura paralela al eje de la calzada.", 1),
        new("DS-1", "DS-1 · Bache", "Cavidad con la base a la vista.", 1),
    ];

    [Test]
    public void LaFusionDelConector_SobreInMemory_FallaAlArrancar()
    {
        var generador = Ejes();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => BuscadorEnAlmacen.CrearAsync(
            new InMemoryVectorStore(), RegistroDeFragmento.NombreDeColeccion("ejes"), Corpus, generador, 0.5, fusionDelConector: true));

        Assert.That(ex!.Message, Does.Contain("IKeywordHybridSearchable").And.Contain("No arranca"));
        Assert.That(generador.Llamadas, Is.Zero, "falla antes de pedir vectores: no degrada en silencio");
    }

    [Test]
    public async Task ElIndicePorTerminos_SaleDelTextoGuardado_YLoCaroPersiste()
    {
        var almacen = new InMemoryVectorStore();
        var nombre = RegistroDeFragmento.NombreDeColeccion("ejes");
        var primero = Ejes();
        await BuscadorEnAlmacen.CrearAsync(almacen, nombre, Corpus, primero, 0.5, fusionDelConector: false);

        // Al volver a arrancar sobre el mismo almacén, sólo se pide el vector de prueba: los vectores ya están.
        var segundo = Ejes();
        var buscador = await BuscadorEnAlmacen.CrearAsync(almacen, nombre, Corpus, segundo, 0.5, fusionDelConector: false);
        var alArrancar = (primero.Llamadas, segundo.Llamadas);
        var r = await buscador.BuscarAsync("FL-3", nivel: 1, k: 3);

        Assert.That(alArrancar, Is.EqualTo((2, 1)), "la segunda vez, sólo el vector de prueba (antes de preguntar)");
        Assert.That(buscador.OrigenDelIndice, Is.EqualTo("almacén"));
        Assert.That(r.PorTerminos.Select(p => p.Id), Is.EqualTo(new[] { "FL-3" }), "el código está en el título, que se guarda");
    }

    [Test]
    public void ElRegistro_IdaYVuelta_DevuelveElMismoFragmento()
    {
        var f = Corpus[0];

        var registro = RegistroDeFragmento.Desde(f, new float[RegistroDeFragmento.Dimensiones]);

        Assert.That(registro.Texto, Does.StartWith("FL-3 · Fisura longitudinal\n"), "el campo de texto completo lleva el título");
        Assert.That(registro.AFragmento(), Is.EqualTo(f));
    }

    [Test]
    public void LasPalabrasClave_ConservanTildes_YDescartanLasVacias()
    {
        Assert.That(BuscadorEnAlmacen.PalabrasClave("¿Qué es la intervención FL-3?"), Is.EqualTo(new[] { "intervención", "fl-3" }));
    }
}
