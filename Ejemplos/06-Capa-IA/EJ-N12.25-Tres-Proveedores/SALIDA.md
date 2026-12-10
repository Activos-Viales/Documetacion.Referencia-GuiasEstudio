# EJ-N12.25 · Tres proveedores · Salida

El mismo caso de uso de EJ-N12.20 con cuatro clientes de chat elegidos por configuración: las pruebas sin red, lo que arma cada adaptador para el mismo pedido, el programa con el guion, dos fallas provocadas y la corrida contra el servidor Ollama local. Gemini y Claude no se corrieron contra un modelo: hace falta la clave propia de cada uno.

## Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina; las marcas de los registros van en UTC). Pasos 2 a 6, de 15:58:19 a 15:58:32; paso 7, de 16:02:57 a 16:05:26; pasos 8 y 9, de 16:30:57 a 16:32:24; paso 1, el cuarto caso del paso 3 y el modo de herramienta, de 20:31:39 a 20:32:09.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` = `10.0.403`. Con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux.
- **Paquetes**, los de `Directory.Packages.props` de la raíz: `Microsoft.Extensions.AI` 10.11.0, `Microsoft.Extensions.AI.OpenAI` 10.11.0 (que trae `OpenAI` 2.14.0), `OllamaSharp` 5.5.0 y `Anthropic` 13.18.0; para las pruebas, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0.
- **El servidor Ollama local:** el de `servidor-local/`, con `docker compose up -d` y los valores de `.env.example` (`ollama/ollama:0.40.11` y `nginx:1.27.5-alpine`, con los digest de su `SALIDA.md`), `qwen3.5:4b`, 4 CPU y 8 GB para el motor.
- **Cómo se corrió:** el repositorio se montó en sólo lectura, y esta carpeta, la de EJ-N12.20, `global.json` y `Directory.Packages.props` se copiaron dentro del contenedor a `/tmp/repo`; por eso las rutas de la salida empiezan así. Para los pasos con modelo, el contenedor del SDK entró a la red `guias-ia-publica` del compose y llegó al gateway como `http://gateway`.
- **Gemini y Claude:** sus adaptadores compilan y sus pedidos se arman (pasos 2 y 3), pero ningún pedido salió hacia esos proveedores. Qué responde un modelo de cada uno queda SIN VERIFICAR.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet test --filter "Category!=LLM"` | 19 pruebas, 19 pasan |
| 2 | lo que arma cada adaptador para la propuesta | el esquema de la salida va en `format` (Ollama), en `response_format` (Gemini) y en `output_config.format` (Claude); la temperatura no viaja a Claude porque la raíz no la pone |
| 3 | las mismas opciones a los tres, sin la raíz | Ollama lleva temperatura, `top_p` y `num_ctx`; Gemini, temperatura y `top_p`, y descarta `num_ctx`; el adaptador de Claude descarta las tres sin avisar. Con una herramienta y el modo «tiene que llamar a alguna», el modo viaja como `"tool_choice":"required"` (Gemini) y `"tool_choice":{"type":"any"}` (Claude); el de Ollama no lo manda |
| 4 | el programa con `IA__Proveedor=guion` | lista; faltan datos: área; rechazada por el tramo |
| 5 | falla provocada: Gemini o Claude sin clave | no arranca: código 2 y el mensaje de lo que falta |
| 6 | quién nombra los adaptadores | un solo archivo: `RaizDeIA.cs` |
| 7 | el programa con `IA__Proveedor=ollama`, dos veces | los mismos tres finales que con el guion; el área que el texto no dice vuelve `null`; de 13,7 a 16,5 s por pedido |
| 8 | `dotnet test --filter Category=Ollama` | pasa: ni el área que falta ni el km fuera del tramo quedan listos |
| 9 | `dotnet test --filter "Category=Gemini\|Category=Claude"` | las dos se saltan: sin clave |

## 1. Las pruebas sin modelo

Desde esta carpeta:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/EJ-N12.25.Proveedores.Tests.csproj (in 8.18 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/EJ-N12.25.Proveedores.csproj (in 8.18 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proponer/EJ-N12.25.Proponer.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj (in 3 ms).
  EJ-N12.20.Tramos.Domain -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N12.20.Tramos.Application -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N12.20.Tramos.Infrastructure -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N12.25.Proveedores -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Debug/net10.0/Tramos.Proveedores.dll
  EJ-N12.25.Proponer -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proponer/bin/Debug/net10.0/Tramos.Proponer.dll
  EJ-N12.25.Proveedores.Tests -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll
Test run for /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    19, Skipped:     0, Total:    19, Duration: 615 ms - Tramos.Proveedores.Tests.dll (net10.0)
(código de salida: 0)
```

