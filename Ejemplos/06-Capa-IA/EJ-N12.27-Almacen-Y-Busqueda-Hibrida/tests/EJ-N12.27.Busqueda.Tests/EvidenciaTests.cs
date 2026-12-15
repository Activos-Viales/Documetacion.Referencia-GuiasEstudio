using Inspeccion.Busqueda.Application;

namespace Inspeccion.Busqueda.Tests;

public class EvidenciaTests
{
    [Test]
    public void Exigir_DejaSoloLoQueCompartePalabrasOLlegaAlUmbral()
    {
        var (terminos, coseno) = Evidencia.Exigir([new("A", 1.2), new("B", 0)], [new("C", 0.55), new("D", 0.49)], umbralCoseno: 0.5);

        Assert.That(terminos.Select(p => p.Id), Is.EqualTo(new[] { "A" }));
        Assert.That(coseno.Select(p => p.Id), Is.EqualTo(new[] { "C" }));
    }

    [Test]
    public void SinEvidencia_LaBusquedaEsVacia_AunqueElCosenoHayaOrdenadoTodo()
    {
        var r = Evidencia.Fusionar([], [new("C", 0.2), new("D", 0.1)], umbralCoseno: 0.5, new FusionRrf(), k: 3, soloTerminos: false);

        Assert.That(r.EsVacio);
        Assert.That(r.PorCoseno, Has.Count.EqualTo(2), "el coseno ordenó: la fusión habría tenido un primer puesto");
    }
}
