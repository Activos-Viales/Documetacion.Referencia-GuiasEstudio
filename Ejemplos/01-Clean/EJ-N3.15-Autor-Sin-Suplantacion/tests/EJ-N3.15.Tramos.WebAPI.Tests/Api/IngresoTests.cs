using System.Net.Http.Json;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Quién llama: sin cookie, 401; con la cookie que emitió el ingreso, la misma consulta da 200. El valor de la cookie
/// es un secreto mientras dura la sesión: la salida de las pruebas lo muestra tapado.
/// </summary>
[Category("Base")]
[TestFixture]
public class IngresoTests : ApiConBase
{
    private const string Consulta = "/api/tramos?ruta=RN9999";

    private static string Tapar(string setCookie)
    {
        var (par, atributos) = (setCookie.Split(';', 2)[0], setCookie.Contains(';') ? setCookie[setCookie.IndexOf(';')..] : "");
        var valor = par[(par.IndexOf('=') + 1)..];
        return $"{par[..par.IndexOf('=')]}=<{valor.Length} caracteres>{atributos}";
    }

    private async Task<string> IngresarAsync(HttpClient cliente)
    {
        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204));
        var setCookie = ingreso.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith(Sesion.Cookie + "="));
        TestContext.Out.WriteLine($"< 204; Set-Cookie: {Tapar(setCookie)}");
        return setCookie;
    }

    [Test]
    public async Task Sin_cookie_la_consulta_responde_401_y_no_redirige()
    {
        using var anonimo = ClienteSinSesion();

        var respuesta = await anonimo.GetAsync(Consulta);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"GET {Consulta}, sin cookie -> {(int)respuesta.StatusCode} {respuesta.Content.Headers.ContentType}");
        TestContext.Out.WriteLine(cuerpo);

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
        Assert.That(respuesta.Headers.Location, Is.Null, "una API no manda a una página de ingreso");
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task Con_la_cookie_del_ingreso_la_misma_consulta_responde_200()
    {
        using var cliente = ClienteSinSesion();
        var setCookie = await IngresarAsync(cliente);

        Assert.That(setCookie.ToLowerInvariant(), Does.Contain("httponly").And.Contain("samesite=lax").And.Contain("path=/"));

        using var pedido = new HttpRequestMessage(HttpMethod.Get, Consulta);
        pedido.Headers.Add("Cookie", setCookie.Split(';')[0]);
        var respuesta = await cliente.SendAsync(pedido);
        TestContext.Out.WriteLine($"GET {Consulta}, con la cookie -> {(int)respuesta.StatusCode}");
        TestContext.Out.WriteLine(await respuesta.Content.ReadAsStringAsync());

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
    }

    [TestCase(Operador, "Clave-equivocada-1")]
    [TestCase("nadie", "Clave-equivocada-1")]
    public async Task Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo(string usuario, string clave)
    {
        using var cliente = ClienteSinSesion();

        var respuesta = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(usuario, clave));
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"POST ingreso ({usuario}) -> {(int)respuesta.StatusCode} {cuerpo}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
        Assert.That(respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith(Sesion.Cookie + "=")), Is.False, "sin cookie de sesión");
        Assert.That(cuerpo, Does.Contain("Usuario o clave incorrectos."));
    }

    [Test]
    public async Task La_sesion_dice_a_quien_reconoce_la_API()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Get, "/api/cuentas/sesion");

        Assert.That((int)estado, Is.EqualTo(200));
        Assert.That(cuerpo, Is.EqualTo("""{"usuario":"operador"}"""));
    }

    [Test]
    public async Task Una_cookie_alterada_da_401()
    {
        using var cliente = ClienteSinSesion();
        var par = (await IngresarAsync(cliente)).Split(';')[0];
        var medio = par.Length / 2;
        var alterada = par[..medio] + (par[medio] == 'A' ? 'B' : 'A') + par[(medio + 1)..];

        using var pedido = new HttpRequestMessage(HttpMethod.Get, Consulta);
        pedido.Headers.Add("Cookie", alterada);
        var respuesta = await cliente.SendAsync(pedido);
        TestContext.Out.WriteLine($"GET {Consulta}, con un carácter cambiado en la cookie -> {(int)respuesta.StatusCode}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task La_salida_le_pide_al_navegador_que_borre_la_cookie()
    {
        var respuesta = await Cliente.PostAsync("/api/cuentas/salida", null);
        var setCookie = respuesta.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith(Sesion.Cookie + "="));
        TestContext.Out.WriteLine($"POST salida -> {(int)respuesta.StatusCode}; Set-Cookie: {setCookie}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(204));
        Assert.That(setCookie, Does.StartWith($"{Sesion.Cookie}=;").And.Contain("expires=Thu, 01 Jan 1970"));
    }
}
