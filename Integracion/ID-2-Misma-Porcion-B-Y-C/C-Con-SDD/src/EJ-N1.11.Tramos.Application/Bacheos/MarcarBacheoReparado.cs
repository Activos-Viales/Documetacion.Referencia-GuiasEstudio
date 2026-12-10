namespace Tramos.Application;

/// <summary>
/// Caso de uso: marcar reparado un bacheo detectado (FR-010). No tiene datos, así que no tiene paso de forma:
/// existencia (404) → regla (422) (R-02). Ante pedidos simultáneos, exactamente uno se acepta (FR-011).
/// </summary>
public sealed class MarcarBacheoReparado(IRepositorioDeBacheos bacheos)
{
    public async Task<ResultadoDeModificacionDeBacheo> EjecutarAsync(Guid id, CancellationToken cancelacion = default) =>
        ResultadoDeModificacionDeBacheo.Desde(
            await bacheos.ModificarAsync(id, bacheo => bacheo.MarcarReparado(), cancelacion));
}
