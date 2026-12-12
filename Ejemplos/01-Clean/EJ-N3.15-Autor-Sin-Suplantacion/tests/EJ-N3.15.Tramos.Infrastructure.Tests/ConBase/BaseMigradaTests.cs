using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Tests.ConBase;

/// <summary>
/// El modelo en PostgreSQL: la base vacía sin migrar, las tres migraciones aplicadas, el alta con los adaptadores
/// reales, la lectura sin seguimiento y la restricción de catálogo de la superficie. Imprimen el SQL que EF Core
/// manda a la base.
///
/// Piden una base: llevan la categoría «Base» y leen la conexión de la variable ConnectionStrings__TramosPruebas,
/// propia de las pruebas (nunca la de la aplicación). Cada prueba borra esa base y la vuelve a crear vacía; las
/// que necesitan las tablas le aplican la migración. Sin la variable, las pruebas quedan ignoradas, no fallan.
/// Migrar aquí es preparar la base de la prueba: la aplicación no migra al arrancar.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class BaseMigradaTests
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
    }

    /// <summary>Un contexto nuevo por paso: un DbContext es una unidad de trabajo corta.</summary>
    private TramosDbContext Nuevo() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .AddInterceptors(new AutorInterceptor(new AutorFijo("ana.carga")))
            .Options);

    /// <summary>Borra la base de las pruebas y la crea vacía: sin tablas, ni siquiera la del historial.</summary>
    private async Task BaseVaciaAsync()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        await db.GetService<IRelationalDatabaseCreator>().CreateAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    /// <summary>La base vacía, migrada, con las zonas y las rutas del conjunto de ejemplo del caso.</summary>
    private async Task BaseMigradaConRutasAsync()
    {
        await BaseVaciaAsync();
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        await db.SaveChangesAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    [Test]
    public async Task Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01()
    {
        await BaseVaciaAsync();
        await using var db = Nuevo();

        var pendientes = (await db.Database.GetPendingMigrationsAsync()).ToList();
        Linea($"Migraciones pendientes: {string.Join(", ", pendientes)}");
        Assert.That(pendientes, Has.Count.EqualTo(3));
        Assert.That(pendientes[0], Does.EndWith("_Inicial"));
        Assert.That(pendientes[1], Does.EndWith("_Bacheos"));
        Assert.That(pendientes[2], Does.EndWith("_Trazabilidad"));

        db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
        var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var deLaBase = error!.InnerException as PostgresException;
        Linea($"{error.GetType().Name}: {error.Message}");
        Linea($"La base respondió SqlState {deLaBase?.SqlState}: {deLaBase?.MessageText}");

        Assert.That(deLaBase?.SqlState, Is.EqualTo(PostgresErrorCodes.UndefinedTable)); // 42P01
    }

    [Test]
    public async Task Migrar_crea_la_base_le_aplica_Inicial_Bacheos_y_Trazabilidad_y_una_segunda_vez_no_aplica_nada()
    {
        // La base de las pruebas no existe: migrar la crea vacía y le aplica Inicial, Bacheos y Trazabilidad, en ese
        // orden, como dotnet ef database update.
        _sql.Mostrar = false;
        await using (var db = Nuevo())
            await db.Database.EnsureDeletedAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();

        await using (var db = Nuevo())
        {
            Linea("Primera vez:");
            await db.Database.MigrateAsync();
            var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            Linea($"Aplicadas: {string.Join(", ", aplicadas)}");
            Assert.That(aplicadas, Has.Count.EqualTo(3));
            Assert.That(aplicadas[0], Does.EndWith("_Inicial"));
            Assert.That(aplicadas[1], Does.EndWith("_Bacheos"));
            Assert.That(aplicadas[2], Does.EndWith("_Trazabilidad"));
        }

        Linea("");
        Linea("Lo que quedó en la base (pg_constraint e índices):");
        List<string> restricciones;
        await using (var db = Nuevo())
        {
            _sql.Mostrar = false;
            restricciones = await FilasAsync(db, """
                SELECT conrelid::regclass::text || ' · ' || conname || ' · ' || pg_get_constraintdef(oid)
                FROM pg_constraint WHERE connamespace = 'public'::regnamespace ORDER BY 1
                """);
            foreach (var fila in restricciones)
                Linea($"  {fila}");
            foreach (var fila in await FilasAsync(db, """
                SELECT tablename || ' · ' || indexname FROM pg_indexes WHERE schemaname = 'public' ORDER BY 1
                """))
                Linea($"  {fila}");
            _sql.Mostrar = true;
        }
        Assert.That(restricciones, Has.Some.Contains("CK_Tramos_Superficie"));
        Assert.That(restricciones, Has.Some.Contains("FK_Bacheos_Tramos_TramoId"));

        Linea("");
        Linea("Segunda vez:");
        _sql.Limpiar();
        await using (var db = Nuevo())
        {
            await db.Database.MigrateAsync();
            var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            Linea($"Aplicadas: {string.Join(", ", aplicadas)}");
            Assert.That(aplicadas, Has.Count.EqualTo(3));
            Assert.That(_sql.Comandos, Has.None.StartsWith("CREATE TABLE \"Tramos\""));
        }
    }

    [Test]
    public async Task El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT()
    {
        await BaseMigradaConRutasAsync();
        await using var db = Nuevo();
        var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));

        var id = await handler.Handle(new AltaDeTramoCommand("RN99990030", Superficie.NoPavimentada, 12.5m, 20m));

        var tramo = db.Tramos.Local.Single();
        Linea($"Tramo {tramo.Codigo}, estado después del alta: {db.Entry(tramo).State}; " +
              $"RutaCodigo = {db.Entry(tramo).Property("RutaCodigo").CurrentValue}");
        Assert.That(tramo.Id, Is.EqualTo(id));
        Assert.That(_sql.Comandos, Has.Count.EqualTo(3));
        Assert.That(_sql.Comandos[2], Does.StartWith("INSERT INTO \"Tramos\""));
        Assert.That(db.Entry(tramo).State, Is.EqualTo(EntityState.Unchanged));
    }

    [Test]
    public async Task El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir()
    {
        await BaseMigradaConRutasAsync();
        await using var db = Nuevo();
        var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));

        var error = Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new AltaDeTramoCommand("RN12340010", Superficie.Pavimentada, 0m, 5m)));
        Linea($"DomainException: {error!.Message}");

        Assert.That(_sql.Comandos, Has.Count.EqualTo(1));
        Assert.That(_sql.Comandos, Has.None.StartsWith("INSERT"));
        Assert.That(await db.Tramos.CountAsync(), Is.Zero);
    }

    [Test]
    public async Task Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian()
    {
        await BaseMigradaConRutasAsync();
        await using (var db = Nuevo())
        {
            var consulta = new ConsultaDeRutas(db);
            var rutas = await consulta.DeLaZonaAsync(1);
            Linea($"Rutas de la zona 1: {string.Join(", ", rutas.Select(r => $"{r.Codigo} «{r.Nombre}»"))}");
            Linea($"Estado de cada ruta: {string.Join(", ", rutas.Select(r => db.Entry(r).State))}");
            Linea($"Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");

            var otraVez = await consulta.DeLaZonaAsync(1);
            Linea($"¿La misma ruta, leída dos veces, es el mismo objeto? {ReferenceEquals(rutas[0], otraVez[0])}");

            var puerto = rutas.Single(r => r.Codigo == "RN9998");
            puerto.CambiarNombre("Ruta del puerto nuevo");
            _sql.Limpiar();
            var filas = await db.SaveChangesAsync();
            Linea($"Cambié el nombre de RN9998 y SaveChangesAsync devolvió {filas}, con {_sql.Comandos.Count} comandos SQL");

            Assert.That(rutas.Select(r => r.Codigo), Is.EqualTo(new[] { "RN9998", "RN9999" }));
            Assert.That(rutas.Select(r => db.Entry(r).State), Is.All.EqualTo(EntityState.Detached));
            Assert.That(db.ChangeTracker.Entries().Count(), Is.Zero);
            Assert.That(ReferenceEquals(rutas[0], otraVez[0]), Is.False);
            Assert.That(filas, Is.Zero);
        }

        await using (var db = Nuevo())
        {
            var enLaBase = await db.Rutas.AsNoTracking().SingleAsync(r => r.Codigo == "RN9998");
            Linea($"En la base, RN9998 sigue «{enLaBase.Nombre}»");
            Assert.That(enLaBase.Nombre, Is.EqualTo("Ruta del puerto"));
        }
    }

    [Test]
    public async Task Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE()
    {
        await BaseMigradaConRutasAsync();
        await using var db = Nuevo();
        var rutas = await db.Rutas.Where(r => r.ZonaId == 1).OrderBy(r => r.Codigo).ToListAsync();
        Linea($"Estado de cada ruta: {string.Join(", ", rutas.Select(r => db.Entry(r).State))}");
        Linea($"Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");

        var puerto = rutas.Single(r => r.Codigo == "RN9998");
        puerto.CambiarNombre("Ruta del puerto nuevo");
        Linea($"Después de cambiar el nombre, RN9998 está {db.Entry(puerto).State}");
        _sql.Limpiar();
        var filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}");

        Assert.That(filas, Is.EqualTo(1));
        Assert.That(_sql.Comandos.Single(), Does.StartWith("UPDATE \"Rutas\""));
    }

    [Test]
    public async Task Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514()
    {
        await BaseMigradaConRutasAsync();
        await using var db = Nuevo();
        // Una fila escrita sin pasar por Tramo.Crear, como la escribiría otro programa (QGIS).
        const string insertar = """
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "AutorDelAlta", "AutorDeLaModificacion")
            VALUES ({0}, {1}, {2}, 20, 25, 'RN9999', 'ana.carga', 'ana.carga')
            """;

        var error = Assert.ThrowsAsync<PostgresException>(() =>
            db.Database.ExecuteSqlRawAsync(insertar, Guid.NewGuid(), "RN99990040", 9));
        Linea($"Superficie 9: SqlState {error!.SqlState}, restricción {error.ConstraintName}: {error.MessageText}");
        Assert.That(error.SqlState, Is.EqualTo(PostgresErrorCodes.CheckViolation)); // 23514
        Assert.That(error.ConstraintName, Is.EqualTo("CK_Tramos_Superficie"));

        var filas = await db.Database.ExecuteSqlRawAsync(insertar, Guid.NewGuid(), "RN99990040", 2);
        Linea($"Superficie 2: entró ({filas} fila)");
        Assert.That(filas, Is.EqualTo(1));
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
