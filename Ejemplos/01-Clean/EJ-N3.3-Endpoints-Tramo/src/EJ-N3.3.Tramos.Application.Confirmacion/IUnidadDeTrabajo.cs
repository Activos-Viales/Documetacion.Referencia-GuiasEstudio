namespace Tramos.Application;

/// <summary>
/// Confirma, todos juntos, los cambios que el caso de uso dejó preparados. El repositorio de EJ-N2.7 prepara y
/// no confirma, y el AltaDeTramoHandler de EJ-N1.13 tampoco: alguien tiene que hacerlo una vez por pedido.
/// Devuelve la cantidad de filas escritas, como DbContext.SaveChangesAsync.
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<int> ConfirmarAsync(CancellationToken ct = default);
}
