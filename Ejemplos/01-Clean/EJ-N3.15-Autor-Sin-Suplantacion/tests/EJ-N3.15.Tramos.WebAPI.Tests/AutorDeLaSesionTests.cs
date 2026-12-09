using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Tramos.Application.AltaDeTramo;
using Tramos.Contracts;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// De dónde sale el autor, sin base y sin servidor: el adaptador AutorDeLaSesion con un pedido armado a mano, y el
/// contrato y el Command del alta, que no tienen dónde llevar un autor.
/// </summary>
public class AutorDeLaSesionTests
{
    private static AutorDeLaSesion ConUsuario(ClaimsPrincipal? usuario)
    {
        var accesor = new HttpContextAccessor();
        if (usuario is not null)
            accesor.HttpContext = new DefaultHttpContext { User = usuario };
        return new AutorDeLaSesion(accesor);
    }

    [Test]
    public void El_autor_es_el_nombre_de_la_persona_autenticada()
    {
        // Como lo arma la autenticación al leer la cookie: una identidad con su esquema y el nombre de cuenta.
        var identidad = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "ana.carga") }, IdentityConstants.ApplicationScheme);
        var autor = ConUsuario(new ClaimsPrincipal(identidad));

        TestContext.Out.WriteLine($"IsAuthenticated = {identidad.IsAuthenticated}, Name = {identidad.Name}");
        Assert.That(autor.NombreDeCuenta, Is.EqualTo("ana.carga"));
    }

    [Test]
    public void Un_nombre_sin_autenticacion_no_es_autor()
    {
        // Un nombre suelto, sin esquema de autenticación: nadie lo verificó. No alcanza con que diga «admin».
        var identidad = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "admin") });
        var autor = ConUsuario(new ClaimsPrincipal(identidad));

        TestContext.Out.WriteLine($"IsAuthenticated = {identidad.IsAuthenticated}, Name = {identidad.Name}");
        var error = Assert.Throws<InvalidOperationException>(() => _ = autor.NombreDeCuenta);
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void Sin_pedido_no_hay_autor()
    {
        var error = Assert.Throws<InvalidOperationException>(() => _ = ConUsuario(null).NombreDeCuenta);
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor()
    {
        foreach (var tipo in new[] { typeof(AltaDeTramoRequest), typeof(AltaDeTramoCommand) })
        {
            var campos = tipo.GetProperties().Select(p => p.Name).ToList();
            TestContext.Out.WriteLine($"{tipo.Name}: {string.Join(", ", campos)}");
            Assert.That(campos, Has.None.Contains("Autor"));
        }
    }
}
