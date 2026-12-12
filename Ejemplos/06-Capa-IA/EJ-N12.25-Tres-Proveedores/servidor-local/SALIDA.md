# EJ-N12.25 · servidor-local · Salida

El ecosistema de IA local de `compose.yaml`: se levanta, se prueba antes y después de bajar el modelo, se mide en CPU, se prueba lo que llama un editor (`/v1`) y se provocan las dos fallas de «Problemas frecuentes» del `README.md`.

## Qué se corrió

- **Fecha:** 2026-12-09, de 09:04:52 a 09:16:02 (hora de Argentina). Los logs del gateway y del motor muestran la hora UTC (12:04 a 12:16).
- **Docker:** Engine 29.10.1 y Docker Compose v5.8.1, en Linux.
- **Imágenes**, con su digest:
  - `ollama/ollama:0.40.11` (`sha256:dea72d1e22270fe095b68fdf756d2b489d615643c5a2eaebbc5f569181e322d8`); `/api/version` responde `0.40.11`;
  - `nginx:1.27.5-alpine` (`sha256:65645c7bb6a0661892a8b03b89d0743208a18dd2f3f17a54ef4b76fb8e2f2a10`).
  - La interfaz web (`ghcr.io/open-webui/open-webui:v0.10.2`) **no se levantó**: el perfil `web` sólo se validó con `docker compose config` (paso 10). El compose le da la dirección interna del motor (`OLLAMA_BASE_URL: http://motor:11434`), no la del gateway. La interfaz se levantó después, en un contenedor aparte (paso 15).
- **Modelo:** `qwen3.5:4b` (4,2 B de parámetros, Q4_K_M, 3.324.173.934 bytes en el volumen).
- **La máquina:** una máquina Linux de 24 hilos, compartida con otros procesos durante la corrida. El motor corrió limitado a **4 CPU y 8 GB** (`MOTOR_CPUS` y `MOTOR_MEMORIA` de `.env.example`), como aproximación de una máquina con Ryzen 5 y 16 GB. **No es tu máquina:** tus números van a ser otros, y por eso el paso 5 te enseña a medir los tuyos.
- **Las órdenes** se corrieron en esta carpeta, con `.env` copiado de `.env.example` sin cambios. Los pedidos con cuerpo largo se guardaron en archivos (`pedido.json` y los demás), que se muestran antes de cada orden.
- **Lo tapado:** las direcciones IP internas de la red de Docker, en el log del gateway del paso 8 (`<ip del motor>`, `<ip del cliente>`). En las respuestas largas, el texto se recortó con `…`.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `docker compose up -d` | se crean dos redes, el volumen del modelo, el motor (sano a los 12 s) y el gateway; un solo puerto, `127.0.0.1:11435` |
| 2 | prueba de vida sin modelo | `/api/version` 200; `/api/tags` y `/v1/models`, vacíos: **el servidor responde, pero todavía no está listo** |
| 3 | el motor no sale a internet | `ollama pull` desde el motor falla: la red `guias-ia-interna` es `internal: true` |
| 4 | descarga con el perfil `descarga` | 3,3 GB en 158 s; el motor ya encendido ve el modelo sin reiniciarse |
| 5 | medida en CPU | 4,2 a 4,4 tokens/s de generación; la primera carga, 3,9 s; 3,6 GiB de memoria |
| 6 | `/v1/chat/completions`, lo que llama un editor | 200 con y sin stream; con una herramienta, `finish_reason: tool_calls`; sin `reasoning_effort`, el modelo gasta los 400 tokens en pensar y `content` vuelve vacío (105 s) |
| 7 | memoria según el contexto | 4096: 3,47 GiB · 8192: 3,65 GiB · 16384: 3,90 GiB (`docker stats`) |
| 8 | falla provocada: tope del gateway en 5 s | sin stream: **504 a los 5,005 s**, con 167 bytes; con stream: 200 en 14,6 s |
| 9 | dos pedidos a la vez | el segundo espera mudo 9,8 s antes del primer byte |
| 10 | perfil `web` | `docker compose config` lo valida; no se levantó |
| 11 | `docker compose down` | no queda ningún contenedor ni red; queda el volumen `guias-ia-modelos` |

## 1. Levantar el ecosistema

