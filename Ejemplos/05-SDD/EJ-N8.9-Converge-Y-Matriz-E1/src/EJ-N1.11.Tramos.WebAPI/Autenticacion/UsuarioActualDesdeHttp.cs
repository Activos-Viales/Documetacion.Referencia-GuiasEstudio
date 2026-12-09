using Tramos.Application;

namespace Tramos.WebAPI.Autenticacion;

/// <summary>La persona autenticada del pedido HTTP: el claim <c>sub</c> de su token.</summary>
public sealed class UsuarioActualDesdeHttp(IHttpContextAccessor accesor) : IUsuarioActual
{
    public string Identificador =>
        accesor.HttpContext?.User.FindFirst(AutenticacionDeTramos.ClaimUsuario)?.Value ?? string.Empty;
}
