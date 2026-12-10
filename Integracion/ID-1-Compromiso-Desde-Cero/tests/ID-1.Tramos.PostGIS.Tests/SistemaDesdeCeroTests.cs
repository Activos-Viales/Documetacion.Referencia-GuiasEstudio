using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Infrastructure.Persistence;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Propio de ID-1 (I5): HC-9, el sistema recién levantado desde cero. Corre contra la base del sistema (el servicio
/// «db» del compose) con la cuenta de la aplicación, y no escribe: mira lo que la base trae sin ningún paso a mano.
/// - las migraciones (U-N2.3, EJ-N2.I): todas las del ensamblado están aplicadas, en orden, y ninguna queda pendiente;
/// - la semilla (U-N2.4, EJ-N2.I): el catálogo v1, que llega con la migración CatalogoV1, y el conjunto de ejemplo;
/// - la base es PostgreSQL con PostGIS de verdad, no una base simulada (HC-9, tercer criterio; PA, «contra
///   PostgreSQL + PostGIS real»).
/// Categoría «DesdeCero»: necesita el sistema arriba (ConnectionStrings__TramosCuentaDeLaApp). Sin ella, quedan ignoradas.
/// </summary>
[Category("DesdeCero")]
public class BaseDesdeCeroTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public void Conexion()
    {
        _conexion = Environment.GetEnvironmentVariable(EscriturasConLaCuentaDeLaAppTests.Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {EscriturasConLaCuentaDeLaAppTests.Variable}.");
    }

    private async Task<List<string>> FilasAsync(string sql)
    {
        await using var c = new NpgsqlConnection(_conexion);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        await using var f = await cmd.ExecuteReaderAsync();
        var filas = new List<string>();
        while (await f.ReadAsync())
            filas.Add(string.Join(" ", Enumerable.Range(0, f.FieldCount).Select(i => f.IsDBNull(i) ? "(nulo)" : Convert.ToString(f.GetValue(i), System.Globalization.CultureInfo.InvariantCulture))));
        TestContext.Out.WriteLine($"> {sql}");
        foreach (var fila in filas)
            TestContext.Out.WriteLine($"< {fila}");
        return filas;
    }

    [Test]
    public async Task HC9_la_base_nacio_con_todas_las_migraciones_aplicadas_y_ninguna_pendiente()
    {
        await using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(_conexion).Options);
        var delEnsamblado = db.Database.GetMigrations().ToList();
        var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
        var pendientes = (await db.Database.GetPendingMigrationsAsync()).ToList();
        TestContext.Out.WriteLine($"en el código: {string.Join(", ", delEnsamblado)}");
        TestContext.Out.WriteLine($"aplicadas en la base: {string.Join(", ", aplicadas)}");
        TestContext.Out.WriteLine($"pendientes: {(pendientes.Count == 0 ? "ninguna" : string.Join(", ", pendientes))}");

        Assert.That(aplicadas, Is.EqualTo(delEnsamblado));
        Assert.That(pendientes, Is.Empty);
    }

    [Test]
    public async Task HC9_la_semilla_del_catalogo_v1_esta_en_la_base()
    {
        var superficies = await FilasAsync("""SELECT "Codigo", "Nombre" FROM "Superficies" ORDER BY 1""");
        var estados = await FilasAsync("""SELECT "Codigo", "Nombre" FROM "EstadosDeBacheo" ORDER BY 1""");
        var tipos = await FilasAsync("""SELECT "Codigo", "Nombre" FROM "TiposDeActivo" ORDER BY 1""");

        Assert.Multiple(() =>
        {
            Assert.That(superficies, Is.EqualTo(new[] { "1 Pavimentada", "2 NoPavimentada" }));
            Assert.That(estados, Is.EqualTo(new[] { "1 Detectado", "2 Reparado" }));
            Assert.That(tipos, Has.Count.EqualTo(6));
            Assert.That(tipos[0], Is.EqualTo("1 Bacheo o daño de pavimento"));
        });
    }

    [Test]
    public async Task HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano()
    {
        var zonas = await FilasAsync("""SELECT "Id", "Nombre" FROM "Zonas" ORDER BY 1""");
        var rutas = await FilasAsync("""SELECT "Codigo", "ZonaId" FROM "Rutas" ORDER BY 1""");
        var tramos = await FilasAsync(
            """SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta" FROM "Tramos" WHERE "Codigo" IN ('RN99990020', 'RN99990030') ORDER BY 1""");
        var bacheos = await FilasAsync(
            """SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado" FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE t."Codigo" = 'RN99990020' ORDER BY 2""");

        Assert.Multiple(() =>
        {
            Assert.That(zonas, Is.EqualTo(new[] { "1 Zona Norte", "2 Zona Sur" }));
            Assert.That(rutas, Is.EqualTo(new[] { "RH0001 2", "RN9998 1", "RN9999 1" }));
            Assert.That(tramos, Is.EqualTo(new[] { "RN99990020 1 0.000 12.500 tramos_duenio", "RN99990030 2 12.500 20.000 tramos_duenio" }));
            Assert.That(bacheos, Has.Some.StartsWith("RN99990020 3.250 1.80"));
        });
    }

    [Test]
    public async Task HC9_la_base_es_PostgreSQL_con_PostGIS_y_no_una_simulada()
    {
        var version = await FilasAsync("SELECT current_setting('server_version_num'), postgis_lib_version()");
        var geometria = await FilasAsync("SELECT ST_AsText(ST_MakeLine(ST_MakePoint(0, 0), ST_MakePoint(1, 1)))");

        Assert.Multiple(() =>
        {
            Assert.That(version.Single(), Does.StartWith("18"));
            Assert.That(version.Single(), Does.Contain(" 3.7"));
            Assert.That(geometria.Single(), Is.EqualTo("LINESTRING(0 0,1 1)"));
        });
    }
}

