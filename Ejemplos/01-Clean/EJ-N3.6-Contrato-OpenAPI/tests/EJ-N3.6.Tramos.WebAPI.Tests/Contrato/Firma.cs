using System.Text.Json;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// La firma de un documento OpenAPI: una línea por cada cosa que quien llama necesita saber. Cada operación (verbo y
/// ruta), su seguridad, sus parámetros, el cuerpo que pide, cada código que responde con su cuerpo, cada campo de
/// los modelos del caso con su tipo JSON, y el esquema de seguridad. Dos documentos con la misma firma dicen lo
/// mismo a quien llama, aunque difieran en descripciones, orden o formato.
/// Los cuerpos de error (ProblemDetails) se comparan por nombre, no por campo: son de la plataforma, no del caso.
/// </summary>
public static class Firma
{
    private static readonly HashSet<string> DeLaPlataforma =
        ["ProblemDetails", "ValidationProblemDetails", "HttpValidationProblemDetails"];

    public static SortedSet<string> De(JsonElement documento)
    {
        var lineas = new SortedSet<string>(StringComparer.Ordinal);
        var esquemas = documento.GetProperty("components").GetProperty("schemas");
        var delCaso = new SortedSet<string>(StringComparer.Ordinal);
        var global = documento.TryGetProperty("security", out var s) ? Requisitos(s) : [];

        foreach (var ruta in documento.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
        {
            if (verbo.Name is not ("get" or "post" or "put" or "patch" or "delete")) continue;
            var op = $"{verbo.Name.ToUpperInvariant()} {ruta.Name}";
            var o = verbo.Value;
            lineas.Add(op);

            foreach (var r in o.TryGetProperty("security", out var so) ? Requisitos(so) : global)
                lineas.Add($"{op} · seguridad {r}");

            if (o.TryGetProperty("parameters", out var ps))
                foreach (var p in ps.EnumerateArray())
                    lineas.Add($"{op} · parámetro {p.GetProperty("name").GetString()} en {p.GetProperty("in").GetString()}: {Tipo(p.GetProperty("schema"), delCaso)}");

            if (o.TryGetProperty("requestBody", out var pedido))
                lineas.Add($"{op} · pedido: {Cuerpo(pedido, delCaso)}");

            foreach (var respuesta in o.GetProperty("responses").EnumerateObject())
                lineas.Add($"{op} · {respuesta.Name}: {Cuerpo(respuesta.Value, delCaso)}");
        }

        foreach (var nombre in delCaso)
        foreach (var campo in esquemas.GetProperty(nombre).GetProperty("properties").EnumerateObject())
            lineas.Add($"{nombre}.{campo.Name}: {Tipo(campo.Value, null)}");

        foreach (var esquema in documento.GetProperty("components").GetProperty("securitySchemes").EnumerateObject())
            lineas.Add($"esquema de seguridad {esquema.Name}: {esquema.Value.GetProperty("type").GetString()} {esquema.Value.GetProperty("scheme").GetString()}");

        return lineas;
    }

    private static IEnumerable<string> Requisitos(JsonElement seguridad) =>
        seguridad.EnumerateArray().SelectMany(r => r.EnumerateObject().Select(e => e.Name)).ToList();

    // El cuerpo de un pedido o de una respuesta: el esquema de su JSON, o «sin cuerpo».
    private static string Cuerpo(JsonElement elemento, ISet<string> delCaso)
    {
        if (!elemento.TryGetProperty("content", out var contenido)) return "sin cuerpo";
        foreach (var tipo in new[] { "application/json", "application/problem+json" })
            if (contenido.TryGetProperty(tipo, out var c) && c.TryGetProperty("schema", out var esquema))
                return Tipo(esquema, delCaso);
        return "sin cuerpo JSON";
    }

    // El tipo JSON: el nombre del modelo si es una referencia, array<…>, o el «type» (con null si admite null).
    private static string Tipo(JsonElement esquema, ISet<string>? delCaso)
    {
        if (esquema.TryGetProperty("$ref", out var referencia))
        {
            var nombre = referencia.GetString()!.Split('/')[^1];
            if (!DeLaPlataforma.Contains(nombre)) delCaso?.Add(nombre);
            return nombre;
        }
        if (!esquema.TryGetProperty("type", out var tipo)) return "sin tipo";
        if (tipo.ValueKind == JsonValueKind.Array)
            return string.Join("|", tipo.EnumerateArray().Select(t => t.GetString()).Order(StringComparer.Ordinal));
        return tipo.GetString() == "array" ? $"array<{Tipo(esquema.GetProperty("items"), delCaso)}>" : tipo.GetString()!;
    }
}
