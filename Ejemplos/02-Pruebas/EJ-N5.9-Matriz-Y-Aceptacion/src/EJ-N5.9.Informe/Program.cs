// Arma dos documentos:
//   Matriz-Criterio-Caso.md   desde criterios.psv y matriz.psv: qué caso instrumenta cada criterio y si lo cubre todo.
//   Informe-De-Aceptacion.md  lo mismo, con el resultado de cada prueba leído de los .trx de la corrida.
// Un criterio cumple si al menos una prueba que cubre todo su «entonces» pasó y ninguna de sus pruebas falló.
// Una historia queda aceptada si cumplen todos sus criterios. Sale con 0 si todas quedan aceptadas; si no, con 1.
using System.Globalization;
using System.Text;
using System.Xml.Linq;

var opciones = LeerOpciones(args);
string Opcion(string nombre, string porDefecto) => opciones.TryGetValue(nombre, out var v) ? v : porDefecto;

var criterios = LeerFilas(Opcion("criterios", "criterios.psv"), 3)
    .Select(f => new Criterio(f[0], f[1], f[2])).ToList();
var filas = LeerFilas(Opcion("matriz", "matriz.psv"), 8)
    .Select(f => new Fila(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7])).ToList();
var salida = Opcion("salida", ".");
var resultados = Opcion("resultados", "");

// Un criterio de la matriz que no está en criterios.psv es un error de quien escribió la matriz, no un resultado.
var desconocidos = filas.Select(f => f.Criterio).Distinct().Except(criterios.Select(c => c.Id)).ToList();
if (desconocidos.Count > 0)
{
    Console.Error.WriteLine($"La matriz nombra criterios que no existen: {string.Join(", ", desconocidos)}");
    return 2;
}

File.WriteAllText(Path.Combine(salida, "Matriz-Criterio-Caso.md"), Matriz(criterios, filas));
Console.WriteLine($"Matriz: {Path.Combine(salida, "Matriz-Criterio-Caso.md")}");

if (resultados == "")
    return 0;

var pruebas = LeerTrx(resultados);
var veredictos = criterios.ToDictionary(c => c.Id, c => Juzgar(c, filas, pruebas));
var informe = Informe(criterios, filas, veredictos, pruebas, Opcion("compromiso", "HC-2 y HC-5 (ILUSTRATIVO)"),
    Opcion("version", "sin dato"), Opcion("entorno", "sin dato"));
File.WriteAllText(Path.Combine(salida, "Informe-De-Aceptacion.md"), informe);
Console.WriteLine($"Informe: {Path.Combine(salida, "Informe-De-Aceptacion.md")}");

var aceptadas = 0;
foreach (var historia in criterios.GroupBy(c => c.Historia))
{
    var fallan = historia.Where(c => veredictos[c.Id].Estado != "cumple").ToList();
    if (fallan.Count == 0) aceptadas++;
    Console.WriteLine(fallan.Count == 0
        ? $"{historia.Key}: aceptada ({historia.Count()} de {historia.Count()} criterios)"
        : $"{historia.Key}: NO aceptada: " + string.Join("; ", fallan.Select(c => $"{c.Id} {veredictos[c.Id].Estado}")));
}
return aceptadas == criterios.Select(c => c.Historia).Distinct().Count() ? 0 : 1;

// ---------------------------------------------------------------------------------------------------------------

static Dictionary<string, string> LeerOpciones(string[] args)
{
    var opciones = new Dictionary<string, string>();
    for (var i = 0; i + 1 < args.Length; i += 2)
        opciones[args[i].TrimStart('-')] = args[i + 1];
    return opciones;
}

// Una fila por línea, columnas separadas por «|»; las líneas vacías y las que empiezan con # no cuentan.
static IEnumerable<string[]> LeerFilas(string ruta, int columnas) =>
    File.ReadAllLines(ruta)
        .Where(l => l.Trim() != "" && !l.TrimStart().StartsWith('#'))
        .Select(l => l.Split('|').Select(c => c.Trim()).ToArray())
        .Select(c => c.Length >= columnas ? c[..columnas] : [.. c, .. Enumerable.Repeat("", columnas - c.Length)]);

