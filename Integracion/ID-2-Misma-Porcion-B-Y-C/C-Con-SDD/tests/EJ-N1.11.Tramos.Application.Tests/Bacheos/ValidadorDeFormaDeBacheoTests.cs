using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class ValidadorDeFormaDeBacheoTests
{
    private const string CodigoObligatorio = "El código del tramo es obligatorio.";
    private const string ProgresivaObligatoria = "La progresiva es obligatoria.";
    private const string AreaObligatoria = "El área es obligatoria.";
    private const string PrecisionDelArea = "El área admite hasta dos decimales (0,01 m²).";

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void CA_2_1_Sin_codigo_del_tramo_esta_mal_formado(string? codigo) =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo(codigo, 4.25m, 3.75m)),
            Is.EqualTo(new[] { new MotivoDeRechazo("codigoTramo", CodigoObligatorio) }));

    [Test]
    public void CA_2_1_Sin_progresiva_esta_mal_formado() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo("RN99990020", null, 3.75m)),
            Is.EqualTo(new[] { new MotivoDeRechazo("progresiva", ProgresivaObligatoria) }));

    [Test]
    public void CA_2_1_Sin_area_esta_mal_formado() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo("RN99990020", 4.25m, null)),
            Is.EqualTo(new[] { new MotivoDeRechazo("area", AreaObligatoria) }));

    [Test]
    public void CA_2_1_Sin_ningun_dato_se_informa_un_motivo_por_campo() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo(null, null, null)), Is.EquivalentTo(new[]
        {
            new MotivoDeRechazo("codigoTramo", CodigoObligatorio),
            new MotivoDeRechazo("progresiva", ProgresivaObligatoria),
            new MotivoDeRechazo("area", AreaObligatoria),
        }));

    [Test]
    public void CA_2_6_Area_con_mas_de_dos_decimales_esta_mal_formada() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo("RN99990020", 4.25m, 3.755m)),
            Is.EqualTo(new[] { new MotivoDeRechazo("area", PrecisionDelArea) }));

    [Test]
    public void CA_2_6_Area_con_ceros_a_la_derecha_esta_bien_formada() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarAlta(new PedidoDeAltaDeBacheo("RN99990020", 4.25m, 3.750m)), Is.Empty);

    [Test]
    public void CA_4_3_Correccion_con_area_de_mas_de_dos_decimales_esta_mal_formada() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarCorreccion(new PedidoDeCorreccionDeArea(3.755m)),
            Is.EqualTo(new[] { new MotivoDeRechazo("area", PrecisionDelArea) }));

    [Test]
    public void CA_4_4_Correccion_sin_area_esta_mal_formada() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarCorreccion(new PedidoDeCorreccionDeArea(null)),
            Is.EqualTo(new[] { new MotivoDeRechazo("area", AreaObligatoria) }));

    [Test]
    public void Correccion_con_area_valida_esta_bien_formada() =>
        Assert.That(ValidadorDeFormaDeBacheo.ValidarCorreccion(new PedidoDeCorreccionDeArea(4.10m)), Is.Empty);
}
