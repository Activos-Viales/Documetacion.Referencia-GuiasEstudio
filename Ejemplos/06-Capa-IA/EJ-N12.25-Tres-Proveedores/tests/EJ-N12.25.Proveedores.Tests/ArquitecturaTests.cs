using System.Reflection;
using System.Text.RegularExpressions;

namespace Tramos.Proveedores.Tests;

/// <summary>Un solo archivo nombra los adaptadores; el programa no conoce ningún proveedor.</summary>
public class ArquitecturaTests
{
    private static readonly Regex Adaptadores = new(@"\b(OllamaApiClient|OpenAI\.Chat\.ChatClient|AnthropicClient|ClienteGuionado)\b");

    private static string CarpetaDelEjemplo()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null && !dir.EnumerateFiles("*.slnx").Any()) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("No encontré la carpeta del ejemplo (la del .slnx).");
    }

    [Test]
    public void SoloLaRaiz_NombraLosAdaptadores()
    {
        var src = Path.Combine(CarpetaDelEjemplo(), "src");
        var conAdaptadores = Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(f => Adaptadores.IsMatch(File.ReadAllText(f)))
            .Select(f => Path.GetRelativePath(src, f))
            .ToList();

        TestContext.Out.WriteLine(string.Join(Environment.NewLine, conAdaptadores));
        Assert.That(conAdaptadores, Is.EqualTo(new[] { Path.Combine("EJ-N12.25.Proveedores", "RaizDeIA.cs") }));
    }

    [Test]
    public void ElPrograma_NoReferenciaNingunProveedor()
    {
        var referencias = Assembly.Load("Tramos.Proponer").GetReferencedAssemblies().Select(a => a.Name).ToList();

        Assert.That(referencias, Has.None.StartsWith("OllamaSharp").And.None.StartsWith("OpenAI").And.None.StartsWith("Anthropic"));
    }
}
