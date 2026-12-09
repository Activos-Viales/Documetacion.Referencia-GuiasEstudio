using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un tramo (el cuerpo JSON del POST). Es el contrato de entrada, separado
/// de la entidad: Tramo no se puede armar desde afuera (su constructor es privado) y no todo lo que tiene lo
/// decide quien llama (el Id lo pone el sistema).
/// Los atributos controlan la forma del pedido, no las reglas del tramo: si falta un dato o la superficie no
/// es una de las dos palabras, la API responde 400 sin llegar al caso de uso. Que el código tenga el formato
/// de la ruta o que la progresiva de destino sea mayor que la de origen lo decide el dominio.
/// </summary>
public record AltaDeTramoRequest(
    [Required] string? Codigo,
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
