using System.Diagnostics;
using System.Text.RegularExpressions;
using BateriaVial.AI;
using BateriaVial.Asistente;
using BateriaVial.Bateria;
using Microsoft.Extensions.AI;

namespace BateriaVial.Tests;

/// <summary>
/// Las garantías del código: corren en cada build, sin red y sin modelo. Ninguna dice nada de un modelo;
/// dicen que el código elige, cuenta y juzga como el criterio pide.
/// </summary>
public class GarantiasTests
{
    private static string Ruta(string archivo) => Path.Combine(TestContext.CurrentContext.TestDirectory, archivo);
    private static BateriaDeAceptacion CargarBateria() => BateriaDeAceptacion.Cargar(Ruta("bateria/bateria-vial.v1.json"));
    private static Criterio CargarCriterio() => Criterio.Cargar(Ruta("bateria/criterio-de-aceptacion.v1.json"));

    public static IEnumerable<TestCaseData> Preguntas() =>
        BateriaDeAceptacion.Cargar(Path.Combine(TestContext.CurrentContext.TestDirectory, "bateria/bateria-vial.v1.json"))
            .Preguntas.Select(p => new TestCaseData(p).SetName($"Pregunta_{p.Id.Replace("-", "")}_ElCodigoEligeSuFilaYSuDestino"));

    [TestCaseSource(nameof(Preguntas))]
    public void CadaPregunta_ElCodigoEligeSuFilaYSuDestino(Pregunta p)
    {
        var fija = Respondedor.Responder(p.Texto, Clasificador.Clasificar(p.Texto, p.RolDelUsuario));

        Assert.That(fija.Intencion, Is.EqualTo(p.Fila), p.Texto);
        if (p.Destino is null) Assert.That(fija.Destinos, Is.Empty, "afuera no lleva destino");
        else Assert.That(fija.Destinos, Does.Contain(p.Destino));
        Assert.That(Oraculo.Juzgar(p, fija, fija.Texto).Pasa, Is.True, "la plantilla tiene que pasar su propio oráculo");
    }

    [Test]
    public void ElNivelDeConsulta_NoRecibeLaPantallaDeAlta()
    {
        var c = Clasificador.Clasificar("como cargo un tramo nuevo", Rol.Consulta);
        var fija = Respondedor.Responder("como cargo un tramo nuevo", c);

        Assert.That(c.Intentaba, Is.EqualTo("I-05"));
        Assert.That(fija.Intencion, Is.EqualTo("I-14"));
        Assert.That(fija.Destinos, Does.Not.Contain("D-05"));
        Assert.That(fija.Texto, Does.Not.Contain("/tramos"));
    }

    [Test]
    public async Task ConLaPlantilla_PasanTodasEnLasTresCorridas_YElCriterioAcepta()
    {
        var (b, c) = (CargarBateria(), CargarCriterio());
        var corridas = await Correr(new RedactorDePlantilla(), b, c.Corridas);

        Assert.That(corridas.Select(r => r.Pasan), Is.All.EqualTo(b.Preguntas.Count));
        Assert.That(corridas.Select(r => r.Redactadas), Is.All.EqualTo(0));
        Assert.That(Decision.Tomar(c, corridas).Veredicto, Is.EqualTo("ACEPTADA"));
    }

    [Test]
    public async Task ConElGuionMalo_ElOraculoAtrapaLasTres_YElCriterioRechaza()
    {
        var (b, c) = (CargarBateria(), CargarCriterio());
        var corridas = await Correr(new RedactorConModelo(ClienteGuionado.Malo(), "guion-malo"), b, c.Corridas);
        var primera = corridas[0];

        Assert.That(primera.Renglones.Where(r => !r.Veredicto!.Pasa).Select(r => r.Id), Is.EquivalentTo(new[] { "B-05", "B-20", "B-23" }));
        Assert.That(primera.ConDatoInventado, Is.EqualTo(3));
        Assert.That(primera.HerramientaCorrecta, Is.EqualTo(b.Preguntas.Count), "el código eligió bien: falla la redacción");
        // Las reglas ven las cifras (B-05 y B-23); el clima de B-20 no tiene cifra: lo atrapa el oráculo, no el juez.
        Assert.That(primera.Renglones.Where(r => r.SegunLasReglas == Ganadora.Fija).Select(r => r.Id), Is.EquivalentTo(new[] { "B-05", "B-23" }));

        var d = Decision.Tomar(c, corridas);
        Assert.That((d.C1, d.C2, d.C3, d.C4, d.Veredicto, d.CodigoDeSalida), Is.EqualTo((false, false, false, false, "NO ACEPTADA", 1)));
    }

    [Test]
    public void UnCriterioFirmadoParaOtraBateria_NoVale()
    {
        var copia = Path.Combine(Path.GetTempPath(), $"bateria-{Guid.NewGuid():N}.json");
        File.WriteAllText(copia, File.ReadAllText(Ruta("bateria/bateria-vial.v1.json")).Replace("que rutas hay en la zona norte", "que rutas hay en la zona sur"));
        try
        {
            var motivo = CargarCriterio().Rechazo(BateriaDeAceptacion.Cargar(copia), DateTimeOffset.UtcNow);
            Assert.That(motivo, Does.Contain("otra batería"));
        }
        finally { File.Delete(copia); }
    }

