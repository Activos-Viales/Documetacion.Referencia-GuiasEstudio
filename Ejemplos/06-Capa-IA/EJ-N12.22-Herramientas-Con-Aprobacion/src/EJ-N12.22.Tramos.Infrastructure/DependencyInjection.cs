using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using OllamaSharp;
using Tramos.Application.Abstractions;
using Tramos.Application.Bacheos;
using Tramos.Infrastructure.AI;
using Tramos.Infrastructure.Datos;

namespace Tramos.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// El único lugar que nombra un proveedor, como en EJ-N12.20. Registra además los casos de uso,
    /// las herramientas y el asistente.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ITramoRepository, TramosEnMemoria>();
        services.AddSingleton<IBacheoRepository, BacheosEnMemoria>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<ListarBacheosAbiertos>();
        services.AddScoped<RegistrarBacheo>();

        services.AddOptions<OpcionesDeIA>()
            .Bind(configuration.GetSection(OpcionesDeIA.Seccion))
            .Validate(o => o.Proveedor is "guion" or "ollama",
                "IA__Proveedor tiene que ser «guion» u «ollama».")
            .Validate(o => o.Proveedor != "ollama" || Uri.TryCreate(o.Endpoint, UriKind.Absolute, out _),
                "Con el proveedor «ollama», IA__Endpoint es obligatorio y tiene que ser una dirección completa (http://…).")
            .Validate(o => o.Proveedor != "ollama" || !string.IsNullOrWhiteSpace(o.Modelo),
                "Con el proveedor «ollama», IA__Modelo es obligatorio.")
            .ValidateOnStart();

        services.AddSingleton<IChatClient>(sp =>
        {
            var ia = sp.GetRequiredService<IOptions<OpcionesDeIA>>().Value;
            return ia.Proveedor switch
            {
                "ollama" => new OllamaApiClient(new Uri(ia.Endpoint!), ia.Modelo!),
                _ => new ClienteGuionado(),
            };
        });
        services.AddSingleton<Conversaciones>();
        services.AddScoped<HerramientasDelInspector>();
        services.AddScoped<IAsistente, AsistenteDeInspeccion>();
        return services;
    }
}
