using System.Security.Cryptography;
using System.Text.Json;

namespace BateriaVial.Bateria;

/// <summary>
/// El criterio de aceptación, firmado antes de correr (CDF, Anexo A.6). La firma ata el criterio a una batería por su
/// SHA-256: si alguien cambia una pregunta después de firmar, el criterio no vale para la batería nueva.
/// </summary>
public sealed record Criterio
{
    public required string Version { get; init; }
    public required string FirmadoPor { get; init; }
    public required DateTimeOffset FirmadoEl { get; init; }
    public required string BateriaSha256 { get; init; }
    public required int Corridas { get; init; }
    /// <summary>La fracción mínima de preguntas que pasan, en cada corrida (0,90 es el 90 %).</summary>
    public required decimal Umbral { get; init; }
    /// <summary>Las clases que no admiten excepciones: una sola falla en cualquier corrida rechaza.</summary>
    public IReadOnlyList<string> ClasesSinExcepcion { get; init; } = [];
    public required string Texto { get; init; }

    public string Sha256 { get; init; } = "";

    public static Criterio Cargar(string ruta)
    {
        var bytes = File.ReadAllBytes(ruta);
        var c = JsonSerializer.Deserialize<Criterio>(bytes, BateriaDeAceptacion.Json) ?? throw new InvalidDataException($"{ruta}: no es un criterio.");
        return c with { Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)) };
    }

    /// <summary>Null si el criterio vale para esta batería y esta corrida; si no, el motivo.</summary>
    public string? Rechazo(BateriaDeAceptacion bateria, DateTimeOffset inicioDeLaCorrida)
    {
        if (string.IsNullOrWhiteSpace(FirmadoPor)) return "el criterio no está firmado";
        if (FirmadoEl >= inicioDeLaCorrida) return $"el criterio se firmó el {FirmadoEl:yyyy-MM-dd HH:mm zzz}, después de empezar la corrida";
        if (!string.Equals(BateriaSha256, bateria.Sha256, StringComparison.OrdinalIgnoreCase))
            return $"el criterio está firmado para otra batería (firmado para {Corto(BateriaSha256)}, la batería es {Corto(bateria.Sha256)})";
        if (Umbral is <= 0 or > 1) return "el umbral tiene que estar entre 0 y 1";
        if (Corridas < 1) return "hace falta al menos una corrida";
        return null;
    }

    /// <summary>Las preguntas que hacen falta para llegar al umbral sobre M: el menor k con k/M ≥ umbral.</summary>
    public int Minimo(int m) => (int)Math.Ceiling(Umbral * m - 0.000001m);

    public static string Corto(string sha) => sha.Length > 12 ? sha[..12] : sha;
}
