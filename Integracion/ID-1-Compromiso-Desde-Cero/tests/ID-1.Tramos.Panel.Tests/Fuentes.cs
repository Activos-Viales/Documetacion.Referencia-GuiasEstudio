namespace Tramos.Panel.Tests;

/// <summary>
/// Dónde está el código del panel, para las pruebas que leen sus archivos (HojaTests). En EJ-N4.20 es una carpeta;
/// en ID-1 son tres, las mismas que compila ID-1.Tramos.Panel.csproj: la propia, la de EJ-N4.20 sin lo que ID-1
/// reemplaza, y los tres archivos que toma de EJ-N4.11. Si el .csproj cambia, esta lista cambia con él.
/// </summary>
internal static class Fuentes
{
    private const string PanelA = "Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel";
    private const string PanelB = "Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel";

    /// <summary>Lo de EJ-N4.20 que ID-1 no compila: lo reemplazan sus propios archivos.</summary>
    private static readonly string[] Reemplazados =
        ["Program.cs", "Components/App.razor", "Components/_Imports.razor", "Components/Pages/ListaDeBacheos.razor"];

    /// <summary>Lo único que ID-1 toma de EJ-N4.11.</summary>
    private static readonly string[] DeB =
        ["Api/ClienteDeBacheos.cs", "Components/Pages/AltaDeBacheo.razor", "Components/Formularios/FormularioDeBacheo.razor"];

    /// <summary>La carpeta de ID-1, subiendo desde la de la prueba hasta la que tiene src/ID-1.Tramos.Panel.</summary>
    private static DirectoryInfo Id1()
    {
        var carpeta = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null && !Directory.Exists(Path.Combine(carpeta.FullName, "src", "ID-1.Tramos.Panel")))
            carpeta = carpeta.Parent;
        return carpeta ?? throw new DirectoryNotFoundException("No se encontró src/ID-1.Tramos.Panel subiendo desde la prueba.");
    }

    /// <summary>Los archivos del panel que se compilan, con su ruta relativa (y su origen), sin bin ni obj.</summary>
    public static IEnumerable<(string Ruta, string[] Lineas)> Archivos(string patron)
    {
        var id1 = Id1();
        var raiz = id1.Parent!.Parent!.FullName;
        var propia = new DirectoryInfo(Path.Combine(id1.FullName, "src", "ID-1.Tramos.Panel"));
        var a = new DirectoryInfo(Path.Combine(raiz, PanelA));
        var b = new DirectoryInfo(Path.Combine(raiz, PanelB));

        var archivos = De(propia, patron).Select(r => ("ID-1/" + r, Path.Combine(propia.FullName, r)))
            .Concat(De(a, patron).Where(r => !Reemplazados.Contains(r)).Select(r => ("EJ-N4.20/" + r, Path.Combine(a.FullName, r))))
            .Concat(De(b, patron).Where(r => DeB.Contains(r)).Select(r => ("EJ-N4.11/" + r, Path.Combine(b.FullName, r))));

        return archivos.OrderBy(x => x.Item1, StringComparer.Ordinal).Select(x => (x.Item1, File.ReadAllLines(x.Item2)));
    }

    private static IEnumerable<string> De(DirectoryInfo carpeta, string patron) =>
        carpeta.GetFiles(patron, SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(carpeta.FullName, f.FullName).Replace(Path.DirectorySeparatorChar, '/'))
            .Where(r => !r.StartsWith("bin/", StringComparison.Ordinal) && !r.StartsWith("obj/", StringComparison.Ordinal));
}
