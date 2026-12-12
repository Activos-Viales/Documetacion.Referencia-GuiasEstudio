using Tramos.E2E.Entorno;
using Tramos.E2E.Panel;

namespace Tramos.E2E.Casos;

/// <summary>
/// US2: un pedido con errores de forma muestra el motivo junto al campo. Cada ausencia se verifica después de ver el
/// motivo que el caso sí espera (E-09).
/// </summary>
[Category("E2E")]
public sealed class ErroresDeFormaTests : CasoDePuntaAPunta
{
    [Test]
    [Description("CA-2.3, CA-2.11 de la 001")]
    public async Task E2E_2_1_Sin_superficie_muestra_el_motivo_junto_al_campo()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo, null, 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await NuevoTramo.VerificarMotivoAsync("E2E-2.1", "junto a «Superficie»",
            NuevoTramo.MotivosDe(PantallaNuevoTramo.Superficie), "obligatoria", "Pavimentada", "NoPavimentada");
        Assert.That(await NuevoTramo.Confirmacion.CountAsync(), Is.Zero, "E2E-2.1: no debe aparecer «Tramo creado».");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo), Is.Empty,
            $"E2E-2.1: {codigo} no debe figurar en la ruta {CodigosDeLaCorrida.Ruta}.");
    }

    [Test]
    [Description("CA-2.1, CA-2.11 de la 001")]
    public async Task E2E_2_2_Sin_codigo_muestra_el_motivo_junto_al_campo()
    {
        // Llegar
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync("", "Pavimentada", 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await NuevoTramo.VerificarMotivoAsync("E2E-2.2", "junto a «Código»",
            NuevoTramo.MotivosDe(PantallaNuevoTramo.Codigo), "obligatorio");
        Assert.That(await NuevoTramo.Confirmacion.CountAsync(), Is.Zero, "E2E-2.2: no debe aparecer «Tramo creado».");
    }

    [Test]
    [Description("CA-2.12 de la 001")]
    public async Task E2E_2_3_Error_de_forma_no_evalua_las_reglas()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo, null, -1m, 18.900m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await NuevoTramo.VerificarMotivoAsync("E2E-2.3", "junto a «Superficie»",
            NuevoTramo.MotivosDe(PantallaNuevoTramo.Superficie), "obligatoria");
        Assert.That(await NuevoTramo.MotivosDeProgresivas.AllInnerTextsAsync(), Is.Empty,
            "E2E-2.3: con un error de forma no se evalúan las reglas; no debe haber motivos junto a las progresivas.");
    }
}
