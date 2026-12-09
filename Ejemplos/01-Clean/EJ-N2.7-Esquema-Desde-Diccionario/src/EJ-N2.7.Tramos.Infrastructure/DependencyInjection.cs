using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor de dependencias: el contexto, con su base, y los
/// adaptadores. Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string cadenaDeConexion)
    {
        // El proveedor. Es la única línea que nombra el motor: el laboratorio decía UseSqlite; el motor
        // del organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(cadenaDeConexion));

        // Un contexto por ámbito (por pedido), y los adaptadores con el mismo ciclo de vida.
        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<ConsultaDeRutas>();

        return services;
    }
}
