using System.Diagnostics;
using Tramos.E2E.Entorno;
using Tramos.E2E.Panel;

namespace Tramos.E2E.Casos;

/// <summary>US1: el alta de un tramo válido se confirma y aparece en la ruta.</summary>
[Category("E2E")]
public sealed class AltaValidaTests : CasoDePuntaAPunta
{
    [Test]
    [Description("CA-1.1, SC-003, SC-002 de la 001")]
    public async Task E2E_1_1_Alta_valida_se_confirma_y_aparece_en_la_ruta()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        var reloj = Stopwatch.StartNew();
        await NuevoTramo.CompletarAsync(codigo, "Pavimentada", 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();
        reloj.Stop();

        // Verificar
        var esperado = new TramoEnPantalla(codigo, "Pavimentada", 12.350m, 18.900m);
        var confirmacion = await NuevoTramo.LeerConfirmacionAsync();
        Assert.That(confirmacion.Identificador, Is.Not.Empty, "E2E-1.1: la confirmación no muestra el identificador.");
        Assert.That(confirmacion.Tramo, Is.EqualTo(esperado), "E2E-1.1: datos de la confirmación.");
        Assert.That(reloj.Elapsed, Is.LessThan(TimeSpan.FromSeconds(60)),
            "E2E-1.1 (SC-005): desde el primer campo hasta ver «Tramo creado».");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo), Is.EqualTo(new[] { esperado }),
            $"E2E-1.1: en la ruta {CodigosDeLaCorrida.Ruta} se esperaba una sola fila {codigo}.");
    }

    [Test]
    [Description("CA-1.3 de la 001")]
    public async Task E2E_1_2_Codigo_con_espacios_y_minusculas_se_normaliza()
    {
        // Llegar
        var codigo = Codigos.Siguiente();
        await Persona.AbrirElPanelAsync();
        await Persona.IngresarAsync(Carga);
        await Persona.IrANuevoTramoAsync();

        // Actuar
        await NuevoTramo.CompletarAsync("  " + codigo.ToLowerInvariant() + " ", "Pavimentada", 12.350m, 18.900m);
        await NuevoTramo.GuardarAsync();

        // Verificar
        var esperado = new TramoEnPantalla(codigo, "Pavimentada", 12.350m, 18.900m);
        var confirmacion = await NuevoTramo.LeerConfirmacionAsync();
        Assert.That(confirmacion.Tramo.Codigo, Is.EqualTo(codigo),
            "E2E-1.2: la confirmación debe mostrar el código en mayúsculas y sin espacios.");
        await Persona.IrATramosDeRutaAsync();
        await TramosDeRuta.BuscarAsync(CodigosDeLaCorrida.Ruta);
        Assert.That(await TramosDeRuta.FilasDeAsync(codigo), Is.EqualTo(new[] { esperado }),
            $"E2E-1.2: en la ruta {CodigosDeLaCorrida.Ruta} se esperaba una sola fila {codigo}, normalizado.");
    }
}
