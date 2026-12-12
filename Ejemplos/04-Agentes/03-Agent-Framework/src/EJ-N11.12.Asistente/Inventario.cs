// Las dos herramientas del asistente de inspección, sin ningún marco: las mismas reglas que
// 01-LangChain/inventario.py y 02-Agents-SDK/inventario.py. HerramientasMaf.cs y HerramientasSk.cs
// las envuelven, cada una con las anotaciones de su marco. Los datos son ILUSTRATIVOS.
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Inspeccion.Asistente;

public sealed class Inventario
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _ruta;
    private readonly string _autor;

    /// <summary>Copia el inventario de partida a la carpeta de la corrida: el original no se toca.</summary>
    public Inventario(string original, string copia, string autor)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(copia))!);
        File.Copy(original, copia, overwrite: true);
        _ruta = copia;
        _autor = autor; // la identidad la pone el código: no es un parámetro de ninguna herramienta
    }

    private JsonObject Leer() => JsonNode.Parse(File.ReadAllText(_ruta))!.AsObject();

    private static JsonObject? Tramo(JsonObject datos, string codigo) =>
        datos["tramos"]!.AsArray().Select(t => t!.AsObject()).FirstOrDefault(t => (string?)t["codigo"] == codigo);

    /// <summary>Sólo lee. Los bacheos sin reparar del tramo, o un error con su motivo.</summary>
    public string ConsultarDefectos(string tramo)
    {
        var datos = Leer();
        JsonObject salida;
        if (Tramo(datos, tramo) is null)
        {
            var validos = string.Join(", ", datos["tramos"]!.AsArray().Select(t => (string?)t!["codigo"]));
            salida = new() { ["error"] = $"El tramo {tramo} no está en el inventario. Tramos válidos: {validos}." };
        }
        else
        {
            var abiertos = new JsonArray();
            foreach (var b in datos["bacheos"]!.AsArray().Select(b => b!.AsObject())
                         .Where(b => (string?)b["tramo"] == tramo && (string?)b["estado"] != "Reparado"))
                abiertos.Add(new JsonObject { ["progresivaKm"] = b["progresivaKm"]!.DeepClone(), ["areaM2"] = b["areaM2"]!.DeepClone(), ["estado"] = b["estado"]!.DeepClone() });
            salida = new() { ["tramo"] = tramo, ["bacheosSinReparar"] = abiertos };
        }
        return Informar($"consultar_defectos(tramo: \"{tramo}\")", salida);
    }

    /// <summary>Escribe. Agrega un bacheo Detectado con id, fecha y autor, o devuelve un error con su motivo.</summary>
    public string RegistrarBacheo(string tramo, double progresivaKm, double areaM2)
    {
        var datos = Leer();
        var t = Tramo(datos, tramo);
        JsonObject salida;
        if (t is null)
            salida = new() { ["error"] = $"El tramo {tramo} no está en el inventario. No se registró nada." };
        else if (progresivaKm < (double)t["progresivaOrigenKm"]! || progresivaKm > (double)t["progresivaDestinoKm"]!)
            salida = new() { ["error"] = $"La progresiva {progresivaKm} está fuera del tramo {tramo} (km {t["progresivaOrigenKm"]} a km {t["progresivaDestinoKm"]}). No se registró nada." };
        else if (areaM2 <= 0)
            salida = new() { ["error"] = "El área tiene que ser mayor que cero. No se registró nada." };
        else
        {
            var nuevo = new JsonObject
            {
                ["id"] = Guid.NewGuid().ToString(),
                ["tramo"] = tramo,
                ["progresivaKm"] = progresivaKm,
                ["areaM2"] = areaM2,
                ["estado"] = "Detectado",
                ["fechaAlta"] = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                ["autorAlta"] = _autor,
            };
            datos["bacheos"]!.AsArray().Add(nuevo);
            File.WriteAllText(_ruta, datos.ToJsonString(Json) + "\n");
            salida = new() { ["registrado"] = nuevo.DeepClone() };
        }
        return Informar($"registrar_bacheo(tramo: \"{tramo}\", progresivaKm: {progresivaKm}, areaM2: {areaM2})", salida);
    }

    private static string Informar(string llamada, JsonObject salida)
    {
        var texto = salida.ToJsonString(new JsonSerializerOptions { Encoder = Json.Encoder });
        Console.WriteLine($"   [código] {llamada} -> {texto}");
        return texto;
    }
}
