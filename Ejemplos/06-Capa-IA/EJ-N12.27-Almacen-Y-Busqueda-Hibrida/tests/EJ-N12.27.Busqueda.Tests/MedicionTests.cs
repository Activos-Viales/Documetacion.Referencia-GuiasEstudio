using Inspeccion.Busqueda.Application;

namespace Inspeccion.Busqueda.Tests;

/// <summary>Las cifras de referencia salen de la guía de la capa de IA de Lab-Documentos (§8.5 y §11.4), no de esta salida.</summary>
public class MedicionTests
{
    [Test]
    public void LaReglaPareada_SeisAFavorYNingunoEnContra_DaP0031()
    {
        var a = Enumerable.Repeat(true, 6).Concat(Enumerable.Repeat(true, 4)).ToList();
        var b = Enumerable.Repeat(false, 6).Concat(Enumerable.Repeat(true, 4)).ToList();

        var c = Medicion.Comparar(a, b);

        Assert.That((c.AFavor, c.EnContra), Is.EqualTo((6, 0)));
        Assert.That(c.P, Is.EqualTo(2 * Math.Pow(0.5, 6)).Within(1e-12));
        Assert.That(c.SeAfirma, Is.True);
    }

    [Test]
    public void LaReglaPareada_SieteContraUno_DaP0070_YNoSeAfirma()
    {
        Assert.That(Medicion.PBinomialBilateral(7, 1), Is.EqualTo(0.0703125).Within(1e-12));
        Assert.That(new ComparacionPareada(7, 1, Medicion.PBinomialBilateral(7, 1)).SeAfirma, Is.False);
        Assert.That(Medicion.PBinomialBilateral(0, 0), Is.EqualTo(1));
    }

    [Test]
    public void ElAzar_ConDoceFragmentos()
    {
        var (enUno, mrr) = Medicion.Azar(12, 1);

        Assert.That(enUno, Is.EqualTo(1.0 / 12).Within(1e-12));
        Assert.That(Medicion.Azar(12, 3).TasaDeAcierto, Is.EqualTo(3.0 / 12).Within(1e-12));
        Assert.That(mrr, Is.EqualTo(0.259).Within(0.0005));
    }

    [Test]
    public void ElPuesto_TasaYMrr()
    {
        IReadOnlyList<Puntuado> lista = [new("A", 1), new("B", 1), new("C", 1)];
        Assert.That(Medicion.PuestoDelPrimerRelevante(lista, ["C", "B"]), Is.EqualTo(2));
        Assert.That(Medicion.PuestoDelPrimerRelevante(lista, ["Z"]), Is.Null);

        int?[] puestos = [1, 2, null, 4];
        Assert.That(Medicion.TasaDeAcierto(puestos, 1), Is.EqualTo(0.25));
        Assert.That(Medicion.TasaDeAcierto(puestos, 3), Is.EqualTo(0.5));
        Assert.That(Medicion.Mrr(puestos), Is.EqualTo((1 + 0.5 + 0 + 0.25) / 4).Within(1e-12));
    }
}
