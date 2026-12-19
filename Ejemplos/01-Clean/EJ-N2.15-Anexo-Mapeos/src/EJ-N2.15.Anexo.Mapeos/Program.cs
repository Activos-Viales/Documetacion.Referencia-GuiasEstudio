// EJ-N2.15 · El anexo de mapeos compilado: cada fila de Anexo-Mapeos-EF-Core.md es un contexto con su
// migración. Para cada una: el script de la migración, la base después de aplicarla y lo que la fila
// muestra (datos, el SQL de una consulta o un rechazo de la base).
//   dotnet run -- filas        todas las filas (o «filas 5 6 7» para algunas)
//   dotnet run -- falla-tpt    la falla provocada de T-N2.7.4: TPT con un objeto de valor
using System.Globalization;
using System.Reflection;
using Anexo.Mapeos;
using Anexo.Mapeos.Fallas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Sin argumentos no hace nada: así «dotnet ef», que arranca el programa para buscar los contextos, no lo corre.
if (args.Length == 0 || EF.IsDesignTime)
{
    Console.WriteLine("Uso: dotnet run -- filas [n…] | falla-tpt");
    return;
}

Console.WriteLine($"EF Core {Version(typeof(DbContext))} · Npgsql.EntityFrameworkCore.PostgreSQL {Version(typeof(NpgsqlDbContextOptionsBuilder))}");

if (args[0] == "falla-tpt")
{
    FallaConObjetoDeValorContext[] fallas = [new FallaTptConObjetoDeValorContext(), new FallaTpcConObjetoDeValorContext()];
    foreach (var db in fallas)
    {
        await using var _ = db;
        Console.WriteLine();
        Console.WriteLine($"### {db.Caso} · base {db.BaseDeDatos}");
        await Paso("a. armar el modelo", () => { Console.WriteLine($"   {db.Model.GetEntityTypes().Count()} entidades"); return Task.CompletedTask; });
        await Paso("b. el script del esquema (GenerateCreateScript)", () =>
        {
            foreach (var linea in db.Database.GenerateCreateScript().Trim().Split('\n'))
                Console.WriteLine($"   {linea.TrimEnd()}");
            return Task.CompletedTask;
        });
        await Paso("c. crear la base (EnsureDeleted y EnsureCreated)", async () =>
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();
            await InspeccionDeLaBase.ImprimirAsync(db);
        });
        await Paso("d. guardar un elemento de cada tipo", async () =>
        {
            var tramoId = Guid.NewGuid();
            db.Elementos.AddRange(
                new Anexo.Mapeos.Fila05.Bacheo { TramoId = tramoId, Progresiva = new() { InicioKm = 3.250m, FinKm = 3.252m }, AreaM2 = 1.80m },
                new Anexo.Mapeos.Fila05.SenalVertical { TramoId = tramoId, Progresiva = new() { InicioKm = 4.000m, FinKm = 4.000m }, Leyenda = "Curva peligrosa" },
                new Anexo.Mapeos.Fila05.Alcantarilla { TramoId = tramoId, Progresiva = new() { InicioKm = 6.100m, FinKm = 6.112m }, DiametroM = 1.20m });
            Console.WriteLine($"   guardado: {await db.SaveChangesAsync()} filas");
        });
        await Paso("e. leerlos (contexto nuevo)", async () =>
        {
            await using var otro = (FallaConObjetoDeValorContext)Activator.CreateInstance(db.GetType())!;
            Ayuda.Consulta("Elementos", otro.Elementos);
            foreach (var e in await otro.Elementos.OrderBy(x => x.Progresiva.InicioKm).ToListAsync())
                Console.WriteLine($"   {e.GetType().Name}: {e.Progresiva}");
        });
    }
    return;
}

FilaContext[] filas =
[
    new Anexo.Mapeos.Fila01.Fila01Context(),
    new Anexo.Mapeos.Fila02.Fila02Context(),
    new Anexo.Mapeos.Fila03.Fila03Context(),
    new Anexo.Mapeos.Fila04.Fila04Context(),
    new Anexo.Mapeos.Fila05.Fila05Context(),
    new Anexo.Mapeos.Fila06.Fila06Context(),
    new Anexo.Mapeos.Fila07.Fila07Context(),
    new Anexo.Mapeos.Fila08.Fila08Context(),
    new Anexo.Mapeos.Fila09.Fila09Context(),
    new Anexo.Mapeos.Fila10.Fila10Context(),
    new Anexo.Mapeos.Fila11.Fila11Context(),
    new Anexo.Mapeos.Fila12.Fila12Context(),
    new Anexo.Mapeos.Fila13.Fila13Context(),
    new Anexo.Mapeos.Fila14.Fila14Context(),
    new Anexo.Mapeos.Fila15.Fila15Context(),
];
var elegidas = args.Skip(1).Select(int.Parse).ToHashSet();

for (var i = 0; i < filas.Length; i++)
{
    if (elegidas.Count > 0 && !elegidas.Contains(i + 1))
        continue;
    await using var db = filas[i];
    Console.WriteLine();
    Console.WriteLine($"### Fila {i + 1} · {db.Caso} · base {db.BaseDeDatos}");

    await db.Database.EnsureDeletedAsync();
    Console.WriteLine($"-- Migraciones del contexto: {string.Join(", ", db.Database.GetMigrations())}");
    Console.WriteLine("-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):");
    var script = db.GetService<IMigrator>().GenerateScript();
    foreach (var linea in script.Trim().Split('\n'))
        Console.WriteLine($"   {linea.TrimEnd()}");

    await db.Database.MigrateAsync(); // crea la base y aplica la migración
    Console.WriteLine($"-- Aplicada: {string.Join(", ", await db.Database.GetAppliedMigrationsAsync())}");
    Console.WriteLine("-- Qué queda en la base (catálogo de PostgreSQL):");
    await InspeccionDeLaBase.ImprimirAsync(db);
    Console.WriteLine("-- Comprobación:");
    await db.DemostrarAsync();
}

static async Task Paso(string titulo, Func<Task> accion)
{
    Console.WriteLine($"-- {titulo}");
    try
    {
        await accion();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"   FALLA: {ex.GetType().Name}: {ex.Message}");
        if (ex.InnerException is { } interna)
            Console.WriteLine($"   adentro, {interna.GetType().Name}: {interna.Message}");
    }
}

static string Version(Type tipo) =>
    tipo.Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "?";
