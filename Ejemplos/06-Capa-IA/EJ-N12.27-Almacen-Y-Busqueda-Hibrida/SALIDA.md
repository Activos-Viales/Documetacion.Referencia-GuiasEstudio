# EJ-N12.27 · Dos modelos, un almacén y la búsqueda híbrida · Salida

La búsqueda de las 30 preguntas del oro sobre el manual de inspección (ILUSTRATIVO): las pruebas sin modelo, el programa con el guion, la falla provocada del generador, el almacén real con las dos fusiones y una corrida con el modelo de embeddings `qwen3-embedding:0.6b` en el servidor Ollama local. El ejemplo sólo recupera: no hay modelo de chat. Voyage AI y todo proveedor con clave no se corrieron.

## Qué se corrió

- **Fecha:** 2026-12-14 (hora de Argentina; las marcas de los registros van en UTC). Pasos 1 a 3, de 20:33:53 a 20:39; paso 4, de 20:56:14 a 20:58.
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` = `10.0.403`. Con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux.
- **Paquetes**, los de `Directory.Packages.props` de la raíz: `Microsoft.Extensions.VectorData.Abstractions` 10.8.2 (la menor de la serie 10 que piden los dos conectores), `CommunityToolkit.VectorData.InMemory` 1.0.1, `CommunityToolkit.VectorData.PgVector` 1.0.2, `Microsoft.Extensions.AI` 10.11.0 y `OllamaSharp` 5.5.0; para las pruebas, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0.
- **El almacén:** `almacen/compose.yaml`, `pgvector/pgvector:0.8.7-pg18-bookworm` (`sha256:38681dc6eaf55308e2a4c6de392d131652dcfac70e1263e35cd9b5ea3fe39782`; PostgreSQL 18.7, extensión `vector` 0.8.7), 1 CPU y 1 GB. El compose publica el puerto sólo en `127.0.0.1`, pero el SDK no pasó por él: entró a la red del compose y llegó al almacén como `almacen`, en su puerto 5432.
- **El servidor Ollama local:** el `servidor-local/` de EJ-N12.25, con los valores por omisión de su compose: `ollama/ollama:0.40.11` (`sha256:dea72d1e22270fe095b68fdf756d2b489d615643c5a2eaebbc5f569181e322d8`), 4 CPU y 8 GB para el motor, y `nginx:1.27.5-alpine` (`sha256:65645c7bb6a0661892a8b03b89d0743208a18dd2f3f17a54ef4b76fb8e2f2a10`) como gateway. El SDK entró a la red `guias-ia-publica` y llegó al gateway como `http://gateway`.
- **Cómo se corrió:** el repositorio se montó en sólo lectura, y esta carpeta, `global.json` y `Directory.Packages.props` se copiaron dentro del contenedor a `/tmp/repo`; por eso las rutas de la salida empiezan así. La caché de NuGet fue un volumen aparte (`NUGET_PACKAGES`). Al terminar, los dos compose se bajaron con `down -v`: no quedó ningún contenedor, red ni volumen, y el volumen con el modelo se borró.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet test --filter "Category!=LLM&Category!=Almacen"` | 55 pruebas, 55 pasan |
| 2 | el programa con `--guion --verificar` | `verificar: ok`, código 0. La medición es del guion: NO calidad |
| 3a | falla provocada: el generador no responde | sigue sólo por términos y lo dice en la primera línea; `verificar: ok`, código 0 |
| 3b | el almacén real: `dotnet test --filter Category=Almacen` | 3 pruebas, 3 pasan; la híbrida del conector da 0.032266 = 1/63 + 1/61 |
| 3c | el programa con `--almacen pgvector`, `--fusion codigo` y `conector` | las dos con `verificar: ok`; el orden de la fusión difiere en 17 de las 30 preguntas |
| 4 | el programa con `qwen3-embedding:0.6b` | `verificar: ok`; la regla pareada no afirma ninguna ventaja; 0 de 6 vacíos correctos; el umbral de coseno, sin calibrar, no separa las dos clases |
| 5 | Voyage AI y los proveedores con clave | no se corrieron |

## 1. Las pruebas sin modelo

Desde esta carpeta:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM&Category!=Almacen"
```

