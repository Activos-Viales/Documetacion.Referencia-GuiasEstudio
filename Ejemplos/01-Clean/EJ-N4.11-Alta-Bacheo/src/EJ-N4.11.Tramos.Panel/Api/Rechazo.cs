using System.Text.Json;

namespace Tramos.Panel.Api;

/// <summary>
/// Un «no» del servidor, leído del ProblemDetails que manda la API. Tiene dos partes: el mensaje general (el
/// título y el detalle) y los mensajes por campo, con el nombre del dato tal como lo usa el contrato.
/// - Un 422 del centro trae «detail» y, si la regla es de un solo dato, «dato»: el mensaje va a ese campo.
/// - Un 400 del contrato trae «errors», un diccionario campo → mensajes.
/// El panel no inventa ni traduce el mensaje: muestra el que decidió el centro.
/// </summary>
public sealed record Rechazo(int Estado, string Mensaje, IReadOnlyDictionary<string, string[]> PorCampo)
{
    public static async Task<Rechazo> LeerAsync(HttpResponseMessage respuesta, CancellationToken ct = default)
    {
        var estado = (int)respuesta.StatusCode;
        var porCampo = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        string? titulo = null, detalle = null;

        try
        {
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(ct));
            var raiz = json.RootElement;
            if (raiz.TryGetProperty("title", out var t)) titulo = t.GetString();
            if (raiz.TryGetProperty("detail", out var d)) detalle = d.GetString();

            if (raiz.TryGetProperty("dato", out var dato) && dato.GetString() is { } campo && detalle is not null)
                porCampo[campo] = [detalle];

            if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                foreach (var error in errores.EnumerateObject())
                    porCampo[Campo(error.Name)] = error.Value.EnumerateArray().Select(m => m.GetString() ?? "").ToArray();
        }
        catch (JsonException)
        {
            // Sin cuerpo legible: queda el mensaje general.
        }

        return new Rechazo(estado, detalle ?? titulo ?? $"El servidor respondió {estado}.", porCampo);
    }

    /// <summary>«$.areaM2» o «AreaM2» → «areaM2»: el nombre del campo en el JSON, sin el prefijo de ruta.</summary>
    private static string Campo(string clave)
    {
        var nombre = clave.StartsWith("$.", StringComparison.Ordinal) ? clave[2..] : clave;
        return nombre.Length == 0 ? nombre : char.ToLowerInvariant(nombre[0]) + nombre[1..];
    }
}
