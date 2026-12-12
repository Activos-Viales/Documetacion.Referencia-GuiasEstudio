using System.Text.Json;
using System.Text.Json.Nodes;
using Tramos.Mapa;

namespace Tramos.Mapa.Tests;

/// <summary>Lee lo que dejó el proyecto del bundle (mapa-tramo/): el fixture y la llamada que hizo main.js en npm test.</summary>
public static class ProyectoDelBundle
{
    public static string Carpeta { get; } = Buscar();

    public static JsonNode Fixture() => JsonNode.Parse(File.ReadAllText(Path.Combine(Carpeta, "fixture", "viaje.json")))!;

    public static VistaDto VistaDelFixture() =>
        new([
            new TramoEnMapaDto(
                Guid.Parse("6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31"),
                "RN99990040",
                [new(-38.9516, -68.0591), new(-38.9475, -68.042), new(-38.9433, -68.0287)]),
            // Un tramo que llegó incompleto: sin código. C# lo manda con «codigo»: null, como lo trae el fixture.
            new TramoEnMapaDto(
                Guid.Parse("b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07"),
                null,
                [new(-38.9601, -68.0552), new(-38.9574, -68.0405), new(-38.9549, -68.0302)])
        ]);

    public sealed record Llamada(string Metodo, string ArgsJson);

    public static Llamada LlamadaHaciaDotNet()
    {
        var archivo = Path.Combine(Carpeta, "build", "llamada-hacia-dotnet.json");
        if (!File.Exists(archivo))
            NUnit.Framework.Assert.Fail($"Falta {archivo}: corré «npm test» en mapa-tramo/. La prueba del viaje despacha lo que main.js mandó.");
        return JsonSerializer.Deserialize<Llamada>(File.ReadAllText(archivo), JsonSerializerOptions.Web)!;
    }

    private static string Buscar()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidata = Path.Combine(dir.FullName, "mapa-tramo");
            if (Directory.Exists(candidata)) return candidata;
        }
        throw new DirectoryNotFoundException("No encontré la carpeta mapa-tramo/ subiendo desde las pruebas.");
    }
}
