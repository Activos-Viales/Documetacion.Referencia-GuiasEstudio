using Microsoft.EntityFrameworkCore;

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
            new Fila13.Fila13Context(),
        ];
        return filas.Select((db, i) => new TestCaseData(db).SetArgDisplayNames($"Fila {i + 1:00} · {db.Caso}"));
    }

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
}
