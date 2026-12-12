namespace Tramos.Domain;

/// <summary>
/// Lo que los casos de uso del bacheo necesitan para guardarlo y encontrarlo, dicho sin nombrar la base: es un puerto,
/// como ITramoRepository. El alta (AddAsync) es la de EJ-N4.11. ID-1 suma GetByIdAsync, que pide la modificación del
/// bacheo (HC-6): para corregir el área o marcarlo reparado, primero hay que traerlo.
/// </summary>
public interface IBacheoRepository
{
    /// <summary>Prepara el bacheo para guardarlo. No confirma: confirma el caso de uso.</summary>
    Task AddAsync(Bacheo bacheo, CancellationToken ct = default);

    /// <summary>El bacheo con ese Id, seguido por el contexto para que el cambio se guarde al confirmar; o null.</summary>
    Task<Bacheo?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