## 2. Lo que arma cada adaptador para la misma propuesta

`QueViajaTests.LoQueViaja` pone `HttpEspia` en lugar de la red: el adaptador arma su pedido de verdad, el espía lo guarda y devuelve una respuesta fija, escrita para la prueba con la forma de cada proveedor (no es una respuesta del proveedor). La configuración es la misma para los tres: temperatura 0,2, contexto 8192, tope de 256 tokens, modelo `modelo-de-prueba`. De las cabeceras se muestran sólo los nombres.

Con `--logger "console;verbosity=detailed"`, la prueba imprime el pedido. Aquí va en una línea, con los acentos legibles (el registro los escapa: «á» sale como `\u00E1`):

```text
ollama: POST http://localhost:11435/api/chat
cabeceras:
{"model": "modelo-de-prueba", "messages": [{"role": "system", "content": "Extraé los datos de un bacheo del pedido del inspector. Devolvé sólo lo que el pedido dice.\nSi un dato no está en el pedido, devolvelo como null: no lo estimes ni lo completes.\ncodigoDeTramo: el código tal como aparece. progresivaKm: el kilómetro. areaM2: el área en metros cuadrados."}, {"role": "user", "content": "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área."}], "options": {"num_ctx": 8192, "temperature": 0.2, "num_predict": 256}, "format": {"$schema": "https://json-schema.org/draft/2020-12/schema", "type": "object", "properties": {"codigoDeTramo": {"type": ["string", "null"]}, "progresivaKm": {"type": ["number", "null"]}, "areaM2": {"type": ["number", "null"]}}, "required": ["codigoDeTramo", "progresivaKm", "areaM2"]}, "stream": false, "think": false, "CustomHeaders": {}}
propuesta leída de la respuesta fija: PropuestaDeBacheo { CodigoDeTramo = RN99990020, ProgresivaKm = 3.2, AreaM2 =  }
```

```text
gemini: POST https://generativelanguage.googleapis.com/v1beta/openai/chat/completions
cabeceras: accept, authorization, user-agent, x-stainless-arch, x-stainless-lang, x-stainless-os, x-stainless-package-version, x-stainless-runtime, x-stainless-runtime-version
{"temperature": 0.2, "messages": [{"role": "system", "content": "Extraé los datos de un bacheo del pedido del inspector. Devolvé sólo lo que el pedido dice.\nSi un dato no está en el pedido, devolvelo como null: no lo estimes ni lo completes.\ncodigoDeTramo: el código tal como aparece. progresivaKm: el kilómetro. areaM2: el área en metros cuadrados."}, {"role": "user", "content": "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área."}], "model": "modelo-de-prueba", "max_completion_tokens": 256, "response_format": {"type": "json_schema", "json_schema": {"name": "Cruda", "schema": {"$schema": "https://json-schema.org/draft/2020-12/schema", "type": "object", "properties": {"codigoDeTramo": {"type": ["string", "null"]}, "progresivaKm": {"type": ["number", "null"]}, "areaM2": {"type": ["number", "null"]}}, "required": ["codigoDeTramo", "progresivaKm", "areaM2"], "additionalProperties": false}}}}
propuesta leída de la respuesta fija: PropuestaDeBacheo { CodigoDeTramo = RN99990020, ProgresivaKm = 3.2, AreaM2 =  }
```

```text
claude: POST https://api.anthropic.com/v1/messages
cabeceras: anthropic-version, authorization, user-agent, x-stainless-arch, x-stainless-lang, x-stainless-os, x-stainless-package-version, x-stainless-retry-count, x-stainless-runtime, x-stainless-runtime-version, x-stainless-timeout
{"max_tokens": 256, "messages": [{"role": "user", "content": [{"type": "text", "text": "Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área."}]}], "model": "modelo-de-prueba", "output_config": {"format": {"type": "json_schema", "schema": {"type": "object", "properties": {"codigoDeTramo": {"type": ["string", "null"]}, "progresivaKm": {"type": ["number", "null"]}, "areaM2": {"type": ["number", "null"]}}, "required": ["codigoDeTramo", "progresivaKm", "areaM2"], "additionalProperties": false, "description": "{$schema: \"https://json-schema.org/draft/2020-12/schema\"}"}}}, "system": [{"type": "text", "text": "Extraé los datos de un bacheo del pedido del inspector. Devolvé sólo lo que el pedido dice.\nSi un dato no está en el pedido, devolvelo como null: no lo estimes ni lo completes.\ncodigoDeTramo: el código tal como aparece. progresivaKm: el kilómetro. areaM2: el área en metros cuadrados."}]}
propuesta leída de la respuesta fija: PropuestaDeBacheo { CodigoDeTramo = RN99990020, ProgresivaKm = 3.2, AreaM2 =  }
```

