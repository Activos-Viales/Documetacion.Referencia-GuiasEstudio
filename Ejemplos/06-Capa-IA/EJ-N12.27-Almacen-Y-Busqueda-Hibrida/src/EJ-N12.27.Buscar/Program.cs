using System.Globalization;
using System.Security.Cryptography;
using Inspeccion.Busqueda.Application;
using Inspeccion.Busqueda.Infrastructure;
using Microsoft.Extensions.Configuration;

// Busca las 30 preguntas del oro sobre el manual (ILUSTRATIVO) y mide las tres listas: términos, coseno y fusión.
// Sólo recupera: no hay modelo de chat.
//   --guion        vectores del generador guionado (NO calidad), sin red ni modelo
//   --almacen X    pisa IA__Busqueda__Almacen: «memoria» (por omisión) o «pgvector» (con IA__Busqueda__Cadena)
//   --fusion X     pisa IA__Busqueda__Fusion: «codigo» (por omisión) o «conector» (la híbrida del almacén)
//   --verificar    comprueba las garantías en cada pregunta y sale con 1 si alguna no se cumple
// Sin --guion, los vectores salen de IA__Embeddings__Endpoint e IA__Embeddings__Modelo; sin ellas, sólo términos.
const int K = 3;
var inv = CultureInfo.InvariantCulture;

var guion = false;
var verificar = false;
var pisadas = new Dictionary<string, string?>();
for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--guion": guion = true; break;
        case "--verificar": verificar = true; break;
        case "--almacen" when i + 1 < args.Length: pisadas[$"{OpcionesDeBusqueda.Seccion}:Almacen"] = args[++i]; break;
        case "--fusion" when i + 1 < args.Length: pisadas[$"{OpcionesDeBusqueda.Seccion}:Fusion"] = args[++i]; break;
        default:
            Console.Error.WriteLine($"Opción desconocida o incompleta: «{args[i]}». Uso: [--guion] [--almacen memoria|pgvector] [--fusion codigo|conector] [--verificar]");
            return 2;
    }
}

var configuracion = new ConfigurationBuilder().AddEnvironmentVariables().AddInMemoryCollection(pisadas).Build();
var (embeddings, busqueda) = RaizDeBusqueda.LeerOpciones(configuracion);
var errores = RaizDeBusqueda.Validar(embeddings, busqueda);
if (errores.Count > 0)
{
    Console.Error.WriteLine($"La configuración no alcanza: {string.Join(" ", errores)}");
    return 2;
}

var corpus = CorpusDelManual.Leer();
var rutaDelOro = CorpusDelManual.BuscarArchivo(CorpusDelManual.RutaDelOro);
var oro = ConjuntoDeOro.Leer(File.ReadAllText(rutaDelOro));
var shaDelOro = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(rutaDelOro)));

BusquedaArmada armada;
try
{
    armada = await RaizDeBusqueda.CrearAsync(embeddings, busqueda, corpus, RaizDeBusqueda.CrearGenerador(embeddings, guion));
}
catch (InvalidOperationException ex)
{
    Console.Error.WriteLine($"No arranca: {ex.Message}");
    return 3;
}

Console.WriteLine("EJ-N12.27 · búsqueda híbrida sobre el manual de inspección (ILUSTRATIVO) · sólo recupera");
Console.WriteLine($"embeddings: {(guion ? "guion (NO calidad)" : armada.Modelo)} · colección: {armada.Coleccion}"
    + (armada.SoloTerminos ? $" · SÓLO TÉRMINOS: {armada.Aviso}" : $" · dimensión {RegistroDeFragmento.Dimensiones}, comprobada al arrancar"));
Console.WriteLine($"almacén: {busqueda.Almacen} · fusión: {busqueda.Fusion} (RRF, constante {FusionRrf.ConstanteDeRrf}, puesto desde 1) · k = {K}"
    + $" · umbral de coseno {busqueda.UmbralCoseno.ToString("0.00", inv)} (sin calibrar)");
Console.WriteLine($"corpus: {corpus.Count} fragmentos (tope {CorpusDelManual.Tope}) · oro {oro.Version}: {oro.Preguntas.Count} preguntas, sha256 {shaDelOro[..12]}");

