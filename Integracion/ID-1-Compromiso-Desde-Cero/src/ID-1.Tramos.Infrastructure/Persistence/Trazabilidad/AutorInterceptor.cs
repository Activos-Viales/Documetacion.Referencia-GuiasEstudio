using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Tramos.Application;

namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>
/// Propio de ID-1 (I4): el interceptor de EJ-N3.15 extendido al bacheo. Antes de cada SaveChanges anota el autor en
/// toda entidad que tiene las columnas de la trazabilidad (en ID-1, el tramo y el bacheo) y se da de alta o se
/// modifica. El autor sale del puerto IAutorActual (la identidad), nunca de la entidad ni del pedido.
/// La única diferencia con el de EJ-N3.15 es cómo elige las filas: aquel recorre los Tramo; éste, las entidades cuyo
/// modelo tiene la columna AutorDelAlta. Las fechas no se anotan aquí: las pone la base (el disparador).
/// </summary>
public class AutorInterceptor : SaveChangesInterceptor
{
    private readonly IAutorActual _autor;

    public AutorInterceptor(IAutorActual autor) => _autor = autor;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AnotarAutor(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        AnotarAutor(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void AnotarAutor(DbContext? context)
    {
        if (context is null)
            return;

        foreach (var entrada in context.ChangeTracker.Entries())
        {
            if (entrada.Metadata.FindProperty(ColumnasDeTrazabilidad.AutorDelAlta) is null)
                continue;   // no tiene trazabilidad (zonas, rutas)

            if (entrada.State == EntityState.Added)
            {
                entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
                entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
            }
            else if (entrada.State == EntityState.Modified)
            {
                entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
            }
        }
    }
}
