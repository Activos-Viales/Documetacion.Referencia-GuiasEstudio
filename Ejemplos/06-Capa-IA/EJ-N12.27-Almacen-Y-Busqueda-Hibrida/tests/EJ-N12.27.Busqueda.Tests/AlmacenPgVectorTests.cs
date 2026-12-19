using CommunityToolkit.VectorData.PgVector;
using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.VectorData;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// Contra el almacén real de almacen/compose.yaml (PostgreSQL con pgvector). Garantías, no calidad. Piden
/// IA__Busqueda__Cadena en el entorno; sin ella, se ignoran y lo dicen. Cada prueba usa su colección y la borra.
/// Se corren con: dotnet test --filter "Category=Almacen".
/// </summary>
[Category("Almacen")]
public class AlmacenPgVectorTests
{
    private static readonly IReadOnlyList<Fragmento> Corpus =
    [
        new("FL-1", "FL-1 · Fisura transversal", "Fisura que cruza el carril de borde a borde.", 1),
        new("FL-3", "FL-3 · Fisura longitudinal", "Fisura paralela al eje de la calzada.", 1),
        new("DS-1", "DS-1 · Bache", "Cavidad con la base a la vista.", 1),
        new("DF-1", "DF-1 · Ahuellamiento", "Depresión en la huella de las ruedas.", 1),
        new("SV-2", "SV-2 · Intervención urgente", "Bache de severidad alta en un carril: se repara en 48 horas.", 2),
    ];

    // Los mismos ejes que el contrato: «¿Qué es FL-3?» queda a 0,707 de FL-1 y de DS-1, y a 0 de FL-3 y de DF-1.
    private static GeneradorDeEjes Generador(int dimensiones = RegistroDeFragmento.Dimensiones) =>
        new(dimensiones, ("transversal", 1), ("qué es", 1), ("bache", 2), ("qué es", 2), ("longitudinal", 3), ("ahuellamiento", 4));

    private PostgresVectorStore _almacen = null!;
    private readonly List<string> _colecciones = [];

    [SetUp]
    public void Conectar()
    {
        var cadena = Environment.GetEnvironmentVariable("IA__Busqueda__Cadena");
        if (string.IsNullOrWhiteSpace(cadena))
            Assert.Ignore("Sin IA__Busqueda__Cadena: levantá almacen/compose.yaml y dala por variable de entorno.");
        _almacen = new PostgresVectorStore(cadena);
    }

    [TearDown]
    public async Task Borrar()
    {
        foreach (var c in _colecciones) await _almacen.EnsureCollectionDeletedAsync(c);
        _colecciones.Clear();
        _almacen?.Dispose();
    }

    private string Coleccion(string modelo)
    {
        var nombre = RegistroDeFragmento.NombreDeColeccion(modelo);
        _colecciones.Add(nombre);
        return nombre;
    }

    [Test]
    public async Task SearchAsync_FiltraPorNivel_AntesDePuntuar()
    {
        var generador = Generador();
        var coleccion = _almacen.GetCollection<string, RegistroDeFragmento>(Coleccion("prueba-filtro"));
        await coleccion.EnsureCollectionExistsAsync();
        await coleccion.UpsertAsync(Corpus.Select(f => RegistroDeFragmento.Desde(f, generador.Vector(f.Indexable))));

        // La pregunta es el texto exacto de SV-2 (nivel 2): con el filtro de nivel 1 no aparece, aunque sobre lugar.
        var vector = new ReadOnlyMemory<float>(generador.Vector(Corpus[^1].Indexable));
        var nivel1 = new List<string>();
        await foreach (var r in coleccion.SearchAsync(vector, top: 10, new VectorSearchOptions<RegistroDeFragmento> { Filter = r => r.Nivel <= 1 }))
            nivel1.Add(r.Record.Id);
        var nivel2 = new List<string>();
        await foreach (var r in coleccion.SearchAsync(vector, top: 10, new VectorSearchOptions<RegistroDeFragmento> { Filter = r => r.Nivel <= 2 }))
            nivel2.Add(r.Record.Id);

        Assert.That(nivel1, Is.EquivalentTo(new[] { "FL-1", "FL-3", "DS-1", "DF-1" }));
        Assert.That(nivel2, Does.Contain("SV-2"), "con nivel 2 sí se puntúa");
    }

    [Test]
    public async Task FL3_QueSoloCoincidePorTermino_EntraConLaHibridaDelConector()
    {
        var conector = await BuscadorEnAlmacen.CrearAsync(_almacen, Coleccion("ejes"), Corpus, Generador(), 0.5, fusionDelConector: true);

        var r = await conector.BuscarAsync("¿Qué es FL-3?", nivel: 1, k: 2);

        // Por coseno FL-3 está a 0 (puesto 3); por términos, sólo FL-3 tiene «fl-3» en el campo Texto (en el título).
        Assert.That(r.PorCoseno.Single(p => p.Id == "FL-3").Puntaje, Is.EqualTo(0).Within(1e-6));
        Assert.That(r.Fusion.Select(p => p.Id), Does.Contain("FL-3"));
        TestContext.Out.WriteLine("híbrida del conector: " + string.Join(" · ", r.Fusion.Select(p => $"{p.Id} {p.Puntaje:0.000000}")));
        TestContext.Out.WriteLine($"1/63 + 1/61 = {1.0 / 63 + 1.0 / 61:0.000000}");
    }

    [Test]
    public async Task LaDimensionDistinta_SeRechaza()
    {
        // El adaptador no arranca con un generador de 768 contra una colección de 1024.
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() =>
            BuscadorEnAlmacen.CrearAsync(_almacen, Coleccion("ejes-768"), Corpus, Generador(768), 0.5, fusionDelConector: false));
        Assert.That(ex!.Message, Does.Contain("768").And.Contain("1024"));

        // Y el almacén tampoco acepta un vector de otro largo en la columna de 1024.
        var coleccion = _almacen.GetCollection<string, RegistroDeFragmento>(Coleccion("prueba-768"));
        await coleccion.EnsureCollectionExistsAsync();
        Assert.CatchAsync(() => coleccion.UpsertAsync(RegistroDeFragmento.Desde(Corpus[0], new float[768])));
    }
}