```console
$ cp .env.example .env
$ docker compose up -d
 Network guias-ia-interna Creating
 Network guias-ia-publica Creating
 Volume guias-ia-modelos Creating
 Volume guias-ia-modelos Created
 Network guias-ia-publica Created
 Network guias-ia-interna Created
 Container guias-ia-motor Creating
 Container guias-ia-motor Created
 Container guias-ia-gateway Creating
 Container guias-ia-gateway Created
 Container guias-ia-motor Starting
 Container guias-ia-motor Started
 Container guias-ia-motor Waiting
 Container guias-ia-motor Healthy
 Container guias-ia-gateway Starting
 Container guias-ia-gateway Started
$ docker compose ps --format 'table {{.Name}}\t{{.Image}}\t{{.Status}}\t{{.Ports}}'
NAME               IMAGE                   STATUS                    PORTS
guias-ia-gateway   nginx:1.27.5-alpine     Up Less than a second     127.0.0.1:11435->80/tcp
guias-ia-motor     ollama/ollama:0.40.11   Up 12 seconds (healthy)   11434/tcp
```

El motor no publica nada (`11434/tcp`, sin flecha): sólo el gateway tiene un puerto en la máquina, y sólo en `127.0.0.1`. El volumen de la interfaz web (`guias-ia-web`) no se crea, porque su perfil no se levantó.

## 2. Prueba de vida, sin modelo

```console
$ curl -s http://localhost:11435/api/version
{"version":"0.40.11"}
$ curl -s http://localhost:11435/api/tags
{"models":[]}
$ curl -s http://localhost:11435/v1/models
{"object":"list","data":null}
$ curl -s -o /dev/null -w '%{http_code}\n' http://localhost:11435/
502
```

El servidor responde, pero la lista de modelos está vacía: todavía no está listo para correr un ejemplo. La raíz `/` da 502 porque la interfaz web no está levantada; el gateway arranca igual (lo dice su log):

```text
2026/12/09 12:05:12 [error] 39#39: *7 interfaz-web could not be resolved (3: Host not found), client: <ip del cliente>, server: , request: "GET / HTTP/1.1", host: "localhost:11435"
```

## 3. El motor no sale a internet

```console
$ docker compose exec motor ollama pull qwen3.5:4b
pulling manifest
Error: pull model manifest: Get "https://registry.ollama.ai/v2/library/qwen3.5/manifests/4b": dial tcp: lookup registry.ollama.ai on 127.0.0.11:53: server misbehaving
$ docker network inspect guias-ia-interna --format '{{.Internal}}'
true
```

## 4. Bajar el modelo (una vez)

```console
$ docker compose --profile descarga run --rm descarga
pulling manifest
pulling e56a899b1540: 100% ▕█████████████████ ▏ 675 MB/675 MB   24 MB/s      0s
pulling a9d0a3e1d8c9: 100% ▕█████████████████ ▏ 2.6 GB/2.6 GB   24 MB/s      0s
pulling b507b9c2f6ca: 100% ▕██████████████████▏   13 B
pulling 9371364b27a5: 100% ▕██████████████████▏   65 B
pulling 788a4d94bc3f: 100% ▕██████████████████▏  177 B
verifying sha256 digest
writing manifest
success
```

La barra de avance se redibuja en la terminal; acá quedan sus líneas finales. Duró 158 s, a unos 24 MB/s. El motor, que ya estaba encendido, ve el modelo sin reiniciarse:

```console
$ curl -s http://localhost:11435/api/tags
{"models":[{"name":"qwen3.5:4b","model":"qwen3.5:4b","modified_at":"2026-12-09T12:07:48.532086504Z","size":3324173934,"digest":"d8b0f5e9760cd1682034f292d7ef72ec46f432149be0df7574bf2d6e92e38c04","details":{"parent_model":"model.gguf","format":"gguf","family":"qwen35","families":["qwen35"],"parameter_size":"4.2B","quantization_level":"Q4_K_M","context_length":262144,"embedding_length":2560,"runner":"llamacpp"},"capabilities":["completion","vision","tools","thinking"]}]}
$ curl -s http://localhost:11435/v1/models
{"object":"list","data":[{"id":"qwen3.5:4b","object":"model","created":1796818068,"owned_by":"library"}]}
```

`capabilities` dice que el modelo usa herramientas (`tools`) y piensa antes de responder (`thinking`). Las dos cosas importan en el paso 6.

## 5. La medida: tokens por segundo en CPU

`pedido.json` (datos inventados):

```json
{"model":"qwen3.5:4b","prompt":"En dos oraciones: ¿qué datos necesita una cuadrilla para ir a reparar un bache en el km 3,2 del tramo T-12?","stream":false,"think":false,"options":{"num_predict":128}}
```

