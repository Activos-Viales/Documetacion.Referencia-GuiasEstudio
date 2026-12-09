using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Migracion;

/// <summary>
/// Las migraciones y el modelo relacional, sin base: el contexto se arma con el proveedor de PostgreSQL y una
/// cadena de conexión que nadie abre. Leer el modelo y las migraciones no se conecta.
/// </summary>
public class MigracionSinBaseTests
{
    private static TramosDbContext Contexto() =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql("Host=localhost;Database=sin_conexion")
            .Options);

    [Test]
    public void Las_migraciones_son_Inicial_Bacheos_y_Trazabilidad_en_ese_orden()
    {
        // Inicial es la de EJ-N2.7, sin tocar; Bacheos suma la tabla del bacheo (EJ-N2.14) sin cambiar las otras;
        // Trazabilidad suma la fecha y el autor del tramo (las columnas de EJ-N2.11, sin la baja lógica).
        using var db = Contexto();
        var migraciones = db.Database.GetMigrations().ToList();

        TestContext.Out.WriteLine($"Migraciones del ensamblado: {string.Join(", ", migraciones)}");
        Assert.That(migraciones, Has.Count.EqualTo(3));
        Assert.That(migraciones[0], Does.EndWith("_Inicial"));
        Assert.That(migraciones[1], Does.EndWith("_Bacheos"));
        Assert.That(migraciones[2], Does.EndWith("_Trazabilidad"));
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
        var tablas = new[] { typeof(Zona), typeof(Ruta), typeof(Tramo), typeof(Bacheo) }
            .Select(t => modelo.FindEntityType(t)!.GetTableName())
            .ToList();
        var restriccion = tramo.GetCheckConstraints().Single();

        TestContext.Out.WriteLine($"Tablas: {string.Join(", ", tablas)}");
        TestContext.Out.WriteLine($"{restriccion.Name}: {restriccion.Sql}");
        Assert.That(tablas, Is.EqualTo(new[] { "Zonas", "Rutas", "Tramos", "Bacheos" }));
        Assert.That(restriccion.Name, Is.EqualTo("CK_Tramos_Superficie"));
        Assert.That(restriccion.Sql, Is.EqualTo("\"Superficie\" IN (1, 2)"));
    }
}
