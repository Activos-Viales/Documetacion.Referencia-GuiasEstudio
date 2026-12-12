namespace Tramos.Panel.Tests;

/// <summary>Dónde está el código del panel, para las pruebas que leen sus archivos.</summary>
internal static class Fuentes
{
    public static DirectoryInfo Panel()
    {
        var carpeta = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null)
        {
            var src = new DirectoryInfo(Path.Combine(carpeta.FullName, "src"));
            var panel = src.Exists ? src.GetDirectories("*.Tramos.Panel").FirstOrDefault() : null;
            if (panel is not null) return panel;
            carpeta = carpeta.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró src/*.Tramos.Panel subiendo desde la carpeta de la prueba.");
    }

    /// <summary>Los archivos del panel con su ruta relativa, sin bin ni obj.</summary>
    public static IEnumerable<(string Ruta, string[] Lineas)> Archivos(string patron)
    {
        var panel = Panel();
        return panel.GetFiles(patron, SearchOption.AllDirectories)
            .Where(f => !f.FullName.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                     && !f.FullName.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .OrderBy(f => f.FullName, StringComparer.Ordinal)
            .Select(f => (Path.GetRelativePath(panel.FullName, f.FullName), File.ReadAllLines(f.FullName)));
    }
}