```console
$ curl -s http://localhost:11435/api/generate -d @pedido.json
```

De cada respuesta se toman los campos de la medida (las duraciones vienen en nanosegundos). La velocidad de generación es `eval_count / eval_duration × 10⁹`; la de lectura del prompt, `prompt_eval_count / prompt_eval_duration × 10⁹`:

| Corrida | `load_duration` | `prompt_eval_count` | `prompt_eval_duration` | `eval_count` | `eval_duration` | Generación | Lectura del prompt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1, en frío | 3.907.501.712 | 47 | 1.613.617.000 | 65 | 14.812.096.000 | **4,39 tokens/s** | 29,13 tokens/s |
| 2 | 1.116.222 | 47 | 252.499.000 | 38 | 8.590.645.000 | **4,42 tokens/s** | 186,14 tokens/s |
| 3 | 45.242.204 | 47 | 401.858.000 | 57 | 13.602.189.000 | **4,19 tokens/s** | 116,96 tokens/s |

La primera respuesta, por ejemplo: «La cuadrilla necesita conocer la dirección de servicio específica (como el número de línea o departamento) asignada al km 3,2 del tramo T-12. Además, debe tener a mano los datos georreferenciados exactos…». Las tres terminan con `done_reason: stop`. El contenido no se juzga acá: el paso mide la velocidad.

Qué usa el motor y cuánta memoria:

```console
$ docker compose exec motor ollama ps
NAME          ID              SIZE      PROCESSOR    CONTEXT    RUNNER      UNTIL
qwen3.5:4b    d8b0f5e9760c    8.5 GB    100% CPU     8192       llamacpp    29 minutes from now
$ docker stats --no-stream --format '{{.Name}} cpu={{.CPUPerc}} mem={{.MemUsage}}' guias-ia-motor
guias-ia-motor cpu=0.00% mem=3.646GiB / 8GiB
$ docker compose logs --no-log-prefix motor | grep -E "inference compute|default context"
time=2026-12-09T12:04:55.295Z level=INFO source=types.go:50 msg="inference compute" id=cpu library=cpu compute="" name=cpu description=cpu libdirs=ollama driver="" pci_id="" type="" total="8.0 GiB" available="8.0 GiB"
time=2026-12-09T12:04:55.295Z level=INFO source=routes.go:2566 msg="vram-based default context" total_vram="0 B" default_num_ctx=4096
```

`100% CPU` y `library=cpu`: no hay placa de video en uso. `SIZE` es lo que Ollama estima que ocupa el modelo con su contexto; `docker stats`, lo que el contenedor usa de verdad en ese momento. Sin placa de video, el contexto por omisión sería 4096; el `.env` lo sube a 8192.

## 6. Lo que llama un editor: `/v1/chat/completions`

`chat.json`:

```json
{"model":"qwen3.5:4b","messages":[{"role":"user","content":"Respondé sólo con el número: ¿cuántos kilómetros hay entre el km 3,2 y el km 5,0?"}],"max_tokens":200,"reasoning_effort":"none"}
```

```console
$ curl -s http://localhost:11435/v1/chat/completions -H "Content-Type: application/json" -H "Authorization: Bearer cualquiera" -d @chat.json
{"id":"chatcmpl-676","object":"chat.completion","created":1796818236,"model":"qwen3.5:4b","system_fingerprint":"fp_ollama","choices":[{"index":0,"message":{"role":"assistant","content":"1,8"},"finish_reason":"stop"}],"usage":{"prompt_tokens":40,"prompt_tokens_details":{"cached_tokens":0},"completion_tokens":4,"total_tokens":44}}
```

Respondió en 2,34 s. La clave `cualquiera` no se valida: el servidor Ollama local no la usa. Con `"stream":true` (`chat-stream.json`), la respuesta llega en trozos, y el primero tardó 0,47 s:

```console
$ curl -sN http://localhost:11435/v1/chat/completions -H "Content-Type: application/json" -d @chat-stream.json
data: {"id":"chatcmpl-64","object":"chat.completion.chunk","created":1796818237,"model":"qwen3.5:4b","system_fingerprint":"fp_ollama","choices":[{"index":0,"delta":{"role":"assistant","content":"1"},"finish_reason":null}]}

data: {"id":"chatcmpl-64","object":"chat.completion.chunk","created":1796818237,"model":"qwen3.5:4b","system_fingerprint":"fp_ollama","choices":[{"index":0,"delta":{"content":","},"finish_reason":null}]}
…
data: [DONE]
```

