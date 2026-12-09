namespace Tramos.Domain;

/// <summary>
/// Se lanza cuando una operación violaría una regla del dominio o del caso de uso.
/// Dato nombra el dato que rompió la regla (por ejemplo, «ProgresivaKm»), cuando la regla es de un solo dato:
/// así quien muestra el rechazo puede ponerlo al lado de ese dato. Si la regla no es de un dato, queda en null.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message, string? dato = null) : base(message) => Dato = dato;

    /// <summary>El nombre del dato que rompió la regla, como se llama en la entidad; null si la regla no es de un dato.</summary>
    public string? Dato { get; }
}
