using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure.Tests.ConBase;

// EF1002 avisa cuando el SQL de ExecuteSqlRawAsync se arma con texto interpolado: es la puerta de la inyección de
// SQL. Aquí el SQL es de la prueba (geometrías, nombres de tabla y de cuenta), no un dato que llega de afuera.
#pragma warning disable EF1002

/// <summary>
/// La línea del tramo en PostgreSQL con PostGIS: el sistema de referencia en la imagen, la columna que deja la
/// migración, la línea que carga QGIS y la aplicación lee, el largo en grados y en metros, lo que la columna
/// rechaza y qué puede hacer con ella la cuenta de la aplicación.
///
/// Los sistemas de referencia son ILUSTRATIVOS, hasta que el organismo complete el dato: la línea se guarda en
/// EPSG:4326 (grados) y se mide en metros en EPSG:5348 (POSGAR 2007 / Argentina faja 6). La línea es la del
/// tramo sintético del complemento de Entorno, a -58,4° de longitud; no es de ninguna ruta real.
///
/// Piden una base, como BaseMigradaTests: categoría «Base» y la variable ConnectionStrings__TramosPruebas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class GeometriaTests
{
    private const string Codigo = "RN99990020";
    private const string LineaWkt = "LINESTRING(-58.4 -34.6, -58.35 -34.62)";
    private const int SridMetrico = 5348;

    // La cuenta de la aplicación de la sonda de permisos. Usuario y clave ILUSTRATIVOS, de la base de prueba.
    private const string CuentaApp = "app_tramos";
    private const string ClaveApp = "app_tramos_prueba";

    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
    }

    private TramosDbContext Nuevo(string? conexion = null) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(conexion ?? _conexion, npgsql => npgsql.UseNetTopologySuite())
            .LogTo(_sql.Filtro, _sql.Registrar)
            .Options);

    /// <summary>Base nueva, migrada (Inicial y Geometria), con la zona 1 y la ruta RN9999.</summary>
    private async Task BaseMigradaAsync()
    {
        _sql.Mostrar = false;
        await using (var db = Nuevo())
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.MigrateAsync();
            db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
            db.Rutas.Add(Ruta.Crear("RN9999", "Ruta de ejemplo", 1));
            await db.SaveChangesAsync();
        }
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    /// <summary>El alta desde la aplicación, con el caso de uso: el tramo queda sin línea.</summary>
    private async Task<Guid> AltaDesdeLaAplicacionAsync(string? conexion = null)
    {
        await using var db = Nuevo(conexion);
        var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        return await handler.Handle(new AltaDeTramoCommand(Codigo, Superficie.Pavimentada, 20m, 25.1m));
    }

    /// <summary>Lo que hace QGIS: escribe la línea directo en la tabla, con SQL, sin pasar por la aplicación.</summary>
    private async Task<int> QgisCargaLaLineaAsync(string geometriaSql, string? conexion = null)
    {
        // El texto se arma antes: los valores son constantes de la prueba, no datos de un usuario.
        var sql = $"UPDATE \"Tramos\" SET \"Geometria\" = {geometriaSql} WHERE \"Codigo\" = '{Codigo}'";
        await using var db = Nuevo(conexion);
        return await db.Database.ExecuteSqlRawAsync(sql);
    }

    [Test]
    public async Task El_SRC_5348_esta_en_spatial_ref_sys_de_la_imagen()
    {
        await BaseMigradaAsync();
        await using var db = Nuevo();
        _sql.Mostrar = false;

        Linea((await FilasAsync(db, """
            SELECT 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version()
                   || ' · PROJ ' || postgis_proj_version()
            """)).Single());
        var srcs = await FilasAsync(db, """
            SELECT srid || ' · ' || auth_name || ':' || auth_srid || ' · ' || split_part(srtext, '"', 2)
                   || ' · ' || proj4text
            FROM spatial_ref_sys WHERE srid IN (4326, 5348) ORDER BY srid
            """);
        foreach (var fila in srcs)
            Linea(fila);

        Assert.That(srcs, Has.Count.EqualTo(2));
        Assert.That(srcs[1], Does.StartWith("5348 · EPSG:5348"));
    }

    [Test]
    public async Task La_migracion_dejo_la_extension_PostGIS_y_la_columna_con_tipo_y_SRC()
    {
        await BaseMigradaAsync();
        await using var db = Nuevo();
        _sql.Mostrar = false;

        var extension = (await FilasAsync(db,
            "SELECT extname || ' ' || extversion FROM pg_extension WHERE extname = 'postgis'")).Single();
        var columna = (await FilasAsync(db, """
            SELECT f_table_name || '.' || f_geometry_column || ' · tipo ' || type || ' · SRID ' || srid
            FROM geometry_columns WHERE f_table_schema = 'public'
            """)).Single();
        Linea($"Extensión: {extension}");
        Linea($"Columna de geometría: {columna}");

        Assert.That(columna, Is.EqualTo("Tramos.Geometria · tipo LINESTRING · SRID 4326"));
    }

    [Test]
    public async Task El_alta_desde_la_aplicacion_no_trae_linea_y_la_linea_que_carga_QGIS_la_lee_la_aplicacion()
    {
        await BaseMigradaAsync();

        Linea("Alta desde la aplicación (caso de uso):");
        var id = await AltaDesdeLaAplicacionAsync();
        await using (var db = Nuevo())
        {
            _sql.Mostrar = false;
            var tramo = await db.Tramos.SingleAsync(t => t.Id == id);
            Linea($"Después del alta: Geometria = {tramo.Geometria?.AsText() ?? "null"}");
            Assert.That(tramo.Geometria, Is.Null);
            _sql.Mostrar = true;
        }

        Linea("");
        Linea("QGIS carga la línea, con SQL:");
        var filas = await QgisCargaLaLineaAsync($"ST_GeomFromText('{LineaWkt}', 4326)");
        Linea($"Filas cambiadas: {filas}");

        Linea("");
        Linea("La aplicación lee el tramo:");
        await using (var db = Nuevo())
        {
            var tramo = await db.Tramos.AsNoTracking().SingleAsync(t => t.Id == id);
            var linea = tramo.Geometria!;
            Linea($"Geometria: {linea.GetType().FullName}, SRID {linea.SRID}, {linea.NumPoints} puntos: {linea.AsText()}");
            Assert.That(linea.SRID, Is.EqualTo(4326));
            Assert.That(linea.NumPoints, Is.EqualTo(2));
        }
    }

    [Test]
    public async Task El_largo_de_la_linea_en_grados_y_en_metros()
    {
        await BaseMigradaAsync();
        _sql.Mostrar = false;
        var id = await AltaDesdeLaAplicacionAsync();
        await QgisCargaLaLineaAsync($"ST_GeomFromText('{LineaWkt}', 4326)");
        _sql.Mostrar = true;

        await using var db = Nuevo();

        Linea("1. En la aplicación, con NetTopologySuite (Geometria.Length):");
        var tramo = await db.Tramos.AsNoTracking().SingleAsync(t => t.Id == id);
        var enLaAplicacion = tramo.Geometria!.Length;
        Linea($"   {enLaAplicacion.ToString(CultureInfo.InvariantCulture)}");

        Linea("");
        Linea("2. En la base, con una consulta LINQ (t.Geometria.Length):");
        var enLaBase = await db.Tramos.Where(t => t.Id == id).Select(t => t.Geometria!.Length).SingleAsync();
        Linea($"   {enLaBase.ToString(CultureInfo.InvariantCulture)}");

        Linea("");
        Linea("3. En la base, con SQL: en grados, transformada a EPSG:5348 y como geography:");
        _sql.Mostrar = false;
        var medidas = (await FilasAsync(db, $"""
            SELECT ST_Length("Geometria")::text || '|' ||
                   ST_Length(ST_Transform("Geometria", {SridMetrico}))::text || '|' ||
                   ST_Length("Geometria"::geography)::text
            FROM "Tramos" WHERE "Id" = '{id}'
            """)).Single().Split('|').Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        var (grados, enFaja, enGeography) = (medidas[0], medidas[1], medidas[2]);
        Linea($"   ST_Length(Geometria)                      = {grados.ToString(CultureInfo.InvariantCulture)}   (grados)");
        Linea($"   ST_Length(ST_Transform(Geometria, 5348))  = {enFaja.ToString(CultureInfo.InvariantCulture)}   (metros, en el plano de la faja)");
        Linea($"   ST_Length(Geometria::geography)           = {enGeography.ToString(CultureInfo.InvariantCulture)}   (metros, sobre el elipsoide)");
        var diferencia = enFaja - enGeography;
        Linea($"   Diferencia 5348 - geography: {diferencia.ToString("F3", CultureInfo.InvariantCulture)} m " +
              $"({(100 * diferencia / enGeography).ToString("F4", CultureInfo.InvariantCulture)} %)");
        Linea($"   Largo por progresivas (LongitudKm): {tramo.LongitudKm.ToString(CultureInfo.InvariantCulture)} km");

        Assert.That(enLaAplicacion, Is.EqualTo(grados).Within(1e-12));
        Assert.That(enLaBase, Is.EqualTo(grados).Within(1e-12));
        Assert.That(grados, Is.LessThan(1));
        Assert.That(Math.Abs(diferencia) / enGeography, Is.LessThan(0.01));
    }

    [Test]
    public async Task Falla_la_columna_rechaza_un_punto_y_una_linea_de_otro_SRC()
    {
        await BaseMigradaAsync();
        _sql.Mostrar = false;
        await AltaDesdeLaAplicacionAsync();

        Linea("Un punto, en 4326:");
        var punto = Assert.ThrowsAsync<PostgresException>(() =>
            QgisCargaLaLineaAsync("ST_GeomFromText('POINT(-58.4 -34.6)', 4326)"));
        Linea($"   SqlState {punto!.SqlState}: {punto.MessageText}");

        Linea("La misma línea, en 5348:");
        var otroSrc = Assert.ThrowsAsync<PostgresException>(() =>
            QgisCargaLaLineaAsync($"ST_Transform(ST_GeomFromText('{LineaWkt}', 4326), {SridMetrico})"));
        Linea($"   SqlState {otroSrc!.SqlState}: {otroSrc.MessageText}");

        Linea("La misma línea, sin SRC (SRID 0):");
        try
        {
            var filas = await QgisCargaLaLineaAsync($"ST_GeomFromText('{LineaWkt}')");
            await using var db = Nuevo();
            var srid = (await FilasAsync(db,
                $"SELECT ST_SRID(\"Geometria\")::text FROM \"Tramos\" WHERE \"Codigo\" = '{Codigo}'")).Single();
            Linea($"   entró ({filas} fila); ST_SRID de lo guardado: {srid}");
        }
        catch (PostgresException e)
        {
            Linea($"   SqlState {e.SqlState}: {e.MessageText}");
        }

        Assert.That(punto.SqlState, Is.EqualTo(PostgresErrorCodes.InvalidParameterValue)); // 22023
        Assert.That(otroSrc.SqlState, Is.EqualTo(PostgresErrorCodes.InvalidParameterValue)); // 22023
    }

    [Test]
    public async Task Sonda_de_permisos_la_cuenta_de_la_aplicacion_sin_permiso_sobre_la_linea()
    {
        // La cuenta App «no toca geometría». Dos maneras de dárselo con permisos por columna, y qué hace EF Core.
        await BaseMigradaAsync();
        _sql.Mostrar = false;
        var deLaApp = new NpgsqlConnectionStringBuilder(_conexion) { Username = CuentaApp, Password = ClaveApp }.ConnectionString;
        var sinLinea = "\"Id\", \"Codigo\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\"";

        await using (var db = Nuevo())
        {
            var crearCuenta = $"""
                DROP ROLE IF EXISTS {CuentaApp};
                CREATE ROLE {CuentaApp} LOGIN PASSWORD '{ClaveApp}';
                GRANT SELECT ON ALL TABLES IN SCHEMA public TO {CuentaApp};
                GRANT INSERT ({sinLinea}), UPDATE ({sinLinea}) ON "Tramos" TO {CuentaApp};
                """;
            await db.Database.ExecuteSqlRawAsync(crearCuenta);
        }
        Linea($"1. {CuentaApp}: INSERT y UPDATE en Tramos sólo sobre las columnas sin la línea. Alta con EF Core:");
        _sql.Mostrar = true;
        var sinInsert = Assert.ThrowsAsync<DbUpdateException>(() => AltaDesdeLaAplicacionAsync(deLaApp));
        var causa = sinInsert!.InnerException as PostgresException;
        Linea($"   {sinInsert.GetType().Name}; la base respondió SqlState {causa?.SqlState}: {causa?.MessageText}");

        _sql.Mostrar = false;
        await using (var db = Nuevo())
        {
            var insertarTodo = $"GRANT INSERT ON \"Tramos\" TO {CuentaApp};";
            await db.Database.ExecuteSqlRawAsync(insertarTodo);
        }
        Linea("");
        Linea($"2. {CuentaApp}: INSERT en todas las columnas; UPDATE, sin la línea. Alta con EF Core:");
        _sql.Mostrar = true;
        await AltaDesdeLaAplicacionAsync(deLaApp);
        _sql.Mostrar = false;
        Linea("   el alta entró, con la línea en NULL");
        Linea($"   La misma cuenta intenta cargar la línea, con SQL:");
        var sinUpdate = Assert.ThrowsAsync<PostgresException>(() =>
            QgisCargaLaLineaAsync($"ST_GeomFromText('{LineaWkt}', 4326)", deLaApp));
        Linea($"   SqlState {sinUpdate!.SqlState}: {sinUpdate.MessageText}");

        // Las conexiones de la cuenta quedan abiertas en el pool: se cierran para que otra prueba pueda borrar la base.
        NpgsqlConnection.ClearAllPools();

        Assert.That(causa?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
        Assert.That(sinUpdate.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
    }

    private static async Task<List<string>> FilasAsync(TramosDbContext db, string sql)
    {
        var conexion = db.Database.GetDbConnection();
        if (conexion.State != System.Data.ConnectionState.Open)
            await conexion.OpenAsync();
        await using DbCommand comando = conexion.CreateCommand();
        comando.CommandText = sql;
        var filas = new List<string>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            filas.Add(lector.GetString(0));
        return filas;
    }

    private static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}
