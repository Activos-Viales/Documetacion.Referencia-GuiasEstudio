# EJ-N12.25 · servidor-local: tu ecosistema de IA local con Compose

Esta carpeta levanta un servidor Ollama local en tu máquina, con un `compose.yaml`: el motor, un gateway y, si querés, una interfaz web de chat. Es el servidor contra el que corren los ejemplos con modelo de las guías 4 y 6, y el que puede usar tu editor (tema T-N12.3.6). La salida de una corrida completa está en [`SALIDA.md`](SALIDA.md).

Necesitás Docker con Compose (Docker Desktop en Windows o macOS; Docker Engine con el complemento `compose` en Linux). Los contenedores se ven en el complemento de Entorno, U-N6.2.

## Qué se monta

| Servicio | Imagen | Para qué | ¿Hace falta? |
| --- | --- | --- | --- |
| `motor` | `ollama/ollama:0.40.11` | Carga el modelo y responde por su API: la nativa (`/api`) y la compatible con OpenAI (`/v1`). Va en una red sin salida y no publica ningún puerto. | Sí |
| `gateway` | `nginx:1.27.5-alpine` | El único puerto publicado, sólo en tu máquina (`127.0.0.1:11435`). Fija cuánto se espera al motor y deja un renglón de log por pedido. | Recomendado |
| `descarga` | `ollama/ollama:0.40.11` | Baja el modelo al volumen `guias-ia-modelos`, una vez (perfil `descarga`). | Una vez |
| `interfaz-web` | `ghcr.io/open-webui/open-webui:v0.10.2` | Chat en el navegador, en `http://localhost:11435/` (perfil `web`). | Opcional; SIN VERIFICAR |

Tu aplicación no va en este compose: llama al motor por su adaptador (T-N12.3.4), con la dirección `http://localhost:11435` en su configuración.

## Pasos

```bash
cp .env.example .env                                  # 1. ajustá .env a tu máquina
docker compose up -d                                  # 2. motor y gateway
curl -s http://localhost:11435/api/tags               # 3. prueba de vida: ¿hay modelo?
docker compose --profile descarga run --rm descarga   # 4. baja qwen3.5:4b (3,3 GB, una vez)
curl -s http://localhost:11435/v1/models              # 5. ¿está listo? el modelo aparece
docker compose down                                   # al terminar; el modelo queda en el volumen
```

En Windows, con PowerShell, la copia es `Copy-Item .env.example .env`, y `curl.exe` hace lo mismo que `curl`.

**¿Está listo?** Lo está cuando `/api/tags` o `/v1/models` nombran el modelo. Que `/api/version` responda sólo dice que el servidor está encendido.

**¿Qué tan rápido es en tu máquina?** Pedí una respuesta por `/api/generate` (el `pedido.json` está en `SALIDA.md`, paso 5) y dividí `eval_count` por `eval_duration` (en nanosegundos): son los tokens por segundo. Para ver si usa la CPU o la placa de video: `docker compose exec motor ollama ps` (columna `PROCESSOR`).

## Las perillas (`.env`)

| Variable | Qué cambia |
| --- | --- |
| `PUERTO_LOCAL` | El puerto de tu máquina. Siempre en `127.0.0.1`: nadie de afuera llega. |
| `MOTOR_CPUS`, `MOTOR_MEMORIA` | Cuánto de tu máquina puede usar el motor. |
| `OLLAMA_CONTEXT_LENGTH` | Cuánto texto entra en un pedido. Más contexto, más memoria (`SALIDA.md`, paso 7). |
| `OLLAMA_NUM_PARALLEL` | Pedidos a la vez. Cada uno reserva su propia memoria de contexto. |
| `OLLAMA_MAX_LOADED_MODELS` | Modelos cargados a la vez. |
| `OLLAMA_KEEP_ALIVE` | Cuánto queda cargado el modelo sin pedidos. La primera respuesta después tarda más (la carga). |
| `OLLAMA_FLASH_ATTENTION` | La atención optimizada (`1` = encendida). |
| `GATEWAY_TIEMPO_DE_LECTURA` | Cuánto espera el gateway al motor sin recibir nada, antes de cortar con 504. |

La lista completa de variables del motor la da el propio motor: `docker compose exec motor ollama serve --help`.

**La placa de video.** Este compose corre en CPU. Con una placa AMD, Ollama usa ROCm, que tiene requisitos de sistema y de placa; con Docker en Windows, lo probable es que el motor siga en CPU. SIN VERIFICAR: no se midió con una placa Radeon, ni con qué imagen o qué cambios del compose la usaría. Si lo probás, compará los tokens por segundo y la columna `PROCESSOR`.

## Problemas frecuentes

- **`/api/tags` responde `{"models":[]}`.** El servidor está encendido, pero falta el modelo: corré el paso 4.
- **`ollama pull` desde el motor falla con `lookup registry.ollama.ai … server misbehaving`.** Es lo esperado: el motor está en una red sin salida. La descarga se hace con el perfil `descarga`.
- **504 justo en el tope, con muy pocos bytes.** Cortó el gateway, no tu programa: el motor tardó más que `GATEWAY_TIEMPO_DE_LECTURA` sin mandar nada. Se ve en `docker compose logs gateway` (`pedido=` igual a `tope=`). Subí el tope o pedí con stream (`SALIDA.md`, paso 8).
- **Un pedido se queda mudo y después tarda el doble.** El motor atiende un pedido por vez; el otro espera sin recibir nada (`SALIDA.md`, paso 9). Subir `OLLAMA_NUM_PARALLEL` cuesta memoria: medí antes.
- **La respuesta llega vacía y con `finish_reason: length`.** El modelo gastó los tokens pensando. Mandá `"reasoning_effort": "none"` en `/v1` o `"think": false` en `/api`, o subí `max_tokens` (`SALIDA.md`, paso 6).
- **Todo va más lento que en `SALIDA.md`.** Otro programa usa la CPU al mismo tiempo, por ejemplo una compilación. Medí con la máquina quieta.
- **La raíz `/` da 502.** La interfaz web no está levantada: `docker compose --profile web up -d`.

## Fuentes

- Ollama, compatibilidad con la API de OpenAI: https://docs.ollama.com/api/openai-compatibility (consultada el 2026-12-09).
- Las variables del motor: `ollama serve --help` de `ollama/ollama:0.40.11`.