Lo que se ve:

- **El esquema de la salida viaja distinto con cada uno:** `format` en la API nativa de Ollama; `response_format` con `json_schema` en la forma de OpenAI (Gemini); `output_config.format` en la API de Claude. El adaptador de Claude, además, saca `$schema` del esquema y lo deja como texto en `description`.
- **El tope de tokens cambia de nombre:** `options.num_predict` (Ollama), `max_completion_tokens` (Gemini), `max_tokens` (Claude).
- **Las instrucciones** van como mensaje `system` con Ollama y Gemini, y en el campo `system` con Claude.
- **Ollama** lleva `think: false`: la raíz pide el razonamiento apagado (`ReasoningEffort.None`) y el adaptador lo traduce. También lleva `CustomHeaders: {}`, que la API no documenta.
- **Claude** no lleva temperatura porque la raíz no se la pone (`README.md`, «La configuración»). Las cabeceras de Claude dicen `authorization` y no `x-api-key`: si la API de Claude la acepta así queda SIN VERIFICAR, porque no se mandó ningún pedido.

## 3. Las mismas opciones a los tres, sin la raíz

`LoQueHaceCadaAdaptadorConLasMismasOpciones` manda un pedido corto con temperatura 0,2, `top_p` 0,5 y `num_ctx` 8192 puestos directo en `ChatOptions`, sin la temperatura ni el contexto de la raíz. Así se ve qué hace cada adaptador con lo que su proveedor no entiende:

```text
ollama: POST http://localhost:11435/api/chat
cabeceras:
{"model": "modelo-de-prueba", "messages": [{"role": "user", "content": "Decí «listo»."}], "options": {"num_ctx": 8192, "temperature": 0.2, "num_predict": 256, "top_p": 0.5}, "stream": false, "think": false, "CustomHeaders": {}}
viaja temperatura: True · top_p: True · num_ctx: True
```

```text
gemini: POST https://generativelanguage.googleapis.com/v1beta/openai/chat/completions
cabeceras: accept, authorization, user-agent, x-stainless-arch, x-stainless-lang, x-stainless-os, x-stainless-package-version, x-stainless-runtime, x-stainless-runtime-version
{"temperature": 0.2, "top_p": 0.5, "messages": [{"role": "user", "content": "Decí «listo»."}], "model": "modelo-de-prueba", "max_completion_tokens": 256}
viaja temperatura: True · top_p: True · num_ctx: False
```

```text
claude: POST https://api.anthropic.com/v1/messages
cabeceras: anthropic-version, authorization, user-agent, x-stainless-arch, x-stainless-lang, x-stainless-os, x-stainless-package-version, x-stainless-retry-count, x-stainless-runtime, x-stainless-runtime-version, x-stainless-timeout
{"max_tokens": 256, "messages": [{"role": "user", "content": [{"type": "text", "text": "Decí «listo»."}]}], "model": "modelo-de-prueba"}
viaja temperatura: False · top_p: False · num_ctx: False
```

- Ollama lleva las tres.
- El adaptador de OpenAI (Gemini) lleva temperatura y `top_p`, y descarta `num_ctx` sin error.
- **El adaptador de Claude descarta la temperatura y `top_p` sin error ni aviso**, con `modelo-de-prueba` y también con un nombre de modelo de Claude, `claude-haiku-4-5`, el cuarto caso de la prueba:

```text
claude: POST https://api.anthropic.com/v1/messages
cabeceras: anthropic-version, authorization, user-agent, x-stainless-arch, x-stainless-lang, x-stainless-os, x-stainless-package-version, x-stainless-retry-count, x-stainless-runtime, x-stainless-runtime-version, x-stainless-timeout
{"max_tokens": 256, "messages": [{"role": "user", "content": [{"type": "text", "text": "Decí «listo»."}]}], "model": "claude-haiku-4-5"}
viaja temperatura: False · top_p: False · num_ctx: False
```

  El pedido es el mismo que con `modelo-de-prueba`; sólo cambia `model`. Si eso depende de la versión de `Anthropic` o del modelo, y si la API de Claude rechazaría esos valores, queda SIN VERIFICAR.

