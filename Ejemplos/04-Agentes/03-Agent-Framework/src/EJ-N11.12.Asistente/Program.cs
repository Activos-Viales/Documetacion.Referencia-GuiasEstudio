// EJ-N11.12 · El asistente de inspección en .NET: con Microsoft Agent Framework (MAF) y, al lado, con
// la forma de Semantic Kernel (SK), sobre el mismo cliente de chat y las mismas dos herramientas.
//
// Dónde está cada pieza:
//   - el modelo:        OllamaApiClient (OllamaSharp), un IChatClient contra el servidor Ollama local;
//   - las herramientas: HerramientasMaf.cs (AIFunctionFactory) y HerramientasSk.cs ([KernelFunction]);
//   - el agente:        MAF: AsAIAgent(instrucciones, herramientas). SK: un Kernel con el plugin y el
//                       servicio de chat, que llama a las funciones solo (FunctionChoiceBehavior.Auto);
//   - la memoria:       MAF: la AgentSession. SK: el ChatHistory.
//
//   dotnet run --project src/EJ-N11.12.Asistente -- --marco maf     (o sk)
//   dotnet run --project src/EJ-N11.12.Asistente -- --marco maf --falla   el tramo T-12, que no existe
using Inspeccion.Asistente;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using OllamaSharp;

var marco = args.SkipWhile(a => a != "--marco").Skip(1).FirstOrDefault() ?? "maf";
var falla = args.Contains("--falla");
if (marco is not ("maf" or "sk"))
{
    Console.Error.WriteLine("Uso: --marco maf|sk [--falla]");
    return 2;
}

var url = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11435";
var modelo = Environment.GetEnvironmentVariable("MODELO") ?? "qwen3.5:4b";
var autor = Environment.GetEnvironmentVariable("INSPECTOR") ?? "inspector.ejemplo";
const string Instrucciones =
    "Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, " +
    "sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.";
string[] tareas = falla
    ? ["¿Qué bacheos sin reparar tiene el tramo T-12?", "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo."]
    : ["¿Qué bacheos sin reparar tiene el tramo RN99990020?", "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo."];

var carpeta = falla ? $"corrida-{marco}-falla" : $"corrida-{marco}";
var inventario = new Inventario(Path.Combine("..", "00-Comun", "datos", "inventario.json"),
    Path.Combine(carpeta, "inventario-despues.json"), autor);

// El cliente de chat, igual para los dos marcos: OllamaSharp, con el razonamiento apagado y un tope de
// tokens (sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío), y el registro de llamadas.
IChatClient cliente = new ChatClientBuilder(new OllamaApiClient(new HttpClient { BaseAddress = new Uri(url), Timeout = TimeSpan.FromMinutes(10) }, modelo))
    .ConfigureOptions(o =>
    {
        o.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.None };
        o.Temperature ??= 0;
        o.MaxOutputTokens ??= 256;
    })
    .Use(interno => new RegistroDeLlamadas(interno))
    .Build();

static string Version(Type t) =>
    t.Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
        .OfType<System.Reflection.AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion.Split('+')[0] ?? "?";

Console.WriteLine($"EJ-N11.12 · marco {marco.ToUpperInvariant()} · Microsoft.Agents.AI {Version(typeof(AIAgent))} · " +
                  $"Microsoft.SemanticKernel {Version(typeof(Kernel))} · Microsoft.Extensions.AI {Version(typeof(ChatClientBuilder))} · OllamaSharp {Version(typeof(OllamaApiClient))}");
Console.WriteLine($"modelo {modelo} en {url} · memoria: {(marco == "maf" ? "AgentSession" : "ChatHistory")}");

Func<string, Task<string>> preguntar;
if (marco == "maf")
{
    // MAF: el agente envuelve el cliente de chat; la sesión guarda la conversación entre tareas.
    AIAgent agente = cliente.AsAIAgent(instructions: Instrucciones, name: "asistente-de-inspeccion",
        tools: new HerramientasMaf(inventario).Crear());
    AgentSession sesion = await agente.CreateSessionAsync();
    preguntar = async tarea => (await agente.RunAsync(tarea, sesion)).Text;
}
else
{
    // SK: un Kernel con el servicio de chat y el plugin; el ChatHistory es la memoria. UseKernelFunctionInvocation
    // agrega el eslabón que ejecuta las funciones del Kernel cuando el modelo las pide: sin él, la respuesta
    // vuelve con el pedido de herramienta y nadie lo ejecuta (SALIDA.md, «La primera corrida de SK»).
    var constructor = Kernel.CreateBuilder();
    var clienteSk = cliente.AsBuilder().UseKernelFunctionInvocation().Build();
    constructor.Services.AddSingleton<IChatCompletionService>(clienteSk.AsChatCompletionService());
    constructor.Plugins.Add(new HerramientasSk(inventario).Crear());
    var kernel = constructor.Build();
    var servicio = kernel.GetRequiredService<IChatCompletionService>();
    var historia = new ChatHistory(Instrucciones);
    var ajustes = new PromptExecutionSettings { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };
    preguntar = async tarea =>
    {
        historia.AddUserMessage(tarea);
        var respuesta = await servicio.GetChatMessageContentAsync(historia, ajustes, kernel);
        historia.Add(respuesta);
        Console.WriteLine($"   ({historia.Count} mensajes en el ChatHistory)");
        return respuesta.Content ?? "";
    };
}

for (var i = 0; i < tareas.Length; i++)
{
    Console.WriteLine();
    Console.WriteLine($"> Tarea {i + 1}: {tareas[i]}");
    var texto = await preguntar(tareas[i]);
    Console.WriteLine($"   [respuesta] {texto.Trim()}");
    if (i == 0) File.WriteAllText(Path.Combine(carpeta, "respuesta-consulta.md"), texto.Trim() + "\n");
}

Console.WriteLine();
Console.WriteLine($"Respuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json");
return 0;
