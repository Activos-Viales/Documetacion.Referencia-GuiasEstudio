namespace Tramos.Domain.Tests;

/// <summary>
/// La modificación del tramo (historia HC-4): las mismas reglas que al crear, revisadas antes de cambiar nada.
/// Si una falla, el tramo queda como estaba, y el rechazo nombra su dato.
/// </summary>
public class ModificarTramoTests
{
    private static Tramo Rn99990030() =>
        Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m);

    [Test]
    public void Cambiar_la_superficie_a_pavimentada()
    {
        var tramo = Rn99990030();

        tramo.Modificar(Superficie.Pavimentada, 12.5m, 20m);

        Assert.That(tramo.Superficie, Is.EqualTo(Superficie.Pavimentada));
    }

    [TestCase(20.0, 12.5, nameof(Tramo.ProgresivaDestinoKm))]   // destino menor que el origen
    [TestCase(-1.0, 20.0, nameof(Tramo.ProgresivaOrigenKm))]
    [TestCase(12.5, 20.0005, nameof(Tramo.ProgresivaDestinoKm))]  // cuatro decimales
    public void Un_cambio_que_rompe_una_regla_no_cambia_nada_y_nombra_el_dato(decimal origen, decimal destino, string dato)
    {
        var tramo = Rn99990030();

        var ex = Assert.Throws<DomainException>(() => tramo.Modificar(Superficie.Pavimentada, origen, destino));
        TestContext.Out.WriteLine($"{origen} a {destino} -> {ex!.Dato}: {ex.Message}");

        Assert.That(ex.Dato, Is.EqualTo(dato));
        Assert.That(tramo.Superficie, Is.EqualTo(Superficie.NoPavimentada), "ni la superficie, que era válida");
        Assert.That(tramo.ProgresivaOrigenKm, Is.EqualTo(12.5m));
        Assert.That(tramo.ProgresivaDestinoKm, Is.EqualTo(20m));
    }

    [Test]
    public void El_codigo_con_otro_formato_nombra_el_codigo()
    {
        var ex = Assert.Throws<DomainException>(() => CodigoDeTramo.Crear("RX12"));

        Assert.That(ex!.Dato, Is.EqualTo(nameof(Tramo.Codigo)));
    }
}
