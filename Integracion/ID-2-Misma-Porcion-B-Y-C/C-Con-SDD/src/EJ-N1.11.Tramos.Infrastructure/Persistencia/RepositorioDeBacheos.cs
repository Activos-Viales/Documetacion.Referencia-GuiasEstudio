using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistencia;

public sealed class RepositorioDeBacheos(TramosDbContext contexto) : IRepositorioDeBacheos
{
    public async Task<FichaDeBacheo> AgregarAsync(Bacheo bacheo, CancellationToken cancelacion = default)
    {
        var entrada = contexto.Add(bacheo);
        await contexto.SaveChangesAsync(cancelacion);
        return Ficha(entrada);
    }

    public Task<FichaDeBacheo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        Fichas(contexto.Set<Bacheo>().AsNoTracking().Where(b => b.Id == id)).SingleOrDefaultAsync(cancelacion);

    // Orden de alta por la fecha que puso el servidor; el id (v7) sólo desempata altas del mismo microsegundo (R-12).
    public async Task<IReadOnlyList<FichaDeBacheo>> ListarDeTramoAsync(CodigoDeTramo tramo, CancellationToken cancelacion = default) =>
        await Fichas(contexto.Set<Bacheo>().AsNoTracking()
                .Where(b => b.Tramo == tramo)
                .OrderBy(b => b.Progresiva)
                .ThenBy(b => EF.Property<DateTimeOffset>(b, RegistroDeEscritura.FechaAlta))
                .ThenBy(b => b.Id))
            .ToListAsync(cancelacion);

    public async Task<ResultadoDeModificacion> ModificarAsync(
        Guid id, Func<Bacheo, IReadOnlyList<MotivoDeRechazo>> cambio, CancellationToken cancelacion = default)
    {
        // La fila queda bloqueada hasta el fin de la transacción: una segunda modificación del mismo bacheo espera y,
        // al seguir, lee el bacheo ya modificado (READ COMMITTED), así que el Domain decide sobre lo último (R-09).
        await using var transaccion = await contexto.Database.BeginTransactionAsync(cancelacion);
        var bloqueadas = await contexto.Database
            .SqlQuery<Guid>($"SELECT id AS \"Value\" FROM bacheos WHERE id = {id} FOR UPDATE")
            .ToListAsync(cancelacion);
        if (bloqueadas.Count == 0)
            return new ResultadoDeModificacion.NoEncontrado();

        var bacheo = await contexto.Set<Bacheo>().SingleAsync(b => b.Id == id, cancelacion);
        var motivos = cambio(bacheo);
        if (motivos.Count > 0)
        {
            // Nada llega a SaveChanges: no cambia la fila ni el registro de modificación.
            await transaccion.RollbackAsync(cancelacion);
            return new ResultadoDeModificacion.Rechazado(motivos);
        }

        var entrada = contexto.Entry(bacheo);
        contexto.ChangeTracker.DetectChanges();
        // Una modificación aceptada que deja el mismo valor (corregir 3,75 por 3,75) también se registra.
        if (entrada.State == EntityState.Unchanged)
            entrada.State = EntityState.Modified;

        await contexto.SaveChangesAsync(cancelacion);
        await transaccion.CommitAsync(cancelacion);
        return new ResultadoDeModificacion.Modificado(Ficha(entrada));
    }

    private static IQueryable<FichaDeBacheo> Fichas(IQueryable<Bacheo> bacheos) =>
        bacheos.Select(b => new FichaDeBacheo(
            b,
            EF.Property<DateTimeOffset>(b, RegistroDeEscritura.FechaAlta),
            EF.Property<string>(b, RegistroDeEscritura.AutorAlta),
            EF.Property<DateTimeOffset?>(b, RegistroDeEscritura.FechaModificacion),
            EF.Property<string?>(b, RegistroDeEscritura.AutorModificacion)));

    // Tras guardar, la entrada tiene los valores que puso el interceptor (R-08).
    private static FichaDeBacheo Ficha(EntityEntry<Bacheo> entrada) => new(
        entrada.Entity,
        entrada.Property<DateTimeOffset>(RegistroDeEscritura.FechaAlta).CurrentValue,
        entrada.Property<string>(RegistroDeEscritura.AutorAlta).CurrentValue,
        entrada.Property<DateTimeOffset?>(RegistroDeEscritura.FechaModificacion).CurrentValue,
        entrada.Property<string?>(RegistroDeEscritura.AutorModificacion).CurrentValue);
}
