namespace Tramos.Application;

/// <summary>
/// Quién está escribiendo: el nombre de cuenta de la persona, que la persistencia guarda como autor del alta y de la
/// última modificación. Es un puerto: lo implementa quien conoce la identidad (en la API, la del usuario
/// autenticado). El autor sale de la identidad, nunca del cuerpo del pedido.
/// </summary>
public interface IAutorActual
{
    /// <summary>El nombre de la cuenta. Si no hay identidad, lanza: sin autor no se escribe.</summary>
    string NombreDeCuenta { get; }
}
