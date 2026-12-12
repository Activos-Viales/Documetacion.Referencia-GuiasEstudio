# EJ-N12.25 · Tres proveedores, tres adaptadores, un puerto

> **Antes de usar Gemini: qué datos salen de tu máquina.** En el nivel gratuito de la API de Gemini, las condiciones dicen que Google «uses the content you submit to the Services and any generated responses to provide, improve, and develop» sus productos, que «human reviewers may read, annotate, and process your API input and output», y piden «Do not submit sensitive, confidential, or personal information to the Unpaid Services» (https://aistudio.google.com/docs/terms, vigentes desde el 23/3/2026; leídas el 2026-12-09). Por eso, a Gemini sólo le mandás datos inventados, como los de este ejemplo: nunca datos de un sistema real ni de un organismo. Antes de usarlo, volvé a leer las condiciones vigentes.

> **Gemini y Claude necesitan tu clave propia.** Este ejemplo trae los tres adaptadores escritos y compilados, pero sólo el del servidor Ollama local se corrió contra un modelo. Para correr Gemini o Claude hace falta la clave de API de cada uno, a tu nombre; sin ella, sus pruebas se saltan y el programa no arranca (lo muestra `SALIDA.md`). Lo que hagan con un modelo de verdad queda SIN VERIFICAR.

El mismo caso de uso de EJ-N12.20 («de este texto, ¿qué bacheo se quiere anotar?») habla con cuatro clientes de chat distintos, y se cambia de uno a otro **sólo con variables de entorno**:

| `IA__Proveedor` | Adaptador (`IChatClient`) | Paquete | Por dónde va |
| --- | --- | --- | --- |
| `guion` | `ClienteGuionado` de EJ-N12.20 | — | sin red ni modelo |
| `ollama` | `OllamaApiClient` | `OllamaSharp` 5.5.0 | la API nativa de Ollama (`/api/chat`) |
| `gemini` | `ChatClient` de OpenAI, con `AsIChatClient()` | `Microsoft.Extensions.AI.OpenAI` 10.11.0 (trae `OpenAI` 2.14.0) | el endpoint de Gemini compatible con OpenAI |
| `claude` | `AnthropicClient`, con `AsIChatClient(…)` | `Anthropic` 13.18.0 | la API de mensajes de Claude |

## Qué tiene

- `src/EJ-N12.25.Proveedores/RaizDeIA.cs`: la raíz de composición. **Es el único archivo que nombra los adaptadores** (una prueba lo verifica, y también un `grep`). Debajo de cada adaptador fija lo que viaja: el tope de tokens para los tres, la temperatura para Ollama y Gemini, `num_ctx` y el razonamiento apagado sólo para Ollama.
- `src/EJ-N12.25.Proveedores/OpcionesDeProveedor.cs`: la sección `IA` de la configuración, y la validación que frena el arranque si falta un dato.
- `src/EJ-N12.25.Proponer/`: un programa de línea de órdenes que corre el caso de uso con tres pedidos y muestra, para cada uno, la propuesta del modelo y lo que decidieron las reglas. No referencia ningún paquete de proveedor.
- `tests/EJ-N12.25.Proveedores.Tests/`: sin red, qué pedido arma cada adaptador (`QueViajaTests`) y qué hace cada uno con el modo de herramienta (`ModoDeHerramientaTests`), la elección por configuración (`RaizDeIATests`) y la regla de dependencia (`ArquitecturaTests`). Con modelo, `ConModeloTests`, con las categorías `LLM` y `Ollama`, `Gemini` o `Claude`.
- `servidor-local/`: el servidor Ollama local en contenedores (su propio `README.md`). Levantalo antes de correr con `ollama`.

Parte de EJ-N12.20 **sin tocarlo**: usa su caso de uso (`ProponerBacheoDesdeTexto`), su puerto (`IExtractorDeBacheo`), su adaptador del puerto (`ExtractorDeBacheo`) y su guion, por referencia de proyecto.

## La configuración

| Variable | `ollama` | `gemini` | `claude` |
| --- | --- | --- | --- |
| `IA__Proveedor` | `ollama` | `gemini` | `claude` |
| `IA__Endpoint` | obligatoria; por ejemplo `http://localhost:11435` | por omisión `https://generativelanguage.googleapis.com/v1beta/openai/` | por omisión `https://api.anthropic.com` |
| `IA__Modelo` | `qwen3.5:4b` | el que elijas; el nombre vigente, en la página de Gemini | el que elijas; el nombre vigente, en la página de Claude |
| `IA__Clave` | no se usa | tu clave, sólo por variable de entorno | tu clave, sólo por variable de entorno |
| `IA__Temperatura` | viaja | viaja | **no se envía** |
| `IA__Contexto` | viaja como `num_ctx` | no existe | no existe |

Ninguna clave va en el repositorio ni en `appsettings.json`.

## Cómo se corre

Desde esta carpeta, sin instalar el SDK (la imagen fija la versión):

```bash
# Sin modelo: las pruebas, y el programa con el guion
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"

# Con el servidor Ollama local (antes: cd servidor-local && docker compose up -d)
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp --network guias-ia-publica \
  -e IA__Proveedor=ollama -e IA__Endpoint=http://gateway -e IA__Modelo=qwen3.5:4b -e IA__Contexto=8192 \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.25.Proponer
```

El contenedor del SDK entra a la red del compose (`guias-ia-publica`) y llega al gateway por su nombre de servicio. Si tenés el SDK de .NET 10 instalado, es lo mismo con `IA__Endpoint=http://localhost:11435` y `dotnet run --project src/EJ-N12.25.Proponer`.

Con tu clave, Gemini o Claude se prueban así (`<proveedor>` es `Gemini` o `Claude`), con la clave en una variable de tu sesión y nunca escrita en un archivo del repo:

```bash
IA__Clave=… IA__Modelo=… dotnet test --filter Category=<proveedor>
```

## Lo que muestra

- La propuesta del modelo es eso, una propuesta: el caso de uso descarta lo que el texto no dice y las reglas del tramo rechazan lo imposible, con cualquier proveedor.
- Cambiar de proveedor no toca el caso de uso ni el adaptador del puerto: cambia la raíz de composición, que elige por configuración.
- Lo que cambia entre proveedores se ve en el pedido: dónde va el esquema de la salida, cómo se llama el tope de tokens, qué opciones viajan y cuáles se pierden (`SALIDA.md`, pasos 2 y 3).

Los datos son inventados (ILUSTRATIVOS).
