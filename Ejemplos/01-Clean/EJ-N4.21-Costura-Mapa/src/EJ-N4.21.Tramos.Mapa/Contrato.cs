namespace Tramos.Mapa;

// El contrato del lado de .NET. Su hermano es mapa-tramo/src/contrato.ts.
// Ninguno importa al otro ni se genera del otro: si uno cambia, el otro cambia en el mismo commit.
// Los nombres van en PascalCase acá y en camelCase allá: la serialización de la interop los traduce.

public static class Contrato
{
    /// <summary>La versión del contrato. Viaja en la vista y en el acuse, y cada lado la compara con la suya.</summary>
    public const int Version = 1;

    /// <summary>El nombre con que main.js llama a .NET. Es el mismo literal que el valor por omisión de «metodo» en main.ts.</summary>
    public const string AlActivar = "TramoActivado";

    public const string TipoTramoActivado = "tramo-activado";
}

public sealed record PuntoDto(double Latitud, double Longitud);

/// <summary>Un tramo, dibujado como una línea y sin fondo. Codigo es null si el tramo vino incompleto.</summary>
public sealed record TramoEnMapaDto(Guid Id, string? Codigo, IReadOnlyList<PuntoDto> Puntos);

/// <summary>Lo que .NET manda para dibujar: la vista entera, cada vez.</summary>
public sealed record VistaDto(IReadOnlyList<TramoEnMapaDto> Tramos)
{
    public int Version { get; init; } = Contrato.Version;
}

/// <summary>Lo que vuelve de JavaScript cuando la persona toca un tramo. Momento es la hora del navegador, en ISO 8601.</summary>
public sealed record AcuseDeActivacion(string Tipo, int Version, Guid Id, string? Codigo, string Momento);
