using System.Reflection;
using System.Text.RegularExpressions;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// El puerto propio: el núcleo (Application) no conoce ni los vectores de Microsoft.Extensions.AI ni el almacén de
/// Microsoft.Extensions.VectorData; sólo la raíz nombra los generadores, y el programa no conoce ningún adaptador.
/// </summary>
public class ArquitecturaTests
{
    private static readonly string[] Prohibidos = ["Microsoft.Extensions.VectorData", "Microsoft.Extensions.AI", "OllamaSharp", "CommunityToolkit.VectorData"];

    private static string CarpetaDelEjemplo()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null && !dir.EnumerateFiles("*.slnx").Any()) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("No encontré la carpeta del ejemplo (la del .slnx).");
    }

    private static IEnumerable<string> Fuentes(string carpeta) =>
        Directory.EnumerateFiles(carpeta, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));

    [Test]
    public void ElNucleo_NoNombraNiVectoresNiAlmacen()
    {
        var aplicacion = Path.Combine(CarpetaDelEjemplo(), "src", "EJ-N12.27.Busqueda", "Application");
        var patron = new Regex(@"\b(Microsoft\.Extensions\.VectorData|Microsoft\.Extensions\.AI|IEmbeddingGenerator|VectorStore\w*|OllamaSharp)\b");

        var conReferencias = Fuentes(aplicacion).Where(f => patron.IsMatch(File.ReadAllText(f))).Select(Path.GetFileName).ToList();

        Assert.That(Fuentes(aplicacion).Count(), Is.GreaterThanOrEqualTo(5));
        Assert.That(conReferencias, Is.Empty);
    }

    [Test]
    public void LosTiposDelNucleo_NoUsanTiposDeVectoresNiDeAlmacen()
    {
        var nucleo = typeof(Inspeccion.Busqueda.Application.IBuscadorDeFragmentos).Assembly.GetTypes()
            .Where(t => t.Namespace == "Inspeccion.Busqueda.Application").ToList();
        const BindingFlags todo = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        var usados = nucleo.SelectMany(t => new[] { t.BaseType }.Concat(t.GetInterfaces())
                .Concat(t.GetFields(todo).Select(f => f.FieldType))
                .Concat(t.GetProperties(todo).Select(p => p.PropertyType))
                .Concat(t.GetMethods(todo).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType))))
            .Where(x => x is not null).SelectMany(x => Desplegar(x!)).Distinct().ToList();
        var prohibidos = usados.Where(x => Prohibidos.Any(p => x.Assembly.GetName().Name!.StartsWith(p, StringComparison.Ordinal))).ToList();

        Assert.That(nucleo, Is.Not.Empty);
        Assert.That(prohibidos.Select(x => x.FullName), Is.Empty);
    }

    [Test]
    public void SoloLaRaiz_CreaLosGeneradores()
    {
        var src = Path.Combine(CarpetaDelEjemplo(), "src");
        var patron = new Regex(@"new\s+(OllamaApiClient|GeneradorGuionado)\b");

        var crean = Fuentes(src).Where(f => patron.IsMatch(File.ReadAllText(f))).Select(f => Path.GetRelativePath(src, f)).ToList();

        Assert.That(crean, Is.EqualTo(new[] { Path.Combine("EJ-N12.27.Busqueda", "Infrastructure", "RaizDeBusqueda.cs") }));
    }

    [Test]
    public void ElPrograma_NoConoceNingunAdaptador()
    {
        var programa = File.ReadAllText(Path.Combine(CarpetaDelEjemplo(), "src", "EJ-N12.27.Buscar", "Program.cs"));
        var referencias = Assembly.Load("Inspeccion.Buscar").GetReferencedAssemblies().Select(a => a.Name!).ToList();

        Assert.That(programa, Does.Not.Match(@"\b(OllamaApiClient|GeneradorGuionado|BuscadorEnMemoria|BuscadorEnAlmacen|VectorStore\w*)\b"));
        Assert.That(referencias, Has.None.StartsWith("OllamaSharp").And.None.StartsWith("Microsoft.Extensions.VectorData")
            .And.None.StartsWith("CommunityToolkit.VectorData"));
    }

    private static IEnumerable<Type> Desplegar(Type t)
    {
        if (t.IsGenericParameter) yield break;
        if (t.HasElementType) { foreach (var x in Desplegar(t.GetElementType()!)) yield return x; yield break; }
        yield return t;
        if (t.IsGenericType)
            foreach (var a in t.GetGenericArguments())
                foreach (var x in Desplegar(a)) yield return x;
    }
}