**Con una herramienta** (`herramienta.json`), que es lo que necesita el modo agente de un editor:

```json
{"model":"qwen3.5:4b","messages":[{"role":"user","content":"Leé el archivo src/Program.cs"}],"tools":[{"type":"function","function":{"name":"leer_archivo","description":"Devuelve el contenido de un archivo del proyecto","parameters":{"type":"object","properties":{"ruta":{"type":"string"}},"required":["ruta"]}}}],"max_tokens":200,"reasoning_effort":"none"}
```

```console
$ curl -s http://localhost:11435/v1/chat/completions -H "Content-Type: application/json" -d @herramienta.json
{"id":"chatcmpl-605","object":"chat.completion","created":1796818261,"model":"qwen3.5:4b","system_fingerprint":"fp_ollama","choices":[{"index":0,"message":{"role":"assistant","content":"","tool_calls":[{"id":"call_0pfnkgnt","index":0,"type":"function","function":{"name":"leer_archivo","arguments":"{\"ruta\":\"src/Program.cs\"}"}}]},"finish_reason":"tool_calls"}],"usage":{"prompt_tokens":282,"prompt_tokens_details":{"cached_tokens":0},"completion_tokens":32,"total_tokens":314}}
```

El modelo no lee el archivo: pide que lo lea quien lo llamó (`tool_calls`). Tardó 14,9 s. `/v1` no dice cuánto fue leer los 282 tokens del prompt (que la definición de la herramienta agranda) y cuánto generar los 32 de la respuesta: lo mide el paso 13, por `/api/chat`, y con el modelo ya cargado casi todo el tiempo es generar.

**Sin `reasoning_effort`** (el mismo `chat.json`, sin ese campo y con `"max_tokens":400`), el modelo piensa antes de responder:

```text
content: ''
reasoning (1431 caracteres): Thinking Process:  1.  **Analyze the Request:**     *   Task: Calculate the distance between km 3,2 and km 5,0. …
finish_reason: length
usage: {'prompt_tokens': 38, 'prompt_tokens_details': {'cached_tokens': 36}, 'completion_tokens': 400, 'total_tokens': 438}
[http 200, 104.79 s]
```

Gastó los 400 tokens pensando y no llegó a responder: `content` vuelve vacío, después de 105 s. Las dos primeras líneas del bloque son lo que se leyó de la respuesta JSON (`choices[0].message`); la última, el código y el tiempo que dio `curl`.

## 7. La memoria según el contexto

Para cada largo se recrea el motor con otra variable y se manda un pedido corto (`pedido.json` con `"num_predict":16`):

```console
$ OLLAMA_CONTEXT_LENGTH=4096 docker compose up -d motor
$ curl -s http://localhost:11435/api/generate -d @pedido-corto.json
$ docker stats --no-stream --format 'mem={{.MemUsage}}' guias-ia-motor
$ docker compose exec motor ollama ps
```

| `OLLAMA_CONTEXT_LENGTH` | `docker stats` (memoria usada) | `ollama ps` (`SIZE`) | Carga | Generación |
| --- | --- | --- | --- | --- |
| 4096 | 3,473 GiB | 7,9 GB | 33,7 s (el motor recién recreado) | 4,56 tokens/s |
| 8192 | 3,646 GiB | 8,5 GB | 3,6 s | 4,97 tokens/s |
| 16384 | 3,897 GiB | 9,3 GB | 4,6 s | 4,48 tokens/s |

Las tres corrieron `100% CPU`. Con 16 tokens por corrida, la velocidad es menos precisa que la del paso 5.

## 8. Falla provocada: el gateway corta a los 5 s

```console
$ GATEWAY_TIEMPO_DE_LECTURA=5s docker compose up -d gateway
 Container guias-ia-gateway Recreated
 Container guias-ia-gateway Started
$ curl -s http://localhost:11435/api/generate -d @pedido.json
<html>
<head><title>504 Gateway Time-out</title></head>
<body>
<center><h1>504 Gateway Time-out</h1></center>
<hr><center>nginx/1.27.5</center>
</body>
</html>
```

`curl` tardó 5,006 s. El mismo pedido con `"stream":true` (`pedido-stream.json`) pasa, porque los tokens llegan antes de que se cumplan los 5 s sin recibir nada: 200, primer byte a los 0,71 s, total 14,6 s. El log del gateway:

