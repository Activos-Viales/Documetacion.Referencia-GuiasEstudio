using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor de dependencias: el contexto, con su base, y los adaptadores
/// de los puertos. Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadenaDeConexion)
    {
        // El proveedor. Es la única línea que nombra el motor: el laboratorio decía UseSqlite; el motor del
        // organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
        // Las opciones se arman la primera vez que alguien pide el contexto: sin cadena, el error sale ahí.
        services.AddDbContext<TramosDbContext>((proveedor, opciones) => opciones
            .UseNpgsql(cadenaDeConexion ?? throw new InvalidOperationException(
                "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos)."))
            // Toda escritura de la aplicación lleva el autor: lo anota el interceptor, con el autor de este pedido.
            .AddInterceptors(proveedor.GetRequiredService<AutorInterceptor>()));

        // Quién escribe. Sin identidad registrada, SinAutor: la escritura de un tramo falla en vez de inventar un autor.
        // Quien conoce la identidad (la API, con el usuario autenticado) registra su IAutorActual y reemplaza éste.
        services.TryAddScoped<IAutorActual, SinAutor>();
        services.AddScoped<AutorInterceptor>();

        // Un contexto por ámbito (por pedido), y los adaptadores con el mismo ciclo de vida.
        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<IConsultaDeRutas, ConsultaDeRutas>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        return services;
    }
}