// Cada .trx se llama como su suite: N4.11-WebAPI.trx deja la suite «N4.11-WebAPI».
static List<Prueba> LeerTrx(string carpeta)
{
    XNamespace ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";
    return Directory.GetFiles(carpeta, "*.trx")
        .SelectMany(trx => XDocument.Load(trx).Descendants(ns + "UnitTestResult")
            .Select(r => new Prueba(Path.GetFileNameWithoutExtension(trx),
                (string?)r.Attribute("testName") ?? "", (string?)r.Attribute("outcome") ?? "")))
        .ToList();
}

static bool Corresponde(Fila fila, Prueba prueba)
{
    if (prueba.Suite != fila.Suite) return false;
    var n = prueba.Nombre;
    var i = n.IndexOf(fila.Prueba, StringComparison.Ordinal);
    if (i < 0 || (i > 0 && n[i - 1] != '.')) return false;
    var fin = i + fila.Prueba.Length;
    if (fin < n.Length && n[fin] != '(') return false;
    return fila.Argumento == "" || n[fin..].Contains(fila.Argumento, StringComparison.Ordinal);
}

static Veredicto Juzgar(Criterio criterio, List<Fila> filas, List<Prueba> pruebas)
{
    var suyas = filas.Where(f => f.Criterio == criterio.Id)
        .Select(f => (Fila: f, Pruebas: pruebas.Where(p => Corresponde(f, p)).ToList()))
        .ToList();
    if (suyas.Count == 0) return new("sin caso", suyas);
    if (suyas.Any(s => s.Pruebas.Any(p => p.Resultado != "Passed" && p.Resultado != "NotExecuted")))
        return new("falla", suyas);
    if (suyas.Any(s => s.Fila.CubreTodo && s.Pruebas.Count > 0 && s.Pruebas.All(p => p.Resultado == "Passed")))
        return new("cumple", suyas);
    if (suyas.Any(s => s.Pruebas.Count == 0 || s.Pruebas.Any(p => p.Resultado != "Passed")))
        return new("no corrió", suyas);
    return new("parcial", suyas);
}

static string Cobertura(Criterio criterio, List<Fila> filas)
{
    var suyas = filas.Where(f => f.Criterio == criterio.Id).ToList();
    return suyas.Count == 0 ? "**sin cobertura**" : suyas.Any(f => f.CubreTodo) ? "cubierto" : "**parcial**";
}

static string Matriz(List<Criterio> criterios, List<Fila> filas)
{
    var sb = new StringBuilder();
    sb.AppendLine("# Matriz criterio → caso");
    sb.AppendLine();
    sb.AppendLine("Generada por `src/EJ-N5.9.Informe` desde `criterios.psv` y `matriz.psv`: no se edita a mano. "
        + "Se lee en las dos direcciones: de criterio a caso (¿qué quedó sin cubrir?) y de caso a criterio "
        + "(¿qué se rompe si cambio esta regla?).");
    sb.AppendLine();
    sb.AppendLine("| Criterio | Casos | Niveles | Cobertura |");
    sb.AppendLine("| --- | --- | --- | --- |");
    foreach (var c in criterios)
    {
        var suyas = filas.Where(f => f.Criterio == c.Id).ToList();
        sb.AppendLine($"| {c.Id} | {Unir(suyas.Select(f => f.Caso))} | {Unir(suyas.Select(f => f.Nivel))} | {Cobertura(c, filas)} |");
    }
    foreach (var historia in criterios.GroupBy(c => c.Historia))
    {
        sb.AppendLine();
        sb.AppendLine($"## {historia.Key}");
        foreach (var c in historia)
        {
            sb.AppendLine();
            sb.AppendLine($"**{c.Id}.** {c.Texto}");
            sb.AppendLine();
            sb.AppendLine("| Caso | Qué verifica | Nivel | Cubre | Prueba |");
            sb.AppendLine("| --- | --- | --- | --- | --- |");
            foreach (var f in filas.Where(f => f.Criterio == c.Id))
                sb.AppendLine($"| {f.Caso} | {f.QueVerifica} | {f.Nivel} | {f.Cubre} | {Nombre(f)} |");
        }
    }
    return sb.ToString();
}

