namespace Tramos.Domain.Tests;

[Category("Unitaria")]
public class CodigoDeRutaTests
{
    [Test]
    public void Se_normaliza_recortando_y_pasando_a_mayusculas()
    {
        var creado = CodigoDeRuta.TryCrear(" rn9999 ", out var ruta);

        Assert.That(creado, Is.True);
        Assert.That(ruta!.Valor, Is.EqualTo("RN9999"));
    }

    [TestCase("RX1234")]
    [TestCase("RN999")]
    [TestCase("RN99990")]
    [TestCase("")]
    [TestCase(null)]
    public void Un_codigo_con_formato_invalido_no_se_crea(string? valor)
    {
        var creado = CodigoDeRuta.TryCrear(valor, out var ruta);

        Assert.That(creado, Is.False);
        Assert.That(ruta, Is.Null);
    }
}
