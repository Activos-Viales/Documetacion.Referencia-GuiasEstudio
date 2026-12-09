using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien corrige un tramo (el cuerpo del PUT /api/tramos/{id}), historia HC-4: la superficie y las
/// dos progresivas. El código y la ruta no se corrigen por aquí. Como en el alta, los atributos controlan la forma
/// (400) y las reglas del tramo las decide el dominio (422).
/// </summary>
public record ModificacionDeTramoRequest(
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
