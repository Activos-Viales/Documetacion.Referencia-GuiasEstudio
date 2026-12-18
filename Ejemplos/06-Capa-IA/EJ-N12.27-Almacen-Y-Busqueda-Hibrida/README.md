# EJ-N12.27 · Dos modelos, un almacén y la búsqueda híbrida con RRF

> **Por los cinco criterios, este corpus va a memoria.** Son 24 fragmentos que salen de la aplicación y cambian con el despliegue: los arma el programa al arrancar, entran en el recorrido lineal, corre una sola instancia, la búsqueda híbrida se escribe en el código y el nivel de lectura se aplica antes de puntuar. La respuesta del caso es `BuscadorEnMemoria`. **El almacén (PostgreSQL con pgvector) está para mostrar el cambio de adaptador sin tocar el núcleo, y qué cambia cuando el criterio se da vuelta**: el corpus lo cargan las personas, crece, o hay varias instancias que no deberían calcular los mismos vectores. No está porque el caso lo pida.

> **ILUSTRATIVO.** El manual de inspección (`corpus/manual-de-inspeccion.md`) y las 30 preguntas del oro (`oro/oro.v1.json`) son inventados: los códigos, los valores y los criterios no salen de ninguna norma ni de ningún organismo. El oro se fijó antes de correr y es del mismo autor que el corpus: toda cifra que salga de él se declara así.

El ejemplo **sólo recupera**: no hay modelo de chat. Responder con citas es EJ-N12.7. Acá se buscan los fragmentos de una pregunta con dos listas (por términos y por coseno), se exige evidencia, se fusionan por puesto con RRF (la constante de RRF es 60 y el puesto se cuenta desde 1) y se mide cada lista contra el oro.

## Qué tiene

- `corpus/manual-de-inspeccion.md`: 23 fichas: fisuras, deformaciones, baches y desprendimientos, exudación, drenaje, banquinas, demarcación y procedimiento de campo, de nivel 1, y tres de supervisión, de nivel 2. Se parte por título con un tope de 500 caracteres: da 24 fragmentos, porque una ficha pasa el tope.
- `oro/oro.v1.json`: 30 preguntas, 12 «de término» (traen el código o la palabra exacta), 12 «de significado» (lo dicen con otras palabras) y 6 no respondibles (lo correcto es una búsqueda vacía).
- `src/EJ-N12.27.Busqueda/Application/`: el núcleo. `IBuscadorDeFragmentos`, `ListaPorTerminos`, `Evidencia`, `FusionRrf` y `Medicion` (tasa de acierto en 1 y en k, MRR, el azar y la regla pareada). No referencia `Microsoft.Extensions.VectorData`.
- `src/EJ-N12.27.Busqueda/Infrastructure/`: `RegistroDeFragmento` (el registro con sus atributos y una dimensión de 1024), `GeneradorGuionado` (vectores por una regla fija: **NO calidad**), `BuscadorEnMemoria`, `BuscadorEnAlmacen`, `CorpusDelManual`, `OpcionesDeBusqueda` y `RaizDeBusqueda`, el único lugar que elige el generador y el almacén.
- `src/EJ-N12.27.Buscar/Program.cs`: busca las 30 preguntas y muestra las tres listas, la medición por tipo de pregunta, los vacíos correctos, la regla pareada y los cosenos del mejor fragmento.
- `almacen/compose.yaml`: PostgreSQL 18 con pgvector, `pgvector/pgvector:0.8.7-pg18-bookworm`, con el puerto publicado sólo en `127.0.0.1`.
- `tests/EJ-N12.27.Busqueda.Tests/`: las pruebas (la tabla del final).

## La configuración

Todo llega por variables de entorno con el prefijo `IA__`. No hay clave de proveedor: el único que da vectores es el servidor Ollama local.

| Variable | Valores | Por omisión | Qué hace |
| --- | --- | --- | --- |
| `IA__Embeddings__Endpoint` | `http://…` | — | La dirección del servidor Ollama. Va junto con la siguiente: las dos o ninguna |
| `IA__Embeddings__Modelo` | `qwen3-embedding:0.6b` | — | El modelo de embeddings, aparte de cualquier modelo de chat. Sin las dos, la búsqueda va sólo por términos, y lo dice |
| `IA__Busqueda__Almacen` | `memoria`, `pgvector` | `memoria` | Dónde viven los vectores. `--almacen` la pisa |
| `IA__Busqueda__Cadena` | cadena de conexión de PostgreSQL | — | Sólo con `pgvector` |
| `IA__Busqueda__Fusion` | `codigo`, `conector` | `codigo` | `codigo`: `FusionRrf`. `conector`: la búsqueda híbrida del almacén (`HybridSearchAsync`); sobre `memoria` no arranca. `--fusion` la pisa |
| `IA__Busqueda__UmbralCoseno` | número | `0.30` | El umbral de coseno de la evidencia. **Sin calibrar**: el programa muestra los cosenos para verlo |

