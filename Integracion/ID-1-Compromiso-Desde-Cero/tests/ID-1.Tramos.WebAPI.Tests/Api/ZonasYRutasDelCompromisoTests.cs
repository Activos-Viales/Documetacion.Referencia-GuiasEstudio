using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Propio de ID-1 (I5): HC-1, consultar zonas y rutas, por la API y contra PostgreSQL con PostGIS. Los datos son los
/// del conjunto de ejemplo que siembra ApiConBase (zonas 1 y 2; RN9999 y RN9998 en la zona 1, RH0001 en la 2).
/// La matriz nivel × operación de estas consultas (200, 200, 401) está en MatrizDelCompromisoTests.
/// </summary>
[Category("Base")]
public class ZonasYRutasDelCompromisoTests : ApiConBase
{
    [Test]
    public async Task HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001()
    {
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);   // quien consulta: nivel 1
        var (estado, _, cuerpo) = await PedirAsync(consulta, HttpMethod.Get, "/api/zonas/1/rutas");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
        var codigos = JsonDocument.Parse(cuerpo).RootElement.EnumerateArray()
            .Select(r => r.GetProperty("codigo").GetString()).ToList();
        Assert.That(codigos, Is.EqualTo(new[] { "RN9998", "RN9999" }));
        Assert.That(codigos, Does.Not.Contain("RH0001"));
    }

    [Test]
    public async Task HC1_las_zonas_se_ven_con_su_numero_y_su_nombre()
    {
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);
        var (estado, _, cuerpo) = await PedirAsync(consulta, HttpMethod.Get, "/api/zonas");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(cuerpo, Is.EqualTo("""[{"numero":1,"nombre":"Zona Norte"},{"numero":2,"nombre":"Zona Sur"}]"""));
    }

    [Test]
    public async Task Una_zona_que_no_existe_404_tambien_al_pedir_sus_rutas()
    {
        var (e1, _, _) = await PedirAsync(HttpMethod.Get, "/api/zonas/9");
        var (e2, _, _) = await PedirAsync(HttpMethod.Get, "/api/zonas/9/rutas");
        var (e3, _, _) = await PedirAsync(HttpMethod.Get, "/api/rutas/RN1234");
        Assert.That(new[] { e1, e2, e3 }, Has.All.EqualTo(HttpStatusCode.NotFound));
    }

    public static IEnumerable<TestCaseData> Escrituras()
    {
        // HC-1, segundo criterio: crear, cambiar o borrar una zona o una ruta es una operación que no existe.
        yield return new TestCaseData("POST", "/api/zonas", """{"numero":3,"nombre":"Zona Este"}""");
        yield return new TestCaseData("PUT", "/api/zonas/1", """{"numero":1,"nombre":"Otra"}""");
        yield return new TestCaseData("DELETE", "/api/zonas/2", null);
        yield return new TestCaseData("POST", "/api/rutas", """{"codigo":"RN9997","nombre":"Otra","zona":1}""");
        yield return new TestCaseData("PUT", "/api/rutas/RN9999", """{"codigo":"RN9999","nombre":"Otra","zona":1}""");
        yield return new TestCaseData("DELETE", "/api/rutas/RH0001", null);
    }

    [TestCaseSource(nameof(Escrituras))]
    public async Task HC1_crear_cambiar_o_borrar_una_zona_o_una_ruta_no_existe_405_para_los_dos_niveles(
        string metodo, string ruta, string? cuerpo)
    {
        using var consulta = await ClienteDe(DeConsulta, ClaveDeConsulta);
        using var anonimo = ClienteSinSesion();
        var (e1, _, _) = await PedirAsync(consulta, new HttpMethod(metodo), ruta, cuerpo);
        var (e2, _, _) = await PedirAsync(new HttpMethod(metodo), ruta, cuerpo);       // nivel 2, la cuenta de carga
        var (e0, _, _) = await PedirAsync(anonimo, new HttpMethod(metodo), ruta, cuerpo);
        // La matriz dice SIN VERIFICAR para quien no se identificó: se registra lo que responde, sin compararlo.
        TestContext.Out.WriteLine($"{metodo} {ruta}: nivel 1 → {(int)e1}, nivel 2 → {(int)e2}, sin sesión → {(int)e0}");

        Assert.That((int)e1, Is.EqualTo(405), "nivel 1 · consulta");
        Assert.That((int)e2, Is.EqualTo(405), "nivel 2 · carga");
        Assert.That(await RutasYZonasAsync(), Is.EqualTo("1 Zona Norte; 2 Zona Sur | RH0001 2; RN9998 1; RN9999 1"),
            "las zonas y las rutas quedan como estaban");
    }

    private async Task<string> RutasYZonasAsync()
    {
        await using var c = new Npgsql.NpgsqlConnection(Conexion);
        await c.OpenAsync();
        async Task<string> Leer(string sql)
        {
            await using var cmd = new Npgsql.NpgsqlCommand(sql, c);
            await using var f = await cmd.ExecuteReaderAsync();
            var filas = new List<string>();
            while (await f.ReadAsync()) filas.Add($"{f.GetValue(0)} {f.GetValue(1)}");
            return string.Join("; ", filas);
        }
        var zonas = await Leer("""SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1""");
        var rutas = await Leer("""SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1""");
        return $"{zonas} | {rutas}";
    }
}
