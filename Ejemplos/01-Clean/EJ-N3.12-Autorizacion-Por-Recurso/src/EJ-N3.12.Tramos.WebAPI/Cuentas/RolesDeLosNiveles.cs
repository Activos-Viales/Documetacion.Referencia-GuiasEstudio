using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// Los niveles viven en la base de cuentas como roles de Identity (la tabla AspNetRoles, que la migración «Cuentas»
/// ya trae), y cada cuenta queda unida a uno (AspNetUserRoles). Estos dos pasos los usan el primer arranque, las
/// cuentas de ejemplo y las pruebas.
/// </summary>
public static class RolesDeLosNiveles
{
    /// <summary>Crea los roles de <see cref="Niveles.Todos"/> que falten. Pide un proveedor con ámbito.</summary>
    public static async Task CrearSiFaltanAsync(IServiceProvider servicios)
    {
        var roles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in Niveles.Todos)
            if (!await roles.RoleExistsAsync(rol))
                Comprobar(await roles.CreateAsync(new IdentityRole(rol)), $"el rol {rol}");
    }

    /// <summary>Crea una cuenta con su clave y la une a un rol. Si Identity rechaza algo, lanza con sus mensajes.</summary>
    public static async Task CrearCuentaAsync(UserManager<IdentityUser> cuentas, string usuario, string clave, string nivel,
        int? zona = null)
    {
        var cuenta = new IdentityUser(usuario);
        Comprobar(await cuentas.CreateAsync(cuenta, clave), $"la cuenta «{usuario}»");
        Comprobar(await cuentas.AddToRoleAsync(cuenta, nivel), $"el nivel de «{usuario}»");
        // La zona, como reclamo de la cuenta (la tabla AspNetUserClaims): al ingresar, viaja en la cookie.
        if (zona is not null)
            Comprobar(await cuentas.AddClaimAsync(cuenta, new Claim(Reclamos.Zona, zona.Value.ToString())), $"la zona de «{usuario}»");
    }

    private static void Comprobar(IdentityResult resultado, string que)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException($"No se pudo crear {que}: "
                + string.Join(" ", resultado.Errors.Select(e => e.Description)));
    }
}
