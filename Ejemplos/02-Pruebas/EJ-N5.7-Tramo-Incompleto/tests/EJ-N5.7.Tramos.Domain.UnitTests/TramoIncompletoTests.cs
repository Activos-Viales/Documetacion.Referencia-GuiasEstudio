namespace Tramos.Domain.UnitTests;

// La regla, del diccionario de datos v1 (campo «Código»): un tramo sin código está incompleto,
// y sin código tampoco tiene ruta, porque la ruta son los seis primeros caracteres del código.
// Cada prueba da una entrada a Tramo.Crear y mira una salida. Sin base, sin pantalla y sin dobles.
// Datos del conjunto de ejemplo del caso: RN99990020, del km 0 al 12,5 (ILUSTRATIVO).
public class TramoIncompletoTests
{
    [Test]
    public void Un_tramo_sin_codigo_esta_incompleto()
    {
        // Preparar: la entrada es un tramo sin código, como llega desde QGIS.
        CodigoDeTramo? sinCodigo = null;

        // Actuar
        var tramo = Tramo.Crear(sinCodigo, Superficie.NoPavimentada, 0m, 3m);

        // Verificar: una sola salida, la de la regla.
        Assert.That(tramo.EstaIncompleto, Is.True);
    }

    [Test]
    public void Un_tramo_con_codigo_no_esta_incompleto()
    {
        var codigo = CodigoDeTramo.Crear("RN99990020");

        var tramo = Tramo.Crear(codigo, Superficie.Pavimentada, 0m, 12.5m);

        Assert.That(tramo.EstaIncompleto, Is.False);
    }

    [Test]
    public void Un_tramo_sin_codigo_no_tiene_ruta()
    {
        var tramo = Tramo.Crear(null, Superficie.NoPavimentada, 0m, 3m);

        Assert.That(tramo.Codigo?.Ruta, Is.Null);
    }
}
