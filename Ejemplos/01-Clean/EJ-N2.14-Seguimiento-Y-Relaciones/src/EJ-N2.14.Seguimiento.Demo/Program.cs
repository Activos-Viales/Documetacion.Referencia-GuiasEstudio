// EJ-N2.14 · Seguimiento de cambios y relaciones: alta, edición y baja de un bacheo sobre un tramo,
// con el estado de cada entidad antes y después de cada SaveChangesAsync y el SQL que manda EF Core.
// Cada paso usa un contexto nuevo: un DbContext es una unidad de trabajo corta (T-N2.7.1).
using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Configurations;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// La base es la del contenedor de PostGIS del ejemplo; la variable EJ_PG la cambia.
var conexion = Environment.GetEnvironmentVariable("EJ_PG")
    ?? "Host=localhost;Port=5432;Database=ej_n2_14;Username=postgres;Password=guias";

// El proveedor (UseNpgsql) se elige acá, al armar las opciones, y no en el contexto.
// LogTo imprime cada comando que EF manda a la base (ver la clase Sql, al final).
var opciones = new DbContextOptionsBuilder<TramosDbContext>()
    .UseNpgsql(conexion)
    .LogTo(Sql.Filtro, Sql.Imprimir)
    .Options;

SeguimientoDbContext Nuevo() => new(opciones);

var codigo = CodigoDeTramo.Crear("RN99990020");
Guid tramoId;
Guid bacheoId;

Titulo("0. Preparar la base: borrarla, crear el esquema y sembrar una zona, una ruta y un tramo");
await using (var db = Nuevo())
{
    Sql.Mostrar = false;
    await db.Database.EnsureDeletedAsync();
    Sql.Mostrar = true;
    await db.Database.EnsureCreatedAsync(); // sin migraciones: las migraciones son de U-N2.3

    db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
    db.Rutas.Add(Ruta.Crear("RN9999", "Ruta de ejemplo", 1));
    var tramo = Tramo.Crear(codigo, Superficie.Pavimentada, 0m, 12.5m);
    db.Tramos.Add(tramo);
    db.Entry(tramo).Property(TramoConfiguration.RutaCodigo).CurrentValue = codigo.Ruta;
    await db.SaveChangesAsync();
    tramoId = tramo.Id;
}

Titulo("1. Alta de un bacheo (contexto nuevo)");
await using (var db = Nuevo())
{
    var tramo = await db.Tramos.SingleAsync(t => t.Id == tramoId);
    Estados(db, "después de leer el tramo");

    var bacheo = Bacheo.Crear(tramo, 3.250m, 1.80m);
    Console.WriteLine($"   El bacheo recién creado, antes de Add: {db.Entry(bacheo).State}");
    db.Bacheos.Add(bacheo);
    Estados(db, "después de Add y antes de SaveChangesAsync");

    var filas = await db.SaveChangesAsync();
    Console.WriteLine($"   SaveChangesAsync devolvió {filas}");
    Estados(db, "después de SaveChangesAsync");
    bacheoId = bacheo.Id;
}

Titulo("2. Edición: el área cambia dos veces antes de guardar (contexto nuevo)");
await using (var db = Nuevo())
{
    var bacheo = await db.Bacheos.Include(b => b.Tramo).SingleAsync(b => b.Id == bacheoId);
    Estados(db, "después de leer el bacheo con su tramo (Include)");

    bacheo.CorregirArea(2.10m);
    bacheo.CorregirArea(2.40m);
    Estados(db, "después de cambiar el área dos veces");
    Console.WriteLine("-- ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):");
    Console.WriteLine(db.ChangeTracker.DebugView.LongView);

    var filas = await db.SaveChangesAsync();
    Console.WriteLine($"   SaveChangesAsync devolvió {filas}");
    Estados(db, "después de SaveChangesAsync");

    Titulo("2.b Edición: el mismo bacheo pasa a reparado (mismo contexto)");
    bacheo.MarcarReparado();
    Estados(db, "después de MarcarReparado");
    filas = await db.SaveChangesAsync();
    Console.WriteLine($"   SaveChangesAsync devolvió {filas}");
}

