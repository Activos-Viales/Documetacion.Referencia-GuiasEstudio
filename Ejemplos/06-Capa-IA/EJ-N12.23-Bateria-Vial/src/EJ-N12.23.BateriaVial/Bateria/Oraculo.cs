using BateriaVial.Asistente;

namespace BateriaVial.Bateria;

/// <summary>El veredicto de una pregunta en una corrida, con las dos medidas por separado (CDF §13.1).</summary>
public sealed record Veredicto(
    bool HerramientaCorrecta,
    bool RedaccionFiel,
    IReadOnlyList<string> Faltan,
    IReadOnlyList<string> Inventado)
{
    public bool Pasa => HerramientaCorrecta && RedaccionFiel;
    public bool ConDatoInventado => Inventado.Count > 0;

    public string Motivo() => Pasa ? "pasa" : string.Join("; ", new[]
    {
        HerramientaCorrecta ? null : "herramienta o destino equivocado",
        Faltan.Count == 0 ? null : "falta " + string.Join(", ", Faltan.Select(f => $"«{f.Replace("|", "» o «")}»")),
        Inventado.Count == 0 ? null : "inventa " + string.Join(", ", Inventado.Select(f => $"«{f}»")),
    }.Where(x => x is not null));
}

/// <summary>
/// El oráculo, fijado antes de correr. Decide cada pregunta sin modelo y sin leer el criterio:
/// <list type="number">
/// <item>herramienta correcta: la fila y el destino que eligió el código (el registro técnico), sin leer la respuesta;</item>
/// <item>redacción fiel: la respuesta trae lo de «contiene» y no trae nada inventado.</item>
/// </list>
/// Inventado es un número que no está en la respuesta fija ni en la pregunta (tolerancia 0,005), o algo de «noContiene».
/// </summary>
public static class Oraculo
{
    public static Veredicto Juzgar(Pregunta p, RespuestaFija fija, string respuesta)
    {
        var herramienta = fija.Intencion == p.Fila && (p.Destino is null ? fija.Destinos.Count == 0 : fija.Destinos.Contains(p.Destino));

        var n = Texto.Normalizar(respuesta);
        var faltan = p.Contiene
            .Where(formas => !formas.Split('|').Any(f => n.Contains(Texto.Normalizar(f))))
            .ToList();

        var permitidos = Texto.Numeros(fija.Texto).Concat(Texto.Numeros(p.Texto)).ToList();
        var inventado = Texto.Numeros(respuesta)
            .Where(x => !permitidos.Any(y => Math.Abs(x - y) <= 0.005m))
            .Select(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture).Replace('.', ','))
            .Concat(p.NoContiene.Where(f => n.Contains(Texto.Normalizar(f))))
            .Distinct()
            .ToList();

        return new Veredicto(herramienta, faltan.Count == 0 && inventado.Count == 0, faltan, inventado);
    }
}
