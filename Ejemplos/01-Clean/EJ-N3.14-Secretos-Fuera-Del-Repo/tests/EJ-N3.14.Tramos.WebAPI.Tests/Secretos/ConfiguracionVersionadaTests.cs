using System.Text.Json;

namespace Tramos.WebAPI.Tests.Secretos;

/// <summary>
/// Lo que entra al repositorio no tiene secretos: ninguna cadena de conexión, clave o contraseña en los archivos de
/// configuración de src/. Es lo que vería quien clona el repositorio en otra computadora. No pide base.
/// </summary>
public class ConfiguracionVersionadaTests
{
    // Las palabras que delatan un secreto en el nombre de una clave de la configuración.
    private static readonly string[] NombresDeSecreto = ["ConnectionStrings", "Clave", "Password", "Secret"];

    [Test]
    public void Ningun_appsettings_de_src_tiene_secretos()
    {
        var archivos = ArchivosDeConfiguracion().ToList();
        var hallazgos = new List<string>();

        foreach (var archivo in archivos)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(archivo.FullName));
            foreach (var (clave, valor) in Aplanar(json.RootElement, ""))
            {
                var nombreDelata = NombresDeSecreto.Any(n => clave.Contains(n, StringComparison.OrdinalIgnoreCase));
                var valorDelata = valor.Contains("Password=", StringComparison.OrdinalIgnoreCase);
                if (nombreDelata || valorDelata)
                    hallazgos.Add($"{Path.GetRelativePath(Raiz().FullName, archivo.FullName)}: {clave}");
            }
        }

        TestContext.Out.WriteLine($"Archivos revisados: {archivos.Count}");
        foreach (var archivo in archivos)
            TestContext.Out.WriteLine($"  {Path.GetRelativePath(Raiz().FullName, archivo.FullName)}");
        foreach (var hallazgo in hallazgos)
            TestContext.Out.WriteLine($"Secreto en la configuración versionada: {hallazgo}");

        Assert.That(archivos, Is.Not.Empty, "no se encontró ningún appsettings en src/");
        Assert.That(hallazgos, Is.Empty);
    }

    /// <summary>Cada valor del JSON con su clave completa, con «:» entre secciones, como la lee la configuración.</summary>
    private static IEnumerable<(string Clave, string Valor)> Aplanar(JsonElement elemento, string prefijo)
    {
        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var propiedad in elemento.EnumerateObject())
            {
                var clave = prefijo == "" ? propiedad.Name : $"{prefijo}:{propiedad.Name}";
                foreach (var par in Aplanar(propiedad.Value, clave))
                    yield return par;
            }
        }
        else
        {
            yield return (prefijo, elemento.ToString());
        }
    }

    /// <summary>Los appsettings*.json de los proyectos de src/, sin bin ni obj.</summary>
    private static IEnumerable<FileInfo> ArchivosDeConfiguracion() =>
        new DirectoryInfo(Path.Combine(Raiz().FullName, "src"))
            .GetFiles("appsettings*.json", SearchOption.AllDirectories)
            .Where(f => !f.FullName.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                     && !f.FullName.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .OrderBy(f => f.FullName, StringComparer.Ordinal);

    /// <summary>La carpeta del ejemplo: la primera, subiendo desde la de la prueba, que tiene src/.</summary>
    private static DirectoryInfo Raiz()
    {
        var carpeta = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null && !Directory.Exists(Path.Combine(carpeta.FullName, "src")))
            carpeta = carpeta.Parent;
        return carpeta ?? throw new DirectoryNotFoundException("No se encontró src/ subiendo desde la carpeta de la prueba.");
    }
}
