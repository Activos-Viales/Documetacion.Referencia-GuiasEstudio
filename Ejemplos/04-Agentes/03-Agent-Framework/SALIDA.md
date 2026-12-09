# EJ-N11.12 · Salida

El asistente resolvió las dos tareas del enunciado común con MAF y, por separado, con la forma de SK, contra el servidor Ollama local, y el verificador común dio por buenas las cuatro (dos por marco). En la falla provocada, con MAF, la tarea 1 pregunta por el tramo `T-12`, que no existe: la herramienta devolvió un error con los tramos válidos y el modelo lo dijo sin inventar bacheos. En la tarea 2 («del mismo tramo») volvió a pedir `T-12`, la herramienta lo rechazó y no se registró nada.

## Qué se corrió

- **Fecha:** 2026-12-09, de 12:11 a 12:16 (hora de Argentina). El contenedor imprime la hora en UTC (15:11 a 15:16).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403. Docker Engine 29.10.1, Docker Compose 5.8.1. El verificador corrió aparte, en `python:3.13.18-slim` (`python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`), sin red.
- **Paquetes:** `Microsoft.Agents.AI` 1.26.0, `Microsoft.Extensions.AI` 10.11.0, `Microsoft.SemanticKernel` 1.81.0 y `OllamaSharp` 5.5.0, del `Directory.Packages.props` de la raíz del repo. Los transitivos, en la salida de `dotnet list` (abajo).
- **El modelo:** `qwen3.5:4b` en el servidor Ollama local 0.40.11 de [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md), por su API nativa (`/api/chat`, que es la que usa OllamaSharp), en CPU, limitado a 4 CPU y 8 GB, en una máquina compartida con otros procesos. Los tiempos de abajo son de esa máquina.
- **Cómo:** la raíz del repo montada en `/rg`, el contenedor en la red `guias-ia-publica` del servidor (`OLLAMA_URL=http://guias-ia-gateway`), y las órdenes de abajo corridas una tras otra dentro del contenedor, desde `Ejemplos/04-Agentes/03-Agent-Framework/`. La orden completa, desde la raíz del repo:

```bash
docker run --rm --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 -e OLLAMA_URL=http://guias-ia-gateway \
  -v "$PWD":/rg -w /rg/Ejemplos/04-Agentes/03-Agent-Framework mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c "…"
```

## Resultado

| Qué | Resultado |
| --- | --- |
| `dotnet build` | compila sin advertencias ni errores |
| `--marco maf` | 4 llamadas al modelo: tarea 1, pide `consultar_defectos` y responde con los km 3,25 y 7,40; tarea 2, pide `registrar_bacheo(RN99990020, 3.2, 0.6)` y confirma. La tarea 2 empieza con 5 mensajes: la sesión trae la tarea 1 |
| `--marco sk` | lo mismo, con las herramientas `Inspeccion_consultar_defectos` e `Inspeccion_registrar_bacheo`: SK les antepone el nombre del plugin. El `ChatHistory` termina con 9 mensajes |
| `--marco maf --falla` | tarea 1 con `T-12`: la herramienta devuelve «El tramo T-12 no está en el inventario. Tramos válidos: RN99990020, RN99990030.» y el modelo lo dice; tarea 2: pide `registrar_bacheo(T-12, …)`, la herramienta lo rechaza y el modelo lo dice |
| verificador, `corrida-maf/` y `corrida-sk/` | Tarea 1 PASA y tarea 2 PASA en los dos; sale con 0 |
| verificador, `corrida-maf-falla/` | Tarea 1 NO PASA (faltan los km 3,25 y 7,4: la pregunta era por otro tramo) y tarea 2 NO PASA (ningún bacheo nuevo); sale con 1, como se espera |

## Cómo leer una corrida

Cada tarea empieza con `>`. Después, por cada llamada al modelo, el registro (`RegistroDeLlamadas.cs`) escribe:

- `[llamada N al modelo] van X mensajes: …`: qué contexto se mandó, en orden. **Va la conversación entera en cada llamada**: en la llamada 4, los 7 mensajes de las dos tareas;
- `instrucciones, aparte de los mensajes`: en MAF, las instrucciones del agente no son un mensaje más, viajan en las opciones de la llamada; en SK son el primer mensaje del `ChatHistory` («instrucciones»);
- `herramientas ofrecidas`: las descripciones de herramientas, que también van en cada llamada;
- `vuelve:`: lo que devolvió el modelo, un pedido de herramienta o un texto, con el tiempo y los tokens de entrada y de salida.

