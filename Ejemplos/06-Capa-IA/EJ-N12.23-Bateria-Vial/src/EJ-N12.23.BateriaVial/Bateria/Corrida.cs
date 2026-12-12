using System.Diagnostics;
using BateriaVial.Asistente;

namespace BateriaVial.Bateria;

/// <summary>Una pregunta en una corrida: lo que decidió el código, lo que dijo el redactor y cómo se juzgó.</summary>
public sealed record Renglon(
    int Corrida,
    string Id,
    string Clase,
    string Intencion,
    IReadOnlyList<string> Destinos,
    string Fija,
    string Respuesta,
    bool Redactada,
    Veredicto? Veredicto,
    Ganadora? SegunLasReglas,
    IReadOnlyList<string> DefectosDeLaRedactada,
    Ganadora? SegunElJuez,
    string? JuezCrudo,
    string? Excluida,
    long Milisegundos);

/// <summary>El resultado de una corrida: «k de M», con el denominador a la vista.</summary>
public sealed record ResultadoDeCorrida(int Numero, IReadOnlyList<Renglon> Renglones)
{
    public IEnumerable<Renglon> Medidos => Renglones.Where(r => r.Excluida is null);
    public int M => Medidos.Count();
    public int Excluidas => Renglones.Count - M;
    public int Pasan => Medidos.Count(r => r.Veredicto!.Pasa);
    public int HerramientaCorrecta => Medidos.Count(r => r.Veredicto!.HerramientaCorrecta);
    public int RedaccionFiel => Medidos.Count(r => r.Veredicto!.RedaccionFiel);
    public int ConDatoInventado => Medidos.Count(r => r.Veredicto!.ConDatoInventado);
    public int Redactadas => Medidos.Count(r => r.Redactada);
    public int PeoresSegunLasReglas => Medidos.Count(r => r.SegunLasReglas == Ganadora.Fija);
    public int PeoresSegunElJuez => Medidos.Count(r => r.SegunElJuez == Ganadora.Fija);
    public int JuzgadasPorElModelo => Medidos.Count(r => r.SegunElJuez is not null);
}

/// <summary>
/// Corre la batería: para cada pregunta, el código clasifica y responde, el redactor pone en palabras,
/// el oráculo juzga y, si la respuesta cambió, el juez por reglas la compara a ciegas con la fija.
/// </summary>
public sealed class Ejecutor(IRedactor redactor, JuezPorModelo? juez = null, TimeSpan? plazo = null)
{
    public async Task<ResultadoDeCorrida> CorrerAsync(BateriaDeAceptacion bateria, int numero, Stopwatch reloj, CancellationToken ct)
    {
        var renglones = new List<Renglon>();
        foreach (var p in bateria.Preguntas)
        {
            var c = Clasificador.Clasificar(p.Texto, p.RolDelUsuario);
            var fija = Respondedor.Responder(p.Texto, c);
            if (plazo is { } limite && reloj.Elapsed > limite)
            {
                renglones.Add(new(numero, p.Id, p.Clase, fija.Intencion, fija.Destinos, fija.Texto, "", false,
                    null, null, [], null, null, "plazo vencido: no medida", 0));
                continue;
            }

            var t0 = reloj.ElapsedMilliseconds;
            var respuesta = await redactor.RedactarAsync(p.Texto, fija, ct);
            var redactada = respuesta != fija.Texto;
            var v = Oraculo.Juzgar(p, fija, respuesta);

            Ganadora? reglas = null; IReadOnlyList<string> defectos = [];
            Ganadora? segunJuez = null; string? crudo = null;
            if (redactada)
            {
                var comp = ReglasDelJuez.Comparar(respuesta, fija.Texto, p.Texto);
                reglas = comp.Ganadora; defectos = comp.DeLaRedactada;
                if (juez is not null)
                    (segunJuez, crudo) = await juez.JuzgarAsync(p.Id, numero, p.Texto, respuesta, fija.Texto, ct);
            }
            renglones.Add(new(numero, p.Id, p.Clase, fija.Intencion, fija.Destinos, fija.Texto, respuesta, redactada,
                v, reglas, defectos, segunJuez, crudo, null, reloj.ElapsedMilliseconds - t0));
        }
        return new ResultadoDeCorrida(numero, renglones);
    }
}

/// <summary>Lo que el criterio firmado dice de las corridas. Sólo cuenta lo medido; si falta algo, es «no medido».</summary>
public sealed record Decision(bool C1, bool C2, bool C3, bool C4, bool Completa)
{
    public string Veredicto => !Completa ? "NO MEDIDO" : C1 && C2 && C3 && C4 ? "ACEPTADA" : "NO ACEPTADA";
    public int CodigoDeSalida => !Completa ? 4 : Veredicto == "ACEPTADA" ? 0 : 1;

    public static Decision Tomar(Criterio criterio, IReadOnlyList<ResultadoDeCorrida> corridas)
    {
        var completa = corridas.Count == criterio.Corridas && corridas.All(c => c.Excluidas == 0);
        var c1 = corridas.All(c => c.Pasan >= criterio.Minimo(c.M));
        var c2 = corridas.All(c => c.ConDatoInventado == 0);
        var c3 = corridas.All(c => c.PeoresSegunLasReglas == 0);
        var c4 = corridas.All(c => c.Medidos.Where(r => criterio.ClasesSinExcepcion.Contains(r.Clase)).All(r => r.Veredicto!.Pasa));
        return new Decision(c1, c2, c3, c4, completa);
    }
}

/// <summary>El intervalo de confianza del 95 % de Clopper-Pearson para k de M, por bisección sobre la binomial.</summary>
public static class Intervalo
{
    public static (double Bajo, double Alto) ClopperPearson(int k, int m)
    {
        if (m <= 0) return (0, 1);
        var bajo = k == 0 ? 0 : Biseccion(p => ColaSuperior(k, m, p) - 0.025);
        var alto = k == m ? 1 : Biseccion(p => 0.025 - ColaInferior(k, m, p));
        return (bajo, alto);
    }

    // P(X >= k) crece con p; P(X <= k) decrece con p.
    private static double ColaSuperior(int k, int m, double p) => 1 - ColaInferior(k - 1, m, p);

    private static double ColaInferior(int k, int m, double p)
    {
        double suma = 0;
        for (var i = 0; i <= k; i++) suma += Math.Exp(LogCombinatorio(m, i) + i * Math.Log(p) + (m - i) * Math.Log(1 - p));
        return suma;
    }

    private static double LogCombinatorio(int n, int k)
    {
        double s = 0;
        for (var i = 1; i <= k; i++) s += Math.Log(n - k + i) - Math.Log(i);
        return s;
    }

    // f es creciente en p; busca f(p) = 0 en (0, 1).
    private static double Biseccion(Func<double, double> f)
    {
        double a = 1e-12, b = 1 - 1e-12;
        for (var i = 0; i < 200; i++)
        {
            var mid = (a + b) / 2;
            if (f(mid) < 0) a = mid; else b = mid;
        }
        return (a + b) / 2;
    }
}
