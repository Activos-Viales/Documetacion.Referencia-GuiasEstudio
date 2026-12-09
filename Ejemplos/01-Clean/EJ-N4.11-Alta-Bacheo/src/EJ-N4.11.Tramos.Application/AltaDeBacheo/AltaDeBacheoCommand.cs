namespace Tramos.Application.AltaDeBacheo;

/// <summary>
/// Lo que la persona de carga quiere hacer: registrar un bacheo sobre un tramo que ya existe (historia HC-5).
/// El tramo va por su código, como lo lee la persona; el estado no se informa: todo bacheo nace detectado.
/// </summary>
public record AltaDeBacheoCommand(
    string Tramo,
    decimal ProgresivaKm,
    decimal AreaM2);
