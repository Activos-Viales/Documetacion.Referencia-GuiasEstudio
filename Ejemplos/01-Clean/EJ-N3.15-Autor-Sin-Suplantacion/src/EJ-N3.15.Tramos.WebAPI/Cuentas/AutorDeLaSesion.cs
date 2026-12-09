using Tramos.Application;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// El autor de una escritura, en la API: el nombre de cuenta de la persona de la sesión. Es el adaptador del puerto
/// IAutorActual (Application lo declara sin saber nada de HTTP ni de cookies; aquí se responde con el pedido en curso).
///
/// Sale del ClaimsPrincipal que armó la autenticación al leer la cookie, que la API cifró al ingresar: quien llama no
/// lo puede escribir. Nada del cuerpo, de la ruta ni de un encabezado cuenta: el pedido de alta ni siquiera tiene un
/// campo de autor. Si en este pedido no hay una persona autenticada, no hay autor y la escritura falla.
/// </summary>
public class AutorDeLaSesion(IHttpContextAccessor accesor) : IAutorActual
{
    public string NombreDeCuenta =>
        accesor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } nombre }
            ? nombre
            : throw new InvalidOperationException(
                "No hay una persona autenticada en este pedido: sin autor no se escribe.");
}
