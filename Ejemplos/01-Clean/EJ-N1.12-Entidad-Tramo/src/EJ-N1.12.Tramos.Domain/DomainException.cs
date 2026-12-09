namespace Tramos.Domain;

/// <summary>Se lanza cuando una operación violaría una regla del tramo.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