El compose del almacén pide `ALMACEN_CLAVE` (la elegís vos; nunca va en el repo) y acepta `ALMACEN_PUERTO` (sin ella, Docker elige un puerto libre).

Las opciones del programa: `--guion` (vectores del generador guionado, sin red ni modelo), `--almacen memoria|pgvector`, `--fusion codigo|conector` y `--verificar` (comprueba las garantías en cada pregunta y sale con 1 si alguna no se cumple).

## Cómo se corre

Desde esta carpeta, con el SDK en un contenedor (`mcr.microsoft.com/dotnet/sdk:10.0.403`). Si tenés el SDK 10.0.403 instalado, son las mismas órdenes de `dotnet` sin el `docker run`.

```bash
SDK="docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v $PWD/../../..:/repo \
  -w /repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida"

# 1. Sin modelo: las pruebas, y el programa con el guion
$SDK mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM&Category!=Almacen"
$SDK mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --guion --verificar

# 2. Con el almacén
export ALMACEN_CLAVE=...            # la elegís vos
docker compose -f almacen/compose.yaml up -d --wait
CADENA="Host=almacen;Port=5432;Username=inspeccion;Password=$ALMACEN_CLAVE;Database=inspeccion"
$SDK --network ej-n12-27-almacen_default -e IA__Busqueda__Cadena="$CADENA" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category=Almacen"
$SDK --network ej-n12-27-almacen_default -e IA__Busqueda__Cadena="$CADENA" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --guion --almacen pgvector --fusion codigo --verificar
$SDK --network ej-n12-27-almacen_default -e IA__Busqueda__Cadena="$CADENA" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --guion --almacen pgvector --fusion conector --verificar
docker compose -f almacen/compose.yaml down -v   # borra también el volumen

# 3. Con el modelo de embeddings, en el servidor Ollama local de EJ-N12.25
cd ../EJ-N12.25-Tres-Proveedores/servidor-local
MODELO=qwen3-embedding:0.6b docker compose --profile descarga up descarga   # baja el modelo, una vez
docker compose up -d
cd -
$SDK --network guias-ia-publica -e IA__Embeddings__Endpoint=http://gateway -e IA__Embeddings__Modelo=qwen3-embedding:0.6b \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --verificar
```

Desde el contenedor del SDK, el almacén se alcanza por su red (`ej-n12-27-almacen_default`) con el nombre `almacen`. Si corrés `dotnet` en tu máquina, usá `Host=localhost` y el puerto que publicó el compose (`docker compose -f almacen/compose.yaml port almacen 5432`). El servidor local publica su gateway en `127.0.0.1:11435`; desde tu máquina, `IA__Embeddings__Endpoint=http://localhost:11435`. Para bajar el servidor local y su volumen de modelos: `docker compose down -v` en `servidor-local/` (el modelo se vuelve a bajar la próxima vez).

**Lo que conviene saber antes de leer la salida.**
- Los vectores del guion y los del modelo nunca comparten colección: la colección se llama por modelo y dimensión (`fragmentos_guion_1024`, `fragmentos_qwen3_embedding_0_6b_1024`). Cambiar de modelo es otra colección, o sea, reindexar.
- Al arrancar se pide un vector de prueba: si su largo no es 1024, no arranca; si el servicio no responde, sigue sólo por términos y lo dice en la primera línea.
- Con `--fusion conector`, la lista por términos la arma PostgreSQL con su texto completo: `plainto_tsquery` sobre todas las palabras de la pregunta, ordenado con `ts_rank_cd`, y con la configuración de idioma `english` por omisión del conector. Este ejemplo no la cambia: su efecto sobre un manual en español queda a la vista en `SALIDA.md`, donde el orden de la fusión del conector no coincide con el de `FusionRrf`.
- Con `--fusion conector`, la evidencia se exige después de fusionar, no antes: el conector devuelve la lista ya fusionada y de ella quedan, hasta k, sólo los fragmentos con evidencia en alguna de las dos listas del proceso (`BuscadorEnAlmacen`). Con `--fusion codigo`, y siempre en memoria, la evidencia se exige antes de fusionar. Este orden sale del código y no se corrió un caso que lo muestre: en `SALIDA.md` (3c), `verificar: ok` dice que todo lo fusionado tiene evidencia, pero la salida no muestra una pregunta en la que un fragmento quede afuera después de la fusión del conector.
- La pregunta va al modelo sin la instrucción de consulta que la tarjeta de `qwen3-embedding` sugiere: se declara, y la medición es la de esa forma de preguntar.

