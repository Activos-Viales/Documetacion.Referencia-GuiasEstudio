using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// Sólo en desarrollo: una cuenta de cada nivel del compromiso, para recorrer la matriz nivel × operación a mano.
/// «consulta» tiene el nivel 1 y «carga», el 2. La clave de las dos sale de la configuración
/// (CuentasDeEjemplo__Clave, fuera del repositorio); sin clave, no se crea nada. Una cuenta que ya existe no se toca.
/// Program.cs la llama sólo si el entorno es Development: en producción las cuentas las crea quien administra.
/// </summary>
public static class CuentasDeEjemplo
{
    public static readonly (string Usuario, string Nivel)[] Cuentas =
    [
        ("consulta", Niveles.Consulta),
        ("carga", Niveles.Carga),
    ];

    /// <summary>Devuelve cuántas cuentas creó.</summary>
    public static async Task<int> CrearSiFaltanAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        var clave = configuracion["CuentasDeEjemplo:Clave"];
        if (string.IsNullOrEmpty(clave))
            return 0;

        await using var ambito = servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var registro = ambito.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Tramos.Cuentas");
        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);

        var creadas = 0;
        foreach (var (usuario, nivel) in Cuentas)
        {
            if (await cuentas.FindByNameAsync(usuario) is not null)
                continue;
            await RolesDeLosNiveles.CrearCuentaAsync(cuentas, usuario, clave, nivel);
            registro.LogInformation("Cuenta de ejemplo «{Usuario}», con el nivel {Nivel}.", usuario, nivel);
            creadas++;
        }
        return creadas;
    }
}
