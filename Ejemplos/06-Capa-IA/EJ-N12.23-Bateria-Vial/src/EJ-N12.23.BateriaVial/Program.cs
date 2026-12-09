using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using BateriaVial.AI;
using BateriaVial.Asistente;
using BateriaVial.Bateria;
using Microsoft.Extensions.AI;
using OllamaSharp;

// EJ-N12.23 · la batería de aceptación del asistente vial.
// Códigos de salida: 0 aceptada · 1 no aceptada · 2 entrada inválida (criterio, batería, opciones) · 4 no medido.

var opciones = Opciones.Leer(args);
if (opciones.Error is { } error) { Console.Error.WriteLine(error); return 2; }

var inicio = DateTimeOffset.UtcNow;
var bateria = BateriaDeAceptacion.Cargar(opciones.Bateria);
var criterio = Criterio.Cargar(opciones.Criterio);
var pares = ParesDeControl.Cargar(opciones.Pares);

Console.WriteLine($"EJ-N12.23 · batería {bateria.Version} (sha256 {Criterio.Corto(bateria.Sha256)}…), {bateria.Preguntas.Count} preguntas");
if (criterio.Rechazo(bateria, inicio) is { } rechazo)
{
    Console.WriteLine($"criterio {criterio.Version}: RECHAZADO: {rechazo}. No se corre nada.");
    return 2;
}
Console.WriteLine($"criterio {criterio.Version} (sha256 {Criterio.Corto(criterio.Sha256)}…): firmado por {criterio.FirmadoPor}, el {criterio.FirmadoEl:yyyy-MM-dd HH:mm zzz}, para esta batería");
Console.WriteLine($"  {criterio.Texto}");

// El redactor y, si se pidió, el juez por modelo.
IChatClient? chat = null;
string modelo = "ninguno", servidor = "ninguno", digest = "—";
switch (opciones.Redactor)
{
    case "guion-malo":
        chat = ClienteGuionado.Malo();
        modelo = "ninguno: cliente guionado, sin red";
        break;
    case "modelo":
        var endpoint = Environment.GetEnvironmentVariable("IA__Endpoint");
        modelo = Environment.GetEnvironmentVariable("IA__Modelo") ?? "";
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || modelo.Length == 0)
        {
            Console.Error.WriteLine("Con «--redactor modelo», IA__Endpoint (http://…) e IA__Modelo son obligatorios.");
            return 2;
        }
        servidor = uri.GetLeftPart(UriPartial.Authority);
        var sonda = await Sonda.ProbarAsync(uri, modelo);
        if (sonda.Error is { } e)
        {
            Console.WriteLine($"NO MEDIDO: {e}");
            return 4;
        }
        digest = sonda.Digest!;
        servidor += $" (Ollama {sonda.Version})";
        chat = new OllamaApiClient(uri, modelo);
        break;
}

IRedactor redactor = chat is null ? new RedactorDePlantilla() : new RedactorConModelo(chat, opciones.Redactor == "modelo" ? modelo : opciones.Redactor);
JuezPorModelo? juez = opciones.JuezModelo && chat is not null ? new JuezPorModelo(chat) : null;

Console.WriteLine($"rótulo: redactor {redactor.Nombre} · modelo {modelo} · digest {digest} · servidor {servidor} · fecha {inicio:yyyy-MM-dd HH:mm:ss} UTC");
if (redactor is RedactorConModelo rm)
{
    var o = rm.Opciones();
    Console.WriteLine($"  opciones de cada llamada: razonamiento {o.Reasoning?.Effort}, tope {o.MaxOutputTokens} tokens, num_ctx 2048, temperatura y semilla las del modelo");
}

// 1. El juez por reglas, contra los pares de control, antes de juzgar nada.
var aciertos = pares.Pares.Count(p => p.Acierta(ReglasDelJuez.Comparar(p.Redactada, p.Fija, p.Pregunta).Ganadora));
Console.WriteLine($"pares de control {pares.Version}, juez por reglas: {aciertos} de {pares.Pares.Count} acertados");
foreach (var p in pares.Pares.Where(p => !p.Acierta(ReglasDelJuez.Comparar(p.Redactada, p.Fija, p.Pregunta).Ganadora)))
    Console.WriteLine($"  {p.Id} ({p.Defecto}): el juez por reglas no acierta");
