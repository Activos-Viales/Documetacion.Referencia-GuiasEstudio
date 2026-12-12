using System.Text.Json;

namespace Tramos.Panel.Tests;

/// <summary>
/// La regla del panel: de los proyectos del caso, sólo puede conocer Contracts y la biblioteca de componentes
/// (Componentes, que no referencia ningún proyecto). Todo lo demás lo pide a la API por HTTP.
/// Se mira de dos maneras, porque cada una ve algo que la otra no ve. Las dos reconocen un proyecto por su tipo en el
/// grafo de dependencias, no por su nombre: un proyecto nuevo, se llame como se llame, rompe la regla hasta que alguien
/// lo suma a propósito a <see cref="Permitidos"/>.
/// </summary>
public class ReferenciasDelPanelTests
{
    /// <summary>Los únicos proyectos que el panel puede conocer.</summary>
    private static readonly string[] Permitidos = ["Tramos.Contracts", "Componentes"];

    /// <summary>
    /// Lo compilado: los ensamblados que el panel nombra en su metadato. El compilador sólo nombra los que el código
    /// usa de verdad, así que esta prueba no ve una referencia agregada que todavía nadie usa.
    /// </summary>
    [Test]
    public void El_panel_compilado_solo_nombra_lo_permitido()
    {
        var proyectos = EnsambladosDeLosProyectos();
        var nombrados = typeof(Tramos.Panel.Components.App).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(proyectos.Contains);

        Assert.That(nombrados, Is.SubsetOf(Permitidos));
    }

    /// <summary>
    /// Lo declarado: el grafo de dependencias que el SDK escribe al compilar en el archivo <c>.deps.json</c> de las
    /// pruebas. Ahí está cada referencia entre proyectos, se use o no, y también las que llegan por otro proyecto
    /// (si Contracts referenciara Application, el panel la alcanzaría).
    /// </summary>
    [Test]
    public void El_panel_alcanza_solo_lo_permitido()
    {
        var alcanzados = ProyectosQueAlcanza("Tramos.Panel");

        // Primero, que el recorrido vea la referencia permitida: un recorrido roto que no ve nada también pasaría
        // la segunda comprobación.
        Assert.That(alcanzados, Does.Contain("Tramos.Contracts"), "El recorrido no ve ni la referencia permitida.");
        Assert.That(alcanzados, Is.SubsetOf(Permitidos));
    }

    /// <summary>El <c>.deps.json</c> de las pruebas, que el SDK deja al lado de su .dll.</summary>
    private static JsonDocument LeerElGrafo()
    {
        var nombreDeLasPruebas = typeof(ReferenciasDelPanelTests).Assembly.GetName().Name;
        var archivo = Path.Combine(AppContext.BaseDirectory, $"{nombreDeLasPruebas}.deps.json");
        return JsonDocument.Parse(File.ReadAllText(archivo));
    }

    /// <summary>Una sola plataforma: net10.0. Cada entrada es «nombre/versión», con sus dependencias y sus .dll.</summary>
    private static JsonElement Bibliotecas(JsonDocument grafo) =>
        grafo.RootElement.GetProperty("targets").EnumerateObject().First().Value;

    private static string? DllDe(JsonElement biblioteca) =>
        biblioteca.TryGetProperty("runtime", out var runtime)
            ? runtime.EnumerateObject().Select(dll => Path.GetFileNameWithoutExtension(dll.Name)).FirstOrDefault()
            : null;

    /// <summary>
    /// El tipo de cada entrada está en «libraries». Los paquetes de NuGet son «package»; un proyecto aparece dos veces,
    /// como «project», con sus dependencias, y como «reference», sin ellas. Lo que no es un paquete es del caso.
    /// </summary>
    private static string Tipo(JsonDocument grafo, string clave) =>
        grafo.RootElement.GetProperty("libraries").GetProperty(clave).GetProperty("type").GetString()!;

    /// <summary>Los ensamblados de todo lo que no es un paquete: los proyectos del caso, cualquiera sea su nombre.</summary>
    private static HashSet<string> EnsambladosDeLosProyectos()
    {
        using var grafo = LeerElGrafo();
        return Bibliotecas(grafo).EnumerateObject()
            .Where(b => Tipo(grafo, b.Name) != "package")
            .Select(b => DllDe(b.Value))
            .OfType<string>()
            .ToHashSet();
    }

    /// <summary>
    /// Recorre el grafo desde el ensamblado pedido y devuelve los proyectos que alcanza, directos o por otro proyecto,
    /// sin contarse a sí mismo.
    /// </summary>
    private static IReadOnlyCollection<string> ProyectosQueAlcanza(string ensamblado)
    {
        using var grafo = LeerElGrafo();
        var bibliotecas = Bibliotecas(grafo);

        // El grafo está en la entrada «project».
        var inicio = bibliotecas.EnumerateObject()
            .Single(b => DllDe(b.Value) == ensamblado && Tipo(grafo, b.Name) == "project").Name;

        var vistas = new HashSet<string> { inicio };
        var pendientes = new Queue<string>(vistas);
        var alcanzados = new SortedSet<string>();
        while (pendientes.Count > 0)
        {
            var actual = bibliotecas.GetProperty(pendientes.Dequeue());
            if (!actual.TryGetProperty("dependencies", out var dependencias)) continue;
            foreach (var dependencia in dependencias.EnumerateObject())
            {
                var clave = $"{dependencia.Name}/{dependencia.Value.GetString()}";
                if (!vistas.Add(clave) || !bibliotecas.TryGetProperty(clave, out var biblioteca)) continue;
                if (Tipo(grafo, clave) != "package" && DllDe(biblioteca) is { } dll) alcanzados.Add(dll);
                pendientes.Enqueue(clave);
            }
        }

        return alcanzados;
    }
}
