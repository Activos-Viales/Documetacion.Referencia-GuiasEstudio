using Tramos.E2E.Entorno;
using Tramos.E2E.Panel;

namespace Tramos.E2E.Casos;

/// <summary>
/// US4: un código que ya existe se rechaza y el tramo existente no cambia. Cada caso da de alta su propio tramo por el
/// panel (FR-004, FR-008); si ese alta no se confirma, el caso falla ahí, con su captura.
/// </summary>
[Category("E2E")]
public sealed class CodigoExistenteTests : CasoDePuntaAPunta
{
    [Test]
    [Description("CA-2.8 de la 001")]
    public async Task E2E_4_1_Codigo_existente_se_rechaza_y_no_cambia_el_tramo()
    {
        // Llegar
        var codigo = await LlegarConUnTramoDadoDeAltaAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo, "NoPavimentada", 20m, 25.5m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await VerificarQueSeRechazoYNoCambioAsync("E2E-4.1", codigo);
    }

    [Test]
    [Description("CA-2.8 de la 001")]
    public async Task E2E_4_2_Codigo_existente_en_minusculas_se_rechaza_igual()
    {
        // Llegar
        var codigo = await LlegarConUnTramoDadoDeAltaAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo.ToLowerInvariant(), "NoPavimentada", 20m, 25.5m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await VerificarQueSeRechazoYNoCambioAsync("E2E-4.2", codigo);
    }

    /// <summary>
    /// Da de alta un código libre por el panel y vuelve a un «Nuevo tramo» vacío. Pasa por «Tramos de una ruta» porque
    /// el enlace a la misma página conserva el formulario y la confirmación anterior.
    /// </summary>
    private async Task<string> LlegarConUnTramoDadoDeAltaAsync()
    {
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();
        await NuevoTramo.CompletarAsync(codigo, "Pavimentada", 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();
        await NuevoTramo.LeerConfirmacionAsync();
        await Persona.IrATramosDeRutaAsync();
        await Persona.IrANuevoTramoAsync();
        return codigo;
    }

    private async Task VerificarQueSeRechazoYNoCambioAsync(string criterio, string codigo)
    {
        await NuevoTramo.VerificarMotivoAsync(criterio, "junto a «Código»",
            NuevoTramo.MotivosDe(PantallaNuevoTramo.Codigo), "Ya existe", codigo);
        Assert.That(await NuevoTramo.Confirmacion.CountAsync(), Is.Zero, $"{criterio}: no debe aparecer «Tramo creado».");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo),
            Is.EqualTo(new[] { new TramoEnPantalla(codigo, "Pavimentada", 12.350m, 18.900m) }),
            $"{criterio}: en la ruta {CodigosDeLaCorrida.Ruta} debe seguir una sola fila {codigo}, sin cambios.");
    }
}
