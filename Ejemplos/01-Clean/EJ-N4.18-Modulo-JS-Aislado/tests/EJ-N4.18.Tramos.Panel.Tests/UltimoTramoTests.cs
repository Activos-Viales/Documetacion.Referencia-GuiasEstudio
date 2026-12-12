using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using NUnit.Framework;
using Tramos.Panel.Components.Pages;

namespace Tramos.Panel.Tests;

/// <summary>
/// bUnit pinta la página en memoria, sin navegador y sin circuito. En lugar del IJSRuntime real
/// va NavegadorDePrueba, que anota cada llamada: así se ve cuándo se importa el módulo, qué se le
/// pide y cuándo se libera.
/// </summary>
public class UltimoTramoTests
{
    private BunitContext _contexto = default!;
    private NavegadorDePrueba _navegador = default!;

    [SetUp]
    public void Crear()
    {
        _contexto = new BunitContext();
        _navegador = new NavegadorDePrueba();
        _contexto.Services.AddSingleton<IJSRuntime>(_navegador);
    }

    [TearDown]
    public void Cerrar()
    {
        foreach (var linea in _navegador.Anotaciones)
            NUnit.Framework.TestContext.Out.WriteLine($"  JS ← {linea}");
        _contexto.Dispose();
    }

    [Test]
    public void Importa_el_modulo_despues_del_primer_render_una_sola_vez()
    {
        _navegador.Almacen["tramos.ultimo"] = "RN99990020";

        var pagina = _contexto.Render<UltimoTramo>();
        pagina.Render(); // un segundo render no vuelve a importar

        Assert.That(_navegador.Anotaciones, Is.EqualTo(new[]
        {
            "import(./js/ultimo-tramo.js)",
            "modulo.leer(tramos.ultimo)",
        }));
        Assert.That(pagina.Find("#recordado").TextContent, Is.EqualTo("El último que consultaste: RN99990020."));
    }

    [Test]
    public void Recordar_le_pide_al_modulo_que_guarde_el_codigo()
    {
        var pagina = _contexto.Render<UltimoTramo>();

        pagina.Find("#codigo").Change(" RN99990040 ");
        pagina.Find("#recordar").Click();

        Assert.That(_navegador.Anotaciones[^1], Is.EqualTo("modulo.guardar(tramos.ultimo, RN99990040)"));
        Assert.That(_navegador.Almacen["tramos.ultimo"], Is.EqualTo("RN99990040"));
        Assert.That(pagina.Find("#recordado").TextContent, Is.EqualTo("El último que consultaste: RN99990040."));
    }

    [Test]
    public async Task Al_descartar_la_pagina_libera_el_modulo()
    {
        _contexto.Render<UltimoTramo>();

        await _contexto.DisposeComponentsAsync();

        Assert.That(_navegador.Anotaciones[^1], Is.EqualTo("modulo.dispose"));
        Assert.That(_navegador.Modulo!.Liberado, Is.True);
    }

    [Test]
    public void Con_el_circuito_cerrado_liberar_no_rompe_la_pagina()
    {
        _navegador.CircuitoCerrado = true;
        _contexto.Render<UltimoTramo>();

        Assert.DoesNotThrowAsync(async () => await _contexto.DisposeComponentsAsync());
        Assert.That(_navegador.Anotaciones[^1], Is.EqualTo("modulo.dispose → JSDisconnectedException"));
    }
}