```console
$ docker compose logs --no-log-prefix gateway | tail -3
2026/12/09 12:14:47 [error] 36#36: *1 upstream timed out (110: Operation timed out) while reading response header from upstream, client: <ip del cliente>, server: , request: "POST /api/generate HTTP/1.1", upstream: "http://<ip del motor>:11434/api/generate", host: "localhost:11435"
09/Dec/2026:12:14:47 +0000 "POST /api/generate HTTP/1.1" 504 167 pedido=5.005 s motor=5.005 s tope=5s
09/Dec/2026:12:15:02 +0000 "POST /api/generate HTTP/1.1" 200 7134 pedido=14.602 s motor=14.601 s tope=5s
```

Así se reconoce que cortó el gateway, y no el cliente ni el motor: un 504 justo en el tope (`pedido=5.005 s`, `tope=5s`) con 167 bytes, que son la página de error de nginx.

## 9. Un pedido por vez

Con el tope de vuelta en el valor de `.env` (`docker compose up -d gateway`), dos pedidos con stream salen al mismo tiempo:

```console
$ for n in A B; do curl -sN -o /dev/null -w "$n: primer byte %{time_starttransfer}s, total %{time_total}s\n" http://localhost:11435/api/generate -d @pedido-stream.json & done; wait
B: primer byte 0.327024s, total 9.517335s
A: primer byte 9.849065s, total 20.145645s
```

El motor atiende uno (`OLLAMA_NUM_PARALLEL=1`); el otro espera 9,8 s sin recibir un solo byte, y después tarda lo mismo que el primero.

## 10. El perfil `web`, sólo validado

```console
$ docker compose --profile web config --services
motor
gateway
interfaz-web
```

## 11. Bajar todo

```console
$ docker compose down
 Container guias-ia-gateway Stopping
 Container guias-ia-gateway Stopped
 Container guias-ia-gateway Removing
 Container guias-ia-gateway Removed
 Container guias-ia-motor Stopping
 Container guias-ia-motor Stopped
 Container guias-ia-motor Removing
 Container guias-ia-motor Removed
 Network guias-ia-interna Removing
 Network guias-ia-publica Removing
 Network guias-ia-interna Removed
 Network guias-ia-publica Removed
$ docker ps -a --filter name=guias-
$ docker volume ls | grep guias-
guias-ia-modelos
```

El volumen queda: la próxima vez, `docker compose up -d` arranca con el modelo ya bajado. Para borrarlo, `docker volume rm guias-ia-modelos`.

## Notas de la corrida

- **Proyecto:** las órdenes se corrieron con `-p guias-ia`, que es el mismo nombre que fija `name:` en `compose.yaml`; el lector no lo necesita.
- **La descarga** se corrió con `-T` (sin terminal), y la salida se limpió de los códigos de la barra de avance.
- **Las órdenes de `curl`** se corrieron desde la misma máquina, contra el puerto publicado. Las de los pasos 6 (sin `reasoning_effort`) y 7 pasaron su salida por un pequeño filtro de Python, que sólo leyó campos de la respuesta.

## Corridas sumadas: el gateway en uso, la herramienta por `/api/chat`, 32k y 64k de contexto, la interfaz web

**Qué se corrió.** 2026-12-09, de 15:59:39 a 16:32:33 (hora de Argentina; los registros del motor y del gateway, en UTC), con las mismas imágenes y el mismo modelo de arriba, `docker compose up -d` sin `.env` (los valores por omisión de `compose.yaml`, que son los de `.env.example`) y el motor en 4 CPU y 8 GB. La interfaz web, `ghcr.io/open-webui/open-webui:v0.10.2` (`sha256:9fcea9c6e32ab60b0498f3986c6cdf651ddbe61db48d2213a3d28048ddd673d4`), en un contenedor aparte, sin cuentas de nadie y borrado al terminar. Las respuestas largas se recortan con `…`.

| Paso | Qué | Resultado |
| --- | --- | --- |
| 12 | `docker stats` del gateway | 21 MiB y 0 % de CPU, en reposo y con un pedido en curso; el motor, al 400 % |
| 13 | la herramienta por `/api/chat` | en frío, 64,1 s (49,7 de carga); con el modelo cargado, 7,1 y 7,5 s, de los que 6,7 a 7,1 son generar 32 tokens |
| 14 | memoria con 32k y 64k de contexto | 4,40 y 5,43 GiB con un prompt corto; con 64k y un prompt largo, el motor llega a los 8 GiB y usa swap |
| 15 | la interfaz web por otra puerta | por su propio puerto anda y ve el modelo; por el gateway, la página carga pero su API (`/api/…`) va al motor y da 404 |

