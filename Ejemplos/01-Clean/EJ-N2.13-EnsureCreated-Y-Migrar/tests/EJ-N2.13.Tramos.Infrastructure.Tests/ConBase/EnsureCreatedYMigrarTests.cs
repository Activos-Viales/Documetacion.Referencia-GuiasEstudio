using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// Dos caminos para hacer el esquema, mezclados: crear la base desde el modelo (EnsureCreated) y después migrarla.
/// La base creada desde el modelo tiene las tablas pero no el historial, así que para EF Core la migración Inicial
/// sigue pendiente, y al aplicarla choca con las tablas que ya están. Al revés, con la base migrada, EnsureCreated
/// no hace nada.
///
/// Pide una base, como BaseMigradaTests: categoría «Base» y la variable ConnectionStrings__TramosPruebas. Cada
/// prueba borra esa base al empezar.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class EnsureCreatedYMigrarTests
{
    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();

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

    private async Task BorrarLaBaseAsync()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    [Test]
    public async Task Falla_EnsureCreated_y_despues_MigrateAsync_la_migracion_choca_con_las_tablas_que_ya_estan()
    {
        await BorrarLaBaseAsync();

        Linea("1. EnsureCreatedAsync: crea la base y las tablas desde el modelo.");
        bool creada;
        await using (var db = Nuevo())
            creada = await db.Database.EnsureCreatedAsync();
        Linea($"EnsureCreatedAsync devolvió {creada}");
        Assert.That(creada, Is.True);

        Linea("");
        Linea("2. Lo que quedó en la base, y lo que EF Core cree que le falta:");
        List<string> tablas;
        await using (var db = Nuevo())
        {
            _sql.Mostrar = false;
            tablas = await FilasAsync(db, "SELECT tablename FROM pg_tables WHERE schemaname = 'public' ORDER BY 1");
            Linea($"Tablas: {string.Join(", ", tablas)}");
            var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            var pendientes = (await db.Database.GetPendingMigrationsAsync()).ToList();
            Linea($"Migraciones aplicadas: {aplicadas.Count}; pendientes: {string.Join(", ", pendientes)}");
            _sql.Mostrar = true;
            Assert.That(tablas, Is.EqualTo(new[] { "Rutas", "Tramos", "Zonas" }));
            Assert.That(aplicadas, Is.Empty);
            Assert.That(pendientes.Single(), Does.EndWith("_Inicial"));
        }

        Linea("");
        Linea("3. MigrateAsync sobre esa base:");
        _sql.Limpiar();
        Exception? error = null;
        await using (var db = Nuevo())
        {
            try { await db.Database.MigrateAsync(); }
            catch (Exception e) { error = e; }
        }
        Linea($"{error?.GetType().FullName}: {error?.Message}");
        var deLaBase = error as PostgresException ?? error?.InnerException as PostgresException;
        Linea($"La base respondió SqlState {deLaBase?.SqlState}: {deLaBase?.MessageText}");

        Assert.That(error, Is.Not.Null);
        Assert.That(deLaBase?.SqlState, Is.EqualTo(PostgresErrorCodes.DuplicateTable)); // 42P07

        Linea("");
        Linea("4. Después de la falla:");
        await using (var db = Nuevo())
        {
            _sql.Mostrar = false;
            var tablasDespues = await FilasAsync(db, "SELECT tablename FROM pg_tables WHERE schemaname = 'public' ORDER BY 1");
            var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            Linea($"Tablas: {string.Join(", ", tablasDespues)}");
            Linea($"Migraciones aplicadas: {aplicadas.Count}");
            Assert.That(aplicadas, Is.Empty);
        }
    }

    [Test]
    public async Task Al_reves_con_la_base_migrada_EnsureCreated_no_hace_nada()
    {
        await BorrarLaBaseAsync();
        _sql.Mostrar = false;
        await using (var db = Nuevo())
            await db.Database.MigrateAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();

        Linea("EnsureCreatedAsync sobre la base migrada:");
        bool creada;
        await using (var db = Nuevo())
            creada = await db.Database.EnsureCreatedAsync();
        Linea($"EnsureCreatedAsync devolvió {creada}; comandos que creó o cambió algo: " +
              $"{_sql.Comandos.Count(c => c.StartsWith("CREATE") || c.StartsWith("ALTER"))}");

        Assert.That(creada, Is.False);
        Assert.That(_sql.Comandos, Has.None.StartsWith("CREATE"));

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
