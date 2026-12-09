namespace Registro;

/// <summary>Lee los .psv: una fila por línea, columnas separadas por «|»; las líneas vacías y las que empiezan con # no cuentan.</summary>
public static class Archivos
{
    public static IEnumerable<string[]> Filas(string ruta, int columnas) =>
        File.ReadAllLines(ruta)
            .Where(l => l.Trim() != "" && !l.TrimStart().StartsWith('#'))
            .Select(l => l.Split('|').Select(c => c.Trim()).ToArray())
            .Select(c => c.Length >= columnas ? c[..columnas] : [.. c, .. Enumerable.Repeat("", columnas - c.Length)]);

    public static List<Sesion> Sesiones(string ruta) =>
        Filas(ruta, 5).Select(f => new Sesion(f[0], f[1], f[2], f[3], f[4])).ToList();

    public static List<Defecto> Defectos(string ruta) =>
        Filas(ruta, 13).Select(f => new Defecto(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], f[8], f[9], f[10], f[11], f[12])).ToList();

    /// <summary>Los criterios de criterios.psv (columna 2) y los casos de matriz.psv (columna 2) por criterio (columna 1), de EJ-N5.9.</summary>
    public static Matriz Matriz(string criterios, string matriz)
    {
        var ids = Filas(criterios, 3).Select(f => f[1]).ToHashSet();
        var casos = Filas(matriz, 2)
            .GroupBy(f => f[0])
            .ToDictionary(g => g.Key, g => (IReadOnlySet<string>)g.Select(f => f[1]).ToHashSet());
        return new Matriz(ids, casos);
    }
}
