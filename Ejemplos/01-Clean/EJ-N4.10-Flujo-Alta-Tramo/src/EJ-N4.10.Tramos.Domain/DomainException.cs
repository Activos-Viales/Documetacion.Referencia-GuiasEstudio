namespace Tramos.Domain;

/// <summary>Se lanza cuando una operación violaría una regla del tramo.</summary>
public class DomainException : Exception
{
    public DomainException(string message, string? campo = null) : base(message) => Campo = campo;

    /// <summary>
    /// El dato del tramo que rompió la regla (Codigo, Superficie, ProgresivaOrigenKm o ProgresivaDestinoKm), o null si
    /// la regla no es de un dato. Lo usa quien muestra el rechazo: la API lo publica en «errors», bajo ese nombre, y el
    /// panel pone el mensaje al lado de ese campo. La regla sigue aquí: el campo sólo dice dónde se rompió.
    /// </summary>
    public string? Campo { get; }
}
