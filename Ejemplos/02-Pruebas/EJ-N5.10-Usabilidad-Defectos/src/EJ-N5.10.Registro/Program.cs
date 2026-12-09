// Revisa el registro de defectos y arma dos documentos:
//   Registro-De-Defectos.md   el registro, legible, con la traza de cada defecto a su criterio y a sus casos.
//   Informe-De-Usabilidad.md  el apartado de usabilidad del informe de aceptación: la tasa de éxito de la tarea
//                             y lo observado, con los defectos abiertos por severidad.
// Si el registro o las sesiones no cumplen sus reglas (Registro.cs), dice qué falla, no escribe nada y sale con 1.
using System.Text;
using Registro;

var opciones = new Dictionary<string, string>();
for (var i = 0; i + 1 < args.Length; i += 2)
    opciones[args[i].TrimStart('-')] = args[i + 1];
string Opcion(string nombre, string porDefecto) => opciones.TryGetValue(nombre, out var v) ? v : porDefecto;

const string Ej59 = "../EJ-N5.9-Matriz-Y-Aceptacion";
string[] partes = ["tramo", "bacheo"];

var sesiones = Archivos.Sesiones(Opcion("sesiones", "sesiones.psv"));
var defectos = Archivos.Defectos(Opcion("defectos", "defectos.psv"));
var matriz = Archivos.Matriz(Opcion("criterios", $"{Ej59}/criterios.psv"), Opcion("matriz", $"{Ej59}/matriz.psv"));
var salida = Opcion("salida", ".");

var problemas = Reglas.Validar(defectos, matriz).Concat(Reglas.ValidarSesiones(sesiones, partes)).ToList();
if (problemas.Count > 0)
{
    Console.Error.WriteLine($"El registro no se puede usar: {problemas.Count} problema(s).");
    foreach (var p in problemas) Console.Error.WriteLine($"  - {p}");
    return 1;
}

var datos = new Datos(Opcion("version", "sin dato"), Opcion("fecha", "sin dato"));
File.WriteAllText(Path.Combine(salida, "Registro-De-Defectos.md"), Documentos.Registro(defectos, matriz, datos));
File.WriteAllText(Path.Combine(salida, "Informe-De-Usabilidad.md"), Documentos.Informe(sesiones, defectos, partes, datos));

var (exitos, n) = Reglas.TasaDeExito(sesiones);
Console.WriteLine($"Registro: {defectos.Count} defectos, sin problemas de forma.");
Console.WriteLine($"Tarea completada sin ayuda: {exitos} de {n}.");
foreach (var parte in partes)
{
    var (e, m) = Reglas.TasaDeExito(sesiones, parte);
    Console.WriteLine($"  parte {parte}: {e} de {m}");
}
foreach (var s in Reglas.Severidades)
    Console.WriteLine($"Abiertos {s}: {defectos.Count(d => d.Severidad == s && d.Estado is "abierto" or "corregido")}");
Console.WriteLine($"Escritos: {Path.Combine(salida, "Registro-De-Defectos.md")} y {Path.Combine(salida, "Informe-De-Usabilidad.md")}");
return 0;

/// <summary>Los datos de la corrida que van en la cabecera de los documentos.</summary>
internal sealed record Datos(string Version, string Fecha);

internal static class Documentos
{
    private const string Ilustrativo =
        "> **ILUSTRATIVO.** Las sesiones y los defectos de este documento muestran el formato: con este ejemplo no se " +
        "condujo ninguna sesión con un usuario. Sólo DEF-004 sale de una corrida (la falla provocada C de EJ-N5.9).";

    public static string Registro(IReadOnlyList<Defecto> defectos, Matriz matriz, Datos datos)
    {
        var t = new StringBuilder();
        t.AppendLine("# Registro de defectos");
        t.AppendLine();
        t.AppendLine("Generado por `src/EJ-N5.10.Registro` desde `defectos.psv`: no se edita a mano.");
        t.AppendLine();
        t.AppendLine(Ilustrativo);
        t.AppendLine();
        t.AppendLine($"- **Versión del código:** {datos.Version}.");
        t.AppendLine($"- **Fecha:** {datos.Fecha}.");
        t.AppendLine();
        t.AppendLine("| Id | Origen | Pantalla | Severidad | Traza | Estado | Responsable |");
        t.AppendLine("| --- | --- | --- | --- | --- | --- | --- |");
        foreach (var d in defectos)
            t.AppendLine($"| {d.Id} | {d.Origen} | `{d.Pantalla}` | {d.Severidad} | {d.Traza} | {d.Estado} | {d.Responsable} |");

        foreach (var d in defectos)
        {
            t.AppendLine();
            t.AppendLine($"## {d.Id} · {d.Severidad} · {d.Estado}");
            t.AppendLine();
            t.AppendLine($"- **Visto:** {d.Fecha}, en {d.Origen}, en `{d.Pantalla}`.");
            t.AppendLine($"- **Pasos para volver a verlo:** {d.Pasos}.");
            t.AppendLine($"- **Esperado:** {d.Esperado}.");
            t.AppendLine($"- **Obtenido:** {d.Obtenido}.");
            if (d.TrazaUnCriterio)
            {
                var casos = matriz.CasosPorCriterio.GetValueOrDefault(d.Traza);
                t.AppendLine($"- **Traza:** el criterio {d.Traza}. Lo instrumentan en la matriz: " +
                             (casos is null || casos.Count == 0 ? "ningún caso (sin caso)." : string.Join(", ", casos.Order()) + "."));
            }
            else
            {
                t.AppendLine($"- **Traza:** {d.Traza}; no rompe ningún criterio de aceptación.");
            }
            t.AppendLine($"- **Responsable:** {d.Responsable}.");
            if (d.Solucion != "")
                t.AppendLine(d.Estado == "rechazado" ? $"- **Rechazado porque:** {d.Solucion}." : $"- **Solución:** {d.Solucion}.");
            if (d.Verificacion != "")
                t.AppendLine($"- **Verificado con:** {d.Verificacion}.");
        }
        return t.ToString();
    }

