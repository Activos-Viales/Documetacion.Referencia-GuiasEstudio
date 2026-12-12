using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Application.Lectura;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Cuentas;
using Tramos.Infrastructure.Persistence.Repositories;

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
        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion)));

        // Las cuentas del panel, en la misma base y en su esquema. Su historial de migraciones va aparte, en
        // identidad.__EFMigrationsHistory: las migraciones del caso y las de las cuentas no se pisan.
        services.AddDbContext<CuentasDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CuentasDbContext.Esquema)));

        // Un contexto por ámbito (por pedido), y los adaptadores con el mismo ciclo de vida.
        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<IConsultaDeRutas, ConsultaDeRutas>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IConsultaDeTramos, ConsultaDeTramos>();

        return services;
    }

    /// <summary>
    /// Dónde guarda Identity las cuentas: en CuentasDbContext, con EF Core. Quien arranca la aplicación registra
    /// Identity (AddIdentityCore) y le dice, con esta línea, dónde están las cuentas, sin nombrar el contexto.
    /// </summary>
    public static IdentityBuilder AddAlmacenDeCuentas(this IdentityBuilder identidad) =>
        identidad.AddEntityFrameworkStores<CuentasDbContext>();

    private static string Cadena(string? cadenaDeConexion) =>
        cadenaDeConexion ?? throw new InvalidOperationException(
            "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).");
}
