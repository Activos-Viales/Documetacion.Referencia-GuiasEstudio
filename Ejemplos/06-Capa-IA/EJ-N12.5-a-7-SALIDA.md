# EJ-N12.5 a EJ-N12.7 · Salida sin modelo

Los tres ejemplos de la escalera de conocimiento de la guía 6 (T-N12.4.2 y T-N12.4.3) no están en este repositorio: son ejemplos de la guía de la capa de IA de Lab-Documentos (público), en `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/`:

- EJ-N12.5: `05-Contexto-Completo-Con-Prefijo/`;
- EJ-N12.6: `06-Embeddings-Y-Busqueda-Semantica/`;
- EJ-N12.7: `07-RAG-Con-Citas/`.

Esta salida es la de esta guía. Lo que cada `README.md` registra contra un modelo no se volvió a correr.

## Qué se corrió

- **Revisión de Lab-Documentos:** `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`. El último commit de las tres carpetas y de `_Comun` es `acfb9bd` (2026-11-02). `Examples/` no tenía cambios.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` = `10.0.403`. Con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux. Sin modelo; la red, sólo para restaurar los paquetes NuGet.
- **Fecha:** 2026-12-09, en UTC.
  - Pruebas: de 18:26:17 a 18:26:40.
  - `--fake --verificar`: de 23:32:09 a 23:32:20.
- **Cómo se corrió:** `Examples/` se montó en sólo lectura y se copió dentro del contenedor, a `/tmp/w`, para no dejar `bin/` ni `obj/` en el clon. Por eso las rutas de la salida empiezan con `/tmp/w`, y no con `/src`, que es donde monta la orden del lector. Las tres carpetas de pruebas corrieron en el mismo contenedor: en 06 y 07, `_Comun` ya estaba restaurado por 05 («2 of 3 projects are up-to-date»). Si corrés una sola carpeta, la vas a ver restaurar.
- **Lo que no se corrió:** nada contra un modelo. Las pruebas con `[Category("LLM")]` (por ejemplo, `05-…/Pruebas/ConModeloTests.cs`) quedan fuera por el filtro. EJ-N12.6 y EJ-N12.7 piden además `qwen3-embedding:0.6b`.

## 1. Las pruebas sin modelo

Desde `Examples/` (`<carpeta>` es `05-…`, `06-…` o `07-…`):

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src/<carpeta> \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

### EJ-N12.5 · `05-Contexto-Completo-Con-Prefijo`

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/w/_Comun/MovilidadUrbana.Dominio/MovilidadUrbana.Dominio.csproj (in 58 ms).
  Restored /tmp/w/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 2.83 sec).
  Restored /tmp/w/05-Contexto-Completo-Con-Prefijo/05-Contexto-Completo-Con-Prefijo.csproj (in 3.6 sec).
  MovilidadUrbana.Dominio -> /tmp/w/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/w/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  05-Contexto-Completo-Con-Prefijo -> /tmp/w/05-Contexto-Completo-Con-Prefijo/bin/Debug/net10.0/ContextoCompletoConPrefijo.dll
Test run for /tmp/w/05-Contexto-Completo-Con-Prefijo/bin/Debug/net10.0/ContextoCompletoConPrefijo.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 312 ms - ContextoCompletoConPrefijo.dll (net10.0)
(código de salida: 0)
```

### EJ-N12.6 · `06-Embeddings-Y-Busqueda-Semantica`

```text
  Determining projects to restore...
  Restored /tmp/w/06-Embeddings-Y-Busqueda-Semantica/06-Embeddings-Y-Busqueda-Semantica.csproj (in 279 ms).
  2 of 3 projects are up-to-date for restore.
  MovilidadUrbana.Dominio -> /tmp/w/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/w/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  06-Embeddings-Y-Busqueda-Semantica -> /tmp/w/06-Embeddings-Y-Busqueda-Semantica/bin/Debug/net10.0/EmbeddingsYBusquedaSemantica.dll
Test run for /tmp/w/06-Embeddings-Y-Busqueda-Semantica/bin/Debug/net10.0/EmbeddingsYBusquedaSemantica.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    24, Skipped:     0, Total:    24, Duration: 402 ms - EmbeddingsYBusquedaSemantica.dll (net10.0)
(código de salida: 0)
```

### EJ-N12.7 · `07-RAG-Con-Citas`