Así, con el repositorio montado en escritura, la compilación deja `bin/` y `obj/` dentro del repositorio. La salida de abajo no salió de esta orden sino de la copia que cuenta «Cómo se corrió»: el repositorio montado en sólo lectura y esta carpeta, `global.json` y `Directory.Packages.props` copiados a `/tmp/repo` dentro del contenedor; por eso las rutas empiezan con `/tmp/repo`. Para no dejar nada en el repositorio, copiá esas tres cosas a una carpeta temporal, con la misma estructura, y corré el mismo `dotnet test` desde la copia.

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/tests/EJ-N12.27.Busqueda.Tests/EJ-N12.27.Busqueda.Tests.csproj.
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/src/EJ-N12.27.Buscar/EJ-N12.27.Buscar.csproj.
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/src/EJ-N12.27.Busqueda/EJ-N12.27.Busqueda.csproj.
  EJ-N12.27.Busqueda -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/src/EJ-N12.27.Busqueda/bin/Debug/net10.0/Inspeccion.Busqueda.dll
  EJ-N12.27.Buscar -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/src/EJ-N12.27.Buscar/bin/Debug/net10.0/Inspeccion.Buscar.dll
  EJ-N12.27.Busqueda.Tests -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/tests/EJ-N12.27.Busqueda.Tests/bin/Debug/net10.0/Inspeccion.Busqueda.Tests.dll
Test run for /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/tests/EJ-N12.27.Busqueda.Tests/bin/Debug/net10.0/Inspeccion.Busqueda.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    55, Skipped:     0, Total:    55, Duration: 407 ms - Inspeccion.Busqueda.Tests.dll (net10.0)
(código de salida: 0)
```

Qué garantiza cada prueba: la tabla del final de `README.md`.

## 2. El programa con el guion

```bash
… mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --guion --verificar
```

```text
EJ-N12.27 · búsqueda híbrida sobre el manual de inspección (ILUSTRATIVO) · sólo recupera
embeddings: guion (NO calidad) · colección: fragmentos_guion_1024 · dimensión 1024, comprobada al arrancar
almacén: memoria · fusión: codigo (RRF, constante 60, puesto desde 1) · k = 3 · umbral de coseno 0.30 (sin calibrar)
corpus: 24 fragmentos (tope 500) · oro v1: 30 preguntas, sha256 8d205a02a123

t01 [termino, nivel 1] «¿Qué dice el manual sobre la fisura FL-3?»
  términos: FL-1 (5.45), FL-3 (5.45), DF-2 (2.10)
  coseno:   FL-3 (0.400), FL-1 (0.364), FL-5 (0.236)
  fusión:   FL-1, FL-3, DF-2
  relevantes FL-3: puesto en términos 2, coseno 1, fusión 2
…
n01 [no-respondible, nivel 1] «¿Cuántos bacheos tiene el tramo RN99990020?»
  términos: PR-5#2 (4.04), DR-1 (2.95), DS-2 (2.95)
  coseno:   DS-2 (0.096), DF-1 (0.093), PR-5#2 (0.082)
  fusión:   PR-5#2, DR-1, DS-2
  no respondible: no quedó vacía
…
Medición (respondibles; tasa de acierto en 1 y en 3, y MRR). De una corrida y con un oro del mismo autor que el corpus.
                      de término (12)           de significado (12)       todas (24)
términos              0.75 1.00 0.861           0.33 0.42 0.410           0.54 0.71 0.635
coseno                0.75 0.92 0.830           0.33 0.50 0.454           0.54 0.71 0.642
fusión                0.75 0.92 0.833           0.42 0.42 0.417           0.58 0.67 0.625
azar (esperanza)      0.05 0.14 0.172           0.05 0.14 0.172           0.05 0.14 0.172

Vacíos correctos (no respondibles): 0/6. Respondibles que quedaron vacías: 2/24.

