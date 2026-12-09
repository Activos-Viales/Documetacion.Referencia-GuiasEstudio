using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// La segunda migración sobre una base que ya tiene la primera y datos: la superficie llega al tramo y los tramos
/// que ya estaban siguen ahí, cada uno con su superficie. Es lo mismo que se hace a mano con dotnet ef y psql,
/// automatizado: si alguien cambia SuperficieDelTramo y pierde filas, esta prueba se pone en rojo.
///
/// Pide una base, como BaseMigradaTests: categoría «Base» y la variable ConnectionStrings__TramosPruebas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class MigracionAditivaTests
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

    [Test]
    public async Task Sobre_la_base_con_Inicial_y_dos_tramos_SuperficieDelTramo_suma_la_columna_sin_perder_filas()
    {
        // 1. La base como estaba antes del cambio: vacía, con Inicial aplicada y los dos tramos del conjunto de
        //    ejemplo del caso, escritos con SQL porque la clase Tramo de hoy ya pide la superficie.
        _sql.Mostrar = false;
        string inicial;
        await using (var db = Nuevo())
        {
            await db.Database.EnsureDeletedAsync();
            await db.GetService<IRelationalDatabaseCreator>().CreateAsync();
            inicial = db.Database.GetMigrations().First();
            await db.GetService<IMigrator>().MigrateAsync(inicial);
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO "Zonas" ("Id", "Nombre") VALUES (1, 'Zona Norte');
                INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId") VALUES ('RN9999', 'Ruta de ejemplo', 1);
                INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") VALUES
                  ('7a3e0c1e-0000-4000-8000-000000000020', 'RN99990020', 0, 12.5, 'RN9999'),
                  ('7a3e0c1e-0000-4000-8000-000000000030', 'RN99990030', 12.5, 20, 'RN9999');
                """);
            Linea($"Antes: aplicada {inicial}; pendientes: {string.Join(", ", await db.Database.GetPendingMigrationsAsync())}");
            foreach (var fila in await FilasAsync(db, """
                SELECT "Codigo" || ' · ' || "ProgresivaOrigenKm" || ' a ' || "ProgresivaDestinoKm" FROM "Tramos" ORDER BY 1
                """))
                Linea($"  {fila}");
        }

        // 2. La segunda migración, con el SQL que manda EF Core.
        _sql.Mostrar = true;
        _sql.Limpiar();
        await using (var db = Nuevo())
        {
            Linea("");
            Linea("Migrar:");
            await db.Database.MigrateAsync();
        }

        // 3. Lo que quedó: las mismas filas, cada una con su superficie, y el historial con las dos migraciones.
        _sql.Mostrar = false;
        await using (var db = Nuevo())
        {
            var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            var tramos = await FilasAsync(db, """
                SELECT "Codigo" || ' · ' || "ProgresivaOrigenKm" || ' a ' || "ProgresivaDestinoKm" || ' · superficie ' || "Superficie"
                FROM "Tramos" ORDER BY 1
                """);
            Linea("");
            Linea($"Después: aplicadas {string.Join(", ", aplicadas)}");
            foreach (var fila in tramos)
                Linea($"  {fila}");

            Assert.That(aplicadas, Has.Count.EqualTo(2));
            Assert.That(tramos, Is.EqualTo(new[]
            {
                "RN99990020 · 0.000 a 12.500 · superficie 1",
                "RN99990030 · 12.500 a 20.000 · superficie 2",
            }));
        }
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
