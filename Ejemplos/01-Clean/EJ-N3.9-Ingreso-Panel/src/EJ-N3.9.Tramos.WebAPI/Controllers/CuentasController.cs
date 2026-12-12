using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El ingreso y la sesión. La API es la única que conoce las cuentas: verifica la clave con Identity y, si es la
/// correcta, emite la cookie de sesión. El panel no ve la base de cuentas: pide el ingreso aquí, por loopback.
/// </summary>
[ApiController]
[Route("api/cuentas")]
public class CuentasController : ControllerBase
{
    private readonly SignInManager<IdentityUser> _ingreso;

    public CuentasController(SignInManager<IdentityUser> ingreso) => _ingreso = ingreso;

    /// <summary>
    /// POST /api/cuentas/ingreso: público a propósito (quien ingresa todavía no tiene sesión). Con la clave correcta,
    /// 204 y la cookie en Set-Cookie. Con cualquier otra cosa, 401 y el mismo mensaje: no se dice si falló el usuario,
    /// la clave o si la cuenta quedó bloqueada por intentos.
    /// </summary>
    [HttpPost("ingreso")]
    [AllowAnonymous]
    public async Task<IActionResult> Ingreso(IngresoRequest pedido)
    {
        var resultado = await _ingreso.PasswordSignInAsync(pedido.Usuario, pedido.Clave,
            isPersistent: false, lockoutOnFailure: true);

        return resultado.Succeeded
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Usuario o clave incorrectos.");
    }

    /// <summary>GET /api/cuentas/sesion: quién es, para la API, el que llama. Sin cookie válida, 401.</summary>
    [HttpGet("sesion")]
    public ActionResult<SesionResponse> Actual() => new SesionResponse(User.Identity!.Name!);

    /// <summary>POST /api/cuentas/salida: la API le pide al navegador que borre la cookie (Set-Cookie vencida).</summary>
    [HttpPost("salida")]
    public async Task<IActionResult> Salida()
    {
        await _ingreso.SignOutAsync();
        return NoContent();
    }
}
