using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un bacheo (el cuerpo JSON del POST /api/bacheos), historia HC-5.
/// Los atributos controlan la forma del pedido: si falta un dato, la API responde 400 sin llegar al caso de uso.
/// Las reglas del bacheo (que el tramo exista, que la progresiva caiga dentro del tramo, que el área sea mayor
/// que cero, las precisiones del diccionario) no están aquí: las decide el centro y responden 422.
/// El estado no se manda: todo bacheo nace detectado.
/// </summary>
public record AltaDeBacheoRequest(
    [Required] string? Tramo,
    [Required] decimal? ProgresivaKm,
    [Required] decimal? AreaM2);
