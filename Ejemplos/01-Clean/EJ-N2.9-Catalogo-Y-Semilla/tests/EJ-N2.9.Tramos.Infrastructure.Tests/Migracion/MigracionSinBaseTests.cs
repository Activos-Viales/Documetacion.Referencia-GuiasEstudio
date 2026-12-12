using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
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
    public void Las_migraciones_son_Inicial_Bacheos_y_CatalogoYSemilla_en_ese_orden()
    {
        using var db = Contexto();
        var migraciones = db.Database.GetMigrations().ToList();

        TestContext.Out.WriteLine($"Migraciones del ensamblado: {string.Join(", ", migraciones)}");
        Assert.That(migraciones.Select(m => m[15..]), Is.EqualTo(new[] { "Inicial", "Bacheos", "CatalogoYSemilla" }));
    }

    [Test]
    public void La_semilla_esta_en_la_migracion_como_operaciones_de_datos()
    {
        // Se lee la migración CatalogoYSemilla como la lee EF al aplicarla: su lista de operaciones. Sin base.
        using var db = Contexto();
        var ensamblado = db.GetService<IMigrationsAssembly>();
        var tipo = ensamblado.Migrations.Single(m => m.Key.EndsWith("_CatalogoYSemilla")).Value;
        var migracion = ensamblado.CreateMigration(tipo, db.Database.ProviderName!);

        foreach (var operacion in migracion.UpOperations)
            TestContext.Out.WriteLine(operacion switch
            {
                InsertDataOperation i => $"InsertData   {i.Table}: {i.Values.GetLength(0)} filas",
                CreateTableOperation c => $"CreateTable  {c.Name}",
                AddForeignKeyOperation f => $"AddForeignKey {f.Name}",
                _ => operacion.GetType().Name,
            });

        var filas = migracion.UpOperations.OfType<InsertDataOperation>()
            .ToDictionary(i => i.Table, i => i.Values.GetLength(0));
        Assert.That(filas, Is.EquivalentTo(new Dictionary<string, int>
        {
            ["Superficies"] = 2, ["EstadosDeBacheo"] = 2, ["TiposDeActivo"] = 6,
            ["Zonas"] = 2, ["Rutas"] = 3, ["Tramos"] = 2,
        }));
        Assert.That(migracion.DownOperations.OfType<DeleteDataOperation>(), Is.Not.Empty);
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
