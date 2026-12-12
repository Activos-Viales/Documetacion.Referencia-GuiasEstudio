namespace Consola;

/// <summary>
/// Las pantallas que la consola reconoce: de cada una, el rótulo del chip de contexto y sus sugerencias. Lo arma el
/// panel. Una dirección que no está aquí no tiene chip: la consola no muestra un contexto que el servidor no validó.
/// </summary>
public sealed class PantallasDelPanel(IReadOnlyList<PantallasDelPanel.Pantalla> pantallas)
{
    /// <summary>Una sugerencia, con los roles que la ven (todos, si Roles es null).</summary>
    public sealed record Sugerencia(string Texto, IReadOnlyList<string>? Roles = null);

    /// <summary>La pantalla: el primer segmento de la dirección («tramos»; «» es el inicio), su rótulo y sus sugerencias.</summary>
    public sealed record Pantalla(string Segmento, string Rotulo, IReadOnlyList<Sugerencia> Sugerencias);

    public Pantalla? De(string rutaRelativa)
    {
        var segmento = rutaRelativa.Split('/', '?', '#')[0];
        return pantallas.FirstOrDefault(p => string.Equals(p.Segmento, segmento, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<string> SugerenciasPara(string rutaRelativa, string rol) =>
        (De(rutaRelativa)?.Sugerencias ?? [])
            .Where(s => s.Roles is null || s.Roles.Contains(rol))
            .Select(s => s.Texto)
            .ToList();
}
