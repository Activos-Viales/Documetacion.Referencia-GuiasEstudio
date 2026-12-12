using Tramos.E2E.Entorno;
using Tramos.E2E.Panel;

namespace Tramos.E2E.Casos;

/// <summary>US5: un usuario de consulta no puede dar de alta.</summary>
[Category("E2E")]
public sealed class UsuarioDeConsultaTests : CasoDePuntaAPunta
{
    [Test]
    [Description("CA-1.4, CA-2.11 de la 001")]
    public async Task E2E_5_1_Usuario_de_consulta_no_puede_dar_de_alta()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Consulta);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync(codigo, "Pavimentada", 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        await NuevoTramo.VerificarMotivoAsync("E2E-5.1", "en el aviso", NuevoTramo.Aviso, "Sin permiso");
        Assert.That(await NuevoTramo.Confirmacion.CountAsync(), Is.Zero, "E2E-5.1: no debe aparecer «Tramo creado».");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo), Is.Empty,
            $"E2E-5.1: {codigo} no debe figurar en la ruta {CodigosDeLaCorrida.Ruta}.");
    }
}