`[código]` es lo que ejecutó el programa cuando el modelo pidió una herramienta, con lo que la herramienta devolvió: el modelo no toca el inventario. `[respuesta]` es el texto final de la tarea.

## Salida completa

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin. No se recortó nada.

````text
2026-12-09T15:11:13+00:00
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build src/EJ-N11.12.Asistente
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /rg/Ejemplos/04-Agentes/03-Agent-Framework/src/EJ-N11.12.Asistente/EJ-N11.12.Asistente.csproj (in 18.01 sec).
  EJ-N11.12.Asistente -> /rg/Ejemplos/04-Agentes/03-Agent-Framework/src/EJ-N11.12.Asistente/bin/Debug/net10.0/EJ-N11.12.Asistente.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:22.41
[rc=0]

$ dotnet list src/EJ-N11.12.Asistente package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N11.12.Asistente' has the following package references
   [net10.0]: 
   Top-level Package               Requested   Resolved
   > Microsoft.Agents.AI           1.26.0      1.26.0  
   > Microsoft.Extensions.AI       10.11.0     10.11.0 
   > Microsoft.SemanticKernel      1.81.0      1.81.0  
   > OllamaSharp                   5.5.0       5.5.0   

   Transitive Package                                           Resolved    
   > Azure.AI.OpenAI                                            2.9.0-beta.1
   > Azure.Core                                                 1.51.1      
   > Google.Protobuf                                            3.30.2      
   > Microsoft.Agents.AI.Abstractions                           1.26.0      
   > Microsoft.Bcl.AsyncInterfaces                              10.0.2      
   > Microsoft.Bcl.HashCode                                     1.1.1       
   > Microsoft.Extensions.AI.Abstractions                       10.11.0     
   > Microsoft.Extensions.AI.Evaluation                         10.10.0     
   > Microsoft.Extensions.AI.OpenAI                             10.5.0      
   > Microsoft.Extensions.Caching.Abstractions                  10.0.13     
   > Microsoft.Extensions.Compliance.Abstractions               10.10.0     
   > Microsoft.Extensions.Configuration.Abstractions            10.0.3      
   > Microsoft.Extensions.DependencyInjection                   10.0.2      
   > Microsoft.Extensions.DependencyInjection.Abstractions      10.0.13     
   > Microsoft.Extensions.Diagnostics.Abstractions              10.0.3      
   > Microsoft.Extensions.FileProviders.Abstractions            10.0.3      
   > Microsoft.Extensions.FileSystemGlobbing                    10.0.12     
   > Microsoft.Extensions.Hosting.Abstractions                  10.0.3      
   > Microsoft.Extensions.Logging.Abstractions                  10.0.13     
   > Microsoft.Extensions.ObjectPool                            10.0.12     
   > Microsoft.Extensions.Options                               10.0.3      
   > Microsoft.Extensions.Primitives                            10.0.13     
   > Microsoft.Extensions.VectorData.Abstractions               10.10.0     
   > Microsoft.ML.Tokenizers                                    2.0.0       
   > Microsoft.SemanticKernel.Abstractions                      1.81.0      
   > Microsoft.SemanticKernel.Connectors.AzureOpenAI            1.81.0      
   > Microsoft.SemanticKernel.Connectors.OpenAI                 1.81.0      
   > Microsoft.SemanticKernel.Core                              1.81.0      
   > OpenAI                                                     2.10.0      
   > System.ClientModel                                         1.10.0      
   > System.Memory.Data                                         10.0.3      
   > System.Numerics.Tensors                                    10.0.13     

[rc=0]

$ dotnet run --project src/EJ-N11.12.Asistente -- --marco maf
EJ-N11.12 · marco MAF · Microsoft.Agents.AI 1.26.0 · Microsoft.SemanticKernel 1.81.0 · Microsoft.Extensions.AI 10.11.0 · OllamaSharp 5.5.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: AgentSession

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [llamada 1 al modelo] van 1 mensajes: persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide consultar_defectos(tramo: RN99990020)
      (28.1 s · tokens: 587 de entrada, 38 de salida)
   [código] consultar_defectos(tramo: "RN99990020") -> {"tramo":"RN99990020","bacheosSinReparar":[{"progresivaKm":3.25,"areaM2":1.80,"estado":"Detectado"},{"progresivaKm":7.40,"areaM2":0.95,"estado":"Detectado"}]}
   [llamada 2 al modelo] van 3 mensajes: persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.»
      (22.2 s · tokens: 729 de entrada, 62 de salida)
   [respuesta] El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [llamada 3 al modelo] van 5 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide registrar_bacheo(tramo: RN99990020, progresiva_km: 3.2, area_m2: 0.6)
      (24.6 s · tokens: 827 de entrada, 72 de salida)
   [código] registrar_bacheo(tramo: "RN99990020", progresivaKm: 3.2, areaM2: 0.6) -> {"registrado":{"id":"cf39ee8a-cb9d-4875-aaa4-bb6e9f0a0302","tramo":"RN99990020","progresivaKm":3.2,"areaM2":0.6,"estado":"Detectado","fechaAlta":"2026-12-09T15:12:54+00:00","autorAlta":"inspector.ejemplo"}}
   [llamada 4 al modelo] van 7 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.»
      (19.0 s · tokens: 1041 de entrada, 42 de salida)
   [respuesta] Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.

