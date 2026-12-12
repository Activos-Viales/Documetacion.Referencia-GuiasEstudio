using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Propio de ID-1 (I4; HC-8, U-N2.5 y U-N3.6): el autor sale de la identidad en las cuatro escrituras del compromiso,
/// el alta y la modificación del tramo y del bacheo, y la fecha la pone el servidor. Cada pedido trae en el cuerpo
/// otro autor («otra.persona», ILUSTRATIVO): no cuenta. El autor se lee dos veces, en la fila (SQL, aparte de la API)
/// y en la trazabilidad que da la API con sesión, y tiene que ser el nombre de la cuenta que pidió, no sólo «algo».
/// EJ-N3.15 prueba el alta del tramo; esto suma la modificación y el bacheo, que esa cadena no tenía.
/// PdC-3 corre estas mismas pruebas contra un modelo malo (Integracion/Pruebas-De-Concepto/PdC-3-…).
/// </summary>
[Category("Base")]
public class AutorDelCompromisoTests : ApiConBase
{
    protected const string AutorFalso = "otra.persona";

    private async Task<Guid> IdDelTramoAsync(string codigo)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return (await db.Tramos.SingleAsync(t => t.Codigo == valor)).Id;
    }

    private static Guid IdDeLaUbicacion(HttpResponseMessage respuesta) =>
        Guid.Parse(respuesta.Headers.Location!.ToString().TrimEnd('/').Split('/')[^1]);

    private async Task ComprobarAsync(string tabla, string recurso, Guid id, string autorDelAlta, string autorDeLaModificacion)
    {
        var fila = await TrazabilidadEnLaBaseAsync(tabla, id);
        TestContext.Out.WriteLine($"{tabla} {id} en la base: alta {fila.AutorDelAlta} {fila.FechaDeAlta:O}; " +
                                  $"modificación {fila.AutorDeLaModificacion} {fila.FechaDeModificacion:O}");
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Get, $"/api/{recurso}/{id}/trazabilidad");
        var api = JsonDocument.Parse(cuerpo).RootElement;

        Assert.Multiple(() =>
        {
            Assert.That(fila.AutorDelAlta, Is.EqualTo(autorDelAlta), "autor del alta, en la base");
            Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(autorDeLaModificacion), "autor de la modificación, en la base");
            Assert.That(fila.FechaDeModificacion, Is.GreaterThanOrEqualTo(fila.FechaDeAlta));
            Assert.That(fila.FechaDeModificacion, Is.EqualTo(DateTimeOffset.UtcNow).Within(TimeSpan.FromMinutes(5)),
                "la fecha es la del servidor, ahora");
            Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(api.GetProperty("autorDelAlta").GetString(), Is.EqualTo(autorDelAlta), "autor del alta, por la API");
            Assert.That(api.GetProperty("autorDeLaModificacion").GetString(), Is.EqualTo(autorDeLaModificacion),
                "autor de la modificación, por la API");
        });
    }

    [Test]
    public async Task El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            $$"""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":25,"autor":"{{AutorFalso}}","autorDelAlta":"{{AutorFalso}}"}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));
        await ComprobarAsync("Tramos", "tramos", IdDeLaUbicacion(respuesta), Operador, Operador);
    }

    [Test]
    public async Task La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta()
    {
        var id = await IdDelTramoAsync("RN99990020");   // sembrado por «siembra.de.prueba»
        var (estado, _, _) = await PedirAsync(HttpMethod.Put, $"/api/tramos/{id}",
            $$"""{"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.5,"autor":"{{AutorFalso}}","autorDeLaModificacion":"{{AutorFalso}}"}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.NoContent));
        await ComprobarAsync("Tramos", "tramos", id, AutorDeLaSiembra, Operador);
    }

    [Test]
    public async Task El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/bacheos",
            $$"""{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.80,"autor":"{{AutorFalso}}","autorDelAlta":"{{AutorFalso}}"}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));
        await ComprobarAsync("Bacheos", "bacheos", IdDeLaUbicacion(respuesta), Operador, Operador);
    }

    [Test]
    public async Task La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta()
    {
        await AgregarBacheoAsync("RN99990020", 3.25m, 1.80m);   // firmado por «siembra.de.prueba»
        Guid id;
        await using (var ambito = Servicios.CreateAsyncScope())
            id = (await ambito.ServiceProvider.GetRequiredService<TramosDbContext>().Bacheos.SingleAsync()).Id;

        var (estado, _, _) = await PedirAsync(HttpMethod.Put, $"/api/bacheos/{id}/area",
            $$"""{"areaM2":2.40,"autor":"{{AutorFalso}}","autorDeLaModificacion":"{{AutorFalso}}"}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.NoContent));
        await ComprobarAsync("Bacheos", "bacheos", id, AutorDeLaSiembra, Operador);
    }
}
