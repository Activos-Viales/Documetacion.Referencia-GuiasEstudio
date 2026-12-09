namespace Tramos.Domain.Tests;

[Category("Unitaria")]
public class CodigoDeTramoTests
{
    [Test]
    public void CA_1_3_Codigo_con_espacios_y_minusculas_se_normaliza()
    {
        var creado = CodigoDeTramo.TryCrear("  rn99990040 ", out var codigo, out var motivo);

        Assert.That(creado, Is.True);
        Assert.That(motivo, Is.Null);
        Assert.That(codigo!.Valor, Is.EqualTo("RN99990040"));
        Assert.That(codigo.Ruta.Valor, Is.EqualTo("RN9999"));
    }

    [TestCase("RX12")]
    [TestCase("RN9999004")]
    [TestCase("RN99990O40")]
    [TestCase("RN999900401")]
    [TestCase("RX99990040")]
    [TestCase("RN٩٩٩٩0040")] // dígitos arábigo-índicos: \d los aceptaría (R-05)
    public void CA_2_2_Codigo_con_formato_invalido_se_rechaza_indicando_el_formato(string valor)
    {
        var creado = CodigoDeTramo.TryCrear(valor, out var codigo, out var motivo);

        Assert.That(creado, Is.False);
        Assert.That(codigo, Is.Null);
        Assert.That(motivo, Is.EqualTo(new MotivoDeRechazo("codigo",
            "El código debe tener 10 caracteres: RN, RH o RI, seguido de ocho dígitos (por ejemplo, RN99990040).")));
    }

    [TestCase("RH12340001", "RH1234")]
    [TestCase("ri00000000", "RI0000")]
    public void Los_tres_prefijos_de_ruta_se_admiten(string valor, string ruta)
    {
        Assert.That(CodigoDeTramo.TryCrear(valor, out var codigo, out _), Is.True);
        Assert.That(codigo!.Ruta.Valor, Is.EqualTo(ruta));
    }
}