### 12. El gateway en uso

```console
$ docker stats --no-stream --format '{{.Name}} cpu={{.CPUPerc}} mem={{.MemUsage}}' guias-ia-gateway guias-ia-motor   # en reposo
guias-ia-gateway cpu=0.00% mem=21.14MiB / 125.6GiB
guias-ia-motor cpu=6.11% mem=106.7MiB / 8GiB
$ docker stats --no-stream --format '{{.Name}} cpu={{.CPUPerc}} mem={{.MemUsage}}' guias-ia-gateway guias-ia-motor   # con un pedido en curso
guias-ia-gateway cpu=0.00% mem=21.29MiB / 125.6GiB
guias-ia-motor cpu=404.64% mem=3.787GiB / 8GiB
```

El gateway no tiene límite en `compose.yaml`: el número de la derecha es la memoria de la máquina, no un tope. Con la interfaz web levantada (paso 15), el gateway seguía en 21,88 MiB.

### 13. La herramienta por `/api/chat`, con duraciones

El mismo pedido del paso 6, por la API nativa, que sí devuelve las duraciones (en nanosegundos). `herramienta-api.json`:

```json
{"model":"qwen3.5:4b","messages":[{"role":"user","content":"Leé el archivo src/Program.cs"}],"tools":[{"type":"function","function":{"name":"leer_archivo","description":"Devuelve el contenido de un archivo del proyecto","parameters":{"type":"object","properties":{"ruta":{"type":"string"}},"required":["ruta"]}}}],"stream":false,"think":false,"options":{"num_predict":200}}
```

```console
$ curl -s http://localhost:11435/api/chat -d @herramienta-api.json   # 1, con el motor recién levantado
{"model":"qwen3.5:4b","created_at":"2026-12-09T19:01:19.383389404Z","message":{"role":"assistant","content":"","tool_calls":[{"id":"call_h8x68e3a","function":{"index":0,"name":"leer_archivo","arguments":{"ruta":"src/Program.cs"}}}]},"done":true,"done_reason":"stop","total_duration":64069400920,"load_duration":49661851196,"prompt_eval_count":282,"prompt_eval_cached_count":0,"prompt_eval_duration":7514053000,"eval_count":32,"eval_duration":6792887000}
[http 200, 64.068058 s]
$ curl -s http://localhost:11435/api/chat -d @herramienta-api.json   # 2
{"model":"qwen3.5:4b","created_at":"2026-12-09T19:01:26.901849458Z","message":{"role":"assistant","content":"","tool_calls":[{"id":"call_p3wj6owv","function":{"index":0,"name":"leer_archivo","arguments":{"ruta":"src/Program.cs"}}}]},"done":true,"done_reason":"stop","total_duration":7509668003,"load_duration":88309351,"prompt_eval_count":282,"prompt_eval_cached_count":278,"prompt_eval_duration":316708000,"eval_count":32,"eval_duration":7101535000}
[http 200, 7.510498 s]
$ curl -s http://localhost:11435/api/chat -d @herramienta-api.json   # 3
{"model":"qwen3.5:4b","created_at":"2026-12-09T19:01:33.978873221Z","message":{"role":"assistant","content":"","tool_calls":[{"id":"call_lkmgclbj","function":{"index":0,"name":"leer_archivo","arguments":{"ruta":"src/Program.cs"}}}]},"done":true,"done_reason":"stop","total_duration":7065139972,"load_duration":577285,"prompt_eval_count":282,"prompt_eval_cached_count":278,"prompt_eval_duration":359677000,"eval_count":32,"eval_duration":6701571000}
[http 200, 7.065994 s]
```

| Pedido | Total | Carga | Leer el prompt (282 tokens) | Generar (32 tokens) |
| --- | --- | --- | --- | --- |
| 1, en frío | 64,07 s | 49,66 s | 7,51 s (37,5 tokens/s; nada en caché) | 6,79 s (4,71 tokens/s) |
| 2 | 7,51 s | 0,09 s | 0,32 s (278 de 282 en caché) | 7,10 s (4,51 tokens/s) |
| 3 | 7,07 s | 0,00 s | 0,36 s (278 en caché) | 6,70 s (4,78 tokens/s) |

