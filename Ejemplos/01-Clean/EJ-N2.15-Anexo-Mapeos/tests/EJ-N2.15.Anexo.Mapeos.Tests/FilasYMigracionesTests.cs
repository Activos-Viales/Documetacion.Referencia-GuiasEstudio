using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Anexo.Mapeos.Tests;

/// <summary>
/// Que cada fila del anexo compila no alcanza: su migración tiene que seguir diciendo lo mismo que su modelo.
/// Si alguien cambia la configuración de una fila y no genera la migración, esta prueba lo frena.
/// No piden base: el modelo y la migración se comparan sin abrir ninguna conexión.
/// </summary>
public class FilasYMigracionesTests
{
    private static IEnumerable<TestCaseData> Filas()
    {
        FilaContext[] filas =
        [
            new Fila01.Fila01Context(), new Fila02.Fila02Context(), new Fila03.Fila03Context(),
            new Fila04.Fila04Context(), new Fila05.Fila05Context(), new Fila06.Fila06Context(),
            new Fila07.Fila07Context(), new Fila08.Fila08Context(), new Fila09.Fila09Context(),
            new Fila10.Fila10Context(), new Fila11.Fila11Context(), new Fila12.Fila12Context(),
            new Fila13.Fila13Context(), new Fila14.Fila14Context(), new Fila15.Fila15Context(),
        ];
        return filas.Select((db, i) => new TestCaseData(db).SetArgDisplayNames($"Fila {i + 1:00} · {db.Caso}"));
    }

    /// <summary>Falla si la fila no tiene su migración o si su modelo cambió y nadie generó otra.</summary>
    [TestCaseSource(nameof(Filas))]
    public void La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(FilaContext db)
    {
        using (db)
        {
            var migraciones = db.Database.GetMigrations().ToList();
            TestContext.Out.WriteLine($"{db.Caso}: {string.Join(", ", migraciones)}");

            Assert.That(migraciones, Has.Count.EqualTo(1));
            Assert.That(migraciones[0], Does.EndWith("_Inicial"));
            Assert.That(db.Database.HasPendingModelChanges(), Is.False);
        }
    }

    private static IEnumerable<TestCaseData> FilasConFuncion()
    {
        yield return new TestCaseData(new Fila14.Fila14Context(), "bacheos_de_tramo", false).SetArgDisplayNames("Fila 14 · Entidad sin clave");
        yield return new TestCaseData(new Fila15.Fila15Context(), "area_bacheada_m2", true).SetArgDisplayNames("Fila 15 · Función mapeada");
    }

    /// <summary>
    /// Falla si la migración no crea la función que la fila usa, si crea una tabla para una entidad
    /// sin clave, si el modelo deja una entidad sin clave dentro de las migraciones (sin ExcludeFromMigrations,
    /// la próxima migración le crearía su tabla), o si la función que el modelo mapea (HasDbFunction)
    /// no es la que crea la migración.
    /// </summary>
    [TestCaseSource(nameof(FilasConFuncion))]
    public void La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(FilaContext db, string funcion, bool mapeada)
    {
        using (db)
        {
            var ensamblado = db.GetService<IMigrationsAssembly>();
            var inicial = ensamblado.CreateMigration(ensamblado.Migrations.Values.Single(), db.Database.ProviderName!);
            var sql = inicial.UpOperations.OfType<SqlOperation>().Select(o => o.Sql).ToList();
            var tablas = inicial.UpOperations.OfType<CreateTableOperation>().Select(o => o.Name).ToList();
            var sinClave = db.Model.GetEntityTypes().Where(e => e.FindPrimaryKey() is null).Select(e => e.GetTableName() ?? "").ToList();
            TestContext.Out.WriteLine($"tablas: {string.Join(", ", tablas)} · sin clave: {string.Join(", ", sinClave)}");

            Assert.That(sql, Has.Some.Contains($"CREATE FUNCTION {funcion}("));
            Assert.That(tablas.Intersect(sinClave), Is.Empty);

            // ExcludeFromMigrations se lee en el modelo de diseño (IDesignTimeModel), el que usa «migrations add»:
            // leída en db.Model, el modelo de ejecución, esta comprobación da rojo también con la fila correcta.
            var diseno = db.GetService<IDesignTimeModel>().Model;
            var sinClaveEnMigraciones = diseno.GetEntityTypes()
                .Where(e => e.FindPrimaryKey() is null && e.GetTableName() is not null && !e.IsTableExcludedFromMigrations())
                .Select(e => e.GetTableName()).ToList();
            Assert.That(sinClaveEnMigraciones, Is.Empty);

            if (mapeada)
                Assert.That(db.Model.GetDbFunctions().Select(f => f.Name), Has.Member(funcion));
        }
    }
}
