namespace Tramos.Domain;

/// <summary>
/// Lo que el alta de un bacheo necesita para guardarlo, dicho sin nombrar la base: es un puerto, como
/// ITramoRepository. La implementación vive en Infrastructure; en las pruebas, un repositorio falso.
/// </summary>
public interface IBacheoRepository
{
    /// <summary>Prepara el bacheo para guardarlo. No confirma: confirma el caso de uso.</summary>
    Task AddAsync(Bacheo bacheo, CancellationToken ct = default);
}
