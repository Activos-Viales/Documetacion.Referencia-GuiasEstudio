using Microsoft.Extensions.DependencyInjection;

namespace Tramos.Application;

// Application registra lo suyo: los casos de uso. Program.cs llama a AddApplication y no sabe cuáles son.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AltaDeTramo>();
        services.AddScoped<ConsultaDeTramos>();
        return services;
    }
}