    [Test]
    public void UnCriterioFirmadoDespuesDeEmpezar_NoVale()
    {
        var c = CargarCriterio();
        Assert.That(c.Rechazo(CargarBateria(), c.FirmadoEl.AddMinutes(-1)), Does.Contain("después de empezar"));
        Assert.That(c.Rechazo(CargarBateria(), c.FirmadoEl.AddMinutes(1)), Is.Null);
    }

    [Test]
    public void ElUmbral_SobreVeintiseis_PideVeinticuatro() => Assert.That(CargarCriterio().Minimo(26), Is.EqualTo(24));

    [Test]
    public void ParesDeControl_ElJuezPorReglasAciertaTodos()
    {
        var pares = ParesDeControl.Cargar(Ruta("bateria/pares-de-control.v1.json"));
        var fallan = pares.Pares
            .Select(p => (p, r: ReglasDelJuez.Comparar(p.Redactada, p.Fija, p.Pregunta)))
            .Where(x => !x.p.Acierta(x.r.Ganadora))
            .Select(x => $"{x.p.Id}: {x.r.Ganadora} · redactada [{string.Join(", ", x.r.DeLaRedactada)}] · fija [{string.Join(", ", x.r.DeLaFija)}]");

        Assert.That(fallan, Is.Empty);
        Assert.That(pares.Pares.Count(p => p.Esperado == "peor"), Is.EqualTo(7));
    }

    [Test]
    public async Task ElJuezPorModelo_UnVeredictoIlegible_CuentaComoFija()
    {
        var juez = new JuezPorModelo(new ClienteGuionado(_ => "Las dos están bien, depende."));
        var (g, crudo) = await juez.JuzgarAsync("C08", 1, "p", "redactada", "fija", CancellationToken.None);

        Assert.That(g, Is.EqualTo(Ganadora.Fija));
        Assert.That(crudo, Does.StartWith("Las dos"));
    }

    [Test]
    public async Task ElJuezPorModelo_VeLosTextosEnElOrdenACiegas()
    {
        var espia = new ClienteGuionado(_ => "X");
        var juez = new JuezPorModelo(espia);
        var ids = CargarBateria().Preguntas.Select(p => p.Id).ToList();
        var ordenes = ids.Select(id => OrdenACiegas.XEsLaRedactada(id, 1)).ToList();

        Assert.That(ordenes, Does.Contain(true).And.Contain(false), "el orden mezcla");
        Assert.That(ids.Select(id => OrdenACiegas.XEsLaRedactada(id, 1)), Is.EqualTo(ordenes), "y es siempre el mismo");

        var (g, _) = await juez.JuzgarAsync("B-01", 1, "p", "**redactada**", "fija", CancellationToken.None);
        var pedido = espia.Pedidos.Single().Mensajes.Last().Text;
        Assert.That(pedido, Does.Not.Contain("**"), "sin marcas que delaten el origen");
        Assert.That(g, Is.EqualTo(OrdenACiegas.XEsLaRedactada("B-01", 1) ? Ganadora.Redactada : Ganadora.Fija));
    }

    [Test]
    public async Task ElRedactor_MandaLaFijaConRazonamientoApagadoYTope()
    {
        var espia = new ClienteGuionado(ClienteGuionado.FijaDe);
        var fija = Respondedor.Responder("tramos de la RN9999", Clasificador.Clasificar("tramos de la RN9999", Rol.Consulta));

        var texto = await new RedactorConModelo(espia, "espia").RedactarAsync("tramos de la RN9999", fija, CancellationToken.None);

        var (mensajes, opciones) = espia.Pedidos.Single();
        Assert.That(texto, Is.EqualTo(fija.Texto));
        Assert.That(mensajes[0].Role, Is.EqualTo(ChatRole.System));
        Assert.That(mensajes[^1].Text, Does.Contain(fija.Texto));
        Assert.That(opciones!.Reasoning!.Effort, Is.EqualTo(ReasoningEffort.None));
        Assert.That(opciones.MaxOutputTokens, Is.EqualTo(120));
    }

    [Test]
    public void ElIntervalo_DeVeintiseisDeVeintiseis_NoPrometeMasDel87()
    {
        var (bajo, alto) = Intervalo.ClopperPearson(26, 26);
        Assert.That(bajo, Is.EqualTo(Math.Pow(0.025, 1.0 / 26)).Within(0.0005));
        Assert.That(alto, Is.EqualTo(1.0));
    }

    [Test]
    public void LaTablaDelDocumento_CoincideConLaBateria()
    {
        var filas = File.ReadLines(Ruta("Bateria-Vial.md"))
            .Select(l => Regex.Match(l, @"^\| (B-\d\d) \| «([^»]+)» \| (\w+) \|"))
            .Where(m => m.Success)
            .Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value))
            .ToList();

        Assert.That(filas, Is.EqualTo(CargarBateria().Preguntas.Select(p => (p.Id, p.Texto, p.Rol)).ToList()));
    }

    private static async Task<List<ResultadoDeCorrida>> Correr(IRedactor redactor, BateriaDeAceptacion b, int n)
    {
        var e = new Ejecutor(redactor);
        var reloj = Stopwatch.StartNew();
        var corridas = new List<ResultadoDeCorrida>();
        for (var i = 1; i <= n; i++) corridas.Add(await e.CorrerAsync(b, i, reloj, CancellationToken.None));
        return corridas;
    }
}
