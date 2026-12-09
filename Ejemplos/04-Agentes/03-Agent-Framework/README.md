# EJ-N11.12 · El asistente de inspección con Microsoft Agent Framework y, al lado, con Semantic Kernel

**Qué es.** El asistente del ejemplo común ([`00-Comun/`](../00-Comun/README.md), EJ-N11.9) armado en C# con Microsoft Agent Framework (MAF) y, en el mismo proyecto, con la forma de Semantic Kernel (SK), su antecesor: las mismas dos herramientas, el mismo cliente de chat y las mismas dos tareas. Corre contra el servidor Ollama local, sin claves. Todos los datos son ILUSTRATIVOS. La corrida completa está en [`SALIDA.md`](SALIDA.md).

El proyecto es `src/EJ-N11.12.Asistente/`.

## Dónde está cada pieza

| Pieza | MAF | SK |
| --- | --- | --- |
| El modelo | `OllamaApiClient` (OllamaSharp), un `IChatClient` de Microsoft.Extensions.AI, igual para los dos (`Program.cs`) | el mismo cliente, con el eslabón que ejecuta las funciones del Kernel (`UseKernelFunctionInvocation()`), convertido con `AsChatCompletionService()` |
| Las herramientas | `HerramientasMaf.cs`: métodos con `[Description]`, convertidos con `AIFunctionFactory.Create` | `HerramientasSk.cs`: los mismos métodos, con `[KernelFunction]`, agrupados en un plugin (`KernelPluginFactory`) |
| El agente | `cliente.AsAIAgent(instructions, name, tools)` | no hay un objeto agente: un `Kernel` con el servicio de chat y el plugin, y `FunctionChoiceBehavior.Auto()` para que llame a las funciones solo |
| La memoria | la `AgentSession` (`agente.CreateSessionAsync()`), que se pasa en cada `RunAsync` | el `ChatHistory`, que el programa completa en cada tarea |

Las reglas de las herramientas están en `Inventario.cs`, sin ningún marco: son las mismas de `01-LangChain/inventario.py`. La identidad (`autorAlta`) la pone el código, con la variable `INSPECTOR`.

Sin `UseKernelFunctionInvocation()`, el modelo pide la función y nadie la ejecuta: la respuesta llega vacía (`SALIDA.md`, «La primera corrida de SK»). MAF no lo necesita: `AsAIAgent` agrega su propio eslabón de invocación.

`RegistroDeLlamadas.cs` es un eslabón del cliente de chat que no cambia nada: por cada llamada al modelo escribe qué contexto se mandó (cuántos mensajes de cada clase), qué herramientas se ofrecieron y qué volvió. Así la corrida se lee sin mirar el código.

## Versiones

.NET SDK 10.0.403 (`global.json` de la raíz del repo). Paquetes, del `Directory.Packages.props` de la raíz: `Microsoft.Agents.AI` 1.26.0, `Microsoft.SemanticKernel` 1.81.0, `Microsoft.Extensions.AI` 10.11.0 y `OllamaSharp` 5.5.0. Los transitivos que resolvió la compilación están en `SALIDA.md`. Servidor Ollama local 0.40.11, modelo `qwen3.5:4b`.

## El razonamiento, limitado

`qwen3.5:4b` piensa antes de responder, y sin límite gasta todos los tokens en pensar y devuelve el contenido vacío. El cliente de chat fija, en cada llamada, `Reasoning = ReasoningEffort.None` (OllamaSharp lo manda como `"think": false`), temperatura 0 y un tope de 256 tokens (`MaxOutputTokens`). Lo fija una vez, en el cliente, y vale para MAF y para SK.

## Cómo se corre

Primero, el servidor Ollama local encendido y con el modelo: [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md).

**Con el SDK de .NET 10 instalado**, desde esta carpeta (`03-Agent-Framework/`):

```bash
dotnet run --project src/EJ-N11.12.Asistente -- --marco maf
dotnet run --project src/EJ-N11.12.Asistente -- --marco sk
python ../00-Comun/verificar.py --respuesta corrida-maf/respuesta-consulta.md --inventario-despues corrida-maf/inventario-despues.json
```

Toma `OLLAMA_URL=http://localhost:11435` si no le decís otra cosa. Cada corrida escribe en `corrida-maf/` o `corrida-sk/` la respuesta de la tarea 1 y el inventario después de la tarea 2.

**Con Docker**, desde la raíz del repo (el `global.json` y el `Directory.Packages.props` están ahí):

```bash
docker run --rm -it --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e OLLAMA_URL=http://guias-ia-gateway -v "$PWD":/rg -w /rg/Ejemplos/04-Agentes/03-Agent-Framework \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N11.12.Asistente -- --marco maf
```

## La falla provocada: un tramo que no existe

```bash
dotnet run --project src/EJ-N11.12.Asistente -- --marco maf --falla
```

La tarea 1 pregunta por el tramo `T-12`, que no está en el inventario. La herramienta no devuelve una lista vacía, que el modelo podría leer como «no hay bacheos»: devuelve un error con su motivo y los tramos válidos. Lo que hizo el modelo con ese error, en `SALIDA.md`.

## Lo que no comprueba

- Que el modelo acierte siempre: es una corrida, con un modelo chico en CPU.
- Que SK y MAF manden lo mismo al modelo: los nombres de las herramientas, por ejemplo, salen distintos (SK les antepone el nombre del plugin). Se ve en `SALIDA.md`.
- El verificador común juzga la respuesta por los números que aparecen y el inventario por sus campos ([`00-Comun/README.md`](../00-Comun/README.md), «Lo que no comprueba»).
