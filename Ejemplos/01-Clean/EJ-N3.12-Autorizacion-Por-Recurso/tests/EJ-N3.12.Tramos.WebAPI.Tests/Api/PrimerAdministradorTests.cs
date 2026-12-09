using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El primer arranque crea la primera cuenta, sólo si no hay ninguna. La clave sale de la configuración; aquí se
/// inventa en cada corrida.
/// </summary>
[Category("Base")]
[TestFixture]
public class PrimerAdministradorTests : ApiConBase
{
    private static readonly string ClaveInicial = $"Inicial-1{Guid.NewGuid():N}";

    private static IConfiguration Configuracion(string? usuario, string? clave) =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AdministradorInicial:Usuario"] = usuario,
            ["AdministradorInicial:Clave"] = clave,
        }).Build();

    private async Task<string[]> CuentasAsync()
    {
        await using var ambito = Servicios.CreateAsyncScope();
        return ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>().Users
            .Select(u => u.UserName!).OrderBy(n => n).ToArray();
    }

    private async Task BorrarLasCuentasAsync()
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var cuenta in cuentas.Users.ToList())
            await cuentas.DeleteAsync(cuenta);
    }

    [Test]
    public async Task Sin_cuentas_crea_la_primera_y_despues_ya_no()
    {
        await BorrarLasCuentasAsync();
        var configuracion = Configuracion("admin", ClaveInicial);

        var primera = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, configuracion);
        var segunda = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, configuracion);

        Assert.That(primera, Is.True);
        Assert.That(segunda, Is.False);
        Assert.That(await CuentasAsync(), Is.EqualTo(new[] { "admin" }));

        using var cliente = ClienteSinSesion();
        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest("admin", ClaveInicial));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "la cuenta creada ingresa");
    }

    [Test]
    public async Task La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta()
    {
        await BorrarLasCuentasAsync();
        await PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion("admin", ClaveInicial));

        await using (var ambito = Servicios.CreateAsyncScope())
        {
            var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roles = await cuentas.GetRolesAsync((await cuentas.FindByNameAsync("admin"))!);
            TestContext.Out.WriteLine($"roles de «admin»: {string.Join(", ", roles)}");
            Assert.That(roles, Is.EqualTo(new[] { Niveles.Administrador }));
        }

        using var admin = await ClienteDe("admin", ClaveInicial);
        var (estado, _, _) = await PedirAsync(admin, HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
        Assert.That((int)estado, Is.EqualTo(201));
    }

    [Test]
    public async Task Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez()
    {
        await BorrarLasCuentasAsync();
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CuentasDeEjemplo:Clave"] = ClaveInicial,
        }).Build();

        var primera = await CuentasDeEjemplo.CrearSiFaltanAsync(Servicios, configuracion);
        var segunda = await CuentasDeEjemplo.CrearSiFaltanAsync(Servicios, configuracion);

        Assert.That(primera, Is.EqualTo(3));
        Assert.That(segunda, Is.EqualTo(0));
        await using var ambito = Servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var (usuario, nivel, _) in CuentasDeEjemplo.Cuentas)
        {
            var roles = await cuentas.GetRolesAsync((await cuentas.FindByNameAsync(usuario))!);
            TestContext.Out.WriteLine($"«{usuario}»: {string.Join(", ", roles)}");
            Assert.That(roles, Is.EqualTo(new[] { nivel }));
        }
    }

    [Test]
    public async Task Con_cuentas_no_crea_otra()
    {
        var creada = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion("admin", ClaveInicial));

        Assert.That(creada, Is.False);
        Assert.That(await CuentasAsync(), Is.EqualTo(new[] { DeConsulta, Operador }));
    }

    [Test]
    public async Task Sin_configuracion_no_hace_nada()
    {
        await BorrarLasCuentasAsync();

        var creada = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion(null, null));

        Assert.That(creada, Is.False);
        Assert.That(await CuentasAsync(), Is.Empty);
    }

    [Test]
    public async Task Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta()
    {
        await BorrarLasCuentasAsync();

        var error = Assert.ThrowsAsync<InvalidOperationException>(() =>
            PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion("admin", "admin")));
        TestContext.Out.WriteLine(error!.Message);

        Assert.That(await CuentasAsync(), Is.Empty);
    }
}