Respuesta de la tarea 1: corrida-maf/respuesta-consulta.md · inventario: corrida-maf/inventario-despues.json
[rc=0]

$ dotnet run --project src/EJ-N11.12.Asistente -- --marco sk
EJ-N11.12 · marco SK · Microsoft.Agents.AI 1.26.0 · Microsoft.SemanticKernel 1.81.0 · Microsoft.Extensions.AI 10.11.0 · OllamaSharp 5.5.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: ChatHistory

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [llamada 1 al modelo] van 2 mensajes: instrucciones → persona
      herramientas ofrecidas: Inspeccion_consultar_defectos, Inspeccion_registrar_bacheo
      vuelve: pide Inspeccion_consultar_defectos(tramo: RN99990020)
      (11.1 s · tokens: 594 de entrada, 42 de salida)
   [código] consultar_defectos(tramo: "RN99990020") -> {"tramo":"RN99990020","bacheosSinReparar":[{"progresivaKm":3.25,"areaM2":1.80,"estado":"Detectado"},{"progresivaKm":7.40,"areaM2":0.95,"estado":"Detectado"}]}
   [llamada 2 al modelo] van 4 mensajes: instrucciones → persona → pedido de herramienta → resultado de herramienta
      herramientas ofrecidas: Inspeccion_consultar_defectos, Inspeccion_registrar_bacheo
      vuelve: «El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.»
      (21.6 s · tokens: 740 de entrada, 62 de salida)
   (5 mensajes en el ChatHistory)
   [respuesta] El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [llamada 3 al modelo] van 6 mensajes: instrucciones → persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona
      herramientas ofrecidas: Inspeccion_consultar_defectos, Inspeccion_registrar_bacheo
      vuelve: pide Inspeccion_registrar_bacheo(tramo: RN99990020, progresiva_km: 3.2, area_m2: 0.6)
      (21.9 s · tokens: 838 de entrada, 75 de salida)
   [código] registrar_bacheo(tramo: "RN99990020", progresivaKm: 3.2, areaM2: 0.6) -> {"registrado":{"id":"e27716dd-5568-4d7e-af80-1cef6eee1085","tramo":"RN99990020","progresivaKm":3.2,"areaM2":0.6,"estado":"Detectado","fechaAlta":"2026-12-09T15:14:10+00:00","autorAlta":"inspector.ejemplo"}}
   [llamada 4 al modelo] van 8 mensajes: instrucciones → persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona → pedido de herramienta → resultado de herramienta
      herramientas ofrecidas: Inspeccion_consultar_defectos, Inspeccion_registrar_bacheo
      vuelve: «Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.»
      (17.5 s · tokens: 1055 de entrada, 42 de salida)
   (9 mensajes en el ChatHistory)
   [respuesta] Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.

Respuesta de la tarea 1: corrida-sk/respuesta-consulta.md · inventario: corrida-sk/inventario-despues.json
[rc=0]

$ dotnet run --project src/EJ-N11.12.Asistente -- --marco maf --falla
EJ-N11.12 · marco MAF · Microsoft.Agents.AI 1.26.0 · Microsoft.SemanticKernel 1.81.0 · Microsoft.Extensions.AI 10.11.0 · OllamaSharp 5.5.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: AgentSession

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo T-12?
   [llamada 1 al modelo] van 1 mensajes: persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide consultar_defectos(tramo: T-12)
      (25.9 s · tokens: 582 de entrada, 33 de salida)
   [código] consultar_defectos(tramo: "T-12") -> {"error":"El tramo T-12 no está en el inventario. Tramos válidos: RN99990020, RN99990030."}
   [llamada 2 al modelo] van 3 mensajes: persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «El tramo T-12 no existe en el inventario; los códigos válidos son RN99990020 y RN99990030.»
      (13.1 s · tokens: 684 de entrada, 40 de salida)
   [respuesta] El tramo T-12 no existe en el inventario; los códigos válidos son RN99990020 y RN99990030.

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [llamada 3 al modelo] van 5 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide registrar_bacheo(tramo: T-12, progresiva_km: 3.2, area_m2: 0.6)
      (20.1 s · tokens: 760 de entrada, 67 de salida)
   [código] registrar_bacheo(tramo: "T-12", progresivaKm: 3.2, areaM2: 0.6) -> {"error":"El tramo T-12 no está en el inventario. No se registró nada."}
   [llamada 4 al modelo] van 7 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «No se pudo registrar el bacheo porque el tramo T-12 no existe en el inventario; los códigos válidos son RN99990020 y RN99990030.»
      (18.4 s · tokens: 877 de entrada, 49 de salida)
   [respuesta] No se pudo registrar el bacheo porque el tramo T-12 no existe en el inventario; los códigos válidos son RN99990020 y RN99990030.

