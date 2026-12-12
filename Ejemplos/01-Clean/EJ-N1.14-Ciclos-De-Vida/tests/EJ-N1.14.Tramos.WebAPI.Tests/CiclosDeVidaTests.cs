using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.EnMemoria;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Cuánto vive lo que entrega el contenedor, mirado sobre el registro real de Program.cs (AddApplication y
/// AddInfrastructure). Cada ámbito (CreateScope) hace de un pedido. El entorno es Production a propósito:
/// en Development el contenedor revisa los ciclos de vida al arrancar; en Production no, y lo que se ve es el síntoma.
/// </summary>
public class CiclosDeVidaTests
{
    private WebApplicationFactory<Program> _fabrica = null!;

    [SetUp]
    public void Arrancar() =>
        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment("Production"));

    [TearDown]
    public void Apagar() => _fabrica.Dispose();

    [Test]
    public void Singleton_el_almacen_es_uno_para_toda_la_aplicacion()
    {
        using var pedido1 = _fabrica.Services.CreateScope();
        using var pedido2 = _fabrica.Services.CreateScope();

        var almacen1 = pedido1.ServiceProvider.GetRequiredService<AlmacenDeTramos>();
        var almacen2 = pedido2.ServiceProvider.GetRequiredService<AlmacenDeTramos>();

        Assert.That(almacen2, Is.SameAs(almacen1));
    }

    [Test]
    public void Scoped_cada_pedido_tiene_su_unidad_de_trabajo_y_al_terminar_se_descarta()
    {
        UnidadDeTrabajoEnMemoria unidad1;
        using (var pedido1 = _fabrica.Services.CreateScope())
        {
            unidad1 = pedido1.ServiceProvider.GetRequiredService<UnidadDeTrabajoEnMemoria>();
            var otraVez = (UnidadDeTrabajoEnMemoria)pedido1.ServiceProvider.GetRequiredService<IUnidadDeTrabajo>();

            // Dentro del mismo pedido, la misma.
            Assert.That(otraVez, Is.SameAs(unidad1));
            Assert.That(unidad1.Descartada, Is.False);
        }

        // El pedido terminó: el contenedor la descartó.
        Assert.That(unidad1.Descartada, Is.True);

        using var pedido2 = _fabrica.Services.CreateScope();
        var unidad2 = pedido2.ServiceProvider.GetRequiredService<UnidadDeTrabajoEnMemoria>();
        TestContext.Out.WriteLine($"pedido 1: unidad de trabajo n.º {unidad1.Numero}; pedido 2: n.º {unidad2.Numero}");

        // Otro pedido, otra.
        Assert.That(unidad2, Is.Not.SameAs(unidad1));
    }

    [Test]
    public void Transient_la_consulta_de_rutas_es_nueva_cada_vez()
    {
        using var pedido = _fabrica.Services.CreateScope();

        var consulta1 = pedido.ServiceProvider.GetRequiredService<IConsultaDeRutas>();
        var consulta2 = pedido.ServiceProvider.GetRequiredService<IConsultaDeRutas>();

        Assert.That(consulta2, Is.Not.SameAs(consulta1));
    }

    [Test]
    public async Task Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido()
    {
        // Dos pedidos de alta, uno después del otro, con los datos de la historia del alta. ILUSTRATIVOS.
        var altas = new[]
        {
            new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m),
            new AltaDeTramoCommand("RN99990050", Superficie.NoPavimentada, 31.5m, 40m),
        };
        var unidadesDeLosPedidos = new List<int>();

        foreach (var alta in altas)
        {
            using var pedido = _fabrica.Services.CreateScope();
            var handler = pedido.ServiceProvider.GetRequiredService<AltaDeTramoHandler>();
            await handler.Handle(alta);
            unidadesDeLosPedidos.Add(pedido.ServiceProvider.GetRequiredService<UnidadDeTrabajoEnMemoria>().Numero);
        }

        var almacen = _fabrica.Services.GetRequiredService<AlmacenDeTramos>();
        var unidadesQueConfirmaron = almacen.Confirmaciones.Select(c => c.UnidadDeTrabajo).ToList();
        foreach (var c in almacen.Confirmaciones)
            TestContext.Out.WriteLine($"{c.Codigo}: lo confirmó la unidad de trabajo n.º {c.UnidadDeTrabajo}");
        TestContext.Out.WriteLine($"unidades de los pedidos: {string.Join(", ", unidadesDeLosPedidos)}");

        Assert.That(unidadesQueConfirmaron, Is.EqualTo(unidadesDeLosPedidos),
            "cada alta tiene que confirmarla la unidad de trabajo de su propio pedido");
    }
}
