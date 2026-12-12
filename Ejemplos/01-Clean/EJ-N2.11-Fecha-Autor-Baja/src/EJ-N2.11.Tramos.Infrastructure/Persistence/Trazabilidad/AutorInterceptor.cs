using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>
/// Antes de cada SaveChanges, anota el autor en los tramos que se dan de alta o se modifican. El autor sale del
/// puerto IAutorActual (la identidad), nunca del tramo ni del pedido. Ningún caso de uso tiene que acordarse: pasa
/// en toda escritura de la aplicación.
/// Las fechas no se anotan aquí: las pone la base, con su reloj (el disparador de la migración Trazabilidad).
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

        foreach (var entrada in context.ChangeTracker.Entries<Tramo>())
        {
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