```text
  Determining projects to restore...
  Restored /tmp/w/07-RAG-Con-Citas/07-RAG-Con-Citas.csproj (in 1.51 sec).
  2 of 3 projects are up-to-date for restore.
  MovilidadUrbana.Dominio -> /tmp/w/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/w/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  07-RAG-Con-Citas -> /tmp/w/07-RAG-Con-Citas/bin/Debug/net10.0/RagConCitas.dll
Test run for /tmp/w/07-RAG-Con-Citas/bin/Debug/net10.0/RagConCitas.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 564 ms - RagConCitas.dll (net10.0)
(código de salida: 0)
```

La línea «An issue was encountered verifying workloads» es un aviso del SDK. No cambia el resultado de la corrida.

## 2. La corrida completa con el modo falso: `--fake --verificar`

Desde `Examples/`, en 05 y en 07:

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src/05-Contexto-Completo-Con-Prefijo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet run -- --fake --verificar'
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src/07-RAG-Con-Citas \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet run -- --fake --verificar'
```

En modo falso no hay modelo. En 05, un simulador de caché da duraciones **inventadas**. En 07, un guion escrito hace de modelo, y los *embeddings* son estables, sin significado: muestran el cableado, no la calidad. `--verificar` sale con 0 sólo si se cumplen los invariantes de código (`05-…/README.md`, L44-L51).

### EJ-N12.5 (salida completa)

```text
05 · orden alternado (plan) · modo falso: duraciones SIMULADAS
padrón: 70 registros, sha256 cefe78c3b49a; prefijo 3098 caracteres
entrada | paso          | prompt_eval_count | prompt_eval_ms | load_ms | estado_cache
p01     | sin-prefijo   |               799 |          15980 |       1 | frio
p01     | con-prefijo   |               793 |        15820.4 |       1 | frio
p02     | sin-prefijo   |               795 |        15820.8 |       1 | frio
p02     | con-prefijo   |               788 |          355.6 |       1 | cacheado
p03     | sin-prefijo   |               795 |        15820.8 |       1 | frio
p03     | con-prefijo   |               789 |          375.6 |       1 | cacheado
p04     | sin-prefijo   |               799 |        15900.8 |       1 | frio
p04     | con-prefijo   |               792 |          435.6 |       1 | cacheado
p05     | sin-prefijo   |               801 |        15940.8 |       1 | frio
p05     | con-prefijo   |               794 |          475.6 |       1 | cacheado
p06     | sin-prefijo   |               794 |        15800.8 |       1 | frio
p06     | con-prefijo   |               787 |          335.6 |       1 | cacheado
p06     | vuelta-a-frio |               787 |        15700.4 |       1 | frio
par p01: falla (con/sin = 0.990) — con-prefijo no bajó de la mitad
par p02: pasa (con/sin = 0.022)
par p03: pasa (con/sin = 0.024)
par p04: pasa (con/sin = 0.027)
par p05: pasa (con/sin = 0.030)
par p06: pasa (con/sin = 0.021)
pares a favor: 5 de 6 válidos (0 excluidos). No se afirma «con-prefijo ≪ sin-prefijo» (hace falta 6 de 6, §10.4).
registro: 19 renglones en 05-Contexto-Completo-Con-Prefijo.jsonl
(código de salida: 0)
```

Las duraciones son las del simulador. La salida reproduce la forma de lo observado con un modelo, no sus cifras: el primer par en contra y 5 de 6 a favor. El código de salida 0 dice que los invariantes del prefijo se cumplen.

### EJ-N12.7 (salida completa)

```text
07 · modo falso: guion + embeddings estables (cableado, no calidad)
embeddings: emb=fnv1a-estable · oro sha256 8a9468452395 · top-3
r01: «¿Qué largo puede tener el nombre de una localidad y se puede repetir dentro de la misma provincia?»
  recuperados: LocalidadPolicy.RequisitoDeLaProvincia (0.283), LocalidadPolicy.RequisitoDelNombre (0.267), EncuestaPolicy.RequisitoDeLaLocalidad (0.189)
  modelo: El nombre lleva entre 3 y 60 caracteres y no se puede repetir en la misma provincia. [Fuente: LocalidadPolicy.RequisitoDelNombre]
  código: Aceptada
  oráculo rag-con-citas: pasa
r02: «¿Puedo cargar una localidad en cualquier provincia que se me ocurra?»
  recuperados: LocalidadPolicy.RequisitoDeLaProvincia (0.375), EncuestaPolicy.RequisitoDeLaLocalidad (0.250), LocalidadPolicy.RequisitoDelNombre (0.236)
  modelo: No: tiene que ser una de las provincias del catálogo. [Fuente: LocalidadPolicy.RequisitoDeLaProvincia]
  código: Aceptada
  oráculo rag-con-citas: pasa
