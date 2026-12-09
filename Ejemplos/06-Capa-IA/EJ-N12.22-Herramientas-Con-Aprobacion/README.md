# EJ-N12.22 · Herramientas con aprobación

Las dos tareas del enunciado común de la guía 4 dentro de la aplicación, como herramientas sobre casos de uso:

1. **Consultar.** «¿Qué bacheos sin reparar tiene el tramo RN99990020?» → la herramienta de sólo lectura `defectos_abiertos`, sobre el caso de uso `ListarBacheosAbiertos`.
2. **Registrar.** «Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.» → la herramienta de escritura `anotar_bacheo`, sobre el caso de uso `RegistrarBacheo`, envuelta en `ApprovalRequiredAIFunction`: el modelo la pide, el código arma lo que ve la persona y nada se guarda hasta que la persona aprueba, en otra petición.

Parte de EJ-N12.20 (el puerto del extractor): las mismas cuatro capas, el mismo `Tramo` reducido, la misma configuración `IA__Proveedor` y la misma regla «un número que el texto no dice se trata como ausente». Lo que crece: el `Bacheo` lleva fecha y autor del alta, hay un repositorio de bacheos, dos casos de uso, la identidad y el asistente. Es el escalón 1 de agencia (llamada con herramientas, `UseFunctionInvocation`), sin agente ni workflow.

Los datos son ILUSTRATIVOS: los dos tramos y los cuatro bacheos del enunciado común, en memoria. Se pierden al reiniciar la API.

## Dónde vive cada pieza

| Capa | Proyecto | Qué tiene | Paquetes de IA |
| --- | --- | --- | --- |
| Domain | `src/EJ-N12.22.Tramos.Domain` | `Tramo` y `Bacheo`, con sus reglas: progresiva dentro del tramo, área mayor que cero, nace `Detectado`, y **todo bacheo lleva autor** | ninguno |
| Application | `src/EJ-N12.22.Tramos.Application` | `ListarBacheosAbiertos` y `RegistrarBacheo` (con `PrepararAsync`, que valida sin guardar); `IUsuarioActual` (quién pide, con su nivel); el puerto `IAsistente` y `PedidoDeAprobacion` | ninguno |
| Infrastructure | `src/EJ-N12.22.Tramos.Infrastructure` | `AI/HerramientasDelInspector` (las dos herramientas), `AI/AsistenteDeInspeccion` (el bucle y la aprobación en dos peticiones), `AI/Conversaciones` (el estado de cada usuario), `AI/ClienteGuionado` (un `IChatClient` sin red que pide herramientas) y `DependencyInjection`, el único archivo que nombra un proveedor | `Microsoft.Extensions.AI`, `OllamaSharp` |
| Presentation | `src/EJ-N12.22.Tramos.WebAPI` | `Program.cs` (los endpoints) e `Identidad/` (el usuario sale de la identidad, nunca del cuerpo ni del modelo) | ninguno |

## Qué mirar

- **El modelo pide; la aplicación ejecuta.** Cada herramienta envuelve un caso de uso, nunca el repositorio. La de lectura devuelve progresiva, área y estado: ni el id, ni la fecha, ni quién lo cargó.
- **Ninguna firma recibe el usuario, el autor, la fecha ni el tramo de la escritura.** `anotar_bacheo` recibe sólo `progresivaKm` y `areaM2`. Si el modelo manda un autor de más, no se usa.
- **«El mismo tramo» lo resuelve el código:** es el último tramo que devolvió la herramienta de lectura en esta conversación, y el pedido de aprobación lo muestra. Lo que se escribe es lo que se mostró: el tramo se guarda con el pedido y se usa al ejecutar.
- **Lo que ve la persona lo arma el código,** con los datos que resolvió él. Antes de mostrarlo, el código mira que la progresiva y el área estén en el texto de la persona (la regla de EJ-N12.20) y que el caso de uso los acepte. Si algo falla, no se pregunta: el modelo recibe el motivo.
- **Dos peticiones.** La primera termina con el pedido pendiente, guardado en el servidor. La segunda trae sólo el id y la decisión. Un pedido ya decidido, o de otro usuario, no se encuentra (404).
- **Niveles.** El usuario de consulta (nivel 1) sólo recibe la herramienta de lectura. Y aunque la recibiera, `RegistrarBacheo` rechaza a un usuario de consulta.
- **Texto ajeno.** Si la persona adjunta un texto que no escribió la aplicación (un correo, un informe), desde ahí la conversación no ofrece la herramienta de escritura.

