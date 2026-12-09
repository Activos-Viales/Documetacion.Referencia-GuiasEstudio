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
}
