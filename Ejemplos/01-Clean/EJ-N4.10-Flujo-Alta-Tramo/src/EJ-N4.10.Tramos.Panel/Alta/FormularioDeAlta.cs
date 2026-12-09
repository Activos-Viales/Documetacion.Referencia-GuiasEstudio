namespace Tramos.Panel.Alta;

/// <summary>
/// Lo que la persona va cargando en la pantalla. No tiene atributos de validación: el panel no decide si un dato
/// sirve; lo manda y muestra lo que la API responde. La superficie vacía viaja como null.
/// </summary>
public sealed class FormularioDeAlta
{
    public string? Codigo { get; set; }
    public string? Superficie { get; set; }
    public decimal? ProgresivaOrigenKm { get; set; }
    public decimal? ProgresivaDestinoKm { get; set; }
}
