namespace Tramos.Application;

/// <summary>
/// Caso de uso: corregir el área de un bacheo, detectado o reparado (FR-008, FR-009). Forma (400) → existencia (404)
/// → reglas (422) (R-02).
/// </summary>
public sealed class CorregirAreaDeBacheo(IRepositorioDeBacheos bacheos)
{
    public async Task<ResultadoDeModificacionDeBacheo> EjecutarAsync(
        Guid id, PedidoDeCorreccionDeArea pedido, CancellationToken cancelacion = default)
    {
        var forma = ValidadorDeFormaDeBacheo.ValidarCorreccion(pedido);
        if (forma.Count > 0)
            return new ResultadoDeModificacionDeBacheo.MalFormado(forma);

        var area = pedido.Area!.Value;
        return ResultadoDeModificacionDeBacheo.Desde(
            await bacheos.ModificarAsync(id, bacheo => bacheo.CorregirArea(area), cancelacion));
    }
}
