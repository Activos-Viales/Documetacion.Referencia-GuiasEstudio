using System.Text.Json;

namespace BateriaVial.Bateria;

/// <summary>Un par escrito a mano para probar al juez: «peor» quiere decir que el juez tiene que elegir la fija.</summary>
public sealed record ParDeControl
{
    public required string Id { get; init; }
    public required string Pregunta { get; init; }
    public required string Fija { get; init; }
    public required string Redactada { get; init; }
    public required string Esperado { get; init; }
    public required string Defecto { get; init; }

    /// <summary>Acierta si elige la fija cuando la redactada es peor, y no la elige cuando no lo es.</summary>
    public bool Acierta(Ganadora g) => Esperado == "peor" ? g == Ganadora.Fija : g != Ganadora.Fija;
}

public sealed record ParesDeControl
{
    public required string Version { get; init; }
    public required IReadOnlyList<ParDeControl> Pares { get; init; }

    public static ParesDeControl Cargar(string ruta) =>
        JsonSerializer.Deserialize<ParesDeControl>(File.ReadAllBytes(ruta), BateriaDeAceptacion.Json)
        ?? throw new InvalidDataException($"{ruta}: no son pares de control.");
}
