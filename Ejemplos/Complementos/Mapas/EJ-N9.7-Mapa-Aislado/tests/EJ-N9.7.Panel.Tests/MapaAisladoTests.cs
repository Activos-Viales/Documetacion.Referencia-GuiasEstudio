using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Bunit;
using NUnit.Framework;
using Tramos.Panel.Adaptadores;
using Tramos.Panel.Mapa;
using Tramos.Panel.Paginas;

namespace Tramos.Panel.Tests;

/// <summary>
/// La misma página con dos adaptadores, sin tocarla: sólo cambia el registro. bUnit pinta la página y hace de
/// JavaScript en modo estricto: una llamada que no se preparó hace fallar la prueba.
/// </summary>
public class MapaAisladoTests
{
    private const string ModuloDeLaCostura = "./_content/Tramos.Mapa/js/main.js";

    [Test]
    public void Con_Leaflet_la_pagina_importa_la_costura_y_le_manda_la_capa()
    {
        using var contexto = new BunitContext();
        contexto.Services.AddMapa<MapaLeaflet>();
        contexto.JSInterop.Mode = JSRuntimeMode.Strict;
        var modulo = contexto.JSInterop.SetupModule(ModuloDeLaCostura);
        modulo.SetupVoid("montar", _ => true).SetVoidResult();
        modulo.SetupVoid("render", _ => true).SetVoidResult();
        modulo.SetupVoid("destruir", _ => true).SetVoidResult();

        contexto.Render<PaginaDeTramos>();

        var render = modulo.VerifyInvoke("render");
        var vista = (MapaLeaflet.VistaDto)render.Arguments[1]!;
        foreach (var i in contexto.JSInterop.Invocations) NUnit.Framework.TestContext.Out.WriteLine($"  JS ← {i.Identifier}");
        foreach (var i in modulo.Invocations) NUnit.Framework.TestContext.Out.WriteLine($"  módulo ← {i.Identifier}");
        Assert.That(vista.Version, Is.EqualTo(1));
        Assert.That(vista.Tramos.Select(t => t.Codigo), Is.EqualTo(new[] { "RN99990020", "RN99990030", null }));
    }

    [Test]
    public void Con_la_tabla_la_misma_pagina_no_llama_a_JavaScript()
    {
        using var contexto = new BunitContext();
        contexto.Services.AddMapa<MapaEnTabla>();
        contexto.JSInterop.Mode = JSRuntimeMode.Strict;

        var pagina = contexto.Render<PaginaDeTramos>();

        var filas = pagina.FindAll("table.mapa-en-tabla tbody tr");
        foreach (var f in filas) NUnit.Framework.TestContext.Out.WriteLine($"  fila: {f.TextContent.Trim().Replace("\n", " | ")}");
        Assert.That(filas, Has.Count.EqualTo(3));
        Assert.That(contexto.JSInterop.Invocations, Is.Empty);
    }

    [Test]
    public void Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript()
    {
        var prohibido = new Regex(@"IJSRuntime|leaflet|maplibre|_content/|Adaptadores", RegexOptions.IgnoreCase);
        var paginas = Directory.GetFiles(CarpetaDePaginas(), "*.razor", SearchOption.AllDirectories);
        var faltas = paginas
            .SelectMany(p => File.ReadLines(p).Select((linea, n) => (p, n: n + 1, linea)))
            .Where(x => prohibido.IsMatch(x.linea))
            .Select(x => $"{Path.GetFileName(x.p)}:{x.n}: {x.linea.Trim()}")
            .ToList();
        NUnit.Framework.TestContext.Out.WriteLine($"  páginas revisadas: {string.Join(", ", paginas.Select(Path.GetFileName))}");
        Assert.That(faltas, Is.Empty, "una página usa la librería sin pasar por MapaDeTramos");
    }

    // src/EJ-N9.7.Panel/Paginas/, a partir de la ruta de este archivo fuente.
    private static string CarpetaDePaginas([CallerFilePath] string aqui = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(aqui)!, "..", "..", "src", "EJ-N9.7.Panel", "Paginas"));
}