Con el modelo cargado, el tiempo es casi todo generar los 32 tokens de la llamada a la herramienta. El prompt cuenta 282 tokens, los mismos que dio `/v1` en el paso 6. La primera carga (49,7 s) es más larga que la del paso 5 (3,9 s): esta vez el motor acababa de levantarse y leyó el modelo del disco.

### 14. La memoria con 32k y 64k de contexto

Como en el paso 7, se recrea el motor con otro largo y se manda `pedido-corto.json` (el `pedido.json` del paso 5 con `"num_predict":16`). De la respuesta se muestran los campos de la medida, leídos con `jq`:

```console
$ OLLAMA_CONTEXT_LENGTH=32768 docker compose up -d motor
$ curl -s http://localhost:11435/api/generate -d @pedido-corto.json
{"load_duration":4387952281,"prompt_eval_count":47,"eval_count":16,"eval_duration":3405729000,"done_reason":"length"}
$ docker stats --no-stream --format 'mem={{.MemUsage}}' guias-ia-motor
mem=4.396GiB / 8GiB
$ docker compose exec motor ollama ps
NAME          ID              SIZE     PROCESSOR    CONTEXT    RUNNER      UNTIL
qwen3.5:4b    d8b0f5e9760c    11 GB    100% CPU     32768      llamacpp    29 minutes from now
$ OLLAMA_CONTEXT_LENGTH=65536 docker compose up -d motor
$ curl -s http://localhost:11435/api/generate -d @pedido-corto.json
{"load_duration":17715685018,"prompt_eval_count":47,"eval_count":16,"eval_duration":4284654000,"done_reason":"length"}
$ docker stats --no-stream --format 'mem={{.MemUsage}}' guias-ia-motor
mem=5.431GiB / 8GiB
$ docker compose exec motor ollama ps
NAME          ID              SIZE     PROCESSOR    CONTEXT    RUNNER      UNTIL
qwen3.5:4b    d8b0f5e9760c    19 GB    100% CPU     65536      llamacpp    29 minutes from now
```

Con los tres largos del paso 7:

| `OLLAMA_CONTEXT_LENGTH` | `docker stats`, prompt de 47 tokens | `ollama ps` (`SIZE`) |
| --- | --- | --- |
| 4096 | 3,473 GiB | 7,9 GB |
| 8192 | 3,646 GiB | 8,5 GB |
| 16384 | 3,897 GiB | 9,3 GB |
| 32768 | 4,396 GiB | 11 GB |
| 65536 | 5,431 GiB | 19 GB |

**Con el contexto lleno, la cuenta cambia.** Con 65536 se mandó un prompt largo (`pedido-largo.json`: una misma oración inventada, repetida 1.500 veces, y `"num_predict":1`). El motor lo leyó a 27 tokens por segundo, y a los 9 minutos, con 14.336 tokens leídos (un cuarto del prompt), ya usaba los 8 GiB del límite y pasaba memoria a swap. No se cortó por falta de memoria (`oom_kill 0`): se volvió más lento. El pedido se canceló a los 10 minutos.

```console
$ curl -s http://localhost:11435/api/generate -d @pedido-largo.json
$ docker compose logs --no-log-prefix motor | grep "prompt processing" | tail -1
slot print_timing: id  0 | task 18 | prompt processing, n_tokens =  14336, progress = 0.25, t = 539.63 s / 26.57 tokens per second
$ docker stats --no-stream --format '{{.Name}} cpu={{.CPUPerc}} mem={{.MemUsage}}' guias-ia-motor
guias-ia-motor cpu=400.51% mem=7.993GiB / 8GiB
$ docker compose exec motor sh -c 'cat /sys/fs/cgroup/memory.swap.current /sys/fs/cgroup/memory.swap.max; grep -E "^(anon|file) " /sys/fs/cgroup/memory.stat; grep oom_kill /sys/fs/cgroup/memory.events'
963780608
8589934592
anon 8523489280
file 40960
oom_kill 0
$ docker compose logs --no-log-prefix gateway | tail -1
09/Dec/2026:19:17:19 +0000 "POST /api/generate HTTP/1.1" 499 0 pedido=624.641 s motor=624.600 s tope=3600s
```

Las dos primeras líneas son lo que ya pasó a swap (0,96 GB) y lo que puede pasar (8 GiB: el compose no fija `memswap_limit`). `anon` es la memoria del proceso: 8,5 GB, todo el límite. El 499 del gateway es el pedido cancelado por el cliente. Con un prompt corto, el motor reserva poco; la memoria crece a medida que el contexto se llena. Con 8 GiB para el motor, 64k de contexto lleno no entra. Cuánto ocupa 32k lleno no se midió.

