using Microsoft.Extensions.DependencyInjection;
using Tramos.Application.AltaDeTramo;

namespace Tramos.Application;

/// <summary>
/// Lo que Application le aporta al contenedor: sus casos de uso. Application no elige implementaciones de los
/// puertos (eso es de Infrastructure); sólo dice cuánto vive cada caso de uso.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Scoped, uno por pedido. El handler recibe IUnidadDeTrabajo, que es Scoped: un servicio no puede vivir
        // más que lo que recibe. Si fuera Singleton, se quedaría con la primera unidad de trabajo que le dieron
        // y la usaría en todos los pedidos (la dependencia cautiva). Transient también serviría; Scoped alcanza.
        services.AddScoped<AltaDeTramoHandler>();

        return services;
    }
}
