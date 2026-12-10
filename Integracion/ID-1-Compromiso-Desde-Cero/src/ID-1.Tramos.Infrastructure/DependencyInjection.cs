using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tramos.Application;
using Tramos.Application.Lectura;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Cuentas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure;

/// <summary>
/// Propio de ID-1 desde I4: junta dos registros que ya existen. Del de EJ-N4.11, los repositorios y las consultas
/// del tramo y del bacheo; del de EJ-N3.15, el interceptor del autor, SinAutor y las cuentas. Suma una sola línea
/// propia: la consulta de la trazabilidad.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadenaDeConexion)
    {
        services.AddDbContext<TramosDbContext>((proveedor, opciones) => opciones
            .UseNpgsql(Cadena(cadenaDeConexion))
            // Toda escritura de la aplicación lleva el autor: lo anota el interceptor, con el autor de este pedido.
            .AddInterceptors(proveedor.GetRequiredService<AutorInterceptor>()));

        // Quién escribe. Sin identidad registrada, SinAutor: la escritura falla en vez de inventar un autor. La API,
        // que conoce a la persona de la sesión, registra su IAutorActual antes, y éste no entra.
        services.TryAddScoped<IAutorActual, SinAutor>();
        services.AddScoped<AutorInterceptor>();

        // Las cuentas, en la misma base y en su esquema, con su propio historial de migraciones (EJ-N3.15).
        services.AddDbContext<CuentasDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CuentasDbContext.Esquema)));

        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<IConsultaDeRutas, ConsultaDeRutas>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IConsultaDeTramos, ConsultaDeTramos>();
        services.AddScoped<IBacheoRepository, BacheoRepository>();
        services.AddScoped<IConsultaDeBacheos, ConsultaDeBacheos>();
        services.AddScoped<IConsultaDeTrazabilidad, ConsultaDeTrazabilidad>();   // propio de ID-1 (HC-8)
        services.AddScoped<IConsultaDeZonas, ConsultaDeZonas>();                 // propio de ID-1 (I5, HC-1)
        return services;
    }

    /// <summary>Dónde guarda Identity las cuentas: en CuentasDbContext (EJ-N3.15).</summary>
    public static IdentityBuilder AddAlmacenDeCuentas(this IdentityBuilder identidad) =>
        identidad.AddEntityFrameworkStores<CuentasDbContext>();

    private static string Cadena(string? cadenaDeConexion) =>
        cadenaDeConexion ?? throw new InvalidOperationException(
            "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).");
}