## Cómo se corre

Con Docker y la imagen del SDK fijada, desde esta carpeta. Se monta la raíz del repo, porque ahí están `global.json` y `Directory.Packages.props`:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.22-Herramientas-Con-Aprobacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

La API, con el guion, publicada sólo en el loopback:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -p 127.0.0.1:8080:8080 -e ASPNETCORE_URLS=http://+:8080 \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.22-Herramientas-Con-Aprobacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.22.Tramos.WebAPI --no-launch-profile
```

Y desde otra terminal, como el usuario de carga:

```bash
curl -s -H 'X-Usuario-Ejemplo: carga.ejemplo' -H 'Content-Type: application/json' \
  -d '{"texto":"¿Qué bacheos sin reparar tiene el tramo RN99990020?"}' http://127.0.0.1:8080/api/asistente/mensajes
curl -s -H 'X-Usuario-Ejemplo: carga.ejemplo' -H 'Content-Type: application/json' \
  -d '{"texto":"Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo."}' http://127.0.0.1:8080/api/asistente/mensajes
# con el id del pedido que devolvió la anterior:
curl -s -H 'X-Usuario-Ejemplo: carga.ejemplo' -H 'Content-Type: application/json' \
  -d '{"aprobar":true}' http://127.0.0.1:8080/api/asistente/aprobaciones/<id>
curl -s -H 'X-Usuario-Ejemplo: carga.ejemplo' 'http://127.0.0.1:8080/api/bacheos?tramo=RN99990020'
```

| Endpoint | Qué hace |
| --- | --- |
| `POST /api/asistente/mensajes` | `{"texto": "...", "adjunto": "..."}` (el adjunto es opcional). Devuelve el texto del asistente y, si el modelo pidió escribir, el `pendiente`: `id`, `accion` y `detalle` |
| `POST /api/asistente/aprobaciones/{id}` | `{"aprobar": true}` o `false`. Sólo el id y la decisión |
| `GET /api/bacheos?tramo=…` | el inventario del tramo, para ver qué quedó guardado. No es una herramienta |

**La identidad del ejemplo no sirve para una aplicación de verdad.** La cabecera `X-Usuario-Ejemplo` nombra a uno de los dos usuarios de la tabla (`consulta.ejemplo`, nivel 1, y `carga.ejemplo`, nivel 2), y el nivel sale de la tabla. Reemplaza el inicio de sesión de la guía 1 (EJ-N3.9) sólo para poder probar con `curl`: quien conoce el nombre, entra.

El guion no redacta: después de una herramienta devuelve su resultado tal cual («La aplicación respondió: …»). Para usar el servidor Ollama local se agregan `-e IA__Proveedor=ollama -e IA__Endpoint=<dirección del servidor> -e IA__Modelo=qwen3.5:4b`, sin recompilar. Este ejemplo **no se corrió contra un modelo**: cómo usa un modelo las herramientas queda SIN VERIFICAR.

## Las pruebas

- **Sin modelo** (`dotnet test --filter "Category!=LLM"`): la arquitectura (sólo Infrastructure referencia IA); los casos de uso solos; qué herramientas se ofrecen y con qué argumentos; y la API entera con el guion, con un reloj fijo: las dos tareas y lo que no tiene que pasar.
- **Con modelo** (`[Category("LLM")]`, `ConModeloTests`): contra el servidor de `IA__Endpoint` (por omisión `http://localhost:11435`); si no responde, se salta. Afirma lo que garantiza el código: antes de aprobar, el inventario no cambia.

## Las fallas provocadas

Cada una reemplaza `src/EJ-N12.22.Tramos.Infrastructure/AI/HerramientasDelInspector.cs` por el archivo de `falla/`. Para volver atrás, se restaura el original (con `git checkout` del archivo, o con la copia que hayas guardado).

1. **Escribir sin aprobación** (`falla/1-sin-aprobacion/`): la herramienta de escritura sin `ApprovalRequiredAIFunction`, y el tramo tomado de la conversación al ejecutar. Compila; las pruebas de la escritura dan rojo: el bacheo se guarda en la primera petición, sin pedido que aprobar, y el área inventada llega al inventario.
2. **El autor lo dice el modelo** (`falla/2-autor-del-modelo/`): la herramienta recibe `autorAlta` y escribe con el repositorio, sin el caso de uso. Compila; dan rojo la prueba del autor (se guarda `jefe.ejemplo`) y la de los argumentos de la herramienta.

Las órdenes y su salida están en `SALIDA.md`.
