using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un tramo (el cuerpo JSON del POST). Es el contrato de entrada, separado
/// de la entidad: Tramo no se puede armar desde afuera (su constructor es privado) y no todo lo que tiene lo
/// decide quien llama (el Id lo pone el sistema, y el autor sale de la sesión: no hay campo para mandarlo).
/// Los atributos controlan la forma del pedido, no las reglas del tramo: si falta una progresiva o la superficie
/// no es una palabra del catálogo, la API responde 400 sin llegar al caso de uso. El código no lleva [Required]:
/// el diccionario de datos lo hace obligatorio en el alta, y eso lo decide el caso de uso (422), como su formato,
/// que su ruta exista, el rango y los decimales de las progresivas o que la de destino sea mayor que la de origen.
/// </summary>
public record AltaDeTramoRequest(
    string? Codigo,
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
