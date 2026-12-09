namespace Tramos.Application.Lectura;

/// <summary>El puerto de las consultas del bacheo. Devuelve ya el modelo de lectura, proyectado en la consulta.</summary>
public interface IConsultaDeBacheos
{
    /// <summary>Todos los bacheos, ordenados por el código de su tramo y su progresiva.</summary>
    Task<IReadOnlyList<BacheoDto>> TodosAsync(CancellationToken ct = default);

    /// <summary>Un bacheo, o null si no existe.</summary>
    Task<BacheoDto?> PorIdAsync(Guid id, CancellationToken ct = default);
}
