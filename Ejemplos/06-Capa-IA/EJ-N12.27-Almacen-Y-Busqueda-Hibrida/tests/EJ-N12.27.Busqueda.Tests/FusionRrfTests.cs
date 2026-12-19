using Inspeccion.Busqueda.Application;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// La fusión, con dos listas dadas y el resultado calculado a mano. Cada lista trae su propio puntaje, en escalas
/// distintas (un conteo de términos y un coseno): la fusión no los mira, sólo el puesto.
/// </summary>
public class FusionRrfTests
{
    // Términos: A, B, C (puntajes 9; 4; 3,5). Coseno: B, D, A (0,81; 0,62; 0,40).
    private static readonly IReadOnlyList<Puntuado> PorTerminos = [new("A", 9.0), new("B", 4.0), new("C", 3.5)];
    private static readonly IReadOnlyList<Puntuado> PorCoseno = [new("B", 0.81), new("D", 0.62), new("A", 0.40)];

    [Test]
    public void ElOrden_EsElCalculadoAMano()
    {
        // Con la constante 60 y el puesto desde 1:
        //   B = 1/62 + 1/61 = 0,032522    A = 1/61 + 1/63 = 0,032266
        //   D = 1/62        = 0,016129    C = 1/63        = 0,015873
        // Si se promediaran los puntajes, A (9 y 0,40) iría primero y C (3,5) antes que B: esta prueba falla.
        var fusion = new FusionRrf().Fusionar([PorTerminos, PorCoseno], k: 4);

        Assert.That(fusion.Select(p => p.Id), Is.EqualTo(new[] { "B", "A", "D", "C" }));
    }

    [Test]
    public void ElPuesto_EmpiezaEn1()
    {
        // Con el puesto desde 0, B valdría 1/61 + 1/60 y D, 1/61: esta prueba falla.
        var fusion = new FusionRrf().Fusionar([PorTerminos, PorCoseno], k: 4).ToDictionary(p => p.Id, p => p.Puntaje);

        Assert.That(fusion["B"], Is.EqualTo(1.0 / 62 + 1.0 / 61).Within(1e-12));
        Assert.That(fusion["A"], Is.EqualTo(1.0 / 61 + 1.0 / 63).Within(1e-12));
        Assert.That(fusion["D"], Is.EqualTo(1.0 / 62).Within(1e-12));
        Assert.That(fusion["C"], Is.EqualTo(1.0 / 63).Within(1e-12));
    }

    [Test]
    public void LaConstante_EsLaDeRrfYSeDeclara()
    {
        Assert.That(FusionRrf.ConstanteDeRrf, Is.EqualTo(60));
        Assert.That(new FusionRrf().Constante, Is.EqualTo(60));
        // Otra constante es otra fusión: con 2 (la de Qdrant por omisión), B = 1/4 + 1/3.
        Assert.That(new FusionRrf(2).Fusionar([PorTerminos, PorCoseno], 1)[0].Puntaje, Is.EqualTo(1.0 / 4 + 1.0 / 3).Within(1e-12));
    }

    [Test]
    public void UnoQueSoloEstaEnTerminos_EntraEnLosK()
    {
        // X encabeza sólo la lista por términos; el coseno trae otros cinco. X (1/61) le gana a los que el coseno pone segundos.
        IReadOnlyList<Puntuado> terminos = [new("X", 2.0)];
        IReadOnlyList<Puntuado> coseno = [new("P", 0.9), new("Q", 0.8), new("R", 0.7), new("S", 0.6), new("T", 0.5)];

        var fusion = new FusionRrf().Fusionar([terminos, coseno], k: 3);

        Assert.That(fusion.Select(p => p.Id), Is.EqualTo(new[] { "P", "X", "Q" }));
    }

    [Test]
    public void SinListas_NoHayPrimerPuesto()
    {
        Assert.That(new FusionRrf().Fusionar([[], []], k: 3), Is.Empty);
    }
}
