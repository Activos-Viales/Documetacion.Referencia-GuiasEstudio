using AltaDeTramo.Data;
using AltaDeTramo.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AltaDeTramo.Tests;

/// <summary>
/// La base de las pruebas. En el esquema clásico no hay otra forma de comprobar las reglas del alta: el servicio
/// recibe el contexto de EF Core, y el contexto necesita una base.
/// La conexión sale de la variable ConnectionStrings__TramosPruebas, propia de las pruebas; cada clase de pruebas
/// usa su propia base, con un sufijo. Sin la variable, las pruebas quedan ignoradas, no fallan.
/// </summary>
public static class BaseDePrueba
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    public static string Conexion(string sufijo)
    {
        var variable = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");

        var cadena = new NpgsqlConnectionStringBuilder(variable);
        cadena.Database = (cadena.Database ?? cadena.Username) + "_" + sufijo;
        return cadena.ConnectionString;
    }

    public static TramosContext Nuevo(string conexion) =>
        new(new DbContextOptionsBuilder<TramosContext>().UseNpgsql(conexion).Options);

    /// <summary>
    /// Borra la base y la vuelve a crear con el conjunto de ejemplo del caso: las rutas RN9999, RN9998 y RH0001,
    /// y el tramo RN99990020, pavimentado, de 0 a 12,5 km.
    /// </summary>
    public static async Task Preparar(string conexion)
    {
        await using var db = Nuevo(conexion);
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();

        db.Rutas.AddRange(
            new Ruta { Codigo = "RN9999", Nombre = "Ruta de ejemplo", ZonaNumero = 1 },
            new Ruta { Codigo = "RN9998", Nombre = "Ruta del puerto", ZonaNumero = 1 },
            new Ruta { Codigo = "RH0001", Nombre = "Ruta del sur", ZonaNumero = 2 });
        db.Tramos.Add(new Tramo
        {
            Id = Guid.NewGuid(),
            Codigo = "RN99990020",
            RutaCodigo = "RN9999",
            Superficie = "Pavimentada",
            ProgresivaOrigenKm = 0m,
            ProgresivaDestinoKm = 12.5m,
            FechaDeCarga = DateTime.UtcNow,
            CargadoPor = "carga.norte",
        });
        await db.SaveChangesAsync();
    }
}
