using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure.Tests.Registro;

/// <summary>
/// ¿Qué SQL mandó EF cuando di de alta el tramo? Tres maneras de verlo, con la misma alta:
/// LogTo al armar el contexto, sin valores (lo que EF hace por omisión); LogTo con EnableSensitiveDataLogging,
/// que muestra los valores; y el registro de la aplicación (Microsoft.Extensions.Logging), que el contexto toma
/// solo cuando se registra con AddInfrastructure.
///
/// Piden una base: categoría «Base» y la variable ConnectionStrings__TramosPruebas, como las de ConBase/.
/// Sin la variable, quedan ignoradas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class RegistroDelAltaTests
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    // El alta de las tres pruebas: un tramo de la ruta RN9999, del conjunto de ejemplo del caso (ILUSTRATIVO).
    private static readonly AltaDeTramoCommand Alta = new("RN99990030", Superficie.NoPavimentada, 12.5m, 20m);

    private string _conexion = "";

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (_conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
    }

    /// <summary>La base de las pruebas, vacía y migrada, con las zonas y las rutas del caso. Sin registro.</summary>
    [SetUp]
    public async Task BaseMigradaConRutas()
    {
        await using var db = new TramosDbContext(
            new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(_conexion).Options);
        await db.Database.EnsureDeletedAsync();
        await db.GetService<IRelationalDatabaseCreator>().CreateAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        await db.SaveChangesAsync();
    }

    [Test]
    public async Task LogTo_muestra_el_SQL_del_alta_sin_los_valores()
    {
        var lineas = new List<string>();
        var opciones = new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(lineas.Add, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
            .Options;

        await DarDeAltaAsync(opciones);
        Imprimir(lineas);

        Assert.That(lineas, Has.Some.Contains("INSERT INTO \"Tramos\""));
        Assert.That(lineas, Has.None.Contains("RN99990030"), "sin EnableSensitiveDataLogging, el valor no se registra");
    }

    [Test]
    public async Task LogTo_con_EnableSensitiveDataLogging_muestra_tambien_los_valores()
    {
        var lineas = new List<string>();
        var opciones = new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .LogTo(lineas.Add, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
            .EnableSensitiveDataLogging() // sólo en desarrollo: el registro pasa a tener los datos
            .Options;

        await DarDeAltaAsync(opciones);
        Imprimir(lineas);

        Assert.That(lineas, Has.Some.Contains("INSERT INTO \"Tramos\""));
        Assert.That(lineas, Has.Some.Contains("RN99990030"));
    }

    [Test]
    public async Task El_registro_de_la_aplicacion_recibe_el_mismo_SQL_sin_LogTo()
    {
        // Como en Program.cs: el contenedor de dependencias con el registro y AddInfrastructure.
        // El contexto no lleva LogTo: toma el ILoggerFactory del contenedor.
        var lineas = new List<string>();
        var servicios = new ServiceCollection()
            .AddLogging(registro => registro
                .SetMinimumLevel(LogLevel.Information)
                .AddProvider(new RegistroEnLista(lineas)))
            .AddInfrastructure(_conexion)
            .BuildServiceProvider();

        await using (var ambito = servicios.CreateAsyncScope())
        {
            var p = ambito.ServiceProvider;
            var handler = new AltaDeTramoHandler(
                p.GetRequiredService<ITramoRepository>(),
                p.GetRequiredService<IConsultaDeRutas>(),
                p.GetRequiredService<IUnidadDeTrabajo>());
            await handler.Handle(Alta);
        }
        await servicios.DisposeAsync();
        Imprimir(lineas);

        Assert.That(lineas, Has.Some.Contains("Microsoft.EntityFrameworkCore.Database.Command"));
        Assert.That(lineas, Has.Some.Contains("INSERT INTO \"Tramos\""));
    }

    /// <summary>El alta con los adaptadores reales, en un contexto armado con estas opciones.</summary>
    private static async Task DarDeAltaAsync(DbContextOptions<TramosDbContext> opciones)
    {
        await using var db = new TramosDbContext(opciones);
        var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        await handler.Handle(Alta);
    }

    private static void Imprimir(IEnumerable<string> lineas)
    {
        foreach (var linea in lineas)
            TestContext.Out.WriteLine(linea.TrimEnd());
    }

    /// <summary>Un proveedor de registro mínimo: anota categoría, evento y mensaje de cada línea.</summary>
    private sealed class RegistroEnLista(List<string> lineas) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoria) => new Registrador(categoria, lineas);

        public void Dispose() { }

        private sealed class Registrador(string categoria, List<string> lineas) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel nivel) => nivel >= LogLevel.Information;

            public void Log<TState>(LogLevel nivel, EventId evento, TState estado, Exception? error,
                Func<TState, Exception?, string> formato)
            {
                lock (lineas)
                    lineas.Add($"{nivel}: {categoria}[{evento.Id}]{Environment.NewLine}      {formato(estado, error)}");
            }
        }
    }
}
