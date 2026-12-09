using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistencia;

public sealed class RepositorioDeTramos(TramosDbContext contexto) : IRepositorioDeTramos
{
    private const string IndiceDeCodigo = "ux_tramos_codigo";

    public Task<bool> ExisteCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default) =>
        contexto.Set<Tramo>().AnyAsync(t => t.Codigo == codigo, cancelacion);

    public Task<Tramo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        contexto.Set<Tramo>().AsNoTracking().SingleOrDefaultAsync(t => t.Id == id, cancelacion);

    // El código llega normalizado: la búsqueda usa ux_tramos_codigo.
    public Task<Tramo?> ObtenerPorCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default) =>
        contexto.Set<Tramo>().AsNoTracking().SingleOrDefaultAsync(t => t.Codigo == codigo, cancelacion);

    public async Task<IReadOnlyList<Tramo>> ListarDeRutaAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default) =>
        await contexto.Set<Tramo>().AsNoTracking()
            .Where(t => t.Ruta == ruta)
            .OrderBy(t => t.ProgresivaInicial)
            .ThenBy(t => t.Codigo)
            .ToListAsync(cancelacion);

    public async Task<ResultadoDeGuardado> AgregarAsync(Tramo tramo, CancellationToken cancelacion = default)
    {
        var entrada = contexto.Add(tramo);
        try
        {
            await contexto.SaveChangesAsync(cancelacion);
            return ResultadoDeGuardado.Guardado;
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
                                              {
                                                  SqlState: PostgresErrorCodes.UniqueViolation,
                                                  ConstraintName: IndiceDeCodigo,
                                              })
        {
            // Otra alta guardó el mismo código entre la consulta y el guardado: lo decide la base (R-07). El contexto
            // queda sin la entrada fallida para que un guardado posterior no la reintente.
            entrada.State = EntityState.Detached;
            return ResultadoDeGuardado.CodigoDuplicado;
        }
    }
}
