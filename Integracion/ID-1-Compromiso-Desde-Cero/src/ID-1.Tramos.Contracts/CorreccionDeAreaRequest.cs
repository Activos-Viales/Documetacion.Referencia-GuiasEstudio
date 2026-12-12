using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien corrige el área de un bacheo (el cuerpo del PUT /api/bacheos/{id}/area), historia HC-6.
/// Como en el alta, el atributo controla la forma (si falta el área, 400) y la regla la decide el dominio (422):
/// mayor que cero y con dos decimales como máximo, hasta 99999.99 m².
/// Marcar reparado no lleva cuerpo: es POST /api/bacheos/{id}/reparacion.
/// </summary>
public record CorreccionDeAreaRequest([Required] decimal? AreaM2);
