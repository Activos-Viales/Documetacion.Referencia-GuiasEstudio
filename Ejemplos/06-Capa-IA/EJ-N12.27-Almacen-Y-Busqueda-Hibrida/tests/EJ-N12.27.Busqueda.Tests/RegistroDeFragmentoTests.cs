using CommunityToolkit.VectorData.InMemory;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.VectorData;

namespace Inspeccion.Busqueda.Tests;

/// <summary>
/// El registro sirve para una colección: con el conector en memoria de CommunityToolkit (sin servidor) se crea la
/// colección del guion, se escriben los 24 fragmentos con sus vectores y se lee de vuelta el texto, filtrando por nivel.
/// </summary>
public class RegistroDeFragmentoTests
{
    [Test]
    public async Task ElRegistro_EntraEnUnaColeccion_YElNivelFiltraAntesDePuntuar()
    {
        var corpus = CorpusDelManual.Leer();
        var guion = new GeneradorGuionado();
        var almacen = new InMemoryVectorStore();
        var coleccion = almacen.GetCollection<string, RegistroDeFragmento>(RegistroDeFragmento.NombreDeColeccion(GeneradorGuionado.Modelo));
        await coleccion.EnsureCollectionExistsAsync();
        await coleccion.UpsertAsync(corpus.Select(f => new RegistroDeFragmento
        {
            Id = f.Id, Titulo = f.Titulo, Texto = f.Texto, Nivel = f.Nivel, Vector = guion.Vector(f.Indexable),
        }));

        var hallados = new List<VectorSearchResult<RegistroDeFragmento>>();
        await foreach (var r in coleccion.SearchAsync(new ReadOnlyMemory<float>(guion.Vector("intervención urgente")), top: 50,
                           new VectorSearchOptions<RegistroDeFragmento> { Filter = r => r.Nivel <= 1 }))
        {
            hallados.Add(r);
        }

        Assert.That(hallados, Has.Count.EqualTo(corpus.Count(f => f.Nivel <= 1)));
        Assert.That(hallados.All(h => h.Record.Nivel == 1));
        var fl3 = hallados.Single(h => h.Record.Id == "FL-3").Record;
        Assert.That(fl3.Texto, Is.EqualTo(corpus.Single(f => f.Id == "FL-3").Texto), "el texto se lee de vuelta");
    }
}