var filas = new List<Fila>();
var fallas = new List<string>();
foreach (var p in oro.Preguntas)
{
    var r = await armada.Buscador.BuscarAsync(p.Texto, p.Nivel, K);
    var fila = new Fila(p, r,
        Medicion.PuestoDelPrimerRelevante(r.PorTerminos, p.Relevantes.ToList()),
        Medicion.PuestoDelPrimerRelevante(r.PorCoseno, p.Relevantes.ToList()),
        Medicion.PuestoDelPrimerRelevante(r.Fusion, p.Relevantes.ToList()),
        corpus.Count(f => f.Nivel <= p.Nivel));
    filas.Add(fila);

    Console.WriteLine();
    Console.WriteLine($"{p.Id} [{p.Tipo}, nivel {p.Nivel}] «{p.Texto}»");
    Console.WriteLine($"  términos: {Lista(r.PorTerminos, "0.00")}");
    Console.WriteLine($"  coseno:   {(r.SoloTerminos ? $"(sin vectores: {r.Motivo})" : Lista(r.PorCoseno, "0.000"))}");
    Console.WriteLine($"  fusión:   {(r.EsVacio ? "(vacía: sin evidencia)" : string.Join(", ", r.Fusion.Select(x => x.Id)))}");
    Console.WriteLine(p.EsRespondible
        ? $"  relevantes {string.Join(", ", p.Relevantes)}: puesto en términos {Puesto(fila.EnTerminos)}, coseno {Puesto(fila.EnCoseno)}, fusión {Puesto(fila.EnFusion)}"
        : $"  no respondible: {(r.EsVacio ? "vacío correcto" : "no quedó vacía")}");

    if (verificar) fallas.AddRange(Garantias(p, r, corpus, busqueda.UmbralCoseno).Select(f => $"{p.Id}: {f}"));
}

Console.WriteLine();
Console.WriteLine($"Medición (respondibles; tasa de acierto en 1 y en {K}, y MRR). De una corrida y con un oro del mismo autor que el corpus.");
Console.WriteLine($"{"",-22}{"de término (12)",-26}{"de significado (12)",-26}{"todas (24)",-26}");
foreach (var (nombre, puesto) in new (string, Func<Fila, int?>)[] { ("términos", f => f.EnTerminos), ("coseno", f => f.EnCoseno), ("fusión", f => f.EnFusion) })
{
    Console.WriteLine($"{nombre,-22}{Celda(Tipo(ConjuntoDeOro.Termino), puesto),-26}{Celda(Tipo(ConjuntoDeOro.Significado), puesto),-26}{Celda(Respondibles(), puesto),-26}");
}
Console.WriteLine($"{"azar (esperanza)",-22}{CeldaAzar(Tipo(ConjuntoDeOro.Termino)),-26}{CeldaAzar(Tipo(ConjuntoDeOro.Significado)),-26}{CeldaAzar(Respondibles()),-26}");

var vacias = filas.Where(f => !f.Pregunta.EsRespondible).ToList();
Console.WriteLine();
Console.WriteLine($"Vacíos correctos (no respondibles): {vacias.Count(f => f.Resultado.EsVacio)}/{vacias.Count}."
    + $" Respondibles que quedaron vacías: {Respondibles().Count(f => f.Resultado.EsVacio)}/{Respondibles().Count}.");

Console.WriteLine();
Console.WriteLine($"Regla pareada (acierto en {K}, binomial exacta bilateral sobre los pares discordantes, p < 0,05):");
foreach (var (nombre, grupo) in new[] { ("de término", Tipo(ConjuntoDeOro.Termino)), ("de significado", Tipo(ConjuntoDeOro.Significado)), ("todas", Respondibles()) })
{
    var fusion = grupo.Select(f => Medicion.Acierta(f.EnFusion, K)).ToList();
    Console.WriteLine($"  {nombre,-15} fusión frente a términos: {Medicion.Comparar(fusion, grupo.Select(f => Medicion.Acierta(f.EnTerminos, K)).ToList())}");
    Console.WriteLine($"  {"",-15} fusión frente a coseno:   {Medicion.Comparar(fusion, grupo.Select(f => Medicion.Acierta(f.EnCoseno, K)).ToList())}");
}

if (!armada.SoloTerminos)
{
    Console.WriteLine();
    Console.WriteLine("Coseno del mejor fragmento de cada pregunta (para ver el umbral, que está sin calibrar):");
    Console.WriteLine($"  respondibles:    {Cosenos(Respondibles())}");
    Console.WriteLine($"  no respondibles: {Cosenos(vacias)}");
}

if (!verificar) return 0;
Console.WriteLine();
fallas.InsertRange(0, VerificarOro(oro, corpus));
if (fallas.Count == 0)
{
    Console.WriteLine("verificar: ok. Oro 12 + 12 + 6, con relevantes que existen y se pueden leer; en las 30 preguntas, nada por encima"
        + " del nivel de quien pregunta en ninguna lista, todo lo fusionado con evidencia y a lo sumo k.");
    return 0;
}
foreach (var f in fallas) Console.WriteLine($"verificar: FALLA {f}");
return 1;

