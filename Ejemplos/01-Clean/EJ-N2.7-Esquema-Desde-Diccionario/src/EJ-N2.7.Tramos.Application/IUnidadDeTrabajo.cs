namespace Tramos.Application;

/// <summary>
/// Confirma, todos juntos, los cambios que el caso de uso dejó preparados. El repositorio prepara y no confirma:
/// el caso de uso confirma una vez, al final, cuando todas sus reglas pasaron.
/// Devuelve la cantidad de filas escritas, como DbContext.SaveChangesAsync.
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<int> ConfirmarAsync(CancellationToken ct = default);
}
