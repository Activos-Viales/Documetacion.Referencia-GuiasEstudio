using System.Security.Claims;
using Tramos.Application.Abstractions;

namespace Tramos.WebAPI.Identidad;

/// <summary>El usuario actual sale de la identidad de la petición (guía 1, U-N3.6), nunca del cuerpo ni del modelo.</summary>
public sealed class UsuarioDesdeLaIdentidad(IHttpContextAccessor accesor) : IUsuarioActual
{
    private ClaimsPrincipal Principal =>
        accesor.HttpContext?.User ?? throw new InvalidOperationException("No hay una petición en curso.");

    public string Nombre =>
        Principal.Identity?.Name ?? throw new InvalidOperationException("La petición no tiene usuario.");

    public NivelDeAcceso Nivel =>
        int.TryParse(Principal.FindFirstValue(EsquemaDeEjemplo.ClaimDeNivel), out var n) ? (NivelDeAcceso)n : NivelDeAcceso.Consulta;
}