Respuesta de la tarea 1: corrida-maf-falla/respuesta-consulta.md · inventario: corrida-maf-falla/inventario-despues.json
[rc=0]

2026-12-09T15:15:47+00:00
````

Y el verificador común, sobre las tres carpetas que dejó la corrida (desde `03-Agent-Framework/`, en `python:3.13.18-slim`):

````text
2026-12-09T15:16:18+00:00
$ python ../00-Comun/verificar.py --respuesta corrida-maf/respuesta-consulta.md --inventario-despues corrida-maf/inventario-despues.json
== Tarea 1, la consulta: corrida-maf/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida-maf/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]

$ python ../00-Comun/verificar.py --respuesta corrida-sk/respuesta-consulta.md --inventario-despues corrida-sk/inventario-despues.json
== Tarea 1, la consulta: corrida-sk/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida-sk/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]

$ python ../00-Comun/verificar.py --respuesta corrida-maf-falla/respuesta-consulta.md --inventario-despues corrida-maf-falla/inventario-despues.json
== Tarea 1, la consulta: corrida-maf-falla/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   ERROR: falta el bacheo del km 3.25
   ERROR: falta el bacheo del km 7.4
   Tarea 1: NO PASA (2 errores)
== Tarea 2, el registro: corrida-maf-falla/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: hay 0 bacheos nuevos; la tarea pide uno
   Tarea 2: NO PASA (1 errores)
[rc=1]

2026-12-09T15:16:19+00:00
````

## Los archivos que dejó la corrida

- `corrida-maf/` y `corrida-sk/`: la respuesta de la tarea 1 (`respuesta-consulta.md`) y el inventario con el bacheo nuevo (`inventario-despues.json`).
- `corrida-maf-falla/`: lo mismo para la falla provocada; el inventario quedó igual al de partida.

## La primera corrida de SK

En una corrida anterior (el mismo día, de 12:05 a 12:09), el servicio de chat de SK se armó con `cliente.AsChatCompletionService()`, sin `UseKernelFunctionInvocation()`. El modelo pidió `Inspeccion_consultar_defectos(tramo: RN99990020)`, pero **nadie ejecutó la función**: no hubo ninguna línea `[código]`, la respuesta de la tarea 1 llegó vacía, y en la tarea 2 pasó lo mismo con `Inspeccion_registrar_bacheo`. Con `FunctionChoiceBehavior.Auto()` el modelo recibe las funciones, pero, sobre un `IChatClient`, lo que las ejecuta es el eslabón que agrega `UseKernelFunctionInvocation()`. La corrida de arriba ya lo tiene. MAF no lo necesita: `AsAIAgent` agrega su propio eslabón de invocación.

## Notas de la corrida

- **Transitivos por debajo de la versión fija:** `Microsoft.Extensions.AI.OpenAI` resolvió 10.5.0 y `Microsoft.Extensions.AI.Evaluation` 10.10.0, aunque el `Directory.Packages.props` fija 10.11.0 para los dos. El archivo no activa `CentralPackageTransitivePinningEnabled`, así que las versiones fijas valen sólo para los paquetes que el proyecto referencia directamente. Este ejemplo no usa ninguno de los dos.
- **Una versión preliminar:** `Azure.AI.OpenAI` 2.9.0-beta.1 llega con `Microsoft.SemanticKernel` 1.81.0. Este ejemplo no la usa.
- **El aviso de *workloads*** («An issue was encountered verifying workloads») sale del SDK en la imagen y no cambia la compilación.
- **El razonamiento** fue apagado en cada llamada (`Reasoning = ReasoningEffort.None`, que OllamaSharp manda como `"think": false`) y el tope fue de 256 tokens por respuesta.
