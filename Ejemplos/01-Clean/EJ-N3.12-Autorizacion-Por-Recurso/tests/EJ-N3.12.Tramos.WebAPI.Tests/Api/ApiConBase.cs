using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tramos.Contracts.Cuentas;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Cuentas;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La API entera dentro del proceso de la prueba (WebApplicationFactory), contra PostgreSQL. Cada prueba parte de
/// la base del conjunto de ejemplo del caso: borrada, migrada y sembrada (zonas 1 y 2; rutas RN9999, RN9998 y
/// RH0001; tramos RN99990020 y RN99990030).
///
/// La conexión sale de la variable ConnectionStrings__TramosPruebas, propia de las pruebas, con «_api» al final del
/// nombre de la base: así no choca con las pruebas de Infrastructure, que usan la misma variable y pueden correr a
/// la vez. Se le pasa a la API como su cadena «Tramos», y la base de la aplicación no se toca aunque su variable
/// esté puesta. Sin la variable de las pruebas, quedan ignoradas, no fallan. Cada clase que hereda lleva la
/// categoría «Base».
///
/// La API pide sesión y nivel. Cada prueba parte también con dos cuentas, cuya clave se inventa en cada corrida (no
/// está escrita en ningún lado): «operador», de nivel 2 (Carga) en la zona 1, y «consulta», de nivel 1 (Consulta). El cliente de
/// las pruebas ingresa con «operador»: guarda la cookie y la manda sola. ClienteDe(...) ingresa con otra cuenta.
/// </summary>
public abstract class ApiConBase
{
    public const string Variable = "ConnectionStrings__TramosPruebas";
    protected const string Operador = "operador";
    protected static readonly string ClaveDelOperador = $"Prueba-1{Guid.NewGuid():N}";
    protected const string DeConsulta = "consulta";
    protected static readonly string ClaveDeConsulta = $"Prueba-1{Guid.NewGuid():N}";

    private string _conexion = "";
    private WebApplicationFactory<Program> _fabrica = null!;
    protected HttpClient Cliente { get; private set; } = null!;
    protected IServiceProvider Servicios => _fabrica.Services;

    /// <summary>Un cliente sin sesión, que no guarda cookies ni sigue redirecciones: lo que llega es lo que se ve.</summary>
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
        var tramos = ambito.ServiceProvider.GetRequiredService<ITramoRepository>();
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
        await db.SaveChangesAsync();

        // Las cuentas, en su esquema, con su propia migración; los roles de los niveles y las dos cuentas de las pruebas.
        await ambito.ServiceProvider.GetRequiredService<CuentasDbContext>().Database.MigrateAsync();
        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, Operador, ClaveDelOperador, Niveles.Carga, zona: 1);
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, DeConsulta, ClaveDeConsulta, Niveles.Consulta);

        var ingreso = await Cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "el ingreso de la cuenta de las pruebas");
    }

    /// <summary>Un cliente que ya ingresó con esa cuenta: guarda su cookie y no sigue redirecciones.</summary>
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

    /// <summary>Un pedido HTTP: lo imprime, con la respuesta entera (estado, encabezados y cuerpo).</summary>
    protected Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
        HttpMethod metodo, string ruta, string? json = null) => PedirAsync(Cliente, metodo, ruta, json);

    /// <summary>El mismo pedido, con otro cliente (otra cuenta, o ninguna).</summary>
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
}
