using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// La primera migración y el modelo relacional, sin base: el contexto se arma con el proveedor de PostgreSQL y una
/// cadena de conexión que nadie abre. Leer el modelo y las migraciones no se conecta.
/// </summary>
public class MigracionSinBaseTests
{
    private static TramosDbContext Contexto() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=localhost;Database=sin_conexion", npgsql => npgsql.UseNetTopologySuite())
            .Options);

    [Test]
    public void Las_migraciones_son_Inicial_y_despues_Geometria()
    {
        // Inicial es la de EJ-N2.7, sin tocar; Geometria es la que suma la columna de la línea del tramo.
        using var db = Contexto();
        var migraciones = db.Database.GetMigrations().ToList();

        TestContext.Out.WriteLine($"Migraciones del ensamblado: {string.Join(", ", migraciones)}");
        Assert.That(migraciones, Has.Count.EqualTo(2));
        Assert.That(migraciones[0], Does.EndWith("_Inicial"));
        Assert.That(migraciones[1], Does.EndWith("_Geometria"));
    }

    [Test]
    public void El_modelo_no_tiene_cambios_sin_migrar()
    {
        // Si alguien cambia una configuración y no genera la migración, esta prueba se pone en rojo.
        using var db = Contexto();
        Assert.That(db.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo()
    {
        // El modelo completo, el que usan las migraciones: el de db.Model, el que usa el contexto al trabajar,
        // no guarda las restricciones de la tabla.
        using var db = Contexto();
        var modelo = db.GetService<IDesignTimeModel>().Model;
        var tramo = modelo.FindEntityType(typeof(Tramo))!;
        var tablas = new[] { typeof(Zona), typeof(Ruta), typeof(Tramo) }
            .Select(t => modelo.FindEntityType(t)!.GetTableName())
            .ToList();
        var restriccion = tramo.GetCheckConstraints().Single();

        TestContext.Out.WriteLine($"Tablas: {string.Join(", ", tablas)}");
        TestContext.Out.WriteLine($"{restriccion.Name}: {restriccion.Sql}");
        Assert.That(tablas, Is.EqualTo(new[] { "Zonas", "Rutas", "Tramos" }));
        Assert.That(restriccion.Name, Is.EqualTo("CK_Tramos_Superficie"));
        Assert.That(restriccion.Sql, Is.EqualTo("\"Superficie\" IN (1, 2)"));
    }
}
