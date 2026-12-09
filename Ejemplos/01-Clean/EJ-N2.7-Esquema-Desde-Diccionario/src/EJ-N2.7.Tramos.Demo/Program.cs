// EJ-N2.7, segunda parte · Zona, ruta y tramo en PostgreSQL.
// El programa arranca como arrancará la API: arma el host, registra Infrastructure (el contexto con el
// proveedor de PostgreSQL y los adaptadores) y el caso de uso de EJ-N1.13. Tiene tres modos:
//   crear-base-vacia  crea la base del ejemplo, sin ninguna tabla (para aplicarle la primera migración);
//   esquema           muestra qué migraciones tiene la base y qué tablas, columnas y restricciones quedaron;
//   recorrido         siembra, da de alta un tramo, lee sin seguimiento y provoca dos fallas.
// No migra al arrancar: la base se actualiza con «dotnet ef database update» (T-N2.3.1 y T-N2.3.3).
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Tramos.Application.AltaDeTramo;
using Tramos.Demo;
using Tramos.Domain;
using Tramos.Infrastructure;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var builder = Host.CreateApplicationBuilder(args);

// La cadena de conexión no está en el repositorio: llega por configuración. En la corrida, por la
// variable de entorno ConnectionStrings__Tramos (la clave «ConnectionStrings:Tramos»).
var cadena = builder.Configuration.GetConnectionString("Tramos")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión «Tramos». Se da con la variable de entorno ConnectionStrings__Tramos.");

builder.Services.AddInfrastructure(cadena);          // el contexto con PostgreSQL y los adaptadores
builder.Services.AddScoped<AltaDeTramoHandler>();    // el caso de uso de EJ-N1.13, tal cual

// Registro: sólo el SQL que manda EF Core, más los avisos y errores.
builder.Logging.ClearProviders();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Logging.AddFilter(DbLoggerCategory.Database.Command.Name, LogLevel.Information);
builder.Logging.AddProvider(new SqlEnConsola());

using var host = builder.Build();
// dotnet ef ejecuta este programa hasta Build() y toma el contexto de los servicios: lo que sigue no corre
// cuando se genera una migración o se actualiza la base.

var modo = args.FirstOrDefault(a => !a.StartsWith('-')) ?? "recorrido";
try
{
    switch (modo)
    {
        case "crear-base-vacia": await CrearBaseVacia(cadena); break;
        case "esquema": await Esquema(host.Services); break;
        case "recorrido": await Recorrido(host.Services); break;
        default:
            Console.WriteLine($"Modo desconocido: {modo}. Modos: crear-base-vacia, esquema, recorrido.");
            return 2;
    }
}
catch (Exception ex) when (DePostgres(ex) is { } pg)
{
    Console.WriteLine();
    Console.WriteLine($"ERROR: {ex.GetType().Name}; la base respondió SqlState {pg.SqlState}: {pg.MessageText}");
    return 1;
}
return 0;

// ---------------------------------------------------------------------------------------------------------

static async Task CrearBaseVacia(string cadena)
{
    Titulo("Crear la base del ejemplo, vacía");
    var datos = new NpgsqlConnectionStringBuilder(cadena);
    var nombre = datos.Database ?? throw new InvalidOperationException("La cadena de conexión no nombra la base.");
    datos.Database = "postgres"; // la base de mantenimiento del servidor: desde ahí se crea la otra
    await using var conexion = new NpgsqlConnection(datos.ConnectionString);
    await conexion.OpenAsync();
    await using var orden = new NpgsqlCommand($"CREATE DATABASE \"{nombre}\"", conexion);
    Console.WriteLine($"SQL> {orden.CommandText}");
    await orden.ExecuteNonQueryAsync();
    Console.WriteLine($"   Base «{nombre}» creada. No tiene ninguna tabla: el esquema lo trae la migración.");
}

