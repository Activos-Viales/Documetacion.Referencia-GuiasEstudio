using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Propio de ID-1 (I4; U-N5.3, HC-7): la matriz nivel × operación del caso (CDE §6), celda por celda, para todas las
/// operaciones que la API de ID-1 publica sobre el tramo y el bacheo. Cada fila se pide tres veces: con la cuenta de
/// nivel 1 (consulta), con la de nivel 2 (carga) y sin sesión. Lee: 200, 200, 401. Escribe: 403, 2xx, 401.
/// La de EJ-N3.15 (MatrizNivelPorOperacionTests) prueba el alta y la consulta del tramo; ésta suma la modificación
/// del tramo, el bacheo entero, la baja y la trazabilidad. Desde I5, también la consulta de zonas y rutas (HC-1); su
/// alta, cambio y baja («No existe (405)») están en ZonasYRutasDelCompromisoTests.
/// </summary>
[Category("Base")]
public class MatrizDelCompromisoTests : ApiConBase
{
    private Guid _tramo;
    private Guid _bacheo;

    [SetUp]
    public async Task UnTramoYUnBacheo()
    {
        await AgregarBacheoAsync("RN99990020", 3.25m, 1.80m);   // el bacheo del caso (ILUSTRATIVO)
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var codigo = CodigoDeTramo.Crear("RN99990020");
        _tramo = (await db.Tramos.SingleAsync(t => t.Codigo == codigo)).Id;
        _bacheo = (await db.Bacheos.SingleAsync(b => b.TramoId == _tramo)).Id;
    }

    public static IEnumerable<TestCaseData> Filas()
    {
        // operación, método, ruta (con {t} y {b}), cuerpo, nivel 1, nivel 2, sin sesión
        yield return F("Consultar las zonas", "GET", "/api/zonas", null, 200, 200, 401);              // desde I5 (HC-1)
        yield return F("Consultar una zona", "GET", "/api/zonas/1", null, 200, 200, 401);
        yield return F("Consultar las rutas de una zona", "GET", "/api/zonas/1/rutas", null, 200, 200, 401);
        yield return F("Consultar las rutas", "GET", "/api/rutas", null, 200, 200, 401);
        yield return F("Consultar una ruta", "GET", "/api/rutas/RN9999", null, 200, 200, 401);
        yield return F("Consultar un tramo", "GET", "/api/tramos/{t}", null, 200, 200, 401);
        yield return F("Consultar los tramos de una ruta", "GET", "/api/tramos?ruta=RN9999", null, 200, 200, 401);
        yield return F("Dar de alta un tramo", "POST", "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":25}""", 403, 201, 401);
        yield return F("Modificar un tramo", "PUT", "/api/tramos/{t}",
            """{"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.5}""", 403, 204, 401);
        yield return F("Consultar un bacheo", "GET", "/api/bacheos/{b}", null, 200, 200, 401);
        yield return F("Consultar los bacheos", "GET", "/api/bacheos", null, 200, 200, 401);
        yield return F("Dar de alta un bacheo", "POST", "/api/bacheos",
            """{"tramo":"RN99990020","progresivaKm":5.5,"areaM2":0.75}""", 403, 201, 401);
        yield return F("Modificar un bacheo: el área", "PUT", "/api/bacheos/{b}/area", """{"areaM2":2.40}""", 403, 204, 401);
        yield return F("Modificar un bacheo: reparado", "POST", "/api/bacheos/{b}/reparacion", null, 403, 204, 401);
        yield return F("Consultar la trazabilidad de un tramo", "GET", "/api/tramos/{t}/trazabilidad", null, 200, 200, 401);
        yield return F("Consultar la trazabilidad de un bacheo", "GET", "/api/bacheos/{b}/trazabilidad", null, 200, 200, 401);
    }

    private static TestCaseData F(string operacion, string metodo, string ruta, string? cuerpo, int nivel1, int nivel2, int sinSesion) =>
        new TestCaseData(metodo, ruta, cuerpo, nivel1, nivel2, sinSesion).SetName(operacion);

    [TestCaseSource(nameof(Filas))]
    public async Task Cada_celda_de_la_fila_responde_lo_que_dice_la_matriz(
        string metodo, string ruta, string? cuerpo, int nivel1, int nivel2, int sinSesion)
    {
        var direccion = ruta.Replace("{t}", _tramo.ToString()).Replace("{b}", _bacheo.ToString());
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);
        using var anonimo = ClienteSinSesion();

        // Primero las dos que no pueden escribir, después la de carga: así cada celda ve la base sin cambios.
        var (e1, _, _) = await PedirAsync(consulta, new HttpMethod(metodo), direccion, cuerpo);
        var (e0, _, _) = await PedirAsync(anonimo, new HttpMethod(metodo), direccion, cuerpo);
        var (e2, _, _) = await PedirAsync(new HttpMethod(metodo), direccion, cuerpo);
        TestContext.Out.WriteLine($"{metodo} {ruta}: nivel 1 → {(int)e1}, nivel 2 → {(int)e2}, sin sesión → {(int)e0}");

        Assert.Multiple(() =>
        {
            Assert.That((int)e1, Is.EqualTo(nivel1), "nivel 1 · consulta");
            Assert.That((int)e2, Is.EqualTo(nivel2), "nivel 2 · carga");
            Assert.That((int)e0, Is.EqualTo(sinSesion), "sin identificar");
        });
    }

    [Test]
    public async Task La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga()
    {
        // DELETE (EJ-N4.20): la matriz no dice quién da de baja (I6). Se elige lo más estrecho: nivel 2.
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);
        using var anonimo = ClienteSinSesion();
        var direccion = $"/api/tramos/{_tramo}";
        var (e1, _, _) = await PedirAsync(consulta, HttpMethod.Delete, direccion);
        var (e0, _, _) = await PedirAsync(anonimo, HttpMethod.Delete, direccion);
        Assert.That(e1, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(e0, Is.EqualTo(HttpStatusCode.Unauthorized));
    }
}