Titulo("3. Baja del bacheo (contexto nuevo)");
await using (var db = Nuevo())
{
    var bacheo = await db.Bacheos.SingleAsync(b => b.Id == bacheoId);
    db.Bacheos.Remove(bacheo);
    Estados(db, "después de Remove");

    var filas = await db.SaveChangesAsync();
    Console.WriteLine($"   SaveChangesAsync devolvió {filas}");
    Estados(db, "después de SaveChangesAsync");
    Console.WriteLine($"   El bacheo borrado, ahora: {db.Entry(bacheo).State}");
}

Titulo("4. Consultas con la relación: Include y proyección (dos bacheos nuevos, sembrados sin mostrar el SQL)");
await using (var db = Nuevo())
{
    Sql.Mostrar = false;
    var tramo = await db.Tramos.SingleAsync(t => t.Id == tramoId);
    db.Bacheos.Add(Bacheo.Crear(tramo, 1.100m, 0.75m));
    db.Bacheos.Add(Bacheo.Crear(tramo, 9.400m, 3.20m));
    await db.SaveChangesAsync();
    Sql.Mostrar = true;
}
await using (var db = Nuevo())
{
    Console.WriteLine("-- 4.a Los bacheos del tramo, cada uno con su tramo (Include):");
    var conTramo = await db.Bacheos
        .Include(b => b.Tramo)
        .Where(b => b.TramoId == tramoId)
        .OrderBy(b => b.ProgresivaKm)
        .ToListAsync();
    foreach (var b in conTramo)
        Console.WriteLine($"   bacheo en km {b.ProgresivaKm}, área {b.AreaM2} m², tramo {b.Tramo!.Codigo}");
    Estados(db, "después de la consulta con Include");
}
await using (var db = Nuevo())
{
    Console.WriteLine("-- 4.b El tramo con sus bacheos, proyectado a un resumen (Select):");
    var resumen = await db.Tramos
        .Where(t => t.Id == tramoId)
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
    Console.WriteLine($"   {resumen.Codigo} (km {resumen.OrigenKm} a {resumen.DestinoKm}): {resumen.Bacheos.Count} bacheos");
    foreach (var b in resumen.Bacheos)
        Console.WriteLine($"     km {b.ProgresivaKm}, área {b.AreaM2} m², {b.Estado}");
    Estados(db, "después de la proyección");
}

Titulo("5. Fallas provocadas");

Console.WriteLine("-- 5.a Seguimiento (T-N2.7.2): se crea un bacheo y se olvida el Add");
await using (var db = Nuevo())
{
    var tramo = await db.Tramos.SingleAsync(t => t.Id == tramoId);
    var olvidado = Bacheo.Crear(tramo, 7.000m, 0.50m);
    var filas = await db.SaveChangesAsync();
    Console.WriteLine($"   SaveChangesAsync devolvió {filas}; el bacheo nuevo está {db.Entry(olvidado).State}");
    var enLaBase = await db.Bacheos.CountAsync(b => b.TramoId == tramoId);
    Console.WriteLine($"   Bacheos del tramo en la base: {enLaBase}");
}