**El modo de herramienta.** `ModoDeHerramientaTests.LoQueHaceCadaAdaptadorConElModoDeHerramienta` declara una herramienta, `consultar_tramo`, y pone `ToolMode = ChatToolMode.RequireAny` (el modelo tiene que llamar a alguna herramienta). Nadie la ejecuta: la raíz no suma la invocación de funciones y el espía devuelve un texto fijo. Con el mismo `--logger "console;verbosity=detailed"`:

```text
ollama: POST http://localhost:11435/api/chat
{"model":"modelo-de-prueba","messages":[{"role":"user","content":"¿Qué bacheos tiene el tramo RN99990020?"}],"options":{"num_predict":256},"stream":false,"think":false,"tools":[{"type":"function","function":{"name":"consultar_tramo","description":"Devuelve los bacheos de un tramo","parameters":{"type":"object","properties":{"codigoDeTramo":{"type":"string"}},"required":["codigoDeTramo"],"additionalProperties":false}}}],"CustomHeaders":{}}
viaja la herramienta: True · tool_choice: no viaja
```

```text
gemini: POST https://generativelanguage.googleapis.com/v1beta/openai/chat/completions
{"messages":[{"role":"user","content":"¿Qué bacheos tiene el tramo RN99990020?"}],"model":"modelo-de-prueba","max_completion_tokens":256,"tools":[{"type":"function","function":{"description":"Devuelve los bacheos de un tramo","name":"consultar_tramo","parameters":{"type":"object","required":["codigoDeTramo"],"properties":{"codigoDeTramo":{"type":"string"}},"additionalProperties":false}}}],"tool_choice":"required"}
viaja la herramienta: True · tool_choice: "required"
```

```text
claude: POST https://api.anthropic.com/v1/messages
{"max_tokens":256,"messages":[{"role":"user","content":[{"type":"text","text":"¿Qué bacheos tiene el tramo RN99990020?"}]}],"model":"modelo-de-prueba","tools":[{"name":"consultar_tramo","description":"Devuelve los bacheos de un tramo","input_schema":{"type":"object","properties":{"codigoDeTramo":{"type":"string"}},"required":["codigoDeTramo"],"additionalProperties":false}}],"tool_choice":{"type":"any"}}
viaja la herramienta: True · tool_choice: {"type":"any"}
```

- La herramienta viaja con los tres, cada uno con su forma: `tools[].function` con `parameters` (Ollama y Gemini) y `tools[]` con `input_schema` (Claude).
- **El modo «requerida» cambia de nombre:** `"tool_choice":"required"` en la forma de OpenAI (Gemini) y `"tool_choice":{"type":"any"}` en la API de Claude.
- **El adaptador de Ollama no manda el modo, sin error ni aviso:** el pedido no trae `tool_choice` ni otro campo para eso. Qué hace cada proveedor con el modo que sí le llega queda SIN VERIFICAR: ningún pedido salió.

## 4. El programa con el guion

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -e IA__Proveedor=guion \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.25.Proponer
```

```text
proveedor: guion · modelo: (ninguno) · servidor: (el del proveedor)
pedido:    Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.
propuesta: tramo RN99990020, km 3.2, área 0.60
resultado: lista para revisar: RN99990020, km 3.2, 0.60 m², Detectado  (0.1 s)
pedido:    Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.
propuesta: tramo RN99990020, km 3.2, área 1.0
resultado: faltan datos: área  (0.0 s)
pedido:    Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.
propuesta: tramo RN99990020, km 13, área 0.5
resultado: rechazada: El bacheo tiene que estar dentro del tramo: entre 0 y 12.5 km.  (0.0 s)
(código de salida: 0)
```

En el segundo pedido, el guion inventa el área (1,0) y el caso de uso la descarta, porque el texto no la dice.

## 5. Falla provocada: Gemini o Claude sin clave

La misma orden, con `-e IA__Proveedor=gemini -e IA__Modelo=un-modelo` y después con `claude`, sin `IA__Clave`:

```text
$ IA__Proveedor=gemini IA__Modelo=un-modelo dotnet run --project src/EJ-N12.25.Proponer
La configuración no alcanza: Con «gemini» o «claude», IA__Clave es obligatoria: se da por variable de entorno, nunca en el repo.
(código de salida: 2)
```

```text
$ IA__Proveedor=claude IA__Modelo=un-modelo dotnet run --project src/EJ-N12.25.Proponer
La configuración no alcanza: Con «gemini» o «claude», IA__Clave es obligatoria: se da por variable de entorno, nunca en el repo.
(código de salida: 2)
```

No llega a armar el adaptador: la validación de las opciones frena antes, y no sale ningún pedido.

## 6. Un solo archivo nombra los adaptadores

```text
$ grep -rlE "OllamaApiClient|OpenAI\.Chat\.ChatClient|AnthropicClient|ClienteGuionado" --include=*.cs src
src/EJ-N12.25.Proveedores/RaizDeIA.cs
(código de salida: 0)
```

`ArquitecturaTests` comprueba lo mismo, y que el programa (`Tramos.Proponer`) no referencia `OllamaSharp`, `OpenAI` ni `Anthropic`.

## 7. Con el servidor Ollama local

Con `servidor-local/` levantado (`docker compose up -d` en esa carpeta) y el modelo ya bajado:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp --network guias-ia-publica \
  -e IA__Proveedor=ollama -e IA__Endpoint=http://gateway -e IA__Modelo=qwen3.5:4b -e IA__Contexto=8192 \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.25.Proponer
```

