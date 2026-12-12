using System.Globalization;

namespace Tramos.Domain.Tests;

// Datos del conjunto de ejemplo del caso: RN99990020 va del km 0 al 12,5 (ILUSTRATIVO).
public class TramoTests
{
    [Test]
    public void Crear_con_datos_validos_da_un_tramo_completo_con_su_longitud()
    {
        var tramo = Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);

        Assert.That(tramo.EstaIncompleto, Is.False);
        Assert.That(tramo.Codigo!.Ruta, Is.EqualTo("RN9999"));
        Assert.That(tramo.LongitudKm, Is.EqualTo(12.5m));
    }

    [Test]
    public void Crear_sin_codigo_da_un_tramo_incompleto()
    {
        var tramo = Tramo.Crear(null, Superficie.NoPavimentada, 0m, 3m);

        Assert.That(tramo.EstaIncompleto, Is.True);
    }

    [TestCase(20.0, 12.5)]
    [TestCase(10.0, 10.0)]
    public void Crear_con_el_destino_antes_del_origen_se_rechaza(double origen, double destino)
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, (decimal)origen, (decimal)destino));

        Assert.That(error!.Message, Does.Contain("mayor que la de origen"));
    }

    [Test]
    public void Crear_con_progresiva_de_origen_negativa_se_rechaza()
    {
        Assert.Throws<DomainException>(() => Tramo.Crear(null, Superficie.Pavimentada, -1m, 3m));
    }

    [Test]
    public void Crear_sin_elegir_la_superficie_se_rechaza()
    {
        // default(Superficie) es 0: ningún valor del enum.
        Assert.Throws<DomainException>(() => Tramo.Crear(null, default, 0m, 3m));
    }

    // La precisión 9,3 del diccionario de datos v1: hasta 999999.999 km, con tres decimales.

    [Test]
    public void Crear_con_la_progresiva_mas_grande_y_tres_decimales_se_acepta()
    {
        var tramo = Tramo.Crear(null, Superficie.Pavimentada, 12.345m, Tramo.ProgresivaMaximaKm);

        Assert.That(tramo.ProgresivaDestinoKm, Is.EqualTo(999_999.999m));
    }

    [TestCase("0", "1000000")]          // el destino pasa de 999999.999
    [TestCase("1000000", "1000001")]    // el origen también
    public void Crear_con_una_progresiva_fuera_de_rango_se_rechaza(string origen, string destino)
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, Km(origen), Km(destino)));

        Assert.That(error!.Message, Does.Contain("no puede pasar de 999999.999 km"));
    }

    [TestCase("0", "12.3456")]          // cuatro decimales en el destino
    [TestCase("0.0005", "12.5")]        // y en el origen
    public void Crear_con_mas_de_tres_decimales_se_rechaza(string origen, string destino)
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, Km(origen), Km(destino)));

        Assert.That(error!.Message, Does.Contain("hasta tres decimales"));
    }

    [Test]
    public void Crear_con_ceros_de_mas_a_la_derecha_se_acepta()
    {
        // 12.5000 tiene cuatro cifras decimales escritas, pero es el mismo número que 12.5.
        var tramo = Tramo.Crear(null, Superficie.Pavimentada, 0m, 12.5000m);

        Assert.That(tramo.ProgresivaDestinoKm, Is.EqualTo(12.5m));
    }

    // Los casos van como texto porque un atributo de C# no admite decimal; el punto es el separador decimal.
    private static decimal Km(string valor) => decimal.Parse(valor, CultureInfo.InvariantCulture);
}