Regla pareada (acierto en 3, binomial exacta bilateral sobre los pares discordantes, p < 0,05):
  de término      fusión frente a términos: 0 a favor, 1 en contra, p = 1.000 → no se pudo afirmar
                  fusión frente a coseno:   0 a favor, 0 en contra, p = 1.000 → no se pudo afirmar
  de significado  fusión frente a términos: 0 a favor, 0 en contra, p = 1.000 → no se pudo afirmar
                  fusión frente a coseno:   1 a favor, 2 en contra, p = 1.000 → no se pudo afirmar
  todas           fusión frente a términos: 0 a favor, 1 en contra, p = 1.000 → no se pudo afirmar
                  fusión frente a coseno:   1 a favor, 2 en contra, p = 1.000 → no se pudo afirmar

Coseno del mejor fragmento de cada pregunta (para ver el umbral, que está sin calibrar):
  respondibles:    0.65 0.53 0.40 0.40 0.37 0.36 0.36 0.31 0.29 0.27 0.24 0.23 0.23 0.20 0.20 0.20 0.19 0.19 0.17 0.17 0.11 0.08 0.08 0.08
  no respondibles: 0.22 0.17 0.15 0.10 0.09 0.09

verificar: ok. Oro 12 + 12 + 6, con relevantes que existen y se pueden leer; en las 30 preguntas, nada por encima del nivel de quien pregunta en ninguna lista, todo lo fusionado con evidencia y a lo sumo k.
(código de salida: 0)
```

Lo que vale de este paso son las garantías (`verificar: ok`): los números salen de vectores guionados y no dicen nada de la calidad de una búsqueda. El MRR de la fusión se cuenta sobre los k fusionados, y el de cada lista, sobre la lista entera: por eso la fusión puede quedar por debajo de una lista que encontró el relevante en el puesto 4 o 6.

## 3. La falla provocada y el almacén real

### 3a. El generador no responde

El programa sin `--guion`, con el modelo configurado y una dirección donde no escucha nadie:

```bash
… -e IA__Embeddings__Endpoint=http://localhost:9 -e IA__Embeddings__Modelo=qwen3-embedding:0.6b \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --verificar
```

```text
EJ-N12.27 · búsqueda híbrida sobre el manual de inspección (ILUSTRATIVO) · sólo recupera
embeddings: ninguno · colección: (ninguna: sólo términos) · SÓLO TÉRMINOS: el generador no respondió al arrancar: sólo términos
almacén: memoria · fusión: codigo (RRF, constante 60, puesto desde 1) · k = 3 · umbral de coseno 0.30 (sin calibrar)
corpus: 24 fragmentos (tope 500) · oro v1: 30 preguntas, sha256 8d205a02a123

t01 [termino, nivel 1] «¿Qué dice el manual sobre la fisura FL-3?»
  términos: FL-1 (5.45), FL-3 (5.45), DF-2 (2.10)
  coseno:   (sin vectores: sin modelo de embeddings configurado: sólo términos)
  fusión:   FL-1, FL-3, DF-2
  relevantes FL-3: puesto en términos 2, coseno —, fusión 2
…
Medición (respondibles; tasa de acierto en 1 y en 3, y MRR). De una corrida y con un oro del mismo autor que el corpus.
                      de término (12)           de significado (12)       todas (24)
términos              0.75 1.00 0.861           0.33 0.42 0.410           0.54 0.71 0.635
coseno                0.00 0.00 0.000           0.00 0.00 0.000           0.00 0.00 0.000
fusión                0.75 1.00 0.861           0.33 0.42 0.375           0.54 0.71 0.618
…
verificar: ok. Oro 12 + 12 + 6, con relevantes que existen y se pueden leer; en las 30 preguntas, nada por encima del nivel de quien pregunta en ninguna lista, todo lo fusionado con evidencia y a lo sumo k.
(código de salida: 0)
```

No falla: la primera línea dice por qué va sólo por términos. Al arrancar, la raíz apagó el generador que no respondió; por eso el renglón de cada pregunta dice «sin modelo de embeddings configurado». Con la lista por coseno vacía, la regla pareada de la fusión frente al coseno da una ventaja que no significa nada (la fusión acierta y el coseno no tiene nada): la comparación que vale en este paso es la de la fusión frente a los términos, que empatan en todas.

### 3b. El almacén: levantar y las pruebas de la categoría `Almacen`

```bash
export ALMACEN_CLAVE=...                       # elegida para la corrida; no va en el repo
docker compose -f almacen/compose.yaml up -d --wait
… --network <red del compose> -e IA__Busqueda__Cadena="Host=almacen;Port=5432;Username=inspeccion;Password=$ALMACEN_CLAVE;Database=inspeccion" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category=Almacen" --logger "console;verbosity=normal"
```

```text
NUnit Adapter 5.0.0.0: Test execution started
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
híbrida del conector: FL-3 0.032266 · DS-1 0.016393
1/63 + 1/61 = 0.032266
NUnit Adapter 5.0.0.0: Test execution complete
  Passed FL3_QueSoloCoincidePorTermino_EntraConLaHibridaDelConector [471 ms]
  Passed LaDimensionDistinta_SeRechaza [31 ms]
  Passed SearchAsync_FiltraPorNivel_AntesDePuntuar [70 ms]