static async Task Esquema(IServiceProvider servicios)
{
    await using var ambito = servicios.CreateAsyncScope();
    var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
    SqlEnConsola.Mostrar = false; // las consultas al catálogo de PostgreSQL no son parte del ejemplo

    Titulo($"Esquema de la base «{db.Database.GetDbConnection().Database}» (proveedor {db.Database.ProviderName})");
    Console.WriteLine($"   Migraciones aplicadas: {Lista(await db.Database.GetAppliedMigrationsAsync())}");
    Console.WriteLine($"   Migraciones pendientes: {Lista(await db.Database.GetPendingMigrationsAsync())}");

    await Imprimir(db, "Tablas", """
        SELECT tablename AS "Value" FROM pg_tables WHERE schemaname = 'public' ORDER BY tablename
        """);
    await Imprimir(db, "Columnas", """
        SELECT table_name || '.' || column_name || ' · ' || data_type
               || COALESCE('(' || character_maximum_length || ')', '')
               || CASE WHEN data_type = 'numeric' THEN '(' || numeric_precision || ',' || numeric_scale || ')' ELSE '' END
               || CASE WHEN is_nullable = 'NO' THEN ' · NOT NULL' ELSE ' · NULL' END AS "Value"
        FROM information_schema.columns
        WHERE table_schema = 'public'
        ORDER BY table_name, ordinal_position
        """);
    await Imprimir(db, "Restricciones (clave primaria, foránea, única y de verificación)", """
        SELECT conrelid::regclass::text || ' · ' || conname || ' · ' || pg_get_constraintdef(oid) AS "Value"
        FROM pg_constraint
        WHERE connamespace = 'public'::regnamespace AND contype IN ('p', 'f', 'u', 'c')
        ORDER BY 1
        """);
    await Imprimir(db, "Índices", """
        SELECT indexname || ' · ' || indexdef AS "Value" FROM pg_indexes WHERE schemaname = 'public' ORDER BY 1
        """);

    SqlEnConsola.Mostrar = true;

    static async Task Imprimir(TramosDbContext db, string rotulo, string sql)
    {
        var filas = await db.Database.SqlQueryRaw<string>(sql).ToListAsync();
        Console.WriteLine($"   {rotulo}: {(filas.Count == 0 ? "ninguna" : filas.Count.ToString())}");
        foreach (var fila in filas)
            Console.WriteLine($"     {fila}");
    }
}