### 15. La interfaz web por otra puerta

La interfaz se levantó en su propio contenedor, con un puerto propio publicado sólo en `127.0.0.1`, y se conectó a la red interna con el nombre que espera el gateway (`interfaz-web`), para probar las dos puertas. Corre como root: escribe en `/app/backend/data`, que es del root de la imagen. Las variables apagan el inicio de sesión (`WEBUI_AUTH=False`), las descargas (`OFFLINE_MODE`, `HF_HUB_OFFLINE`) y la conexión a servicios compatibles con OpenAI:

```console
$ docker run --rm --name guias-ia-web-h1 --network guias-ia-publica -p 127.0.0.1:11436:8080 \
    -e OLLAMA_BASE_URL=http://motor:11434 -e WEBUI_AUTH=False -e OFFLINE_MODE=true -e HF_HUB_OFFLINE=1 \
    -e ENABLE_OPENAI_API=False ghcr.io/open-webui/open-webui:v0.10.2
$ docker network connect --alias interfaz-web guias-ia-interna guias-ia-web-h1
```

Respondió a `/health` alrededor de un minuto y medio después de arrancar, con 1011 MiB de memoria. Según su log, cargó el modelo de *embeddings* desde la caché que trae la imagen (`/app/backend/data/cache/embedding/…`) y, en modo sin conexión, no instaló dependencias.

```console
$ curl -s http://localhost:11436/health
{"status":true}  [http 200]
$ curl -s http://localhost:11436/api/config | jq '{version: .version, auth: .features.auth, nombre: .name}'
{"version":"0.10.2","auth":false,"nombre":"Open WebUI"}
$ curl -s http://localhost:11436/api/models
{"detail":"Not authenticated"}  [http 401]
$ curl -s -X POST http://localhost:11436/api/v1/auths/signin -H 'Content-Type: application/json' -d '{"email":"","password":""}' | jq '{role, name, email, token_type}'
{"role":"admin","name":"User","email":"admin@localhost","token_type":"Bearer"}
$ curl -s http://localhost:11436/api/models -H "Authorization: Bearer $TOKEN" | jq -r '.data[] | "\(.id) \(.owned_by)"'
qwen3.5:4b ollama
arena-model arena
```

Sin inicio de sesión, la interfaz crea sola un usuario local (`admin@localhost`) y le da un token. Por su propia puerta, ve el modelo del motor, por la dirección interna. **Por el gateway**, en cambio:

```console
$ curl -s -o /dev/null -w '%{http_code} %{content_type}' http://localhost:11435/
200 text/html; charset=utf-8
$ curl -s http://localhost:11435/api/config
404 page not found  [http 404]
$ curl -s -X POST -H 'Content-Type: application/json' -d '{"email":"","password":""}' http://localhost:11435/api/v1/auths/signin
404 page not found  [http 404]
```

La página llega, pero los pedidos de la interfaz a su propia API (`/api/config`, `/api/v1/…`) caen en `location /api/` del gateway, que los manda al motor, y el motor responde `404 page not found`. **Por el gateway de este compose, la interfaz no funciona; por su propio puerto en `127.0.0.1`, sí.**

**Un chat por la API de la interfaz no terminó.** Se pidió dos veces la pregunta del paso 6 a `/api/chat/completions` de la interfaz: con `"think":false` y `"max_tokens":50` arriba, y después con `"options":{"think":false,"num_predict":50}`. En los dos casos, el motor generó sin tope (más de 1.100 y más de 700 tokens, a 4,1 tokens/s, según su log) y `curl` se cortó sin respuesta (el segundo, con `--max-time 240`). Al cortar el cliente, el pedido siguió en el motor: hubo que reiniciarlo (`docker compose restart motor`). Cómo pasarle el tope y el razonamiento apagado al modelo por la interfaz queda SIN VERIFICAR, tanto por su API como desde el navegador.

Al terminar, `docker stop guias-ia-web-h1` (con `--rm`, el contenedor se borra con sus datos), `docker compose down` y, como en el paso 11, no quedó ningún contenedor ni red; sí el volumen `guias-ia-modelos`.

**Lo que no se corrió:** el perfil `web` del compose, que sigue sólo validado (paso 10); el servidor sin gateway, con el motor publicado en `127.0.0.1`.
