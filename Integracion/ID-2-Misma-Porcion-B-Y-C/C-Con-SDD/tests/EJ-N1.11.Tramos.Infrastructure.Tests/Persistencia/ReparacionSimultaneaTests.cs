using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>Dos reparaciones simultáneas del mismo bacheo: exactamente una se acepta (FR-011, 002 R-09).</summary>
[Category("Integracion")]
public class ReparacionSimultaneaTests
{
    [SetUp]
    public async Task PrepararAsync()
    {
        await BaseDePruebas.VaciarAsync();
        await RegistroDeModificacionTests.AgregarTramoAsync();
    }

    [Test]
    public async Task CA_5_4_Dos_contextos_marcan_reparado_a_la_vez_y_solo_uno_se_acepta()
    {
        var id = (await RegistroDeModificacionTests.AgregarBacheoAsync()).Bacheo.Id;
        await using var primero = BaseDePruebas.CrearContexto("ana.carga");
        await using var segundo = BaseDePruebas.CrearContexto("beto.carga");

        // La demora dentro del cambio deja al otro pedido esperando el bloqueo: sin FOR UPDATE, los dos leerían el
        // bacheo Detectado y los dos se aceptarían.
        static IReadOnlyList<MotivoDeRechazo> MarcarConDemora(Bacheo bacheo)
        {
            Thread.Sleep(200);
            return bacheo.MarcarReparado();
        }

        var resultados = await Task.WhenAll(
            Task.Run(() => new RepositorioDeBacheos(primero).ModificarAsync(id, MarcarConDemora)),
            Task.Run(() => new RepositorioDeBacheos(segundo).ModificarAsync(id, MarcarConDemora)));

        Assert.That(resultados.OfType<ResultadoDeModificacion.Modificado>().Count(), Is.EqualTo(1));
        var rechazado = resultados.OfType<ResultadoDeModificacion.Rechazado>().Single();
        Assert.That(rechazado.Motivos, Is.EqualTo(new[] { new MotivoDeRechazo("estado", "El bacheo ya está reparado.") }));

        var fila = await RegistroDeModificacionTests.LeerFilaAsync(id);
        var ganador = resultados.OfType<ResultadoDeModificacion.Modificado>().Single().Ficha.AutorModificacion;
        Assert.That(fila.Estado, Is.EqualTo("Reparado"));
        Assert.That(fila.AutorModificacion, Is.EqualTo(ganador).And.AnyOf("ana.carga", "beto.carga"));
    }
}
