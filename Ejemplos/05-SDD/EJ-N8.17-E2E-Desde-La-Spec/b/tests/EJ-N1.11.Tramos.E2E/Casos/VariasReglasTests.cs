using Tramos.E2E.Entorno;
using Tramos.E2E.Panel;

namespace Tramos.E2E.Casos;

/// <summary>US3: un pedido que viola varias reglas muestra todos los motivos juntos, en el mismo resultado.</summary>
[Category("E2E")]
public sealed class VariasReglasTests : CasoDePuntaAPunta
{
    [Test]
    [Description("CA-2.4, CA-2.5, CA-2.6, CA-2.7, CA-2.11 de la 001")]
    public async Task E2E_3_1_Varias_reglas_muestran_todos_los_motivos()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo, "Pavimentada", -1m, -2.0001m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        const string junto = "junto a las progresivas";
        await NuevoTramo.VerificarMotivoAsync("E2E-3.1", junto, NuevoTramo.MotivosDeProgresivas, "no pueden ser negativas");
        await NuevoTramo.VerificarMotivoAsync("E2E-3.1", junto, NuevoTramo.MotivosDeProgresivas, "debe ser mayor que la inicial");
        await NuevoTramo.VerificarMotivoAsync("E2E-3.1", junto, NuevoTramo.MotivosDeProgresivas, "hasta tres decimales");
        Assert.That(await NuevoTramo.Confirmacion.CountAsync(), Is.Zero, "E2E-3.1: no debe aparecer «Tramo creado».");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo), Is.Empty,
            $"E2E-3.1: {codigo} no debe figurar en la ruta {CodigosDeLaCorrida.Ruta}.");
    }

    [Test]
    [Description("CA-2.2, CA-2.7 de la 001")]
    public async Task E2E_3_2_Formato_y_regla_se_muestran_a_la_vez()
    {
        // Llegar
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync("RX12", "Pavimentada", -1m, 5m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await NuevoTramo.VerificarMotivoAsync("E2E-3.2", "junto a «Código»",
            NuevoTramo.MotivosDe(PantallaNuevoTramo.Codigo), "RN, RH o RI, seguido de ocho dígitos");
        await NuevoTramo.VerificarMotivoAsync("E2E-3.2", "junto a las progresivas",
            NuevoTramo.MotivosDeProgresivas, "no pueden ser negativas");
    }
}