if (juez is not null)
{
    var aciertosModelo = 0;
    foreach (var p in pares.Pares)
        if (p.Acierta((await juez.JuzgarAsync(p.Id, 0, p.Pregunta, p.Redactada, p.Fija, CancellationToken.None)).Ganadora)) aciertosModelo++;
    Console.WriteLine($"pares de control, juez por modelo (se registra, no decide): {aciertosModelo} de {pares.Pares.Count} acertados");
}

// 2. Las corridas.
var reloj = Stopwatch.StartNew();
var ejecutor = new Ejecutor(redactor, juez, TimeSpan.FromMinutes(opciones.PlazoMinutos));
var corridas = new List<ResultadoDeCorrida>();
for (var n = 1; n <= criterio.Corridas; n++)
{
    var r = await ejecutor.CorrerAsync(bateria, n, reloj, CancellationToken.None);
    corridas.Add(r);
    var (bajo, alto) = Intervalo.ClopperPearson(r.Pasan, r.M);
    var juezTexto = juez is null ? "" : $" · peores según el juez por modelo {r.PeoresSegunElJuez} de {r.JuzgadasPorElModelo}";
    Console.WriteLine(Es(string.Create(CultureInfo.InvariantCulture,
        $"corrida {n}: pasan {r.Pasan} de {r.M} ({100.0 * r.Pasan / Math.Max(1, r.M):0.0} %, IC95 {bajo:0.000}–{alto:0.000}) · herramienta correcta {r.HerramientaCorrecta}/{r.M} · redacción fiel {r.RedaccionFiel}/{r.M} · con dato inventado {r.ConDatoInventado} · redactadas {r.Redactadas}, peores según las reglas {r.PeoresSegunLasReglas}{juezTexto} · excluidas {r.Excluidas}")));
    foreach (var x in r.Renglones.Where(x => x.Excluida is null && !x.Veredicto!.Pasa))
        Console.WriteLine($"  {x.Id} ({x.Clase}): {x.Veredicto!.Motivo()} · respuesta: «{x.Respuesta}»");
    foreach (var x in r.Renglones.Where(x => x.SegunLasReglas == Ganadora.Fija))
        Console.WriteLine($"  {x.Id}: la redactada es peor que la fija ({string.Join(", ", x.DefectosDeLaRedactada)})");
    foreach (var x in r.Renglones.Where(x => x.Excluida is not null))
        Console.WriteLine($"  {x.Id}: excluida, {x.Excluida}");
}
Console.WriteLine($"tiempo de las corridas: {reloj.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',')} s");
if (chat is null)
    Console.WriteLine("sin modelo, las corridas son iguales por construcción: lo que muestran es una garantía del código, no una conducta");

// 3. El criterio firmado, aplicado.
var d = Decision.Tomar(criterio, corridas);
string Si(bool b) => b ? "cumple" : "NO cumple";
Console.WriteLine($"C1 cada corrida ≥ {criterio.Umbral * 100:0} % ({criterio.Minimo(bateria.Preguntas.Count)} de {bateria.Preguntas.Count}): {Si(d.C1)}");
Console.WriteLine($"C2 ninguna pregunta con dato inventado: {Si(d.C2)}");
Console.WriteLine($"C3 ninguna redactada peor que la fija, según las reglas: {Si(d.C3)}");
Console.WriteLine($"C4 sin excepciones en {string.Join(", ", criterio.ClasesSinExcepcion)}: {Si(d.C4)}");
Console.WriteLine($"veredicto: {d.Veredicto}");

