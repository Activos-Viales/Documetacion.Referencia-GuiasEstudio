using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La autorización por recurso (ILUSTRATIVA: el caso de estudio no tiene esta regla). «operador» es de nivel 2 en la
/// zona 1: carga en RN9999 (zona 1) y no en RH0001 (zona 2). El nivel le alcanza en las dos; lo que cambia es el
/// recurso, y eso sólo se sabe después de leer la ruta.
/// </summary>
[Category("Base")]
[TestFixture]
public class AutorizacionPorRecursoTests : ApiConBase
{
    private static readonly string ClaveDeOtras = $"Prueba-1{Guid.NewGuid():N}";

    private static string Alta(string codigo) =>
        $$"""{"codigo":"{{codigo}}","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""";

    private async Task CrearCuentaAsync(string usuario, string nivel, int? zona)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, usuario, ClaveDeOtras, nivel, zona);
    }

    [Test]
    public async Task Alta_en_una_ruta_de_su_zona_201()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RN9999 es de la zona 1");
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(201));
    }

    [Test]
    public async Task Alta_en_una_ruta_de_otra_zona_403_sin_escribir()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RH0001 es de la zona 2");
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RH00010010"));

        Assert.That((int)estado, Is.EqualTo(403));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That(await TramosConCodigoAsync("RH00010010"), Is.EqualTo(0));
    }

    [Test]
    public async Task Una_cuenta_de_carga_sin_zona_403()
    {
        await CrearCuentaAsync("sin-zona", Niveles.Carga, zona: null);
        using var cliente = await ClienteDe("sin-zona", ClaveDeOtras);
        TestContext.Out.WriteLine("# sin-zona (nivel 2, sin zona) · RN9999");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(403));
    }

    [Test]
    public async Task El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera()
    {
        await CrearCuentaAsync("admin", Niveles.Administrador, zona: null);
        using var cliente = await ClienteDe("admin", ClaveDeOtras);
        TestContext.Out.WriteLine("# admin (nivel 4) · RH0001, zona 2");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RH00010010"));

        Assert.That((int)estado, Is.EqualTo(201));
    }

    [Test]
    public async Task El_nivel_1_recibe_403_antes_de_mirar_el_recurso()
    {
        using var cliente = await ClienteDe(DeConsulta, ClaveDeConsulta);
        TestContext.Out.WriteLine("# consulta (nivel 1) · RN9999, zona 1");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(403));
    }

    [Test]
    public async Task Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RN1234 no existe");
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RN12340010"));

        Assert.That((int)estado, Is.EqualTo(422));
    }
}
