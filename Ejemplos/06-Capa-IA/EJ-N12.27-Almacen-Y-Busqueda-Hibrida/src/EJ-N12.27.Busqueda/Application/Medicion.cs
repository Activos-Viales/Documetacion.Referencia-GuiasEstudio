using System.Text.Json;
using System.Text.Json.Serialization;

namespace Inspeccion.Busqueda.Application;

/// <summary>Una pregunta del conjunto de oro. <see cref="Tipo"/>: «termino», «significado» o «no-respondible».</summary>
public sealed record PreguntaDeOro(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("nivel")] int Nivel,
    [property: JsonPropertyName("texto")] string Texto,
    [property: JsonPropertyName("relevantes")] IReadOnlyList<string> Relevantes)
{
    public bool EsRespondible => Tipo != ConjuntoDeOro.NoRespondible;
}

/// <summary>El conjunto de oro, fijado antes de correr (oro/oro.v1.json).</summary>
public sealed record ConjuntoDeOro(
    [property: JsonPropertyName("rotulo")] string Rotulo,
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("preguntas")] IReadOnlyList<PreguntaDeOro> Preguntas)
{
    public const string Termino = "termino";
    public const string Significado = "significado";
    public const string NoRespondible = "no-respondible";

    public static ConjuntoDeOro Leer(string json) =>
        JsonSerializer.Deserialize<ConjuntoDeOro>(json) ?? throw new InvalidDataException("El conjunto de oro está vacío.");
}

/// <summary>
/// La medición de la recuperación, sin generar nada (continúa la de T-N12.4.3): tasa de acierto en k y MRR de cada
/// lista contra el mismo oro, frente al azar, desagregadas por tipo de pregunta. Las no respondibles se cuentan aparte,
/// como vacíos correctos, y nunca solas: una búsqueda que siempre devuelve vacío las acierta todas.
/// Una ventaja entre dos listas se afirma sólo con la regla pareada, sobre las mismas preguntas.
/// </summary>
public static class Medicion
{
    /// <summary>El puesto (desde 1) del primer fragmento relevante de la lista, o null si no está.</summary>
    public static int? PuestoDelPrimerRelevante(IReadOnlyList<Puntuado> lista, IReadOnlyCollection<string> relevantes)
    {
        for (var i = 0; i < lista.Count; i++)
        {
            if (relevantes.Contains(lista[i].Id)) return i + 1;
        }
        return null;
    }

    /// <summary>¿Hay algún relevante entre los k primeros?</summary>
    public static bool Acierta(int? puesto, int k) => puesto is { } p && p <= k;

    /// <summary>La fracción de preguntas con algún relevante entre los k primeros (hit rate@k).</summary>
    public static double TasaDeAcierto(IReadOnlyCollection<int?> puestos, int k) =>
        puestos.Count == 0 ? 0 : puestos.Count(p => Acierta(p, k)) / (double)puestos.Count;

    /// <summary>El promedio del rango recíproco del primer relevante (0 si no está).</summary>
    public static double Mrr(IReadOnlyCollection<int?> puestos) =>
        puestos.Count == 0 ? 0 : puestos.Sum(p => p is { } x ? 1.0 / x : 0) / puestos.Count;

    /// <summary>
    /// Lo que se espera del azar para una pregunta con un relevante entre <paramref name="n"/> fragmentos que se
    /// pueden leer: hit@k = k / n y MRR = (1 + 1/2 + … + 1/n) / n. Con 12 fragmentos da hit@1 = 1/12 y MRR ≈ 0,259.
    /// </summary>
    public static (double TasaDeAcierto, double Mrr) Azar(int n, int k)
    {
        if (n <= 0) return (0, 0);
        var armonico = 0.0;
        for (var i = 1; i <= n; i++) armonico += 1.0 / i;
        return (Math.Min(k, n) / (double)n, armonico / n);
    }

    /// <summary>
    /// La regla pareada: dos variantes sobre las mismas preguntas; se afirma una diferencia si la binomial exacta
    /// bilateral sobre los pares discordantes da p &lt; 0,05. Seis a favor y ninguno en contra dan 2 · 0,5⁶ = 0,031;
    /// siete contra uno, 0,070. Decide la p, no el conteo.
    /// </summary>
    public static ComparacionPareada Comparar(IReadOnlyList<bool> a, IReadOnlyList<bool> b)
    {
        if (a.Count != b.Count) throw new ArgumentException("Las dos variantes tienen que medirse sobre las mismas preguntas.");
        var aFavor = a.Zip(b).Count(x => x.First && !x.Second);
        var enContra = a.Zip(b).Count(x => !x.First && x.Second);
        return new ComparacionPareada(aFavor, enContra, PBinomialBilateral(aFavor, enContra));
    }

    /// <summary>p bilateral exacta de la binomial(n, 1/2) con n = a + b pares discordantes.</summary>
    public static double PBinomialBilateral(int a, int b)
    {
        var n = a + b;
        if (n == 0) return 1;
        var menor = Math.Min(a, b);
        var cola = 0.0;
        var combinatorio = 1.0; // C(n, 0)
        for (var i = 0; i <= menor; i++)
        {
            cola += combinatorio * Math.Pow(0.5, n);
            combinatorio = combinatorio * (n - i) / (i + 1);
        }
        return Math.Min(1, 2 * cola);
    }
}

/// <summary>El resultado de la regla pareada: cuántos pares discordantes van a favor de la primera variante y cuántos en contra.</summary>
public sealed record ComparacionPareada(int AFavor, int EnContra, double P)
{
    public const double Alfa = 0.05;

    public bool SeAfirma => P < Alfa;

    public override string ToString() =>
        $"{AFavor} a favor, {EnContra} en contra, p = {P.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)}"
        + (SeAfirma ? (AFavor > EnContra ? " → se afirma la ventaja" : " → se afirma la desventaja") : " → no se pudo afirmar");
}