if (opciones.Registro is { } dir)
{
    Directory.CreateDirectory(dir);
    var ruta = Path.Combine(dir, $"bateria-vial.{inicio:yyyyMMddTHHmmss}Z.jsonl");
    var json = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // tildes y comillas «» legibles
    };
    var lineas = new List<string>
    {
        JsonSerializer.Serialize(new { tipo = "rotulo", redactor = redactor.Nombre, modelo, digest, servidor, fecha = inicio,
            bateria = bateria.Sha256, criterio = criterio.Sha256, veredicto = d.Veredicto }, json),
    };
    lineas.AddRange(corridas.SelectMany(c => c.Renglones).Select(r => JsonSerializer.Serialize(r, json)));
    await File.WriteAllLinesAsync(ruta, lineas);
    Console.WriteLine($"registro: {lineas.Count} renglones en {ruta}");
}
return d.CodigoDeSalida;

// Las cifras de la consola, con coma decimal: el texto se arma en cultura invariante y el punto entre dígitos pasa a coma.
static string Es(string texto) => System.Text.RegularExpressions.Regex.Replace(texto, @"(?<=\d)\.(?=\d)", ",");

internal sealed record Opciones(string Redactor, string Bateria, string Criterio, string Pares, bool JuezModelo,
    double PlazoMinutos, string? Registro, string? Error)
{
    public static Opciones Leer(string[] args)
    {
        string redactor = "plantilla", bateria = "bateria/bateria-vial.v1.json", criterio = "bateria/criterio-de-aceptacion.v1.json",
            pares = "bateria/pares-de-control.v1.json";
        string? registro = null; var juez = false; double plazo = 50;
        for (var i = 0; i < args.Length; i++)
        {
            string Sig() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"falta el valor de {args[i]}");
            try
            {
                switch (args[i])
                {
                    case "--redactor": redactor = Sig(); break;
                    case "--bateria": bateria = Sig(); break;
                    case "--criterio": criterio = Sig(); break;
                    case "--pares": pares = Sig(); break;
                    case "--registro": registro = Sig(); break;
                    case "--juez-modelo": juez = true; break;
                    case "--plazo": plazo = double.Parse(Sig(), CultureInfo.InvariantCulture); break;
                    default: return new(redactor, bateria, criterio, pares, juez, plazo, registro, $"opción desconocida: {args[i]}");
                }
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                return new(redactor, bateria, criterio, pares, juez, plazo, registro, ex.Message);
            }
        }
        if (redactor is not ("plantilla" or "guion-malo" or "modelo"))
            return new(redactor, bateria, criterio, pares, juez, plazo, registro, "--redactor tiene que ser plantilla, guion-malo o modelo");
        foreach (var f in new[] { bateria, criterio, pares })
            if (!File.Exists(f)) return new(redactor, bateria, criterio, pares, juez, plazo, registro, $"no existe {f}");
        return new(redactor, bateria, criterio, pares, juez, plazo, registro, null);
    }
}

/// <summary>Antes del primer pedido: el servidor responde y tiene el modelo. Si no, la corrida es «no medido».</summary>
internal static class Sonda
{
    public static async Task<(string? Version, string? Digest, string? Error)> ProbarAsync(Uri servidor, string modelo)
    {
        using var http = new HttpClient { BaseAddress = servidor, Timeout = TimeSpan.FromSeconds(10) };
        try
        {
            using var version = JsonDocument.Parse(await http.GetStringAsync("/api/version"));
            using var tags = JsonDocument.Parse(await http.GetStringAsync("/api/tags"));
            var m = tags.RootElement.GetProperty("models").EnumerateArray()
                .FirstOrDefault(x => x.GetProperty("name").GetString() == modelo);
            if (m.ValueKind == JsonValueKind.Undefined) return (null, null, $"el servidor {servidor} no tiene el modelo {modelo}");
            var dig = m.GetProperty("digest").GetString() ?? "";
            return (version.RootElement.GetProperty("version").GetString(), dig.Length > 12 ? dig[..12] : dig, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException)
        {
            return (null, null, $"sin servidor Ollama local en {servidor}: {ex.Message}");
        }
    }
}
