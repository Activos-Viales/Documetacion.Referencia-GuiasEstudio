using System.Security.Claims;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// El nivel de quien ingresó, para mostrarlo. Sale del rol que trae la cookie que emitió la API. Sirve para la vista,
/// no para decidir: lo que cada nivel puede hacer lo deciden las políticas.
/// </summary>
public static class NivelDeLaSesion
{
    public static string Rotulo(ClaimsPrincipal usuario) =>
        usuario.IsInRole(Niveles.Administrador) ? "nivel 4 · Administrador"
        : usuario.IsInRole(Niveles.Carga) ? "nivel 2 · Carga"
        : usuario.IsInRole(Niveles.Consulta) ? "nivel 1 · Consulta"
        : "sin nivel";
}