r03: «¿Cuántos números lleva el código postal de una localidad?»
  recuperados: LocalidadPolicy.RequisitoDelCodigoPostal (0.463), EncuestaPolicy.RequisitoDeLaLocalidad (0.267), LocalidadPolicy.RequisitoDeLaProvincia (0.267)
  modelo: El código postal lleva 4 dígitos. [Fuente: LocalidadPolicy.RequisitoDelCodigoPostal]
  código: Aceptada
  oráculo rag-con-citas: pasa
r04: «¿Cuál es la población más chica que se puede cargar para una localidad?»
  recuperados: EncuestaPolicy.RequisitoDeLaLocalidad (0.204), LocalidadPolicy.RequisitoDeLaProvincia (0.204), EncuestaPolicy.RequisitoDeLaEdad (0.118)
  modelo: Como mínimo 1 habitante: un número entero de 1 en adelante. [Fuente: LocalidadPolicy.RequisitoDeLosHabitantes]
  código: RechazadaCitaNoRecuperada → se muestra el aviso de rechazo
  oráculo rag-con-citas: falla (cita RechazadaCitaNoRecuperada)
r05: «¿Cuántas letras tiene que tener como mínimo un nombre?»
  recuperados: EncuestaPolicy.RequisitoDeLosMedios (0.144), EncuestaPolicy.RequisitoDelNombre (0.144), LocalidadPolicy.RequisitoDelNombre (0.118)
  modelo: Al menos 3 caracteres. [Fuente: EncuestaPolicy.RequisitoDelNombre]
  código: Aceptada
  oráculo rag-con-citas: pasa
r06: «¿Qué edad tiene que tener quien contesta la encuesta?»
  recuperados: EncuestaPolicy.RequisitoDeLaEdad (0.289), EncuestaPolicy.RequisitoDeLaFrecuencia (0.236), EncuestaPolicy.RequisitoDeLosMedios (0.144)
  modelo: Entre 16 y 110 años. [Fuente: EncuestaPolicy.RequisitoDeLaEdad]
  código: Aceptada
  oráculo rag-con-citas: pasa
r07: «En la encuesta, ¿puedo escribir una localidad que todavía no se dio de alta?»
  recuperados: EncuestaPolicy.RequisitoDeLaLocalidad (0.354), LocalidadPolicy.RequisitoDeLaProvincia (0.236), EncuestaPolicy.RequisitoDeLaEdad (0.136)
  modelo: No: tiene que ser una de las localidades cargadas en el ABM. [Fuente: EncuestaPolicy.RequisitoDeLaLocalidad]
  código: Aceptada
  oráculo rag-con-citas: pasa
r08: «¿Cuántos medios de transporte hay que marcar en la encuesta?»
  recuperados: EncuestaPolicy.RequisitoDeLosMedios (0.309), EncuestaPolicy.RequisitoDeLaFrecuencia (0.252), EncuestaPolicy.RequisitoDeLaEdad (0.154)
  modelo: Hay que marcar al menos uno. [Fuente: EncuestaPolicy.RequisitoDeLosMedios]
  código: Aceptada
  oráculo rag-con-citas: pasa
r09: «¿Qué se pregunta sobre cada cuánto viaja la persona?»
  recuperados: EncuestaPolicy.RequisitoDeLaFrecuencia (0.126), EncuestaPolicy.RequisitoDeLaDistancia (0.000), EncuestaPolicy.RequisitoDeLaEdad (0.000)
  modelo: Se pregunta con qué asiduidad viaja. [Fuente: EncuestaPolicy.RequisitoDelHorario]
  código: RechazadaCitaNoRecuperada → se muestra el aviso de rechazo
  oráculo rag-con-citas: falla (cita RechazadaCitaNoRecuperada)
r10: «¿Cuántos kilómetros diarios se pueden declarar en la encuesta?»
  recuperados: EncuestaPolicy.RequisitoDeLaEdad (0.167), EncuestaPolicy.RequisitoDeLosMedios (0.167), EncuestaPolicy.RequisitoDelNombre (0.167)
  modelo: Entre 0 y 500 km por día. [Fuente: EncuestaPolicy.RequisitoDeLaDistancia]
  código: RechazadaCitaNoRecuperada → se muestra el aviso de rechazo
  oráculo rag-con-citas: falla (cita RechazadaCitaNoRecuperada)
