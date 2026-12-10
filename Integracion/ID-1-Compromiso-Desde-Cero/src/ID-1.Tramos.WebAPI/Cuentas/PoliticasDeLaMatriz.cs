using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Routing;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// Propio de ID-1 (I4): la matriz nivel × operación del caso (CDE §6), en un solo lugar. En EJ-N3.11 y EJ-N3.15 cada
/// acción lleva su [Authorize(Policy = …)]; aquí el controlador del tramo es el de EJ-N4.20, que se compila por su
/// ruta y no tiene esos atributos, y no se copia para ponérselos. Esta convención le pone a cada acción de los
/// controladores del caso la misma marca que el atributo: leer (GET) pide «Lectura» (niveles 1, 2 y 4); dar de alta,
/// modificar, marcar reparado o dar de baja (POST, PUT, DELETE) pide «AltaYModificacion» (niveles 2 y 4).
/// La baja del tramo (DELETE, de EJ-N4.20) va con la carga: la matriz no la fija en esta versión (I6) y se elige lo
/// más estrecho. El ingreso (CuentasController) decide lo suyo con sus propios atributos y no entra.
/// </summary>
public sealed class PoliticasDeLaMatriz : IActionModelConvention
{
    // Desde I5, también «Zonas» (HC-1): zonas y rutas sólo se leen, así que todas sus acciones piden «Lectura».
    private static readonly string[] Controladores = ["Tramos", "Bacheos", "Trazabilidad", "Zonas"];

    public void Apply(ActionModel accion)
    {
        if (!Controladores.Contains(accion.Controller.ControllerName))
            return;

        var metodos = accion.Attributes.OfType<IActionHttpMethodProvider>().SelectMany(m => m.HttpMethods).ToList();
        var soloLee = metodos.Count > 0 && metodos.All(m => m is "GET" or "HEAD");
        var politica = soloLee ? Politicas.Lectura : Politicas.AltaYModificacion;

        // Lo mismo que hace [Authorize(Policy = …)]: un dato más del endpoint, que lee UseAuthorization.
        foreach (var selector in accion.Selectors)
            selector.EndpointMetadata.Add(new AuthorizeAttribute(politica));
    }
}
