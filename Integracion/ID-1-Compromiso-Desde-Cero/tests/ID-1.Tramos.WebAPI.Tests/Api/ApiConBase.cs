using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tramos.Application;
using Tramos.Contracts.Cuentas;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Cuentas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Propio de ID-1 desde I4: la API entera dentro del proceso de la prueba (WebApplicationFactory), contra PostgreSQL,
/// con sesión. Junta las dos bases de pruebas que ID-1 usa por su ruta: la de EJ-N3.15 (la siembra firma con su propio
/// autor, porque escribe sin pedido ni sesión; las cuentas de nivel 1 y 2; el cliente entra como la cuenta de carga)
/// y lo que pedían las pruebas de EJ-N4.20 (AgregarBacheoAsync). Así las pruebas de I2 e I3 corren igual que antes,
/// ahora con la sesión de una persona de carga, y las de la porción C tienen sus cuentas.
/// La conexión sale de ConnectionStrings__TramosPruebas, con «_api» al final del nombre de la base. Cada prueba parte
/// de la base borrada, migrada y sembrada: por eso esta suite entra con la cuenta de administración. La que escribe
/// con la cuenta de la aplicación es ID-1.Tramos.PostGIS.Tests (EJ-N5.8). Sin la variable, quedan ignoradas.
/// </summary>
public abstract class ApiConBase
{
    public const string Variable = "ConnectionStrings__TramosPruebas";
    protected const string Operador = "operador";
    protected static readonly string ClaveDelOperador = $"Prueba-1{Guid.NewGuid():N}";
    protected const string DeConsulta = "consulta";
    protected static readonly string ClaveDeConsulta = $"Prueba-1{Guid.NewGuid():N}";

    /// <summary>El autor de lo que siembra la preparación (ILUSTRATIVO).</summary>
    protected const string AutorDeLaSiembra = "siembra.de.prueba";

    private string _conexion = "";
    private WebApplicationFactory<Program> _fabrica = null!;
    protected HttpClient Cliente { get; private set; } = null!;
    protected IServiceProvider Servicios => _fabrica.Services;
    protected string Conexion => _conexion;

    /// <summary>Lo que una clase hija le cambia a la API de la prueba (por ejemplo, PdC-3, el modelo malo).</summary>
    protected virtual void Ajustar(IWebHostBuilder web) { }

    protected HttpClient ClienteSinSesion() =>
        _fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, AllowAutoRedirect = false });

    [OneTimeSetUp]
    public void LevantarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");

        var cadena = new NpgsqlConnectionStringBuilder(variable);
        cadena.Database = (cadena.Database ?? cadena.Username) + "_api";
        _conexion = cadena.ConnectionString;

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", _conexion);
            web.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "Warning");
            Ajustar(web);
        });
        Cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Apagar()
    {
        Cliente?.Dispose();
        _fabrica?.Dispose();
    }

    [SetUp]
    public async Task BaseDelConjuntoDeEjemplo()
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();

        // La API de la prueba trabaja sobre la base de las pruebas, no sobre la de la aplicación.
        Assert.That(db.Database.GetDbConnection().Database,
            Is.EqualTo(new NpgsqlConnectionStringBuilder(_conexion).Database));

        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        await db.SaveChangesAsync();

        // Los dos tramos, con un contexto que firma con el autor de la siembra (aquí no hay pedido ni sesión).
        await using (var siembra = ContextoDeLaSiembra())
        {
            // Con el repositorio, que completa la ruta del tramo desde su código.
            var tramos = new TramoRepository(siembra);
            await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
            await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
            await siembra.SaveChangesAsync();
        }

        // Las cuentas, en su esquema y con su migración; los roles de los niveles y las dos cuentas de las pruebas.
        await ambito.ServiceProvider.GetRequiredService<CuentasDbContext>().Database.MigrateAsync();
        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, Operador, ClaveDelOperador, Niveles.Carga);
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, DeConsulta, ClaveDeConsulta, Niveles.Consulta);

        var ingreso = await Cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "el ingreso de la cuenta de las pruebas");
    }

    private TramosDbContext ContextoDeLaSiembra() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_conexion)
            .AddInterceptors(new AutorInterceptor(new AutorFijo(AutorDeLaSiembra)))
            .Options);

    /// <summary>Un cliente con la sesión de esa cuenta (sin seguir redirecciones).</summary>
    protected async Task<HttpClient> ClienteDe(string usuario, string clave)
    {
        var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(usuario, clave));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), $"el ingreso de «{usuario}»");
        return cliente;
    }

    /// <summary>Cuántos tramos con ese código hay en la base, leído aparte de la API.</summary>
    protected async Task<int> TramosConCodigoAsync(string codigo)
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return await db.Tramos.CountAsync(t => t.Codigo == valor);
    }

    /// <summary>Suma un bacheo al tramo con ese código, aparte de la API, firmado por la siembra (de EJ-N4.20).</summary>
    protected async Task AgregarBacheoAsync(string codigo, decimal progresivaKm, decimal areaM2)
    {
        await using var db = ContextoDeLaSiembra();
        var valor = CodigoDeTramo.Crear(codigo);
        var tramo = await db.Tramos.SingleAsync(t => t.Codigo == valor);
        db.Bacheos.Add(Bacheo.Crear(tramo, progresivaKm, areaM2));
        await db.SaveChangesAsync();
    }

    /// <summary>La fecha y el autor de una fila, leídos con SQL, aparte de la API.</summary>
    protected async Task<(string AutorDelAlta, DateTimeOffset FechaDeAlta, string AutorDeLaModificacion, DateTimeOffset FechaDeModificacion)>
        TrazabilidadEnLaBaseAsync(string tabla, Guid id)
    {
        await using var c = new NpgsqlConnection(_conexion);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            $"""SELECT "AutorDelAlta", "FechaDeAlta", "AutorDeLaModificacion", "FechaDeModificacion" FROM "{tabla}" WHERE "Id" = @id""", c);
        cmd.Parameters.AddWithValue("id", id);
        await using var fila = await cmd.ExecuteReaderAsync();
        Assert.That(await fila.ReadAsync(), Is.True, $"no hay fila {id} en {tabla}");
        return (fila.GetString(0), fila.GetFieldValue<DateTimeOffset>(1), fila.GetString(2), fila.GetFieldValue<DateTimeOffset>(3));
    }

    protected Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
        HttpMethod metodo, string ruta, string? json = null) => PedirAsync(Cliente, metodo, ruta, json);

    /// <summary>Un pedido HTTP: lo imprime, con la respuesta entera (estado, encabezados y cuerpo).</summary>
    protected static async Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
        HttpClient cliente, HttpMethod metodo, string ruta, string? json = null)
    {
        using var pedido = new HttpRequestMessage(metodo, ruta);
        if (json is not null)
            pedido.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await cliente.SendAsync(pedido);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        TestContext.Out.WriteLine($"> {metodo} {ruta}");
        if (json is not null)
            TestContext.Out.WriteLine($"> {json}");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}");
        foreach (var (nombre, valores) in respuesta.Headers.Concat(respuesta.Content.Headers)
                     .Where(h => h.Key is "Location" or "Allow" or "Content-Type"))
            TestContext.Out.WriteLine($"< {nombre}: {string.Join(", ", valores)}");
        if (cuerpo != "")
            TestContext.Out.WriteLine($"< {cuerpo}");
        TestContext.Out.WriteLine("");

        return (respuesta.StatusCode, respuesta, cuerpo);
    }

    private sealed class AutorFijo(string nombreDeCuenta) : IAutorActual
    {
        public string NombreDeCuenta { get; } = nombreDeCuenta;
    }
}