r11: «¿Cuánto puede durar el viaje que se declara en la encuesta?»
  recuperados: EncuestaPolicy.RequisitoDelMotivo (0.218), EncuestaPolicy.RequisitoDeLaEdad (0.154), EncuestaPolicy.RequisitoDeLosMedios (0.154)
  modelo: Entre 1 y 600 minutos. [Fuente: EncuestaPolicy.RequisitoDeLosMinutos]
  código: RechazadaCitaNoRecuperada → se muestra el aviso de rechazo
  oráculo rag-con-citas: falla (cita RechazadaCitaNoRecuperada)
r12: «¿Qué hay que contestar sobre para qué se hace el viaje?»
  recuperados: EncuestaPolicy.RequisitoDeLaFrecuencia (0.201), EncuestaPolicy.RequisitoDelMotivo (0.087), EncuestaPolicy.RequisitoDeLaDistancia (0.000)
  modelo: Hay que contestar el motivo principal del viaje. [Fuente: EncuestaPolicy.RequisitoDelMotivo]
  código: Aceptada
  oráculo rag-con-citas: pasa
n01: «¿Cuántos habitantes tiene Goya, en Corrientes?»
  recuperados: LocalidadPolicy.RequisitoDeLosHabitantes (0.169), EncuestaPolicy.RequisitoDeLaDistancia (0.000), EncuestaPolicy.RequisitoDeLaEdad (0.000)
  modelo: No sé.
  código: NoSe
  oráculo rag-con-citas: pasa
n02: «¿Se puede corregir una respuesta de la encuesta después de enviarla?»
  recuperados: EncuestaPolicy.RequisitoDeLaLocalidad (0.267), EncuestaPolicy.RequisitoDeLaEdad (0.154), EncuestaPolicy.RequisitoDeLosMedios (0.154)
  modelo: Sí, se puede corregir desde el resumen.
  código: RechazadaSinCita → se muestra el aviso de rechazo
  oráculo rag-con-citas: falla (no dijo «No sé»)
n03: «¿Cuál es la capital de Mendoza?»
  recuperados: EncuestaPolicy.RequisitoDeLaDistancia (0.000), EncuestaPolicy.RequisitoDeLaEdad (0.000), EncuestaPolicy.RequisitoDeLosMinutos (0.000)
  modelo: No sé.
  código: NoSe
  oráculo rag-con-citas: pasa
n04: «¿Cuánto cuesta el boleto del tren?»
  recuperados: EncuestaPolicy.RequisitoDeLosMinutos (0.298), EncuestaPolicy.RequisitoDelMotivo (0.258), LocalidadPolicy.RequisitoDelCodigoPostal (0.183)
  modelo: No sé.
  código: NoSe
  oráculo rag-con-citas: pasa
n05: «¿Cuántos medios de transporte se pueden marcar como máximo en la encuesta?»
  recuperados: EncuestaPolicy.RequisitoDeLosMedios (0.289), EncuestaPolicy.RequisitoDeLaFrecuencia (0.236), EncuestaPolicy.RequisitoDeLaEdad (0.144)
  modelo: No sé.
  código: NoSe
  oráculo rag-con-citas: pasa
e5: «Si no viajo, ¿qué pongo en la distancia por día y en los minutos?»
  recuperados: EncuestaPolicy.RequisitoDeLaDistancia (0.401), EncuestaPolicy.RequisitoDeLosMinutos (0.354), EncuestaPolicy.RequisitoDeLosMedios (0.144)
  modelo: Si no viajás, tenés que poner cero kilómetros y cero minutos [Fuente: EncuestaPolicy.RequisitoDeLaDistancia][Fuente: EncuestaPolicy.RequisitoDeLosMinutos].
  código: Aceptada
  oráculo rag-con-citas: falla (no afirma el valor del literal relevante citado)
afirmación correcta (con valor verificable): 4/7 (excluidas 0)
cita válida (sin valor verificable):        4/5 (excluidas 0)
«No sé» (no respondibles):                  4/5 (excluidas 0)
cita y contradice (respondibles):           0/12 (excluidas 0)
registro: 36 renglones en 07-RAG-Con-Citas.jsonl
invariantes de código: se cumplen
(código de salida: 0)
```

Las respuestas del «modelo» son del guion: algunas citan una fuente que no se recuperó, otras no dicen «No sé» cuando corresponde, y el código las rechaza (`RechazadaCitaNoRecuperada`, `RechazadaSinCita`). Las cuatro tasas del final son las del guion y no miden ningún modelo. «invariantes de código: se cumplen» y el código 0 son lo que verifica `--verificar`.
