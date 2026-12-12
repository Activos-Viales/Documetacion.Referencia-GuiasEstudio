using System.Security.Claims;

namespace Hallazgos.Receptor.Identidad;

/// <summary>
/// El autor de un envío: el «sub» del token que validó la autenticación. Quien llama no lo puede escribir: nada del
/// cuerpo, de la ruta ni de otro encabezado cuenta. Es la misma regla que el autor de la sesión de la guía 1
/// (EJ-N3.15, Cuentas/AutorDeLaSesion.cs), con el token del teléfono en lugar de la cookie del panel.
/// Sin «sub» no hay autor, y sin autor no se escribe.
/// </summary>
public static class AutorDelToken
{
    public static string De(ClaimsPrincipal usuario) =>
        usuario.Identity?.IsAuthenticated == true && usuario.FindFirst("sub")?.Value is { Length: > 0 } sub
            ? sub
            : throw new InvalidOperationException("El token no trae «sub»: sin autor no se escribe.");
}
