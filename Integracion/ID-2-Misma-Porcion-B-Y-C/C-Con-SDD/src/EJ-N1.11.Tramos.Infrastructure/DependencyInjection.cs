using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registra la persistencia. No abre ninguna conexión al registrar: la API arranca aunque no haya cadena.
    /// Quien compone debe registrar <see cref="TimeProvider"/> y <see cref="Application.IUsuarioActual"/>.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadena)
    {
        services.AddScoped<RegistroDeEscrituraInterceptor>();
        services.AddDbContext<TramosDbContext>((proveedor, opciones) =>
        {
            if (string.IsNullOrWhiteSpace(cadena))
                opciones.UseNpgsql();
            else
                opciones.UseNpgsql(cadena);
            opciones.AddInterceptors(proveedor.GetRequiredService<RegistroDeEscrituraInterceptor>());
        });
        services.AddScoped<IRepositorioDeTramos, RepositorioDeTramos>();
        services.AddScoped<IRepositorioDeRutas, RepositorioDeRutas>();
        services.AddScoped<IRepositorioDeBacheos, RepositorioDeBacheos>();
        return services;
    }

    /// <summary>Aplica las migraciones pendientes (sólo si la composición lo pide, R-17).</summary>
    public static async Task AplicarMigracionesAsync(IServiceProvider servicios, CancellationToken cancelacion = default)
    {
        await using var alcance = servicios.CreateAsyncScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<TramosDbContext>();
        await contexto.Database.MigrateAsync(cancelacion);
    }
}
