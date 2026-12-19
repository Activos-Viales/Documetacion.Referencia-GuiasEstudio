using Inspeccion.Busqueda.Application;

namespace Inspeccion.Busqueda.Tests;

public class ListaPorTerminosTests
{
    private static readonly IReadOnlyList<Fragmento> Corpus =
    [
        new("FL-1", "FL-1 · Fisura transversal", "Fisura que cruza el carril. No se confunde con FL-3.", 1),
        new("FL-3", "FL-3 · Fisura longitudinal", "Fisura paralela al eje de la calzada.", 1),
        new("DS-1", "DS-1 · Bache", "Cavidad con la base a la vista.", 1),
        new("SV-2", "SV-2 · Intervención urgente", "Un bache de severidad alta se repara en 48 horas.", 2),
    ];

    [Test]
    public void Normaliza_TildesPluralesYPalabrasVacias_YDejaLosCodigosEnteros()
    {
        Assert.That(ListaPorTerminos.Terminos("¿Qué dice el manual sobre las fisuras FL-3 y las Intervenciones longitudinales?"),
            Is.EqualTo(new[] { "fisura", "fl-3", "intervencion", "longitudinal" }));
    }

    [Test]
    public void ElTerminoRaro_PesaMasQueElComun()
    {
        // Nivel 1: tres fichas. «bache» está en una (1 + ln 3 = 2,099) y «fisura», en dos (1 + ln 1,5 = 1,405).
        var lista = new ListaPorTerminos(Corpus).Ordenar("fisura o bache", nivel: 1);

        Assert.That(lista.Select(p => p.Id), Is.EqualTo(new[] { "DS-1", "FL-1", "FL-3" }));
        Assert.That(lista[0].Puntaje, Is.EqualTo(1 + Math.Log(3)).Within(1e-12));
        Assert.That(lista[1].Puntaje, Is.EqualTo(1 + Math.Log(1.5)).Within(1e-12));
    }

    [Test]
    public void ElCodigo_DistingueLaFicha()
    {
        // «fl-3» está en FL-3 y en FL-1, que la nombra; DS-1 no comparte nada.
        var lista = new ListaPorTerminos(Corpus).Ordenar("¿Qué dice el manual sobre FL-3?", nivel: 1);

        Assert.That(lista.Select(p => p.Id), Is.EqualTo(new[] { "FL-1", "FL-3" }));
    }

    [Test]
    public void Ordena_NoFiltra_YNoTraeLoQueNoComparteNada()
    {
        var lista = new ListaPorTerminos(Corpus).Ordenar("cavidad en el carril", nivel: 1);

        Assert.That(lista.Select(p => p.Id), Is.EquivalentTo(new[] { "DS-1", "FL-1" }));
        Assert.That(lista.All(p => p.Puntaje > 0));
    }

    [Test]
    public void ElNivel2_NoSePuntuaParaElNivel1()
    {
        var paraNivel1 = new ListaPorTerminos(Corpus).Ordenar("bache de severidad alta", nivel: 1);
        var paraNivel2 = new ListaPorTerminos(Corpus).Ordenar("bache de severidad alta", nivel: 2);

        Assert.That(paraNivel1.Select(p => p.Id), Is.EqualTo(new[] { "DS-1" }));
        Assert.That(paraNivel2[0].Id, Is.EqualTo("SV-2"));
    }
}
