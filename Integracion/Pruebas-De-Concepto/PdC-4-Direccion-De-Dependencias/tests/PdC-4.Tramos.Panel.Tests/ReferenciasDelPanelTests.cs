using System.Text.Json;

namespace Tramos.Panel.Tests;

/// <summary>
/// La regla del panel: de las capas, sólo puede conocer Contracts. Todo lo demás lo pide a la API por HTTP.
/// Se mira de dos maneras, porque cada una ve algo que la otra no ve.
/// </summary>
public class ReferenciasDelPanelTests
{
    /// <summary>
    /// Lo compilado: los ensamblados que el panel nombra en su metadato. El compilador sólo nombra los que el código
    /// usa de verdad, así que esta prueba no ve una referencia agregada que todavía nadie usa.
    /// </summary>
    [Test]
    public void El_panel_compilado_solo_nombra_Contracts()
    {
        var capas = typeof(Tramos.Panel.Components.App).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(nombre => nombre.StartsWith("Tramos."));

        Assert.That(capas, Is.SubsetOf(new[] { "Tramos.Contracts" }));
    }

    /// <summary>
    /// Lo declarado: el grafo de dependencias que el SDK escribe al compilar en el archivo <c>.deps.json</c> de las
    /// pruebas. Ahí está cada referencia entre proyectos, se use o no, y también las que llegan por otro proyecto
    /// (si Contracts referenciara Application, el panel la alcanzaría).
    /// </summary>
    [Test]
    public void El_panel_alcanza_solo_Contracts_entre_las_capas()
    {
        var alcanzadas = CapasQueAlcanza("Tramos.Panel");

        // Primero, que el recorrido vea la referencia permitida: un recorrido roto que no ve nada también pasaría
        // la segunda comprobación.
        Assert.That(alcanzadas, Does.Contain("Tramos.Contracts"), "El recorrido no ve ni la referencia permitida.");
        Assert.That(alcanzadas, Is.SubsetOf(new[] { "Tramos.Contracts" }));
    }

    /// <summary>
    /// Recorre el grafo del <c>.deps.json</c> desde el ensamblado pedido y devuelve los ensamblados <c>Tramos.*</c> que
    /// alcanza, sin contarse a sí mismo.
    /// </summary>
    private static IReadOnlyCollection<string> CapasQueAlcanza(string ensamblado)
    {
        var nombreDeLasPruebas = typeof(ReferenciasDelPanelTests).Assembly.GetName().Name;
        var archivo = Path.Combine(AppContext.BaseDirectory, $"{nombreDeLasPruebas}.deps.json");
        using var documento = JsonDocument.Parse(File.ReadAllText(archivo));

        // Una sola plataforma: net10.0. Cada entrada es «nombre/versión», con sus dependencias y sus .dll.
        var bibliotecas = documento.RootElement.GetProperty("targets").EnumerateObject().First().Value;

        string? DllDe(JsonElement biblioteca) =>
            biblioteca.TryGetProperty("runtime", out var runtime)
                ? runtime.EnumerateObject().Select(dll => Path.GetFileNameWithoutExtension(dll.Name)).FirstOrDefault()
                : null;

        // Cada proyecto aparece dos veces: como «project», con sus dependencias, y como «reference», sin ellas.
        // El grafo está en la entrada «project».
        var tipos = documento.RootElement.GetProperty("libraries");
        var inicio = bibliotecas.EnumerateObject()
            .Single(b => DllDe(b.Value) == ensamblado
                         && tipos.GetProperty(b.Name).GetProperty("type").GetString() == "project").Name;

        var vistas = new HashSet<string> { inicio };
        var pendientes = new Queue<string>(vistas);
        var capas = new SortedSet<string>();
        while (pendientes.Count > 0)
        {
            var actual = bibliotecas.GetProperty(pendientes.Dequeue());
            if (!actual.TryGetProperty("dependencies", out var dependencias)) continue;
            foreach (var dependencia in dependencias.EnumerateObject())
            {
                var clave = $"{dependencia.Name}/{dependencia.Value.GetString()}";
                if (!vistas.Add(clave) || !bibliotecas.TryGetProperty(clave, out var biblioteca)) continue;
                if (DllDe(biblioteca) is { } dll && dll.StartsWith("Tramos.")) capas.Add(dll);
                pendientes.Enqueue(clave);
            }
        }

        return capas;
    }
}
