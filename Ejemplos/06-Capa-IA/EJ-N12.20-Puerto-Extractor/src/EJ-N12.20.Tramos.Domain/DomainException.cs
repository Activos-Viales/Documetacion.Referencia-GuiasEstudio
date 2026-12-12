namespace Tramos.Domain;

/// <summary>Una regla del dominio no se cumple. El mensaje es para la persona que cargó el dato.</summary>
public class DomainException(string mensaje) : Exception(mensaje);
