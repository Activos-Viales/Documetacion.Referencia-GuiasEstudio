using Microsoft.AspNetCore.Identity;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// El primer arranque: si no hay ninguna cuenta y la configuración trae «AdministradorInicial», crea esa cuenta.
/// El usuario y la clave salen de la configuración (en desarrollo, de las variables de entorno
/// AdministradorInicial__Usuario y AdministradorInicial__Clave), nunca del repositorio. Si ya hay cuentas, no hace
/// nada: la clave inicial deja de servir para crear otra. Las demás cuentas las crea quien administra.
/// </summary>
public static class PrimerAdministrador
{
    /// <summary>Devuelve true si creó la cuenta.</summary>
    public static async Task<bool> CrearSiFaltaAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        var usuario = configuracion["AdministradorInicial:Usuario"];
        var clave = configuracion["AdministradorInicial:Clave"];
        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            return false;   // nada que crear: no se pidió

        await using var ambito = servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var registro = ambito.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Tramos.Cuentas");

        if (cuentas.Users.Any())
        {
            registro.LogInformation("Ya hay cuentas: no se crea el administrador inicial.");
            return false;
        }

        // Identity guarda el hash de la clave, no la clave, y rechaza la que no cumple su política (largo, dígito,
        // mayúscula, minúscula y un signo, por omisión).
        var resultado = await cuentas.CreateAsync(new IdentityUser(usuario), clave);
        if (!resultado.Succeeded)
            throw new InvalidOperationException("No se pudo crear el administrador inicial: "
                + string.Join(" ", resultado.Errors.Select(e => e.Description)));

        registro.LogInformation("Se creó la primera cuenta, «{Usuario}».", usuario);
        return true;
    }
}
