namespace Tramos.Domain.Tests;

public class CodigoDeTramoTests
{
    [Test]
    public void Dos_codigos_con_el_mismo_texto_son_el_mismo_codigo()
    {
        var uno = CodigoDeTramo.Crear("RN99990020");
        var otro = CodigoDeTramo.Crear(" rn99990020 ");

        Assert.That(otro, Is.EqualTo(uno));
    }

    [TestCase("RN9999002")]    // nueve caracteres
    [TestCase("RX99990020")]   // prefijo que no existe
    [TestCase("RN9999002A")]   // una letra donde va un dígito
    [TestCase("")]
    public void Un_codigo_con_otro_formato_se_rechaza(string valor)
    {
        Assert.Throws<DomainException>(() => CodigoDeTramo.Crear(valor));
    }
}
