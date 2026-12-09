using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Npgsql;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;
using Tramos.Infrastructure.Tests.ConBase;

namespace Tramos.Infrastructure.Tests.Seguimiento;

/// <summary>
/// Alta, edición y baja de un bacheo sobre un tramo, contra PostgreSQL: el estado de cada entidad que el contexto
/// sigue, antes y después de cada SaveChangesAsync, y el SQL que EF Core manda a la base. También la relación
/// tramo–bacheos en la consulta (Include y proyección) y tres fallas provocadas.
///
/// Piden una base: llevan la categoría «Base» y leen la conexión de la variable ConnectionStrings__TramosPruebas,
/// propia de las pruebas. Cada prueba borra esa base y la vuelve a crear con EnsureCreated (no las migraciones,
/// que prueba BaseMigradaTests). Sin la variable, las pruebas quedan ignoradas, no fallan.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class SeguimientoConBaseTests
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    private string _conexion = "";
    private readonly RegistroDeSql _sql = new();
    private Guid _tramoId;

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
    }

    /// <summary>
    /// Un contexto nuevo por paso: un DbContext es una unidad de trabajo corta. El proveedor (UseNpgsql) se elige
    /// aquí, al armar las opciones, y no en el contexto.
    /// </summary>
    private TramosDbContext Nuevo() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .AddInterceptors(new AutorInterceptor(new AutorFijo("ana.carga")))
            .Options);

    /// <summary>
    /// La base de cada prueba: la zona 1, la ruta RN9999 y el tramo RN99990020 (km 0 a 12,5) del conjunto de
    /// ejemplo del caso. El tramo entra por el adaptador del puerto y se confirma con la unidad de trabajo.
    /// </summary>
    [SetUp]
    public async Task PrepararLaBase()
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();

        db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
        db.Rutas.Add(Ruta.Crear("RN9999", "Ruta de ejemplo", 1));
        var tramo = Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m);
        await new TramoRepository(db).AddAsync(tramo);
        await new UnidadDeTrabajo(db).ConfirmarAsync();
        _tramoId = tramo.Id;

        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    private async Task<Guid> SembrarBacheoAsync(decimal progresivaKm, decimal areaM2)
    {
        _sql.Mostrar = false;
        await using var db = Nuevo();
        var tramo = await db.Tramos.SingleAsync(t => t.Id == _tramoId);
        var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
        db.Bacheos.Add(bacheo);
        await db.SaveChangesAsync();
        _sql.Mostrar = true;
        _sql.Limpiar();
        return bacheo.Id;
    }

    [Test]
    public async Task Alta_el_bacheo_pasa_de_Detached_a_Added_y_a_Unchanged_con_un_INSERT()
    {
        await using var db = Nuevo();
        var tramo = await db.Tramos.SingleAsync(t => t.Id == _tramoId);
        Estados(db, "después de leer el tramo");

        var bacheo = Bacheo.Crear(tramo, 3.25m, 1.80m);
        Linea($"El bacheo recién creado, antes de Add: {db.Entry(bacheo).State}");
        Assert.That(db.Entry(bacheo).State, Is.EqualTo(EntityState.Detached));

        db.Bacheos.Add(bacheo);
        Estados(db, "después de Add y antes de SaveChangesAsync");
        Assert.That(db.Entry(bacheo).State, Is.EqualTo(EntityState.Added));
        Assert.That(db.Entry(tramo).State, Is.EqualTo(EntityState.Unchanged));

        _sql.Limpiar();
        var filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}");
        Estados(db, "después de SaveChangesAsync");

        Assert.That(filas, Is.EqualTo(1));
        Assert.That(_sql.Comandos.Single(), Does.StartWith("INSERT INTO \"Bacheos\""));
        Assert.That(db.Entry(bacheo).State, Is.EqualTo(EntityState.Unchanged));
    }

    [Test]
    public async Task Edicion_dos_cambios_de_la_misma_propiedad_salen_en_un_solo_UPDATE_y_el_tramo_no_cambia()
    {
        var id = await SembrarBacheoAsync(3.25m, 1.80m);

        await using var db = Nuevo();
        var bacheo = await db.Bacheos.Include(b => b.Tramo).SingleAsync(b => b.Id == id);
        Estados(db, "después de leer el bacheo con su tramo (Include)");

        bacheo.CorregirArea(2.10m);
        bacheo.CorregirArea(2.40m);
        Estados(db, "después de cambiar el área dos veces");
        Linea("ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):");
        Linea(db.ChangeTracker.DebugView.LongView);

        var entrada = db.Entry(bacheo);
        Assert.That(entrada.State, Is.EqualTo(EntityState.Modified));
        Assert.That(entrada.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name), Is.EqualTo(new[] { "AreaM2" }));
        Assert.That(db.Entry(bacheo.Tramo!).State, Is.EqualTo(EntityState.Unchanged), "sólo cambió el bacheo");

        _sql.Limpiar();
        var filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}");
        Assert.That(filas, Is.EqualTo(1));
        Assert.That(_sql.Comandos.Single(), Does.StartWith("UPDATE \"Bacheos\" SET \"AreaM2\" = @p0"));

        Linea("El mismo bacheo pasa a reparado (mismo contexto):");
        bacheo.MarcarReparado();
        Estados(db, "después de MarcarReparado");
        _sql.Limpiar();
        filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}");
        Assert.That(_sql.Comandos.Single(), Does.StartWith("UPDATE \"Bacheos\" SET \"Estado\" = @p0"));

        _sql.Mostrar = false;
        await using var otro = Nuevo();
        var leido = await otro.Bacheos.SingleAsync(b => b.Id == id);
        Linea($"Leído con un contexto nuevo: área {leido.AreaM2.ToString(CultureInfo.InvariantCulture)} m², {leido.Estado}");
        Assert.That(leido.AreaM2, Is.EqualTo(2.40m));
        Assert.That(leido.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
    }

    [Test]
    public async Task Baja_el_bacheo_pasa_a_Deleted_con_un_DELETE_y_despues_el_contexto_lo_suelta()
    {
        var id = await SembrarBacheoAsync(3.25m, 1.80m);

        await using var db = Nuevo();
        var bacheo = await db.Bacheos.SingleAsync(b => b.Id == id);
        db.Bacheos.Remove(bacheo);
        Estados(db, "después de Remove");
        Assert.That(db.Entry(bacheo).State, Is.EqualTo(EntityState.Deleted));

        _sql.Limpiar();
        var filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}");
        Estados(db, "después de SaveChangesAsync");
        Linea($"El bacheo borrado, ahora: {db.Entry(bacheo).State}");

        Assert.That(filas, Is.EqualTo(1));
        Assert.That(_sql.Comandos.Single(), Does.StartWith("DELETE FROM \"Bacheos\""));
        Assert.That(db.Entry(bacheo).State, Is.EqualTo(EntityState.Detached));
    }

    [Test]
    public async Task Include_trae_cada_bacheo_con_su_tramo_en_un_JOIN_y_el_contexto_sigue_todo()
    {
        await SembrarBacheoAsync(3.25m, 1.80m);
        await SembrarBacheoAsync(1.10m, 0.75m);

        await using var db = Nuevo();
        var bacheos = await db.Bacheos
            .Include(b => b.Tramo)
            .Where(b => b.TramoId == _tramoId)
            .OrderBy(b => b.ProgresivaKm)
            .ToListAsync();
        foreach (var b in bacheos)
            Linea($"bacheo en km {Km(b.ProgresivaKm)}, área {Km(b.AreaM2)} m², tramo {b.Tramo!.Codigo}");
        Estados(db, "después de la consulta con Include");

        Assert.That(_sql.Comandos.Single(), Does.Contain("JOIN \"Tramos\""));
        Assert.That(bacheos.Select(b => b.ProgresivaKm), Is.EqualTo(new[] { 1.10m, 3.25m }));
        Assert.That(db.ChangeTracker.Entries().Count(), Is.EqualTo(3), "los dos bacheos y su tramo");
        Assert.That(db.ChangeTracker.Entries().Select(e => e.State), Is.All.EqualTo(EntityState.Unchanged));
    }

    [Test]
    public async Task La_proyeccion_trae_el_tramo_con_sus_bacheos_sin_seguir_ninguna_entidad()
    {
        await SembrarBacheoAsync(3.25m, 1.80m);
        await SembrarBacheoAsync(9.40m, 3.20m);

        await using var db = Nuevo();
        var resumen = await db.Tramos
            .Where(t => t.Id == _tramoId)
            .Select(t => new TramoConBacheos(
                t.Codigo,
                t.ProgresivaOrigenKm,
                t.ProgresivaDestinoKm,
                db.Bacheos
                    .Where(b => b.TramoId == t.Id)
                    .OrderBy(b => b.ProgresivaKm)
                    .Select(b => new BacheoResumen(b.ProgresivaKm, b.AreaM2, b.Estado))
                    .ToList()))
            .SingleAsync();
        Linea($"{resumen.Codigo} (km {Km(resumen.OrigenKm)} a {Km(resumen.DestinoKm)}): {resumen.Bacheos.Count} bacheos");
        foreach (var b in resumen.Bacheos)
            Linea($"  km {Km(b.ProgresivaKm)}, área {Km(b.AreaM2)} m², {b.Estado}");
        Estados(db, "después de la proyección");

        Assert.That(resumen.Bacheos, Has.Count.EqualTo(2));
        Assert.That(db.ChangeTracker.Entries(), Is.Empty);
    }

    [Test]
    public async Task Falla_si_se_olvida_el_Add_SaveChanges_devuelve_cero_y_el_bacheo_no_llega_a_la_base()
    {
        await using var db = Nuevo();
        var tramo = await db.Tramos.SingleAsync(t => t.Id == _tramoId);
        var olvidado = Bacheo.Crear(tramo, 7.00m, 0.50m);

        _sql.Limpiar();
        var filas = await db.SaveChangesAsync();
        Linea($"SaveChangesAsync devolvió {filas}; el bacheo nuevo está {db.Entry(olvidado).State}");
        Assert.That(_sql.Comandos, Is.Empty, "no se mandó ningún comando");

        var enLaBase = await db.Bacheos.CountAsync(b => b.TramoId == _tramoId);
        Linea($"Bacheos del tramo en la base: {enLaBase}");

        Assert.That(filas, Is.EqualTo(0));
        Assert.That(db.Entry(olvidado).State, Is.EqualTo(EntityState.Detached));
        Assert.That(enLaBase, Is.EqualTo(0));
    }

    [Test]
    public async Task Falla_borrar_un_tramo_con_bacheos_lo_rechaza_la_base_y_no_EF_Core()
    {
        await SembrarBacheoAsync(3.25m, 1.80m);

        await using var db = Nuevo();
        var tramo = await db.Tramos.SingleAsync(t => t.Id == _tramoId);
        db.Tramos.Remove(tramo);
        Estados(db, "después de Remove del tramo");

        var ex = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var pg = ex!.InnerException as PostgresException;
        Linea($"{ex.GetType().Name}: {ex.Message}");
        Linea($"adentro, {pg?.GetType().Name}: SqlState {pg?.SqlState}, restricción {pg?.ConstraintName}");
        Linea(pg?.MessageText ?? "");

        Assert.That(pg, Is.Not.Null);
        Assert.That(pg!.SqlState, Is.EqualTo(PostgresErrorCodes.RestrictViolation)); // 23001
        Assert.That(pg.ConstraintName, Is.EqualTo("FK_Bacheos_Tramos_TramoId"));
    }

    [Test]
    public async Task Falla_sin_Include_la_navegacion_queda_en_null_aunque_la_clave_tenga_valor()
    {
        await SembrarBacheoAsync(3.25m, 1.80m);

        await using var db = Nuevo();
        var bacheo = await db.Bacheos.SingleAsync(b => b.TramoId == _tramoId);
        Linea($"Sin Include: TramoId {(bacheo.TramoId == _tramoId ? "es el del tramo" : "es otro")}; Tramo = {(bacheo.Tramo is null ? "null" : bacheo.Tramo.Codigo?.ToString())}");
        Assert.That(bacheo.Tramo, Is.Null);

        await db.Tramos.SingleAsync(t => t.Id == _tramoId);
        Linea($"Después de leer el tramo con el mismo contexto: Tramo = {bacheo.Tramo?.Codigo?.ToString() ?? "null"}");
        Assert.That(bacheo.Tramo, Is.Not.Null, "el contexto completa la navegación con lo que ya sigue");
    }

    private static void Linea(string texto) => TestContext.Out.WriteLine($"   {texto}");

    private static string Km(decimal valor) => valor.ToString(CultureInfo.InvariantCulture);

    private static void Estados(DbContext db, string momento)
    {
        TestContext.Out.WriteLine($"-- Estados {momento}:");
        List<EntityEntry> entradas = db.ChangeTracker.Entries().ToList(); // Entries() detecta los cambios antes de responder
        if (entradas.Count == 0)
        {
            Linea("(el contexto no sigue ninguna entidad)");
            return;
        }
        foreach (var e in entradas)
        {
            var modificadas = e.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name).ToList();
            var detalle = modificadas.Count > 0 ? $"  (propiedades modificadas: {string.Join(", ", modificadas)})" : "";
            Linea($"{Describir(e.Entity),-22} {e.State}{detalle}");
        }
    }

    private static string Describir(object entidad) => entidad switch
    {
        Tramo t => $"tramo {t.Codigo}",
        Bacheo b => $"bacheo en km {Km(b.ProgresivaKm)}",
        Zona z => $"zona {z.Id}",
        Ruta r => $"ruta {r.Codigo}",
        _ => entidad.GetType().Name,
    };

    /// <summary>El resumen que arma la proyección: sólo lo que se muestra, sin entidades.</summary>
    public record TramoConBacheos(CodigoDeTramo? Codigo, decimal OrigenKm, decimal DestinoKm, List<BacheoResumen> Bacheos);

    public record BacheoResumen(decimal ProgresivaKm, decimal AreaM2, EstadoDeBacheo Estado);
}
