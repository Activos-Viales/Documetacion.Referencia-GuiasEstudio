using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Semilla;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// El catálogo v1 y la red de ejemplo, sembrados por la migración CatalogoYSemilla: lo que queda en una base nueva,
/// que aplicar dos veces no duplica nada, que la base rechaza un estado fuera del catálogo y que con la red sembrada
/// ya se puede cargar un bacheo.
///
/// Como BaseMigradaTests: categoría «Base», la conexión en ConnectionStrings__TramosPruebas, y cada prueba borra la
/// base y la vuelve a crear. Sin la variable, quedan ignoradas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class CatalogoYSemillaTests
{
    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();

    private static readonly string[] Tablas =
        ["Superficies", "EstadosDeBacheo", "TiposDeActivo", "Zonas", "Rutas", "Tramos", "Bacheos"];

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
    }

    private TramosDbContext Nuevo() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .Options);

    /// <summary>Borra la base de las pruebas: la próxima migración la crea de cero.</summary>
    private async Task SinBaseAsync()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    private async Task BaseNuevaMigradaAsync()
    {
        await SinBaseAsync();
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.MigrateAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    /// <summary>Cuántas filas tiene cada tabla, contadas con SQL.</summary>
    private async Task<Dictionary<string, long>> ContarAsync()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        var conteo = new Dictionary<string, long>();
        foreach (var tabla in Tablas)
            conteo[tabla] = await EscalarAsync(db, $"SELECT count(*) FROM \"{tabla}\"");
        _sql.Mostrar = true;
        return conteo;
    }

    [Test]
    public async Task Aplicar_dos_veces_no_duplica_el_catalogo_ni_la_red()
    {
        await SinBaseAsync();

        await using (var db = Nuevo())
        {
            _sql.Mostrar = false;
            await db.Database.MigrateAsync();
        }
        var primera = await ContarAsync();
        Linea($"Después de la primera vez: {Mostrar(primera)}");

        _sql.Limpiar();
        await using (var db = Nuevo())
        {
            _sql.Mostrar = true;
            Linea("Segunda vez (el SQL que manda EF):");
            await db.Database.MigrateAsync();
        }
        var comandos = _sql.Comandos.ToList();
        var segunda = await ContarAsync();
        Linea($"Después de la segunda vez: {Mostrar(segunda)}");

        Assert.That(primera, Is.EqualTo(new Dictionary<string, long>
        {
            ["Superficies"] = 2, ["EstadosDeBacheo"] = 2, ["TiposDeActivo"] = 6,
            ["Zonas"] = 2, ["Rutas"] = 3, ["Tramos"] = 2, ["Bacheos"] = 0,
        }));
        Assert.That(segunda, Is.EqualTo(primera));
        Assert.That(comandos, Has.None.StartsWith("INSERT"));
    }

    [Test]
    public async Task El_catalogo_queda_en_la_base_con_su_codigo_y_su_nombre()
    {
        await BaseNuevaMigradaAsync();
        _sql.Mostrar = false;
        await using var db = Nuevo();

        foreach (var tabla in new[] { "Superficies", "EstadosDeBacheo" })
        {
            Linea($"{tabla}:");
            foreach (var fila in await FilasAsync(db, $"""
                SELECT "Codigo" || ' · ' || "Nombre" || ' · ' || "Descripcion" FROM "{tabla}" ORDER BY "Codigo"
                """))
                Linea($"  {fila}");
        }
        Linea("TiposDeActivo:");
        var tipos = await FilasAsync(db, """
            SELECT "Codigo" || ' · ' || "Nombre" || ' · ' || coalesce("Naturaleza", '(sin naturaleza)')
            FROM "TiposDeActivo" ORDER BY "Codigo"
            """);
        foreach (var fila in tipos)
            Linea($"  {fila}");

        var estados = await db.EstadosDeBacheo.AsNoTracking().OrderBy(e => e.Codigo).ToListAsync();
        Assert.That(estados.Select(e => (int)e.Codigo), Is.EqualTo(new[] { 1, 2 }));
        Assert.That(estados.Select(e => e.Nombre), Is.EqualTo(Enum.GetNames<EstadoDeBacheo>()));
        Assert.That(tipos, Has.Count.EqualTo(6));
    }

    [Test]
    public async Task Falla_un_estado_fuera_del_catalogo_escrito_por_SQL_lo_rechaza_la_base_con_23503()
    {
        await BaseNuevaMigradaAsync();
        await using var db = Nuevo();
        // Un bacheo escrito sin pasar por Bacheo.Crear, como lo escribiría otro programa (QGIS), sobre un tramo
        // de la semilla.
        const string insertar = """
            INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado")
            VALUES ({0}, {1}, 3.25, 1.80, {2})
            """;

        var error = Assert.ThrowsAsync<PostgresException>(() =>
            db.Database.ExecuteSqlRawAsync(insertar, Guid.NewGuid(), RedDeEjemplo.TramoRN99990020, 9));
        Linea($"Estado 9: SqlState {error!.SqlState}, restricción {error.ConstraintName}: {error.MessageText}");
        Linea($"Detalle: {error.Detail}");
        Assert.That(error.SqlState, Is.EqualTo(PostgresErrorCodes.ForeignKeyViolation)); // 23503
        Assert.That(error.ConstraintName, Is.EqualTo("FK_Bacheos_EstadosDeBacheo_Estado"));

        var filas = await db.Database.ExecuteSqlRawAsync(insertar, Guid.NewGuid(), RedDeEjemplo.TramoRN99990020, 1);
        Linea($"Estado 1: entró ({filas} fila)");
        Assert.That(filas, Is.EqualTo(1));
    }

    [Test]
    public async Task Con_la_red_sembrada_el_bacheo_del_caso_se_carga_sin_cargar_nada_antes()
    {
        await BaseNuevaMigradaAsync();
        await using var db = Nuevo();

        // El tramo RN99990020 no lo cargó nadie: lo trajo la migración.
        var tramo = await db.Tramos.SingleAsync(t => t.Id == RedDeEjemplo.TramoRN99990020);
        Linea($"Tramo de la semilla: {tramo.Codigo}, {tramo.Superficie}, de {tramo.ProgresivaOrigenKm} a {tramo.ProgresivaDestinoKm} km");

        var bacheo = Bacheo.Crear(tramo, 3.25m, 1.80m);
        db.Bacheos.Add(bacheo);
        await db.SaveChangesAsync();

        Assert.That(_sql.Comandos.Last(), Does.StartWith("INSERT INTO \"Bacheos\""));
        Assert.That(await db.Bacheos.CountAsync(b => b.Estado == EstadoDeBacheo.Detectado), Is.EqualTo(1));
    }

    private static async Task<List<string>> FilasAsync(TramosDbContext db, string sql)
    {
        var filas = new List<string>();
        await using var comando = await ComandoAsync(db, sql);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            filas.Add(lector.GetString(0));
        return filas;
    }

    private static async Task<long> EscalarAsync(TramosDbContext db, string sql)
    {
        await using var comando = await ComandoAsync(db, sql);
        return (long)(await comando.ExecuteScalarAsync())!;
    }

    private static async Task<DbCommand> ComandoAsync(TramosDbContext db, string sql)
    {
        var conexion = db.Database.GetDbConnection();
        if (conexion.State != System.Data.ConnectionState.Open)
            await conexion.OpenAsync();
        var comando = conexion.CreateCommand();
        comando.CommandText = sql;
        return comando;
    }

    private static string Mostrar(Dictionary<string, long> conteo) =>
        string.Join(", ", conteo.Select(par => $"{par.Key} {par.Value}"));

    private static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}
