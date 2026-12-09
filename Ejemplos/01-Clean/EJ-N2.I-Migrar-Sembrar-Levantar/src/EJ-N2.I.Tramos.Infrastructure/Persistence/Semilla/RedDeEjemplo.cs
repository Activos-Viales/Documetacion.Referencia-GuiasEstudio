using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Semilla;

/// <summary>
/// La red mínima con la que arranca una base nueva: dos zonas, tres rutas y dos tramos, los del conjunto de
/// datos de ejemplo del caso de estudio. Son datos SINTÉTICOS (ILUSTRATIVOS): en el organismo, la primera red
/// sale de su propia exportación, cuyo formato no se conoce todavía.
///
/// Como el catálogo, entra al modelo con HasData y la migración la escribe como InsertData. No son datos de
/// prueba: las pruebas cargan los suyos, y no pueden volver a insertar estas filas.
/// </summary>
public static class RedDeEjemplo
{
    // Los tramos tienen Guid, que en la aplicación genera Tramo.Crear. En la semilla se fija a mano: con un
    // Guid nuevo en cada compilación, cada migración nueva borraría y volvería a insertar los tramos.
    public static readonly Guid TramoRN99990020 = Guid.Parse("00000000-0000-0000-0000-999900200000");
    public static readonly Guid TramoRN99990030 = Guid.Parse("00000000-0000-0000-0000-999900300000");

    public static void Sembrar(ModelBuilder modelBuilder)
    {
        // Zona y ruta se crean con sus métodos Crear: la semilla pasa por las mismas reglas que la aplicación.
        modelBuilder.Entity<Zona>().HasData(
            Zona.Crear(1, "Zona Norte"),
            Zona.Crear(2, "Zona Sur"));

        modelBuilder.Entity<Ruta>().HasData(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));

        // El tramo no: Tramo.Crear genera un Guid nuevo, y la ruta del tramo (RutaCodigo) es una propiedad que la
        // clase no tiene. Va un objeto anónimo con los nombres de las propiedades del modelo.
        modelBuilder.Entity<Tramo>().HasData(
            new
            {
                Id = TramoRN99990020,
                Codigo = CodigoDeTramo.Crear("RN99990020"),
                Superficie = Superficie.Pavimentada,
                ProgresivaOrigenKm = 0m,
                ProgresivaDestinoKm = 12.5m,
                RutaCodigo = "RN9999",
            },
            new
            {
                Id = TramoRN99990030,
                Codigo = CodigoDeTramo.Crear("RN99990030"),
                Superficie = Superficie.NoPavimentada,
                ProgresivaOrigenKm = 12.5m,
                ProgresivaDestinoKm = 20m,
                RutaCodigo = "RN9999",
            });
    }
}
