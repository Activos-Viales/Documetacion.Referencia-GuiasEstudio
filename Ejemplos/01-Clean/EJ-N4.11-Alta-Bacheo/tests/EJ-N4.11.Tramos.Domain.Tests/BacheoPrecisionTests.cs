namespace Tramos.Domain.Tests;

/// <summary>
/// Las precisiones del diccionario de datos v1 para el bacheo (progresiva 9,3; área 7,2) y el dato que nombra cada
/// rechazo. Son reglas del centro: valen igual si el bacheo llega del panel, de la API o de una prueba.
/// </summary>
public class BacheoPrecisionTests
{
    private static Tramo TramoDeEjemplo() =>
        Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);

    [TestCase(1.234, "El área del bacheo admite hasta dos decimales.")]
    [TestCase(100000, "El área del bacheo no puede pasar de 99999.99 m².")]
    [TestCase(0, "El área del bacheo tiene que ser mayor que cero.")]
    public void Un_area_fuera_del_diccionario_se_rechaza_y_nombra_el_area(decimal areaM2, string mensaje)
    {
        var ex = Assert.Throws<DomainException>(() => Bacheo.Crear(TramoDeEjemplo(), 3.25m, areaM2));
        TestContext.Out.WriteLine($"{areaM2} -> {ex!.Dato}: {ex.Message}");

        Assert.That(ex.Message, Is.EqualTo(mensaje));
        Assert.That(ex.Dato, Is.EqualTo(nameof(Bacheo.AreaM2)));
    }

    [Test]
    public void El_area_con_dos_decimales_y_la_maxima_valen()
    {
        Assert.DoesNotThrow(() => Bacheo.Crear(TramoDeEjemplo(), 3.25m, 1.80m));
        Assert.DoesNotThrow(() => Bacheo.Crear(TramoDeEjemplo(), 3.25m, 99_999.99m));
    }

    [TestCase(3.2505, "El bacheo tiene una progresiva con cuatro decimales")]
    [TestCase(13.0, "El bacheo está fuera del tramo")]
    public void Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(decimal progresivaKm, string caso)
    {
        var ex = Assert.Throws<DomainException>(() => Bacheo.Crear(TramoDeEjemplo(), progresivaKm, 1.80m));
        TestContext.Out.WriteLine($"{caso}: {progresivaKm} -> {ex!.Dato}: {ex.Message}");

        Assert.That(ex.Dato, Is.EqualTo(nameof(Bacheo.ProgresivaKm)));
    }

    [Test]
    public void Corregir_el_area_con_tres_decimales_se_rechaza_y_el_area_queda()
    {
        var bacheo = Bacheo.Crear(TramoDeEjemplo(), 3.25m, 1.80m);

        Assert.Throws<DomainException>(() => bacheo.CorregirArea(2.105m));
        Assert.That(bacheo.AreaM2, Is.EqualTo(1.80m));
    }
}
