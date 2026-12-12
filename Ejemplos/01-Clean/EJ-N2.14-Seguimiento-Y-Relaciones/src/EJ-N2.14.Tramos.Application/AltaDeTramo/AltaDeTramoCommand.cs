using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: dar de alta un tramo, con estos datos.</summary>
public record AltaDeTramoCommand(
    string Codigo,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);
