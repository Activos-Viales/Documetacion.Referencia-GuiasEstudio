namespace Registro;

/// <summary>Una fila de sesiones.psv: cómo le fue a un participante en una parte de la tarea.</summary>
public sealed record Sesion(string Participante, string Parte, string Resultado, string Tiempo, string Ayuda);

/// <summary>Una fila de defectos.psv: un defecto, con lo que se vio, su traza y su solución.</summary>
public sealed record Defecto(
    string Id, string Fecha, string Origen, string Pantalla, string Pasos, string Esperado, string Obtenido,
    string Severidad, string Traza, string Estado, string Responsable, string Solucion, string Verificacion)
{
    /// <summary>Verdadero si el defecto rompe un criterio de aceptación (HC-x.y); falso si es una heurística.</summary>
    public bool TrazaUnCriterio => Traza.StartsWith("HC-", StringComparison.Ordinal);
}

/// <summary>Lo que el registro necesita de EJ-N5.9: qué criterios existen y qué casos los instrumentan.</summary>
public sealed record Matriz(IReadOnlySet<string> Criterios, IReadOnlyDictionary<string, IReadOnlySet<string>> CasosPorCriterio)
{
    public bool TieneCaso(string caso) => CasosPorCriterio.Values.Any(c => c.Contains(caso));
}

public static class Reglas
{
    public static readonly string[] Severidades = ["crítico", "mayor", "menor"];
    public static readonly string[] Estados = ["abierto", "corregido", "cerrado", "rechazado"];
    public static readonly string[] Resultados = ["sin ayuda", "con ayuda", "no completó"];

    /// <summary>
    /// Lo que no cumple el registro, un renglón por problema. Vacío si el registro está bien formado.
    /// No juzga si el defecto es real: juzga si quien lo lea puede volver a verlo, sabe qué rompe y sabe cómo se cerró.
    /// </summary>
    public static List<string> Validar(IReadOnlyList<Defecto> defectos, Matriz matriz)
    {
        var problemas = new List<string>();

        foreach (var repetido in defectos.GroupBy(d => d.Id).Where(g => g.Count() > 1))
            problemas.Add($"{repetido.Key}: el id está {repetido.Count()} veces");

        foreach (var d in defectos)
        {
            void Falta(string campo, string valor)
            {
                if (string.IsNullOrWhiteSpace(valor)) problemas.Add($"{d.Id}: falta {campo}");
            }

            Falta("la fecha", d.Fecha);
            Falta("el origen", d.Origen);
            Falta("la pantalla", d.Pantalla);
            Falta("los pasos para volver a verlo", d.Pasos);
            Falta("lo esperado", d.Esperado);
            Falta("lo obtenido", d.Obtenido);
            Falta("el responsable", d.Responsable);

            if (!Severidades.Contains(d.Severidad))
                problemas.Add($"{d.Id}: la severidad «{d.Severidad}» no es de la escala ({string.Join(", ", Severidades)})");
            if (!Estados.Contains(d.Estado))
                problemas.Add($"{d.Id}: el estado «{d.Estado}» no es uno de {string.Join(", ", Estados)}");

            // La traza: un criterio que exista, o una heurística de las diez.
            if (d.TrazaUnCriterio)
            {
                if (!matriz.Criterios.Contains(d.Traza))
                    problemas.Add($"{d.Id}: el criterio {d.Traza} no está en criterios.psv");
            }
            else if (!EsHeuristica(d.Traza))
            {
                problemas.Add($"{d.Id}: la traza «{d.Traza}» no es un criterio (HC-x.y) ni una heurística (heurística 1 a 10)");
            }

            // Lo corregido y lo rechazado dicen qué se hizo; lo cerrado, además, qué lo verifica.
            if (d.Estado is "corregido" or "cerrado" or "rechazado")
                Falta(d.Estado == "rechazado" ? "el motivo del rechazo" : "la solución", d.Solucion);

            if (d.Estado == "cerrado")
            {
                if (string.IsNullOrWhiteSpace(d.Verificacion))
                    problemas.Add($"{d.Id}: está cerrado sin lo que lo verifica (el caso TC- o la sesión Pn)");
                else if (d.TrazaUnCriterio && !matriz.TieneCaso(d.Verificacion))
                    problemas.Add($"{d.Id}: el caso {d.Verificacion} no está en la matriz");
                else if (d.TrazaUnCriterio && matriz.Criterios.Contains(d.Traza)
                         && !matriz.CasosPorCriterio.GetValueOrDefault(d.Traza, new HashSet<string>()).Contains(d.Verificacion))
                    problemas.Add($"{d.Id}: el caso {d.Verificacion} no instrumenta {d.Traza}");
            }
        }

        return problemas;
    }

    /// <summary>Lo que no cumple sesiones.psv: resultados fuera de los tres, y participantes a los que les falta una parte.</summary>
    public static List<string> ValidarSesiones(IReadOnlyList<Sesion> sesiones, IReadOnlyList<string> partes)
    {
        var problemas = new List<string>();
        foreach (var s in sesiones.Where(s => !Resultados.Contains(s.Resultado)))
            problemas.Add($"{s.Participante}, {s.Parte}: el resultado «{s.Resultado}» no es uno de {string.Join(", ", Resultados)}");
        foreach (var s in sesiones.Where(s => s.Resultado == "con ayuda" && string.IsNullOrWhiteSpace(s.Ayuda)))
            problemas.Add($"{s.Participante}, {s.Parte}: con ayuda, pero no dice qué se dijo");
        foreach (var p in sesiones.GroupBy(s => s.Participante))
            foreach (var parte in partes.Except(p.Select(s => s.Parte)))
                problemas.Add($"{p.Key}: falta la parte «{parte}»");
        return problemas;
    }

    /// <summary>
    /// La tasa de éxito de la tarea: participantes que completaron todas sus partes sin ayuda, sobre participantes.
    /// Se informa como «k de n», con el número de participantes al lado: con pocos, un porcentaje solo engaña.
    /// </summary>
    public static (int Exitos, int Participantes) TasaDeExito(IReadOnlyList<Sesion> sesiones)
    {
        var porParticipante = sesiones.GroupBy(s => s.Participante).ToList();
        var exitos = porParticipante.Count(p => p.All(s => s.Resultado == "sin ayuda"));
        return (exitos, porParticipante.Count);
    }

    /// <summary>La misma tasa, para una sola parte de la tarea.</summary>
    public static (int Exitos, int Participantes) TasaDeExito(IReadOnlyList<Sesion> sesiones, string parte) =>
        TasaDeExito(sesiones.Where(s => s.Parte == parte).ToList());

    public static bool EsHeuristica(string traza) =>
        traza.StartsWith("heurística ", StringComparison.Ordinal)
        && int.TryParse(traza["heurística ".Length..], out var n) && n is >= 1 and <= 10;
}
