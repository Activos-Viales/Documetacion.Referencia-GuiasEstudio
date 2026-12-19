using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.AI;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// El contrato de <see cref="IBuscadorDeFragmentos"/>: garantías, no calidad. Lo pasa todo buscador que fusiona en el
/// código; cada uno hereda esta clase y dice cómo se crea (en memoria, abajo; en un almacén, su propia clase).
/// Los vectores salen de <see cref="GeneradorDeEjes"/>, con los cosenos a la vista.
/// </summary>
public abstract class ContratoDelBuscador
{
    protected const double Umbral = 0.5;

    // Ejes: «transversal» y «qué es» → 1; «bache» y «qué es» → 2; «longitudinal» → 3; «ahuellamiento» → 4. Un texto
    // sin ninguna clave cae en el último eje. «¿Qué es FL-3?» queda a 0,707 de FL-1 y de DS-1, y a 0 de FL-3 y de DF-1;
    // «precio del combustible», a 0 de todos.
    protected static GeneradorDeEjes Generador(int dimensiones = RegistroDeFragmento.Dimensiones) =>
        new(dimensiones, ("transversal", 1), ("qué es", 1), ("bache", 2), ("qué es", 2), ("longitudinal", 3), ("ahuellamiento", 4));

    protected static readonly IReadOnlyList<Fragmento> Corpus =
    [
        new("FL-1", "FL-1 · Fisura transversal", "Fisura que cruza el carril de borde a borde.", 1),
        new("FL-3", "FL-3 · Fisura longitudinal", "Fisura paralela al eje de la calzada.", 1),
        new("DS-1", "DS-1 · Bache", "Cavidad con la base a la vista.", 1),
        new("DF-1", "DF-1 · Ahuellamiento", "Depresión en la huella de las ruedas.", 1),
        new("SV-2", "SV-2 · Intervención urgente", "Bache de severidad alta en un carril: se repara en 48 horas.", 2),
    ];

    /// <summary>Crea el buscador sobre <paramref name="corpus"/>, ya indexado con <paramref name="generador"/>.</summary>
    protected abstract Task<IBuscadorDeFragmentos> CrearAsync(
        IReadOnlyList<Fragmento> corpus, IEmbeddingGenerator<string, Embedding<float>> generador, double umbralCoseno);

    [Test]
    public async Task UnoQueSoloEstaEnTerminos_EntraEnLosKFusionados()
    {
        var buscador = await CrearAsync(Corpus, Generador(), Umbral);

        var r = await buscador.BuscarAsync("¿Qué es FL-3?", nivel: 1, k: 2);

        // El coseno trae DS-1 y FL-1 con evidencia, y FL-3 a 0. Por términos sólo comparten «fl-3» FL-3 (y nadie más).
        Assert.That(r.PorCoseno.Where(p => p.Puntaje >= Umbral).Select(p => p.Id), Is.EquivalentTo(new[] { "DS-1", "FL-1" }));
        Assert.That(r.PorTerminos.Select(p => p.Id), Is.EqualTo(new[] { "FL-3" }));
        Assert.That(r.Fusion.Select(p => p.Id), Is.EqualTo(new[] { "DS-1", "FL-3" }), "FL-3 (1/61) le gana a FL-1 (1/62)");
    }

    [Test]
    public async Task SiElGeneradorSeCae_SiguePorTerminos()
    {
        var generador = Generador();
        var buscador = await CrearAsync(Corpus, generador, Umbral);
        generador.Caido = true;

        var r = await buscador.BuscarAsync("¿Qué es FL-3?", nivel: 1, k: 3);

        Assert.That(r.SoloTerminos, Is.True);
        Assert.That(r.Motivo, Does.Contain("términos"));
        Assert.That(r.PorCoseno, Is.Empty);
        Assert.That(r.Fusion.Select(p => p.Id), Is.EqualTo(new[] { "FL-3" }));
    }

    [Test]
    public async Task SinEvidenciaEnNingunaLista_DevuelveVacio()
    {
        var buscador = await CrearAsync(Corpus, Generador(), Umbral);

        var r = await buscador.BuscarAsync("precio del combustible", nivel: 1, k: 3);

        Assert.That(r.EsVacio, Is.True);
        Assert.That(r.PorTerminos, Is.Empty);
        Assert.That(r.PorCoseno, Is.Not.Empty, "el coseno ordenó igual: sin la evidencia, la fusión habría tenido un primer puesto");
    }

    [Test]
    public async Task NingunFragmentoSinEvidencia_EntraEnLaFusion()
    {
        var buscador = await CrearAsync(Corpus, Generador(), Umbral);

        var r = await buscador.BuscarAsync("¿Qué es FL-3?", nivel: 1, k: 10);

        // DF-1 está en la lista por coseno (a 0) y no comparte términos: no entra aunque sobre lugar.
        Assert.That(r.PorCoseno.Select(p => p.Id), Does.Contain("DF-1"));
        Assert.That(r.Fusion.Select(p => p.Id), Is.EquivalentTo(new[] { "DS-1", "FL-1", "FL-3" }));
    }

    [Test]
    public async Task ElNivel2_NuncaSePuntuaParaElNivel1()
    {
        var buscador = await CrearAsync(Corpus, Generador(), Umbral);
        const string pregunta = "Bache de severidad alta en un carril: se repara en 48 horas.";

        var nivel1 = await buscador.BuscarAsync(pregunta, nivel: 1, k: 5);
        var nivel2 = await buscador.BuscarAsync(pregunta, nivel: 2, k: 5);

        // Ni en las dos listas (lo puntuado) ni en la fusión, aunque la pregunta sea su texto exacto.
        Assert.That(nivel1.PorTerminos.Select(p => p.Id), Does.Not.Contain("SV-2"));
        Assert.That(nivel1.PorCoseno.Select(p => p.Id), Does.Not.Contain("SV-2"));
        Assert.That(nivel1.Fusion.Select(p => p.Id), Does.Not.Contain("SV-2"));
        Assert.That(nivel2.Fusion.Select(p => p.Id), Does.Contain("SV-2"));
    }

    [Test]
    public void LaDimensionDistinta_SeRechazaAlArrancar()
    {
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => CrearAsync(Corpus, Generador(768), Umbral));

        Assert.That(ex!.Message, Does.Contain("768").And.Contain("1024"));
    }
}

/// <summary>El contrato, con el buscador en memoria (la respuesta del caso).</summary>
[TestFixture]
public class ContratoEnMemoriaTests : ContratoDelBuscador
{
    protected override async Task<IBuscadorDeFragmentos> CrearAsync(
        IReadOnlyList<Fragmento> corpus, IEmbeddingGenerator<string, Embedding<float>> generador, double umbralCoseno) =>
        await BuscadorEnMemoria.CrearAsync(corpus, generador, umbralCoseno);
}