Test Run Successful.
Total tests: 3
     Passed: 3
(código de salida: 0)
```

La híbrida del conector usa la constante de RRF 60 y cuenta el puesto desde 1: 0.032266 es 1/63 + 1/61 (desde 0 daría 0.032796).

### 3c. Indexar y buscar con las dos fusiones

```bash
… dotnet run --project src/EJ-N12.27.Buscar -- --guion --almacen pgvector --fusion codigo --verificar
… dotnet run --project src/EJ-N12.27.Buscar -- --guion --almacen pgvector --fusion conector --verificar
… dotnet run --project src/EJ-N12.27.Buscar -- --guion --almacen pgvector --fusion codigo --verificar   # otra vez, con la colección ya escrita
```

Con `--fusion codigo`:

```text
almacén: pgvector · fusión: codigo (RRF, constante 60, puesto desde 1) · k = 3 · umbral de coseno 0.30 (sin calibrar)
t01 [termino, nivel 1] «¿Qué dice el manual sobre la fisura FL-3?»
  términos: FL-1 (5.45), FL-3 (5.45), DF-2 (2.10)
  coseno:   FL-3 (0.400), FL-1 (0.364), FL-5 (0.236)
  fusión:   FL-1, FL-3, DF-2
…
fusión                0.75 0.92 0.833           0.42 0.42 0.417           0.58 0.67 0.625
verificar: ok. …
(código de salida: 0)
```

Con `--fusion conector`:

```text
almacén: pgvector · fusión: conector (RRF, constante 60, puesto desde 1) · k = 3 · umbral de coseno 0.30 (sin calibrar)
t01 [termino, nivel 1] «¿Qué dice el manual sobre la fisura FL-3?»
  términos: FL-1 (5.45), FL-3 (5.45), DF-2 (2.10)
  coseno:   FL-3 (0.400), FL-1 (0.364), FL-5 (0.236)
  fusión:   FL-3, FL-1, FL-5
…
fusión                0.58 0.92 0.736           0.33 0.50 0.417           0.46 0.71 0.576
verificar: ok. …
(código de salida: 0)
```

El almacén quedó con una tabla y sus índices (`psql`, después de las tres corridas):

```text
        relname        | n_live_tup
-----------------------+------------
 fragmentos_guion_1024 |         24
 fragmentos_guion_1024_Nivel_index | CREATE INDEX … USING btree ("Nivel")
 fragmentos_guion_1024_Texto_index | CREATE INDEX … USING gin (to_tsvector('english'::regconfig, "Texto"))
 fragmentos_guion_1024_pkey        | CREATE UNIQUE INDEX … USING btree ("Id")