## Lo que garantiza cada prueba

Las pruebas comprueban garantías, no calidad. La calidad se mide aparte, con el programa, y de una sola corrida sólo se afirma lo que la regla pareada permite.

| Prueba (archivo) | Categoría | Qué garantiza |
| --- | --- | --- |
| `FusionRrfTests` | sin modelo | El orden de la fusión es el calculado a mano con 1/(60 + puesto); el puesto empieza en 1; la constante es la de RRF y se declara; uno que sólo está en la lista por términos entra en los k; sin listas no hay primer puesto. Falla si la fusión se cambia por un promedio de puntajes o si el puesto empieza en 0 |
| `ListaPorTerminosTests` | sin modelo | La normalización (tildes, plurales, palabras vacías) deja los códigos enteros (FL-3 no es FL-1); el término raro pesa más que el común; ordena y no filtra; el nivel 2 no se puntúa para el nivel 1 |
| `EvidenciaTests` | sin modelo | Sólo queda lo que comparte palabras o llega al umbral de coseno; sin evidencia, la búsqueda es vacía aunque el coseno haya ordenado todo |
| `ContratoDelBuscador` (con `ContratoEnMemoriaTests` y `ContratoEnAlmacenTests`) | sin modelo | El mismo contrato para la memoria y para el almacén sobre `InMemory`: el que sólo está en términos entra en los k; con el generador caído sigue por términos; sin evidencia, vacío; nada sin evidencia entra en la fusión; el nivel 2 nunca se puntúa para el nivel 1; la dimensión distinta se rechaza al arrancar |
| `BuscadorEnAlmacenTests` | sin modelo | La fusión del conector sobre `InMemory` falla al arrancar, no degrada; el índice por términos sale del texto guardado y lo caro (los vectores) persiste; el registro va y vuelve igual; las palabras clave conservan las tildes |
| `RegistroDeFragmentoTests` | sin modelo | El registro entra en una colección y el nivel filtra antes de puntuar |
| `RaizDeBusquedaTests` | sin modelo | Las variables son las del prefijo `IA`; sin variables, memoria y fusión en el código; sin modelo, sólo términos; el generador caído al arrancar da sólo términos y lo dice; la dimensión distinta no arranca; una colección por modelo y dimensión; la configuración que no alcanza se dice en palabras |
| `CorpusYOroTests` | sin modelo | El manual da 24 fragmentos con nivel 1 o 2 e ids únicos; la sección que pasa el tope se parte; el oro trae 12 + 12 + 6 y cada relevante existe y quien pregunta lo puede leer |
| `MedicionTests` | sin modelo | La regla pareada (binomial exacta bilateral sobre los pares discordantes): 6 a 0 da p = 0,031; 7 a 1 da p = 0,070 y no se afirma; el azar con doce fragmentos; puesto, tasa y MRR |
| `ArquitecturaTests` | sin modelo | El núcleo no nombra vectores ni almacén; sólo la raíz crea los generadores; el programa no conoce ningún adaptador |
| `AlmacenPgVectorTests` | `Almacen` | Contra PostgreSQL con pgvector: el filtro por nivel va en `SearchAsync`, antes de puntuar; FL-3, que sólo coincide por término, entra con la híbrida del conector; la dimensión distinta se rechaza (en el adaptador y en la columna). Sin `IA__Busqueda__Cadena`, se ignoran y lo dicen |
| `Program.cs --verificar` | programa | En las 30 preguntas: nada por encima del nivel de quien pregunta en ninguna lista, todo lo fusionado con evidencia y a lo sumo k; el oro es 12 + 12 + 6 con relevantes que existen |

## Lo que no se corrió

- **Voyage AI.** La documentación de Anthropic dice «Anthropic does not offer its own embedding model» y nombra a Voyage AI como un proveedor de embeddings, además de pedir «assess a variety of embeddings vendors» (https://platform.claude.com/docs/en/build-with-claude/embeddings). No hay adaptador: Voyage AI no publica un cliente oficial para .NET, y pide clave. SIN VERIFICAR.
- **Todo proveedor que pida clave.** Ningún pedido salió hacia un servicio con clave.
