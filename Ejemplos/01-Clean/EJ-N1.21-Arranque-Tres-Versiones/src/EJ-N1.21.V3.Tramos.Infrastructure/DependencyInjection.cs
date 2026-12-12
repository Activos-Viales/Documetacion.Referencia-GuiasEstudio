using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;

namespace Tramos.Infrastructure;

// Infrastructure registra lo suyo: qué clase entrega el contenedor cuando alguien pide cada interfaz.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IEnumerable<string> rutas)
    {
        services.AddSingleton<ITramoRepository, TramosEnMemoria>();          // por interfaz
        services.AddSingleton<IConsultaDeRutas>(sp => new RutasConocidas(rutas)); // por fábrica
        return services;
    }
}
