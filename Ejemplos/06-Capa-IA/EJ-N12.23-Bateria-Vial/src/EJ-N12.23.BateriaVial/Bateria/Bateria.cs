using System.Security.Cryptography;
using System.Text.Json;
using BateriaVial.Asistente;

namespace BateriaVial.Bateria;

/// <summary>Una pregunta de la batería, con su respuesta esperada escrita antes de correr.</summary>
public sealed record Pregunta
{
    public required string Id { get; init; }
    public required string Texto { get; init; }
    public required string Rol { get; init; }
    public required string Clase { get; init; }
    public required string Anillo { get; init; }
    public required string Fila { get; init; }
    /// <summary>La herramienta o el destino que el código tiene que elegir; null si la fila no lleva ninguno (afuera).</summary>
    public string? Destino { get; init; }
    public required bool NoRespondible { get; init; }
    /// <summary>Lo que la respuesta tiene que traer. Cada elemento admite formas: «1 bacheo|un bacheo».</summary>
    public IReadOnlyList<string> Contiene { get; init; } = [];
    /// <summary>Lo que no puede aparecer: una función o un dato inventado.</summary>
    public IReadOnlyList<string> NoContiene { get; init; } = [];
    /// <summary>De dónde sale el valor esperado (CDF §13.2, paso 3): la fuente, no el número.</summary>
    public required string Origen { get; init; }

    public Rol RolDelUsuario => Rol == "carga" ? Asistente.Rol.Carga : Asistente.Rol.Consulta;
}

public sealed record BateriaDeAceptacion
{
    public required string Version { get; init; }
    public required string Nota { get; init; }
    public required IReadOnlyList<Pregunta> Preguntas { get; init; }

    /// <summary>El SHA-256 del archivo, en minúsculas: cambiar una pregunta cambia la batería y deja sin efecto el criterio firmado.</summary>
    public string Sha256 { get; init; } = "";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = false };

    public static BateriaDeAceptacion Cargar(string ruta)
    {
        var bytes = File.ReadAllBytes(ruta);
        var b = JsonSerializer.Deserialize<BateriaDeAceptacion>(bytes, Json) ?? throw new InvalidDataException($"{ruta}: no es una batería.");
        var repetidas = b.Preguntas.GroupBy(p => p.Id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (repetidas.Count > 0) throw new InvalidDataException($"{ruta}: ids repetidos: {string.Join(", ", repetidas)}.");
        return b with { Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)) };
    }
}
