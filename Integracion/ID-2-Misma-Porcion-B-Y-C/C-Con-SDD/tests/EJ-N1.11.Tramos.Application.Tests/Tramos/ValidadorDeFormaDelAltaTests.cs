using Tramos.Domain;

namespace Tramos.Application.Tests;

[Category("Unitaria")]
public class ValidadorDeFormaDelAltaTests
{
    private const string SuperficieInvalida = "La superficie es obligatoria y debe ser una de: Pavimentada, NoPavimentada.";

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void CA_2_1_Sin_codigo_el_pedido_esta_mal_formado(string? codigo)
    {
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta(codigo, "Pavimentada", 12.350m, 18.900m));

        Assert.That(forma.EsValida, Is.False);
        Assert.That(forma.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("codigo", "El código es obligatorio.") }));
    }

    [TestCase(null)]
    [TestCase("pavimentada")]
    [TestCase(" Pavimentada")]
    [TestCase("Pavimentada ")]
    [TestCase("Asfalto")]
    [TestCase("0")]
    [TestCase("")]
    public void CA_2_3_Superficie_ausente_o_fuera_del_catalogo_esta_mal_formada_e_indica_las_admitidas(string? superficie)
    {
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta("RN99990040", superficie, 12.350m, 18.900m));

        Assert.That(forma.EsValida, Is.False);
        Assert.That(forma.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("superficie", SuperficieInvalida) }));
    }

    [TestCase("Pavimentada", Superficie.Pavimentada)]
    [TestCase("NoPavimentada", Superficie.NoPavimentada)]
    public void Las_superficies_del_catalogo_escritas_exactamente_se_aceptan(string texto, Superficie esperada)
    {
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta("RN99990040", texto, 12.350m, 18.900m));

        Assert.That(forma.EsValida, Is.True);
        Assert.That(forma.Pedido!.Superficie, Is.EqualTo(esperada));
    }

    [Test]
    public void Sin_progresivas_el_pedido_esta_mal_formado()
    {
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta("RN99990040", "Pavimentada", null, null));

        Assert.That(forma.EsValida, Is.False);
        Assert.That(forma.Motivos, Is.EqualTo(new[]
        {
            new MotivoDeRechazo("progresivaInicial", "La progresiva inicial es obligatoria."),
            new MotivoDeRechazo("progresivaFinal", "La progresiva final es obligatoria."),
        }));
    }

    [Test]
    public void Varios_errores_de_forma_se_informan_todos_juntos()
    {
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta(null, "Asfalto", null, 18.900m));

        Assert.That(forma.Motivos.Select(m => m.Campo), Is.EqualTo(new[] { "codigo", "superficie", "progresivaInicial" }));
    }

    [Test]
    public void El_codigo_con_formato_invalido_no_es_un_error_de_forma()
    {
        // El formato del código es una regla del dominio (422), no de forma (CA-2.2).
        var forma = ValidadorDeFormaDelAlta.Validar(new PedidoDeAlta("RX12", "Pavimentada", 12.350m, 18.900m));

        Assert.That(forma.EsValida, Is.True);
    }
}