    public static string Informe(IReadOnlyList<Sesion> sesiones, IReadOnlyList<Defecto> defectos, string[] partes, Datos datos)
    {
        var (exitos, n) = Reglas.TasaDeExito(sesiones);
        var t = new StringBuilder();
        t.AppendLine("# Informe de la prueba de usabilidad");
        t.AppendLine();
        t.AppendLine("Es el apartado de usabilidad del informe de pruebas de aceptación y de usabilidad; el de aceptación es " +
                     "`Informe-De-Aceptacion.md` de EJ-N5.9. Generado por `src/EJ-N5.10.Registro` desde `sesiones.psv` y " +
                     "`defectos.psv`: no se edita a mano.");
        t.AppendLine();
        t.AppendLine(Ilustrativo);
        t.AppendLine();
        t.AppendLine("## 1. Datos");
        t.AppendLine();
        t.AppendLine("- **La tarea, una sola:** dar de alta un tramo y un bacheo, con un usuario de carga (`Guion-De-Usabilidad.md`).");
        t.AppendLine($"- **Participantes:** {n}.");
        t.AppendLine($"- **Versión del código:** {datos.Version}.");
        t.AppendLine($"- **Fecha:** {datos.Fecha}.");
        t.AppendLine();
        t.AppendLine("## 2. La tarea y su resultado");
        t.AppendLine();
        t.AppendLine($"**Tarea completada sin ayuda: {exitos} de {n}.** Cuenta sólo quien completó sus dos partes sin ayuda.");
        t.AppendLine();
        t.AppendLine("| Participante | Parte | Resultado | Tiempo | Ayuda |");
        t.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var s in sesiones.OrderBy(s => s.Participante).ThenBy(s => Array.IndexOf(partes, s.Parte)))
            t.AppendLine($"| {s.Participante} | {s.Parte} | {s.Resultado} | {Vacio(s.Tiempo)} | {Vacio(s.Ayuda)} |");
        t.AppendLine();
        t.AppendLine("Por parte: " + string.Join("; ", partes.Select(p =>
        {
            var (e, m) = Reglas.TasaDeExito(sesiones, p);
            return $"{p}, {e} de {m}";
        })) + ".");
        t.AppendLine();
        t.AppendLine("## 3. Lo que se observó");
        t.AppendLine();
        var observados = defectos.Where(d => d.Origen.StartsWith("usabilidad", StringComparison.Ordinal)).ToList();
        if (observados.Count == 0)
        {
            t.AppendLine("Ninguna observación registrada.");
        }
        else
        {
            t.AppendLine("| Id | Participante | Pantalla | Lo observado | Traza | Severidad | Estado |");
            t.AppendLine("| --- | --- | --- | --- | --- | --- | --- |");
            foreach (var d in observados)
                t.AppendLine($"| {d.Id} | {d.Origen["usabilidad ".Length..]} | `{d.Pantalla}` | {d.Obtenido} | {d.Traza} | {d.Severidad} | {d.Estado} |");
        }
        t.AppendLine();
        t.AppendLine("## 4. Defectos abiertos, de todos los orígenes");
        t.AppendLine();
        t.AppendLine("| Severidad | Abiertos o corregidos sin cerrar | Cerrados | Rechazados |");
        t.AppendLine("| --- | --- | --- | --- |");
        foreach (var s in Reglas.Severidades)
        {
            var de = defectos.Where(d => d.Severidad == s).ToList();
            t.AppendLine($"| {s} | {de.Count(d => d.Estado is "abierto" or "corregido")} | {de.Count(d => d.Estado == "cerrado")} | {de.Count(d => d.Estado == "rechazado")} |");
        }
        t.AppendLine();
        t.AppendLine("Cuántos abiertos admite la salida lo dice el criterio de salida del plan de pruebas, no este informe. " +
                     "El detalle de cada uno está en `Registro-De-Defectos.md`.");
        t.AppendLine();
        t.AppendLine("## 5. Lo que este informe no dice");
        t.AppendLine();
        t.AppendLine($"- Cuántas personas podrían completar la tarea: con {n} participante{(n == 1 ? "" : "s")}, dice lo que " +
                     $"pasó con {(n == 1 ? "esa persona" : "esas personas")}, no más.");
        t.AppendLine("- Si la pantalla gusta: la satisfacción (SUS) es opcional y va aparte, con su fuente.");
        t.AppendLine("- Si las reglas se cumplen: eso lo dice el informe de aceptación.");
        t.AppendLine();
        t.AppendLine("## 6. Conformidad");
        t.AppendLine();
        t.AppendLine("| Quién | Papel | Fecha | Firma |");
        t.AppendLine("| --- | --- | --- | --- |");
        t.AppendLine("| | Condujo la sesión | | |");
        t.AppendLine("| | Observó y registró | | |");
        return t.ToString();
    }

    private static string Vacio(string valor) => valor == "" ? "—" : valor;
}