/// <summary>
/// Propio de ID-1 (I5): HC-9, segundo criterio, por la API del sistema recién levantado, como lo haría una persona de
/// carga: consulta las rutas de la zona 1, da de alta un tramo con su superficie, lo modifica y lo consulta. Usa la
/// API publicada por el compose (Sistema__Api, por omisión http://api:8080/) y la cuenta de prueba «carga»
/// (Sistema__ClaveDeCarga, la clave CUENTAS_DE_PRUEBA_CLAVE). Escribe el tramo RN99989000 (ILUSTRATIVO), que el conjunto
/// de ejemplo no trae: se corre una vez por base nueva. Sin la clave, queda ignorada.
/// </summary>
[Category("DesdeCero")]
public class RecorridoDelSistemaTests
{
    [Test]
    public async Task HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan()
    {
        var clave = Environment.GetEnvironmentVariable("Sistema__ClaveDeCarga") ?? "";
        if (clave == "")
            Assert.Ignore("Sin la clave de la cuenta de prueba «carga»: falta la variable Sistema__ClaveDeCarga.");
        var api = Environment.GetEnvironmentVariable("Sistema__Api") is { Length: > 0 } a ? a : "http://api:8080/";
        using var cliente = new HttpClient(new HttpClientHandler { CookieContainer = new CookieContainer() }) { BaseAddress = new Uri(api) };

        // El alta responde 201 sin cuerpo (CreatedAtAction con valor nulo): el id del tramo nuevo va en Location.
        async Task<(HttpStatusCode, string, Uri?)> Pedir(HttpMethod metodo, string ruta, object? cuerpo = null)
        {
            using var pedido = new HttpRequestMessage(metodo, ruta) { Content = cuerpo is null ? null : JsonContent.Create(cuerpo) };
            using var respuesta = await cliente.SendAsync(pedido);
            var texto = await respuesta.Content.ReadAsStringAsync();
            var ubicacion = respuesta.Headers.Location;
            TestContext.Out.WriteLine($"> {metodo} {ruta}{(cuerpo is null ? "" : " " + JsonSerializer.Serialize(cuerpo))}");
            TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode}{(ubicacion is null ? "" : " Location: " + ubicacion)}{(texto == "" ? "" : " " + texto)}");
            return (respuesta.StatusCode, texto, ubicacion);
        }

        var (ingreso, _, _) = await Pedir(HttpMethod.Post, "api/cuentas/ingreso", new { usuario = "carga", clave });
        Assert.That(ingreso, Is.EqualTo(HttpStatusCode.NoContent), "el ingreso de la cuenta de carga");

        var (eRutas, rutas, _) = await Pedir(HttpMethod.Get, "api/zonas/1/rutas");
        Assert.That(eRutas, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(JsonDocument.Parse(rutas).RootElement.EnumerateArray().Select(r => r.GetProperty("codigo").GetString()),
            Is.EqualTo(new[] { "RN9998", "RN9999" }));

        var (eAlta, _, ubicacion) = await Pedir(HttpMethod.Post, "api/tramos",
            new { codigo = "RN99989000", superficie = "Pavimentada", progresivaOrigenKm = 0m, progresivaDestinoKm = 5.5m });
        Assert.That(eAlta, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(ubicacion, Is.Not.Null, "el 201 del alta trae Location");
        var id = Guid.Parse(ubicacion!.ToString().TrimEnd('/').Split('/')[^1]);

        var (eCambio, _, _) = await Pedir(HttpMethod.Put, $"api/tramos/{id}",
            new { superficie = "NoPavimentada", progresivaOrigenKm = 0m, progresivaDestinoKm = 6m });
        Assert.That(eCambio, Is.EqualTo(HttpStatusCode.NoContent));

        var (eConsulta, consulta, _) = await Pedir(HttpMethod.Get, $"api/tramos/{id}");
        Assert.That(eConsulta, Is.EqualTo(HttpStatusCode.OK));
        var tramo = JsonDocument.Parse(consulta).RootElement;
        Assert.Multiple(() =>
        {
            Assert.That(tramo.GetProperty("codigo").GetString(), Is.EqualTo("RN99989000"));
            Assert.That(tramo.GetProperty("superficie").GetString(), Is.EqualTo("NoPavimentada"));
            Assert.That(tramo.GetProperty("progresivaDestinoKm").GetDecimal(), Is.EqualTo(6m));
        });
    }
}