```

- **Los dos órdenes no son iguales**, y no se afirma que lo sean: la fusión del conector difiere de la de `FusionRrf` en 17 de las 30 preguntas (el primer puesto coincide en 21). Las listas `términos` y `coseno` que muestra el programa son las del proceso; con `conector`, la lista por términos que se fusiona la arma PostgreSQL (`plainto_tsquery` con todas las palabras de la pregunta, ordenada con `ts_rank_cd`) con la configuración `english`, la que muestra el índice. Con vectores del guion, la diferencia de la medición no dice cuál es mejor.
- **Persistencia:** la tercera corrida encontró la colección escrita (24 filas, no 48) y dio la misma salida que la primera.
- **Memoria y almacén, con el mismo guion,** dan la misma fusión en las 30 preguntas. En la lista por coseno, un fragmento que no entra en los k cambió del puesto 6 al 7 (MRR del coseno «de significado»: 0.454 en memoria, 0.452 en el almacén): un empate o la precisión del almacén; no se investigó.

Al terminar: `docker compose -f almacen/compose.yaml down -v`.

## 4. Con el modelo de embeddings

Con el `servidor-local/` de EJ-N12.25:

```bash
cd ../EJ-N12.25-Tres-Proveedores/servidor-local
MODELO=qwen3-embedding:0.6b docker compose --profile descarga up descarga
docker compose up -d --wait
cd -
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp --network guias-ia-publica \
  -e IA__Embeddings__Endpoint=http://gateway -e IA__Embeddings__Modelo=qwen3-embedding:0.6b \
  -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N12.27.Buscar -- --verificar
```

**Rótulo.** `qwen3-embedding:0.6b`, digest `ac6da0dfba84` y 639 MB (`ollama list`); Q8_0, 595,78 M de parámetros, contexto de 32.768 y vectores de 1024 (`ollama show`). La descarga tardó 37 s; no hizo falta el reemplazo `bge-m3:567m`. Servidor Ollama 0.40.11. Corrida del 2026-12-14, 20:57 (hora de Argentina). La pregunta va sin la instrucción de consulta que sugiere la tarjeta del modelo: la medición es la de esa forma de preguntar. Almacén: memoria; fusión: la del código.

```text
EJ-N12.27 · búsqueda híbrida sobre el manual de inspección (ILUSTRATIVO) · sólo recupera
embeddings: qwen3-embedding:0.6b · colección: fragmentos_qwen3_embedding_0_6b_1024 · dimensión 1024, comprobada al arrancar
almacén: memoria · fusión: codigo (RRF, constante 60, puesto desde 1) · k = 3 · umbral de coseno 0.30 (sin calibrar)
corpus: 24 fragmentos (tope 500) · oro v1: 30 preguntas, sha256 8d205a02a123

t01 [termino, nivel 1] «¿Qué dice el manual sobre la fisura FL-3?»
  términos: FL-1 (5.45), FL-3 (5.45), DF-2 (2.10)
  coseno:   FL-3 (0.515), FL-1 (0.511), FL-4 (0.487)
  fusión:   FL-1, FL-3, FL-4
  relevantes FL-3: puesto en términos 2, coseno 1, fusión 2

t02 [termino, nivel 1] «¿Cómo se registra una falla FL-1?»
  términos: FL-1 (5.52), FL-4 (3.91), PR-1 (2.44)
  coseno:   FL-4 (0.574), FL-3 (0.520), PR-3 (0.507)
  fusión:   FL-4, FL-1, PR-3
  relevantes FL-1: puesto en términos 1, coseno 4, fusión 2
…
s01 [significado, nivel 1] «Grietas a lo largo de la calzada»
  términos: FL-1 (4.51), FL-3 (4.51), FL-5 (4.51)
  coseno:   EX-1 (0.490), FL-3 (0.487), DS-3 (0.487)
  fusión:   FL-3, FL-1, DS-3
  relevantes FL-3: puesto en términos 2, coseno 2, fusión 1
…
n01 [no-respondible, nivel 1] «¿Cuántos bacheos tiene el tramo RN99990020?»
  términos: PR-5#2 (4.04), DR-1 (2.95), DS-2 (2.95)
  coseno:   DS-1 (0.477), BQ-1 (0.403), SN-1 (0.394)
  fusión:   DS-1, PR-5#2, BQ-1
  no respondible: no quedó vacía
…
Medición (respondibles; tasa de acierto en 1 y en 3, y MRR). De una corrida y con un oro del mismo autor que el corpus.
                      de término (12)           de significado (12)       todas (24)
términos              0.75 1.00 0.861           0.33 0.42 0.410           0.54 0.71 0.635
coseno                0.58 0.67 0.686           0.58 0.83 0.732           0.58 0.75 0.709
fusión                0.58 0.92 0.736           0.50 0.83 0.653           0.54 0.88 0.694
azar (esperanza)      0.05 0.14 0.172           0.05 0.14 0.172           0.05 0.14 0.172