static async Task Recorrido(IServiceProvider servicios)
{
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        Titulo($"0. Proveedor: {db.Database.ProviderName}; base «{db.Database.GetDbConnection().Database}»");
    }

    Titulo("1. Siembra mínima: dos zonas y tres rutas (el tramo necesita que su ruta exista: clave foránea)");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        Console.WriteLine($"   SaveChangesAsync: {await db.SaveChangesAsync()} filas");
    }

    Titulo("2. Alta de un tramo con el caso de uso de EJ-N1.13 (sin cambios) y el repositorio de Infrastructure");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var alta = ambito.ServiceProvider.GetRequiredService<AltaDeTramoHandler>();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var id = await alta.Handle(new AltaDeTramoCommand("RN99990020", Superficie.Pavimentada, 0m, 12.5m));
        var entrada = db.ChangeTracker.Entries<Tramo>().Single();
        Console.WriteLine($"   Después de Handle: tramo {id} en estado {entrada.State}; " +
                          $"RutaCodigo = {entrada.Property("RutaCodigo").CurrentValue}");
        Console.WriteLine($"   SaveChangesAsync: {await db.SaveChangesAsync()} fila; estado {entrada.State}");
    }

    Titulo("3. Lectura sin seguimiento (T-N2.1.5): las rutas de la zona 1, con ConsultaDeRutas");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var consulta = ambito.ServiceProvider.GetRequiredService<ConsultaDeRutas>();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var rutas = await consulta.DeLaZonaAsync(1);
        foreach (var r in rutas)
            Console.WriteLine($"   {r.Codigo} · {r.Nombre} · zona {r.ZonaId} · estado {db.Entry(r).State}");
        Console.WriteLine($"   Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");
        var otraVez = await consulta.DeLaZonaAsync(1);
        Console.WriteLine($"   Leída dos veces, ¿es el mismo objeto {rutas[0].Codigo}? {ReferenceEquals(rutas[0], otraVez[0])}");
    }

    Titulo("3.b La misma consulta con seguimiento (el contraste)");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var rutas = await db.Rutas.Where(r => r.ZonaId == 1).OrderBy(r => r.Codigo).ToListAsync();
        foreach (var r in rutas)
            Console.WriteLine($"   {r.Codigo} · {r.Nombre} · zona {r.ZonaId} · estado {db.Entry(r).State}");
        Console.WriteLine($"   Entidades que sigue el contexto: {db.ChangeTracker.Entries().Count()}");
        var otraVez = await db.Rutas.Where(r => r.ZonaId == 1).OrderBy(r => r.Codigo).ToListAsync();
        Console.WriteLine($"   Leída dos veces, ¿es el mismo objeto {rutas[0].Codigo}? {ReferenceEquals(rutas[0], otraVez[0])}");
    }

    Titulo("4. Falla provocada (T-N2.1.5): se cambia una ruta leída sin seguimiento y se guarda");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var consulta = ambito.ServiceProvider.GetRequiredService<ConsultaDeRutas>();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var ruta = (await consulta.DeLaZonaAsync(1)).Single(r => r.Codigo == "RN9998");
        ruta.CambiarNombre("Ruta del puerto (renombrada)");
        Console.WriteLine($"   En memoria: «{ruta.Nombre}»; estado para el contexto: {db.Entry(ruta).State}");
        Console.WriteLine($"   SaveChangesAsync: {await db.SaveChangesAsync()} filas (sin SQL y sin error)");
    }
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var nombre = await db.Rutas.AsNoTracking().Where(r => r.Codigo == "RN9998").Select(r => r.Nombre).SingleAsync();
        Console.WriteLine($"   En la base sigue: «{nombre}»");
    }

    Titulo("4.b El mismo cambio sobre una ruta leída con seguimiento");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var ruta = await db.Rutas.SingleAsync(r => r.Codigo == "RN9998");
        ruta.CambiarNombre("Ruta del puerto (renombrada)");
        Console.WriteLine($"   En memoria: «{ruta.Nombre}»; estado para el contexto: {db.Entry(ruta).State}");
        Console.WriteLine($"   SaveChangesAsync: {await db.SaveChangesAsync()} fila");
    }

    Titulo("5. Falla provocada: superficie 9, fuera del catálogo, escrita sin pasar por Tramo.Crear (como desde QGIS)");
    await using (var ambito = servicios.CreateAsyncScope())
    {
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        const string insertar = """
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
            VALUES (gen_random_uuid(), {0}, {1}, 12.5, 20, 'RN9999')
            """;
        try
        {
            await db.Database.ExecuteSqlRawAsync(insertar, "RN99990030", 9);
            Console.WriteLine("   (no falló)");
        }
        catch (PostgresException pg)
        {
            Console.WriteLine($"   {pg.GetType().Name}: SqlState {pg.SqlState}, restricción {pg.ConstraintName}");
            Console.WriteLine($"   {pg.MessageText}");
        }
        Console.WriteLine("   La misma fila con superficie 2, que está en el catálogo:");
        Console.WriteLine($"   {await db.Database.ExecuteSqlRawAsync(insertar, "RN99990030", 2)} fila");
        Console.WriteLine($"   Tramos en la base: {await db.Tramos.CountAsync()}");
    }
}

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine($"== {texto}");
}

static string Lista(IEnumerable<string> valores) =>
    valores.Any() ? string.Join(", ", valores) : "ninguna";

static PostgresException? DePostgres(Exception ex) =>
    ex as PostgresException ?? ex.InnerException as PostgresException;
