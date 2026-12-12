using Microsoft.AspNetCore.Authorization;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Autorizacion;

/// <summary>
/// El recurso que se autoriza: la zona de la ruta a la que va el tramo. La acción la lee de la base y se la pasa a
/// IAuthorizationService.AuthorizeAsync junto con la política «MismaZona».
/// </summary>
public sealed record ZonaDelRecurso(int ZonaId);

/// <summary>El requisito de la política «MismaZona»: no tiene datos; la regla está en su manejador.</summary>
public sealed class MismaZonaRequirement : IAuthorizationRequirement;

/// <summary>
/// La regla, ILUSTRATIVA (el caso de estudio no la tiene): una cuenta da de alta tramos sólo en las rutas de su zona,
/// la que dice su reclamo «zona». El administrador (nivel 4) no tiene zona: puede en todas. Si el manejador no llama
/// a Succeed, la política falla y la acción responde 403.
/// </summary>
public sealed class MismaZonaHandler : AuthorizationHandler<MismaZonaRequirement, ZonaDelRecurso>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, MismaZonaRequirement requirement, ZonaDelRecurso recurso)
    {
        if (context.User.IsInRole(Niveles.Administrador)
            || context.User.FindFirst(Reclamos.Zona)?.Value == recurso.ZonaId.ToString())
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