Vacíos correctos (no respondibles): 0/6. Respondibles que quedaron vacías: 0/24.

Regla pareada (acierto en 3, binomial exacta bilateral sobre los pares discordantes, p < 0,05):
  de término      fusión frente a términos: 0 a favor, 1 en contra, p = 1.000 → no se pudo afirmar
                  fusión frente a coseno:   4 a favor, 1 en contra, p = 0.375 → no se pudo afirmar
  de significado  fusión frente a términos: 6 a favor, 1 en contra, p = 0.125 → no se pudo afirmar
                  fusión frente a coseno:   1 a favor, 1 en contra, p = 1.000 → no se pudo afirmar
  todas           fusión frente a términos: 6 a favor, 2 en contra, p = 0.289 → no se pudo afirmar
                  fusión frente a coseno:   5 a favor, 2 en contra, p = 0.453 → no se pudo afirmar

Coseno del mejor fragmento de cada pregunta (para ver el umbral, que está sin calibrar):
  respondibles:    0.65 0.65 0.64 0.59 0.57 0.56 0.53 0.52 0.52 0.52 0.51 0.51 0.50 0.50 0.50 0.49 0.49 0.48 0.46 0.46 0.46 0.46 0.40 0.35
  no respondibles: 0.48 0.38 0.36 0.35 0.33 0.33

verificar: ok. Oro 12 + 12 + 6, con relevantes que existen y se pueden leer; en las 30 preguntas, nada por encima del nivel de quien pregunta en ninguna lista, todo lo fusionado con evidencia y a lo sumo k.
(código de salida: 0)
```

El programa tardó 27 s. El log del gateway registra 32 pedidos a `/api/embed`, todos con 200: uno de prueba al arrancar, uno con los 24 fragmentos (19,0 s) y uno por pregunta (desde 0,10 s).

**Lo que se puede decir de esta corrida, y lo que no.**
- **La regla pareada no afirma ninguna ventaja:** ni la fusión frente a los términos ni frente al coseno, ni por tipo de pregunta ni en total. La mejor diferencia es «de significado», fusión frente a términos, 6 a favor y 1 en contra, p = 0,125: no se pudo afirmar. Las tasas de la tabla (por ejemplo, 0,88 de acierto en 3 de la fusión contra 0,71 de los términos y 0,75 del coseno) son de una corrida y de un oro del mismo autor que el corpus: describen esta corrida y no se afirma que la fusión sea mejor.
- **Por tipo de pregunta**, la lista por términos acierta las 12 «de término» en 3 (1,00) y el coseno, 8 (0,67); en las «de significado» se invierte: 5 (0,42) contra 10 (0,83). La fusión queda en 11 y 10.
- **Los vacíos correctos, aparte y nunca solos:** 0 de 6. Ninguna no respondible quedó vacía, y ninguna respondible tampoco (0 de 24). Con el umbral de 0,30, todas las no respondibles tienen evidencia por coseno, y además comparten palabras con algún fragmento.
- **El umbral de coseno está sin calibrar.** Los cosenos del mejor fragmento de las respondibles van de 0,35 a 0,65, y los de las no respondibles, de 0,33 a 0,48: los rangos se solapan. La no respondible más alta (0,48) supera a 6 respondibles. Con estos números, ningún umbral de coseno separa las dos clases en esta corrida; calibrarlo pide más preguntas y otro oro.

Al terminar, en `servidor-local/`: `docker compose --profile descarga down -v` (borra también el volumen con el modelo).

## Lo que no se corrió

- **Voyage AI:** la documentación de Anthropic dice «Anthropic does not offer its own embedding model» y nombra a Voyage AI como un proveedor de embeddings. No hay adaptador ni cliente oficial para .NET, y pide clave. SIN VERIFICAR.
- **Todo proveedor que pida clave:** ningún pedido salió hacia un servicio con clave. Los vectores de esta salida son del guion (pasos 2 y 3) o del servidor Ollama local (paso 4).
- **El almacén con el modelo:** la corrida del paso 4 fue en memoria. Con `--almacen pgvector`, los vectores del modelo irían a la colección `fragmentos_qwen3_embedding_0_6b_1024`; no se corrió.
