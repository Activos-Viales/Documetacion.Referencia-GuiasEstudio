using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;

namespace Inspeccion.Busqueda.Tests;

/// <summary>El corpus partido por título con tope, y el oro fijado antes de correr.</summary>
public class CorpusYOroTests
{
    private static readonly IReadOnlyList<Fragmento> Corpus = CorpusDelManual.Leer();
    private static readonly ConjuntoDeOro Oro = ConjuntoDeOro.Leer(File.ReadAllText(CorpusDelManual.BuscarArchivo(CorpusDelManual.RutaDelOro)));

    [Test]
    public void ElManual_DaVeinticuatroFragmentos_ConNivel1O2_YIdsUnicos()
    {
        TestContext.Out.WriteLine(string.Join(" ", Corpus.Select(f => $"{f.Id}({f.Nivel},{f.Texto.Length})")));
        Assert.That(Corpus, Has.Count.EqualTo(24));
        Assert.That(Corpus.Select(f => f.Id), Is.Unique);
        Assert.That(Corpus.Select(f => f.Nivel).Distinct(), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void LaSeccionQuePasaElTope_SeParte()
    {
        Assert.That(Corpus.Where(f => f.Id.StartsWith("PR-5", StringComparison.Ordinal)).Select(f => f.Id), Is.EqualTo(new[] { "PR-5", "PR-5#2" }));
        Assert.That(Corpus.All(f => f.Texto.Length <= CorpusDelManual.Tope));
    }

    [Test]
    public void UnParrafoMasLargoQueElTope_VaEntero_YSinNivelNoArranca()
    {
        var largo = new string('x', 30);
        var partes = CorpusDelManual.Partir($"## AA-1 · Prueba\n\nNivel: 1\n\n{largo}\n\ncorto", tope: 20);
        Assert.That(partes.Select(f => (f.Id, f.Texto)), Is.EqualTo(new[] { ("AA-1", largo), ("AA-1#2", "corto") }));

        Assert.Throws<InvalidDataException>(() => CorpusDelManual.Partir("## AA-1 · Prueba\n\nTexto sin nivel."));
    }

    [Test]
    public void ElOro_Trae12DeTermino12DeSignificadoY6NoRespondibles()
    {
        Assert.That(Oro.Preguntas, Has.Count.EqualTo(30));
        Assert.That(Oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.Termino), Is.EqualTo(12));
        Assert.That(Oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.Significado), Is.EqualTo(12));
        Assert.That(Oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.NoRespondible), Is.EqualTo(6));
        Assert.That(Oro.Preguntas.Select(p => p.Id), Is.Unique);
    }

    [Test]
    public void CadaRelevante_ExisteYQuienPreguntaLoPuedeLeer()
    {
        var nivelDe = Corpus.ToDictionary(f => f.Id, f => f.Nivel);
        foreach (var p in Oro.Preguntas)
        {
            Assert.That(p.Relevantes.Count > 0, Is.EqualTo(p.EsRespondible), p.Id);
            foreach (var id in p.Relevantes)
            {
                Assert.That(nivelDe.ContainsKey(id), $"{p.Id}: {id} no está en el corpus");
                Assert.That(nivelDe[id], Is.LessThanOrEqualTo(p.Nivel), $"{p.Id}: {id} no se puede leer con nivel {p.Nivel}");
            }
        }
    }
}