List<Fila> Tipo(string tipo) => filas.Where(f => f.Pregunta.Tipo == tipo).ToList();
List<Fila> Respondibles() => filas.Where(f => f.Pregunta.EsRespondible).ToList();

string Celda(List<Fila> grupo, Func<Fila, int?> puesto)
{
    var puestos = grupo.Select(puesto).ToList();
    return $"{Medicion.TasaDeAcierto(puestos, 1).ToString("0.00", inv)} {Medicion.TasaDeAcierto(puestos, K).ToString("0.00", inv)} {Medicion.Mrr(puestos).ToString("0.000", inv)}";
}

string CeldaAzar(List<Fila> grupo)
{
    var azar = grupo.Select(f => Medicion.Azar(f.Permitidos, 1)).ToList();
    var enK = grupo.Select(f => Medicion.Azar(f.Permitidos, K)).ToList();
    return $"{azar.Average(a => a.TasaDeAcierto).ToString("0.00", inv)} {enK.Average(a => a.TasaDeAcierto).ToString("0.00", inv)} {azar.Average(a => a.Mrr).ToString("0.000", inv)}";
}

string Cosenos(List<Fila> grupo) =>
    string.Join(" ", grupo.Select(f => f.Resultado.PorCoseno.Count > 0 ? f.Resultado.PorCoseno[0].Puntaje : double.NaN)
        .OrderByDescending(c => c).Select(c => c.ToString("0.00", inv)));

string Lista(IReadOnlyList<Puntuado> lista, string formato) =>
    lista.Count == 0 ? "(ninguno)" : string.Join(", ", lista.Take(K).Select(x => $"{x.Id} ({x.Puntaje.ToString(formato, inv)})"));

static string Puesto(int? puesto) => puesto?.ToString(CultureInfo.InvariantCulture) ?? "—";

// Las garantías de cada búsqueda: lo que el código promete, no lo que acierta.
static IEnumerable<string> Garantias(PreguntaDeOro p, ResultadoDeBusqueda r, IReadOnlyList<Fragmento> corpus, double umbral)
{
    var nivelDe = corpus.ToDictionary(f => f.Id, f => f.Nivel);
    foreach (var (nombre, lista) in new[] { ("términos", r.PorTerminos), ("coseno", r.PorCoseno), ("fusión", r.Fusion) })
    {
        foreach (var x in lista.Where(x => nivelDe[x.Id] > p.Nivel))
            yield return $"{x.Id} (nivel {nivelDe[x.Id]}) se puntuó en {nombre} para nivel {p.Nivel}";
    }
    var conEvidencia = r.PorTerminos.Where(x => x.Puntaje > 0).Select(x => x.Id)
        .Concat(r.PorCoseno.Where(x => x.Puntaje >= umbral).Select(x => x.Id)).ToHashSet();
    foreach (var x in r.Fusion.Where(x => !conEvidencia.Contains(x.Id)))
        yield return $"{x.Id} entró en la fusión sin evidencia";
    if (r.Fusion.Count > K) yield return $"la fusión trae {r.Fusion.Count}, más que k = {K}";
}

static IEnumerable<string> VerificarOro(ConjuntoDeOro oro, IReadOnlyList<Fragmento> corpus)
{
    var conteo = $"{oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.Termino)}/{oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.Significado)}/{oro.Preguntas.Count(p => p.Tipo == ConjuntoDeOro.NoRespondible)}";
    if (oro.Preguntas.Count != 30 || conteo != "12/12/6") yield return $"oro: se esperaban 30 preguntas (12/12/6) y hay {oro.Preguntas.Count} ({conteo})";
    if (oro.Preguntas.Select(p => p.Id).Distinct().Count() != oro.Preguntas.Count) yield return "oro: hay ids repetidos";
    var nivelDe = corpus.ToDictionary(f => f.Id, f => f.Nivel);
    foreach (var p in oro.Preguntas)
    {
        if (p.EsRespondible == (p.Relevantes.Count == 0)) yield return $"oro {p.Id}: una respondible lleva relevantes y una no respondible, ninguno";
        foreach (var id in p.Relevantes.Where(id => !nivelDe.TryGetValue(id, out var n) || n > p.Nivel))
            yield return $"oro {p.Id}: el relevante {id} no existe o quien pregunta no lo puede leer";
    }
}

sealed record Fila(PreguntaDeOro Pregunta, ResultadoDeBusqueda Resultado, int? EnTerminos, int? EnCoseno, int? EnFusion, int Permitidos);
