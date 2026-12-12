using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.EnMemoria;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor: qué implementación recibe cada puerto, y cuánto vive.
/// Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton: uno para toda la aplicación. Es la «base» en memoria: si cada pedido tuviera la suya,
        // lo que se confirma en un pedido no existiría en el siguiente.
        services.AddSingleton<AlmacenDeTramos>();

        // Scoped: una por pedido. Lo que un pedido prepara no lo ve ni lo confirma otro. El repositorio y el
        // caso de uso del mismo pedido reciben la misma (por eso IUnidadDeTrabajo se pide a la clase concreta).
        services.AddScoped<UnidadDeTrabajoEnMemoria>();
        services.AddScoped<IUnidadDeTrabajo>(sp => sp.GetRequiredService<UnidadDeTrabajoEnMemoria>());
        services.AddScoped<ITramoRepository, TramoRepositoryEnMemoria>();

        // Transient: una nueva cada vez que alguien la pide. No guarda nada propio; Scoped también serviría.
        services.AddTransient<IConsultaDeRutas, ConsultaDeRutasEnMemoria>();

        return services;
    }
}