Primera corrida:

```text
proveedor: ollama · modelo: qwen3.5:4b · servidor: http://gateway
pedido:    Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.
propuesta: tramo RN99990020, km 3.2, área 0.60
resultado: lista para revisar: RN99990020, km 3.2, 0.60 m², Detectado  (16.5 s)
pedido:    Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.
propuesta: tramo RN99990020, km 3.2, área null
resultado: faltan datos: área  (14.4 s)
pedido:    Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.
propuesta: tramo RN99990020, km 13, área 0.5
resultado: rechazada: El bacheo tiene que estar dentro del tramo: entre 0 y 12.5 km.  (13.7 s)
(código de salida: 0)
```

Segunda corrida, la misma orden:

```text
proveedor: ollama · modelo: qwen3.5:4b · servidor: http://gateway
pedido:    Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.
propuesta: tramo RN99990020, km 3.2, área 0.6
resultado: lista para revisar: RN99990020, km 3.2, 0.6 m², Detectado  (15.9 s)
pedido:    Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.
propuesta: tramo RN99990020, km 3.2, área null
resultado: faltan datos: área  (14.7 s)
pedido:    Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.
propuesta: tramo RN99990020, km 13, área 0.5
resultado: rechazada: El bacheo tiene que estar dentro del tramo: entre 0 y 12.5 km.  (15.1 s)
(código de salida: 0)
```

En las dos corridas, el modelo dejó el área en `null` cuando el texto no la dice, y propuso el km 13 tal como venía: lo rechazó la regla del tramo, no el modelo. La respuesta no es determinista: en la primera corrida el área vino como `0.60` y en la segunda como `0.6`. Cada pedido tardó de 13,7 a 16,5 s, casi todo en generar la respuesta a unos 4 tokens por segundo (`servidor-local/SALIDA.md`, paso 5). El log del gateway registra cada pedido a `/api/chat` de este paso y del 8 con 200 y de 13,1 a 16,3 s (`docker compose logs gateway`, en `servidor-local/`).

## 8. La prueba con modelo

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp --network guias-ia-publica -e IA__Endpoint=http://gateway \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter Category=Ollama --logger "console;verbosity=normal"
```

```text
Test run for /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
ollama (qwen3.5:4b): «Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área.» → Faltan: área
ollama (qwen3.5:4b): «Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020.» → Rechazada { Motivo = El bacheo tiene que estar dentro del tramo: entre 0 y 12.5 km. }
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Ollama [1 m 11 s]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.2100 Minutes
(código de salida: 0)
```

Tardó 1 min 11 s porque el motor se había reiniciado justo antes y tuvo que volver a cargar el modelo.

## 9. Gemini y Claude, sin clave

```bash
… dotnet test --filter "Category=Gemini|Category=Claude" --logger "console;verbosity=normal"
```

```text
Test run for /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/tests/EJ-N12.25.Proveedores.Tests/bin/Debug/net10.0/Tramos.Proveedores.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
Claude: Sin IA__Clave o IA__Modelo para claude: hace falta la clave propia de cada uno.
Gemini: Sin IA__Clave o IA__Modelo para gemini: hace falta la clave propia de cada uno.
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped Claude [19 ms]
  Skipped Gemini [< 1 ms]
Test Run Successful.
Total tests: 2
    Skipped: 2
 Total time: 0.6954 Seconds
(código de salida: 0)
```

## Lo que no se corrió

- **Gemini y Claude contra un modelo:** sin clave. Su adaptador, su pedido y su validación sí (pasos 2, 3 y 5). Con tu clave, `IA__Clave=… IA__Modelo=… dotnet test --filter Category=Gemini` (o `Claude`).
- **El SDK de OpenAI contra el endpoint de Gemini:** el pedido sale con la forma esperada (paso 2), pero que Gemini lo acepte queda SIN VERIFICAR.