Console.WriteLine();
Console.WriteLine("-- 5.b Relación (T-N2.7.3): se borra un tramo que tiene bacheos (Restrict)");
await using (var db = Nuevo())
{
    var tramo = await db.Tramos.SingleAsync(t => t.Id == tramoId);
    db.Tramos.Remove(tramo);
    Estados(db, "después de Remove del tramo");
    try
    {
        await db.SaveChangesAsync();
        Console.WriteLine("   (no falló)");
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
    {
        Console.WriteLine($"   {ex.GetType().Name}: {ex.Message}");
        Console.WriteLine($"   adentro, {pg.GetType().Name}: SqlState {pg.SqlState}, restricción {pg.ConstraintName}");
        Console.WriteLine($"   {pg.MessageText}");
        Console.WriteLine($"   {pg.Detail}");
    }
}

Console.WriteLine();
Console.WriteLine("-- 5.c Consulta (T-N2.7.5): la navegación sin Include");
await using (var db = Nuevo())
{
    var b = await db.Bacheos.Where(x => x.TramoId == tramoId).OrderBy(x => x.ProgresivaKm).FirstAsync();
    Console.WriteLine($"   Sin Include: TramoId = {(b.TramoId == tramoId ? "el del tramo" : "otro")}; Tramo = {(b.Tramo is null ? "null" : b.Tramo.Codigo?.ToString())}");
    await db.Tramos.SingleAsync(t => t.Id == tramoId);
    Console.WriteLine($"   Después de leer el tramo con el mismo contexto: Tramo = {b.Tramo?.Codigo?.ToString() ?? "null"}");
}

Console.WriteLine();
Console.WriteLine("-- 5.d Vida del contexto (T-N2.7.1): el contexto dentro de un Singleton");
var mal = new ServiceCollection();
mal.AddDbContext<TramosDbContext>(o => o.UseNpgsql(conexion));
mal.AddSingleton<RegistroDeBacheos>();
try
{
    using var proveedor = mal.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    Console.WriteLine("   (no falló)");
}
catch (AggregateException ex)
{
    Console.WriteLine($"   {ex.GetType().Name}: {ex.Message}");
}

Console.WriteLine("   Lo mismo con AddScoped:");
var bien = new ServiceCollection();
bien.AddDbContext<TramosDbContext>(o => o.UseNpgsql(conexion));
bien.AddScoped<RegistroDeBacheos>();
using (var proveedor = bien.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }))
{
    using var pedido1 = proveedor.CreateScope();
    using var pedido2 = proveedor.CreateScope();
    var a = pedido1.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
    var a2 = pedido1.ServiceProvider.GetRequiredService<TramosDbContext>();
    var b = pedido2.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
    Console.WriteLine($"   mismo ámbito, el mismo contexto: {ReferenceEquals(a, a2)}; otro ámbito, otro contexto: {!ReferenceEquals(a, b)}");
}

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine($"### {texto}");
}

static void Estados(DbContext db, string momento)
{
    Console.WriteLine($"-- Estados {momento}:");
    var entradas = db.ChangeTracker.Entries().ToList(); // Entries() detecta los cambios antes de responder
    if (entradas.Count == 0)
    {
        Console.WriteLine("   (el contexto no sigue ninguna entidad)");
        return;
    }
    foreach (var e in entradas)
    {
        var modificadas = e.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name).ToList();
        var detalle = modificadas.Count > 0 ? $"  (propiedades modificadas: {string.Join(", ", modificadas)})" : "";
        Console.WriteLine($"   {Describir(e.Entity),-22} {e.State}{detalle}");
    }
}

static string Describir(object entidad) => entidad switch
{
    Tramo t => $"tramo {t.Codigo}",
    Bacheo b => $"bacheo en km {b.ProgresivaKm}",
    Zona z => $"zona {z.Id}",
    Ruta r => $"ruta {r.Codigo}",
    _ => entidad.GetType().Name,
};

record TramoConBacheos(CodigoDeTramo? Codigo, decimal OrigenKm, decimal DestinoKm, List<BacheoResumen> Bacheos);

record BacheoResumen(decimal ProgresivaKm, decimal AreaM2, EstadoDeBacheo Estado);

/// <summary>Un servicio que guarda el contexto que recibe: sirve para la falla 5.d.</summary>
class RegistroDeBacheos(TramosDbContext contexto)
{
    public TramosDbContext Contexto => contexto;
}

/// <summary>Imprime el SQL de cada comando que EF manda a la base, con el valor de sus parámetros.</summary>
static class Sql
{
    public static bool Mostrar = true;

    public static bool Filtro(EventId id, LogLevel nivel) =>
        Mostrar && (id == RelationalEventId.CommandExecuted || id == RelationalEventId.CommandError);

    public static void Imprimir(EventData datos)
    {
        if (datos is not CommandEndEventData fin)
            return;
        var rotulo = datos is CommandErrorEventData ? "SQL (falló)>" : "SQL>";
        Console.WriteLine($"{rotulo} {fin.Command.CommandText.Trim().Replace("\n", "\n     ")}");
        foreach (DbParameter p in fin.Command.Parameters)
            Console.WriteLine($"     {p.ParameterName} = {Valor(p.Value)}");
    }

    private static string Valor(object? v) => v switch
    {
        null or DBNull => "NULL",
        string s => $"'{s}'",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? "",
    };
}
