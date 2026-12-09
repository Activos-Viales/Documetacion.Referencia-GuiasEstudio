using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Componentes.Tests;

/// <summary>
/// El criterio de admisión de la biblioteca de componentes, comprobable: cero ProjectReference y
/// ninguna palabra del dominio en sus fuentes. El compilador no lo ve: una referencia que no forma
/// ciclo compila igual. Se mira el .csproj, no lo compilado, porque el compilador sólo nombra en el
/// ensamblado lo que el código usa: una referencia sin uso pasaría.
/// </summary>
public class AdmisionTests
{
    private static readonly Regex VocabularioDelDominio =
        new(@"\b(tramos?|bacheos?|rutas?|zonas?|progresivas?)\b", RegexOptions.IgnoreCase);

    private static string CarpetaDeLaBiblioteca()
    {
        var carpeta = new DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null && !File.Exists(Path.Combine(carpeta.FullName, "EJ-N4.13-Biblioteca-Razor.slnx")))
            carpeta = carpeta.Parent;
        Assert.That(carpeta, Is.Not.Null, "no se encontró la carpeta del ejemplo");
        return Path.Combine(carpeta!.FullName, "src", "EJ-N4.13.Componentes");
    }

    [Test]
    public void La_biblioteca_no_referencia_ningun_proyecto()
    {
        var csproj = XDocument.Load(Path.Combine(CarpetaDeLaBiblioteca(), "EJ-N4.13.Componentes.csproj"));
        var referencias = csproj.Descendants("ProjectReference")
            .Select(r => (string?)r.Attribute("Include"));

        Assert.That(referencias, Is.Empty);
    }

    [Test]
    public void La_biblioteca_no_nombra_el_dominio()
    {
        var carpeta = CarpetaDeLaBiblioteca();
        var hallazgos = Directory.EnumerateFiles(carpeta, "*.*", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(f => f.EndsWith(".razor") || f.EndsWith(".cs") || f.EndsWith(".css"))
            .SelectMany(f => File.ReadLines(f).Select((linea, i) => (f, i, linea)))
            .Where(x => VocabularioDelDominio.IsMatch(x.linea))
            .Select(x => $"{Path.GetRelativePath(carpeta, x.f)}:{x.i + 1}: {x.linea.Trim()}");

        Assert.That(hallazgos, Is.Empty);
    }
}