static string Informe(List<Criterio> criterios, List<Fila> filas, Dictionary<string, Veredicto> veredictos,
    List<Prueba> pruebas, string compromiso, string version, string entorno)
{
    var sb = new StringBuilder();
    sb.AppendLine("# Informe de pruebas de aceptación");
    sb.AppendLine();
    sb.AppendLine("Generado por `src/EJ-N5.9.Informe` desde la matriz y los resultados de la corrida: no se edita a mano.");
    sb.AppendLine();
    sb.AppendLine("## 1. Datos de la corrida");
    sb.AppendLine();
    sb.AppendLine($"- **Compromiso:** {compromiso}.");
    sb.AppendLine($"- **Versión del código:** {version}.");
    sb.AppendLine($"- **Entorno:** {entorno}.");
    sb.AppendLine($"- **Fecha:** {DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC.");
    sb.AppendLine($"- **Suites leídas:** {Unir(pruebas.Select(p => p.Suite))}; {pruebas.Count} resultados.");
    sb.AppendLine();
    sb.AppendLine("## 2. Resultado por historia");
    sb.AppendLine();
    sb.AppendLine("| Historia | Criterios | Cumplen | Veredicto | Lo que falta |");
    sb.AppendLine("| --- | --- | --- | --- | --- |");
    foreach (var historia in criterios.GroupBy(c => c.Historia))
    {
        var cumplen = historia.Count(c => veredictos[c.Id].Estado == "cumple");
        var falta = historia.Where(c => veredictos[c.Id].Estado != "cumple").Select(c => $"{c.Id}: {veredictos[c.Id].Estado}");
        sb.AppendLine($"| {historia.Key} | {historia.Count()} | {cumplen} | "
            + (cumplen == historia.Count() ? "aceptada" : "**no aceptada**") + $" | {Unir(falta, "; ", "—")} |");
    }
    sb.AppendLine();
    sb.AppendLine("## 3. Criterio por criterio");
    foreach (var c in criterios)
    {
        var v = veredictos[c.Id];
        sb.AppendLine();
        sb.AppendLine($"**{c.Id} · {v.Estado}.** {c.Texto}");
        sb.AppendLine();
        if (v.Filas.Count == 0)
        {
            sb.AppendLine("Ningún caso de la matriz lo instrumenta.");
            continue;
        }
        sb.AppendLine("| Caso | Nivel | Cubre | Prueba | Resultado |");
        sb.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var (f, ps) in v.Filas)
        {
            var resultado = ps.Count == 0 ? "no corrió"
                : string.Join(", ", ps.GroupBy(p => p.Resultado).Select(g => $"{g.Count()} {Traducir(g.Key)}"));
            sb.AppendLine($"| {f.Caso} | {f.Nivel} | {f.Cubre} | {Nombre(f)} | {resultado} |");
        }
    }
    sb.AppendLine();
    sb.AppendLine("## 4. Lo que este informe no dice");
    sb.AppendLine();
    sb.AppendLine("- Que la historia esté terminada: la aceptación es uno de los puntos de la definición de terminado "
        + "(`Definicion-De-Terminado.md`).");
    sb.AppendLine("- Lo que no está en la matriz: un criterio sin caso no aparece aquí como fallido, sino como «sin caso».");
    sb.AppendLine("- La usabilidad: el apartado de usabilidad del informe es otro ejemplo (EJ-N5.10).");
    sb.AppendLine();
    sb.AppendLine("## 5. Conformidad");
    sb.AppendLine();
    sb.AppendLine("| Quién | Papel | Fecha | Firma |");
    sb.AppendLine("| --- | --- | --- | --- |");
    sb.AppendLine("| | Ejecutó las pruebas | | |");
    sb.AppendLine("| | Validó el criterio de cierre | | |");
    return sb.ToString();
}

static string Nombre(Fila f) => $"`{f.Suite}` · `{f.Prueba}`" + (f.Argumento == "" ? "" : $" ({f.Argumento})");

static string Traducir(string resultado) => resultado switch
{
    "Passed" => "pasó",
    "Failed" => "falló",
    "NotExecuted" => "no se ejecutó",
    _ => resultado,
};

static string Unir(IEnumerable<string> valores, string separador = ", ", string vacio = "—")
{
    var lista = valores.Distinct().ToList();
    return lista.Count == 0 ? vacio : string.Join(separador, lista);
}

record Criterio(string Historia, string Id, string Texto);

record Fila(string Criterio, string Caso, string QueVerifica, string Nivel, string Cubre, string Suite, string Prueba,
    string Argumento)
{
    public bool CubreTodo => Cubre == "todo";
}

record Prueba(string Suite, string Nombre, string Resultado);

record Veredicto(string Estado, List<(Fila Fila, List<Prueba> Pruebas)> Filas);
