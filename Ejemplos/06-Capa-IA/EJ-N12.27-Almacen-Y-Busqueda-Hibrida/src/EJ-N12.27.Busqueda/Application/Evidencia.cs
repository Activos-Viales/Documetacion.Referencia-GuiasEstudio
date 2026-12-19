namespace Inspeccion.Busqueda.Application;

/// <summary>
/// La evidencia, antes de fusionar. La fusión siempre tiene un primer puesto, aunque nada del corpus conteste: por
/// eso a cada lista se le exige evidencia antes. Es evidencia lo que pasa el umbral de coseno o lo que comparte
/// términos (guía de la capa de IA de Lab-Documentos, §8.8). Sin evidencia en ninguna lista, la búsqueda devuelve vacío, y el «No sé» de T-N12.4.3 es
/// el camino previsto.
/// El umbral es sobre el coseno, que tiene escala; nunca sobre el puntaje fusionado, que es ordinal.
/// El umbral de coseno está sin calibrar: se declara y se muestra junto con los cosenos que da cada pregunta.
/// </summary>
public static class Evidencia
{
    /// <summary>Lo que queda de cada lista: los que comparten términos y los que llegan al umbral de coseno.</summary>
    public static (IReadOnlyList<Puntuado> PorTerminos, IReadOnlyList<Puntuado> PorCoseno) Exigir(
        IReadOnlyList<Puntuado> porTerminos, IReadOnlyList<Puntuado> porCoseno, double umbralCoseno) =>
        (porTerminos.Where(p => p.Puntaje > 0).ToList(), porCoseno.Where(p => p.Puntaje >= umbralCoseno).ToList());

    /// <summary>
    /// El paso común de todo buscador que fusiona en el código: exige evidencia a las dos listas y fusiona lo que
    /// queda. <paramref name="porCoseno"/> llega completa (para medir) y sale completa en el resultado.
    /// </summary>
    public static ResultadoDeBusqueda Fusionar(
        IReadOnlyList<Puntuado> porTerminos, IReadOnlyList<Puntuado> porCoseno, double umbralCoseno, FusionRrf fusion,
        int k, bool soloTerminos, string? motivo = null)
    {
        var (terminos, coseno) = Exigir(porTerminos, porCoseno, umbralCoseno);
        return new ResultadoDeBusqueda(fusion.Fusionar([terminos, coseno], k), terminos, porCoseno, soloTerminos, motivo);
    }
}
