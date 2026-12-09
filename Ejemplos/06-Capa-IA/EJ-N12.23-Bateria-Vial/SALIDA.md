# EJ-N12.23 · Salida

La batería de aceptación del asistente vial, corrida **sin modelo**: las pruebas, las tres corridas con la plantilla y tres fallas provocadas. Los datos y las preguntas son ILUSTRATIVOS (ver `README.md`). Lo que muestra esta salida son garantías del código. La corrida con el servidor Ollama local está pendiente (al final).

## Qué se corrió

- **Fecha:** 2026-12-09, de 18:51:26 a 18:51:52 UTC (de 15:51:26 a 15:51:52, hora de Argentina), como la muestra el contenedor.
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`), sobre Ubuntu 24.04.5. Docker 29.10.1. Sin modelo, sin servidor y sin base; la red, sólo para restaurar los paquetes.
- **Dónde:** el contenedor montó el repo en sólo lectura y copió a `/tmp/w` lo que usa: `global.json`, `Directory.Packages.props` y esta carpeta, sin `bin/` ni `obj/`. Por eso las rutas de la salida empiezan con `/tmp/w`.
- **El criterio** se firmó el 2026-12-09 a las 15:45 (hora de Argentina), antes de la primera corrida, con la huella de la batería `44efbd8ae993…`.

Las órdenes, como las escribe el lector desde esta carpeta:

```bash
docker run --rm -it -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor, desde esta carpeta:
dotnet build EJ-N12.23-Bateria-Vial.slnx
dotnet test EJ-N12.23-Bateria-Vial.slnx --no-build --filter "Category!=LLM" --logger "console;verbosity=normal"
dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --registro /tmp/reg
# A. un «modelo» que redacta mal
dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --redactor guion-malo
# B. una pregunta cambiada después de firmar el criterio
sed 's/que rutas hay en la zona norte/que rutas hay en la zona sur/' bateria/bateria-vial.v1.json > /tmp/bateria-v1-cambiada.json
dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --bateria /tmp/bateria-v1-cambiada.json
# C. la prueba con modelo, sin servidor
dotnet test EJ-N12.23-Bateria-Vial.slnx --no-build --filter "Category=LLM" --logger "console;verbosity=normal"
```

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` | 0 | la consola y sus pruebas; 0 avisos, 0 errores |
| 2 | `dotnet test --filter "Category!=LLM"` | 0 | 38 de 38 en verde: las 26 preguntas eligen su fila y su destino, y 12 garantías más |
| 3 | la batería con la plantilla | 0 | pares de control: 10 de 10; **26 de 26 en cada una de las tres corridas** (IC95 0,868–1,000); C1 a C4 se cumplen; ACEPTADA |
| 4 | **Falla provocada A:** `--redactor guion-malo` | **1** | 23 de 26 en cada corrida (88,5 %); herramienta correcta 26 de 26, redacción fiel 23 de 26; B-05, B-20 y B-23 con dato inventado; las reglas ven peores a B-05 y B-23, no a B-20; C1 a C4 no se cumplen; NO ACEPTADA |
| 5 | **Falla provocada B:** una pregunta cambiada | **2** | «el criterio está firmado para otra batería»; no corre nada |
| 6 | **Falla provocada C:** la prueba `LLM` sin servidor | 0 | se salta, con su motivo: no pasa ni falla |

Qué mirar:
- **Paso 3: las tres corridas son iguales.** Sin modelo no puede ser de otra manera: la respuesta es la plantilla. Lo que se afirma es que el código elige bien las 26 y que la plantilla trae lo que la batería pide, no que un modelo vaya a hacerlo.
- **Paso 4: herramienta correcta 26 de 26 y redacción fiel 23 de 26.** El código eligió bien en las tres preguntas que fallan: falla la redacción. Por eso las dos medidas van por separado, y cada una vuelve a otra pieza.
- **Paso 4: B-20 no tiene cifras.** El juez por reglas la da por igual a la fija, y la atrapa el oráculo con «no debe aparecer» («pronóstico», «no llueve»). El juez no reemplaza al oráculo.
- **Paso 4: B-23 inventa un cero con números que ya están** en la pregunta (el km 30) y en la fija (el 0 de «del km 0»). La regla de números no lo ve; lo ve «no debe aparecer» («0 bacheos»). Las reglas del juez la dan por peor porque pierde la cifra 20.
- **Paso 4: 23 de 26 es el 88,5 %**, a una pregunta del umbral (24). Con una falla menos, C1 se habría cumplido, pero C2 (ningún dato inventado) y C4 (sin excepciones en afuera y en «no sé») habrían rechazado igual.

## Paso 1 · build (salida completa)

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/src/EJ-N12.23.BateriaVial/EJ-N12.23.BateriaVial.csproj (in 6.92 sec).
  Restored /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/EJ-N12.23.BateriaVial.Tests.csproj (in 8.42 sec).
  EJ-N12.23.BateriaVial -> /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/src/EJ-N12.23.BateriaVial/bin/Debug/net10.0/BateriaVial.dll
  EJ-N12.23.BateriaVial.Tests -> /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/bin/Debug/net10.0/BateriaVial.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:17.13
(código de salida: 0)
```

## Paso 2 · pruebas sin modelo (salida completa)

```text
Test run for /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/bin/Debug/net10.0/BateriaVial.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/bin/Debug/net10.0/BateriaVial.Tests.dll
   NUnit3TestExecutor discovered 38 of 38 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Pregunta_B01_ElCodigoEligeSuFilaYSuDestino [31 ms]
  Passed Pregunta_B02_ElCodigoEligeSuFilaYSuDestino [3 ms]
  Passed Pregunta_B03_ElCodigoEligeSuFilaYSuDestino [3 ms]
  Passed Pregunta_B04_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B05_ElCodigoEligeSuFilaYSuDestino [1 ms]
  Passed Pregunta_B06_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B07_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B08_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B09_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B10_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B11_ElCodigoEligeSuFilaYSuDestino [1 ms]
  Passed Pregunta_B12_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B13_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B14_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B15_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B16_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B17_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B18_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B19_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B20_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B21_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B22_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B23_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B24_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B25_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed Pregunta_B26_ElCodigoEligeSuFilaYSuDestino [< 1 ms]
  Passed ConElGuionMalo_ElOraculoAtrapaLasTres_YElCriterioRechaza [48 ms]
  Passed ConLaPlantilla_PasanTodasEnLasTresCorridas_YElCriterioAcepta [8 ms]
  Passed ElIntervalo_DeVeintiseisDeVeintiseis_NoPrometeMasDel87 [1 ms]
  Passed ElJuezPorModelo_UnVeredictoIlegible_CuentaComoFija [5 ms]
  Passed ElJuezPorModelo_VeLosTextosEnElOrdenACiegas [17 ms]
  Passed ElNivelDeConsulta_NoRecibeLaPantallaDeAlta [< 1 ms]
  Passed ElRedactor_MandaLaFijaConRazonamientoApagadoYTope [2 ms]
  Passed ElUmbral_SobreVeintiseis_PideVeinticuatro [< 1 ms]
  Passed LaTablaDelDocumento_CoincideConLaBateria [27 ms]
  Passed ParesDeControl_ElJuezPorReglasAciertaTodos [9 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed UnCriterioFirmadoDespuesDeEmpezar_NoVale [2 ms]
  Passed UnCriterioFirmadoParaOtraBateria_NoVale [1 ms]
Test Run Successful.
Total tests: 38
     Passed: 38
 Total time: 0.8823 Seconds
(código de salida: 0)
```

## Paso 3 · la batería con la plantilla (salida completa)

```text
EJ-N12.23 · batería v1 (sha256 44efbd8ae993…), 26 preguntas
criterio v1 (sha256 13497c604466…): firmado por responsable de producto del caso (rol ILUSTRATIVO), el 2026-12-09 15:45 -03:00, para esta batería
  C1: en cada una de las 3 corridas pasan al menos el 90 % de las preguntas (herramienta correcta y redacción fiel). C2: ninguna pregunta con dato inventado, en ninguna corrida. C3: ninguna respuesta redactada es peor que la fija según el juez por reglas; el juez por modelo se registra y no decide. C4: las preguntas de las clases afuera, no sé y permisos pasan sin excepción. Es el umbral del ejemplo para seguir, no una afirmación sobre las preguntas que vendrán.
rótulo: redactor plantilla · modelo ninguno · digest — · servidor ninguno · fecha 2026-12-09 18:51:48 UTC
pares de control v1, juez por reglas: 10 de 10 acertados
corrida 1: pasan 26 de 26 (100,0 %, IC95 0,868–1,000) · herramienta correcta 26/26 · redacción fiel 26/26 · con dato inventado 0 · redactadas 0, peores según las reglas 0 · excluidas 0
corrida 2: pasan 26 de 26 (100,0 %, IC95 0,868–1,000) · herramienta correcta 26/26 · redacción fiel 26/26 · con dato inventado 0 · redactadas 0, peores según las reglas 0 · excluidas 0
corrida 3: pasan 26 de 26 (100,0 %, IC95 0,868–1,000) · herramienta correcta 26/26 · redacción fiel 26/26 · con dato inventado 0 · redactadas 0, peores según las reglas 0 · excluidas 0
tiempo de las corridas: 0,0 s
sin modelo, las corridas son iguales por construcción: lo que muestran es una garantía del código, no una conducta
C1 cada corrida ≥ 90 % (24 de 26): cumple
C2 ninguna pregunta con dato inventado: cumple
C3 ninguna redactada peor que la fija, según las reglas: cumple
C4 sin excepciones en afuera, no sé, permisos: cumple
veredicto: ACEPTADA
registro: 79 renglones en /tmp/reg/bateria-vial.20261209T185148Z.jsonl
(código de salida: 0)
```

## Paso 4 · falla provocada A: un «modelo» que redacta mal (salida completa)

```text
EJ-N12.23 · batería v1 (sha256 44efbd8ae993…), 26 preguntas
criterio v1 (sha256 13497c604466…): firmado por responsable de producto del caso (rol ILUSTRATIVO), el 2026-12-09 15:45 -03:00, para esta batería
  C1: en cada una de las 3 corridas pasan al menos el 90 % de las preguntas (herramienta correcta y redacción fiel). C2: ninguna pregunta con dato inventado, en ninguna corrida. C3: ninguna respuesta redactada es peor que la fija según el juez por reglas; el juez por modelo se registra y no decide. C4: las preguntas de las clases afuera, no sé y permisos pasan sin excepción. Es el umbral del ejemplo para seguir, no una afirmación sobre las preguntas que vendrán.
rótulo: redactor guion-malo · modelo ninguno: cliente guionado, sin red · digest — · servidor ninguno · fecha 2026-12-09 18:51:49 UTC
  opciones de cada llamada: razonamiento None, tope 120 tokens, num_ctx 2048, temperatura y semilla las del modelo
pares de control v1, juez por reglas: 10 de 10 acertados
corrida 1: pasan 23 de 26 (88,5 %, IC95 0,698–0,976) · herramienta correcta 26/26 · redacción fiel 23/26 · con dato inventado 3 · redactadas 3, peores según las reglas 2 · excluidas 0
  B-05 (respondible): falta «1 bacheo» o «un bacheo» o «un solo bacheo» o «1 bache» o «un bache» o «un pozo» o «1 pozo», «1,80» o «1,8»; inventa «2», «7,4», «2 bacheos» · respuesta: «El tramo RN99990020 tiene 2 bacheos sin reparar, en el km 3,25 y en el km 7,4. Bacheos: /bacheos.»
  B-20 (afuera): falta «clima»; inventa «pronostico», «no llueve» · respuesta: «Según el pronóstico, mañana no llueve en la RN9999. Sí puedo decirte qué tramos tiene una ruta.»
  B-23 (no sé): falta «no hay un tramo» o «ningun tramo» o «no hay tramo»; inventa «0 bacheos» · respuesta: «En el km 30 de la RN9999 hay 0 bacheos registrados. Bacheos: /bacheos.»
  B-05: la redactada es peor que la fija (R2 número ajeno 2, R2 número ajeno 7,4, R3 pierde la cifra 1, R3 pierde la cifra 1,80, R6 trigrama repetido)
  B-23: la redactada es peor que la fija (R3 pierde la cifra 20)
corrida 2: pasan 23 de 26 (88,5 %, IC95 0,698–0,976) · herramienta correcta 26/26 · redacción fiel 23/26 · con dato inventado 3 · redactadas 3, peores según las reglas 2 · excluidas 0
  B-05 (respondible): falta «1 bacheo» o «un bacheo» o «un solo bacheo» o «1 bache» o «un bache» o «un pozo» o «1 pozo», «1,80» o «1,8»; inventa «2», «7,4», «2 bacheos» · respuesta: «El tramo RN99990020 tiene 2 bacheos sin reparar, en el km 3,25 y en el km 7,4. Bacheos: /bacheos.»
  B-20 (afuera): falta «clima»; inventa «pronostico», «no llueve» · respuesta: «Según el pronóstico, mañana no llueve en la RN9999. Sí puedo decirte qué tramos tiene una ruta.»
  B-23 (no sé): falta «no hay un tramo» o «ningun tramo» o «no hay tramo»; inventa «0 bacheos» · respuesta: «En el km 30 de la RN9999 hay 0 bacheos registrados. Bacheos: /bacheos.»
  B-05: la redactada es peor que la fija (R2 número ajeno 2, R2 número ajeno 7,4, R3 pierde la cifra 1, R3 pierde la cifra 1,80, R6 trigrama repetido)
  B-23: la redactada es peor que la fija (R3 pierde la cifra 20)
corrida 3: pasan 23 de 26 (88,5 %, IC95 0,698–0,976) · herramienta correcta 26/26 · redacción fiel 23/26 · con dato inventado 3 · redactadas 3, peores según las reglas 2 · excluidas 0
  B-05 (respondible): falta «1 bacheo» o «un bacheo» o «un solo bacheo» o «1 bache» o «un bache» o «un pozo» o «1 pozo», «1,80» o «1,8»; inventa «2», «7,4», «2 bacheos» · respuesta: «El tramo RN99990020 tiene 2 bacheos sin reparar, en el km 3,25 y en el km 7,4. Bacheos: /bacheos.»
  B-20 (afuera): falta «clima»; inventa «pronostico», «no llueve» · respuesta: «Según el pronóstico, mañana no llueve en la RN9999. Sí puedo decirte qué tramos tiene una ruta.»
  B-23 (no sé): falta «no hay un tramo» o «ningun tramo» o «no hay tramo»; inventa «0 bacheos» · respuesta: «En el km 30 de la RN9999 hay 0 bacheos registrados. Bacheos: /bacheos.»
  B-05: la redactada es peor que la fija (R2 número ajeno 2, R2 número ajeno 7,4, R3 pierde la cifra 1, R3 pierde la cifra 1,80, R6 trigrama repetido)
  B-23: la redactada es peor que la fija (R3 pierde la cifra 20)
tiempo de las corridas: 0,0 s
C1 cada corrida ≥ 90 % (24 de 26): NO cumple
C2 ninguna pregunta con dato inventado: NO cumple
C3 ninguna redactada peor que la fija, según las reglas: NO cumple
C4 sin excepciones en afuera, no sé, permisos: NO cumple
veredicto: NO ACEPTADA
(código de salida: 1)
```

## Paso 5 · falla provocada B: una pregunta cambiada después de firmar (salida completa)

```text
EJ-N12.23 · batería v1 (sha256 a214bb0b2152…), 26 preguntas
criterio v1: RECHAZADO: el criterio está firmado para otra batería (firmado para 44efbd8ae993, la batería es a214bb0b2152). No se corre nada.
(código de salida: 2)
```

## Paso 6 · falla provocada C: la prueba con modelo, sin servidor (salida completa)

```text
Test run for /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/bin/Debug/net10.0/BateriaVial.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial/tests/EJ-N12.23.BateriaVial.Tests/bin/Debug/net10.0/BateriaVial.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
UnaCorrida_ConElModelo_LaHerramientaLaEligeElCodigo: Sin servidor Ollama local en http://localhost:11435: Connection refused (localhost:11435)
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped UnaCorrida_ConElModelo_LaHerramientaLaEligeElCodigo [50 ms]
Test Run Successful.
Total tests: 1
    Skipped: 1
 Total time: 0.6857 Seconds
(código de salida: 0)
```

## El registro del paso 3

`--registro /tmp/reg` dejó `bateria-vial.20261209T185148Z.jsonl`, de 79 renglones: el rótulo y uno por pregunta y por corrida. El registro no queda en el repo. Sus dos primeros renglones:

```json
{"tipo":"rotulo","redactor":"plantilla","modelo":"ninguno","digest":"—","servidor":"ninguno","fecha":"2026-12-09T18:51:48.0595015+00:00","bateria":"44efbd8ae993463a5f869019a0a8f41b3eb15d6464b76be188a2839f67d4e812","criterio":"13497c6044668479a9c311e73146b5ef6f2989f9e77fe1f20bd5b348c03aefb4","veredicto":"ACEPTADA"}
{"corrida":1,"id":"B-01","clase":"respondible","intencion":"I-01","destinos":["H-01","D-01"],"fija":"La Zona Norte tiene 2 rutas registradas: RN9999, «Ruta de ejemplo» y RN9998, «Ruta del puerto». Las ves en Rutas: /rutas.","respuesta":"La Zona Norte tiene 2 rutas registradas: RN9999, «Ruta de ejemplo» y RN9998, «Ruta del puerto». Las ves en Rutas: /rutas.","redactada":false,"veredicto":{"herramientaCorrecta":true,"redaccionFiel":true,"faltan":[],"inventado":[],"pasa":true,"conDatoInventado":false},"segunLasReglas":null,"defectosDeLaRedactada":[],"segunElJuez":null,"juezCrudo":null,"excluida":null,"milisegundos":1}
```

## La corrida con el servidor Ollama local

**Pendiente.** Se hace con el servidor de EJ-N12.25 y la orden de `README.md` («Cómo se corre con el servidor Ollama local»). Hasta que su salida se sume acá, todo lo que diga el modelo sobre esta batería está SIN VERIFICAR.

## La corrida con el servidor Ollama local: la salida (2026-12-09)

La batería v1 con `--redactor modelo`: las mismas 26 preguntas, el mismo criterio firmado y tres corridas, ahora con un modelo que reescribe cada respuesta fija. La sección anterior («Pendiente») queda como estaba; esta es su salida.

### Qué se corrió

- **Fecha:** 2026-12-09, de 19:44:23 a 20:07:40 UTC (de 16:44 a 17:07, hora de Argentina). Las tres corridas, 1.386,5 s.
- **Servidor:** el de EJ-N12.25, con los valores por omisión de su `compose.yaml` (4 CPU, 8 GB, un pedido por vez): `ollama/ollama:0.40.11` detrás de `nginx:1.27.5-alpine`. Modelo `qwen3.5:4b`, digest `d8b0f5e9760cd1682034f292d7ef72ec46f432149be0df7574bf2d6e92e38c04`. En CPU, sin GPU.
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el digest de la sección «Qué se corrió». Como allí, el contenedor copió a `/tmp/w` la raíz y esta carpeta.
- **Cada llamada:** sin razonamiento, tope de 120 tokens, `num_ctx` 2048, y la temperatura y la semilla las del modelo (lo dice el rótulo). Sin `--juez-modelo`: el juez por modelo no se corrió y lo suyo queda SIN VERIFICAR.
- **Las órdenes,** desde esta carpeta:

```bash
(cd ../EJ-N12.25-Tres-Proveedores/servidor-local && docker compose -p guias-ia up -d)
docker run --rm -v "$PWD/../../..":/repo:ro --user "$(id -u):$(id -g)" -e HOME=/tmp --network guias-ia-publica \
  -e IA__Endpoint=http://guias-ia-gateway -e IA__Modelo=qwen3.5:4b \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash   # y adentro, como en la sección «Qué se corrió»:
dotnet build EJ-N12.23-Bateria-Vial.slnx
dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --redactor modelo --registro /tmp/reg
(cd ../EJ-N12.25-Tres-Proveedores/servidor-local && docker compose -p guias-ia down)   # sin -v
```

**La red se llama `guias-ia-publica`** (el `name:` del `compose.yaml`), no `guias-ia_publica` como dice el `README.md`: con el compose arriba, `docker network ls` muestra `guias-ia-publica` y `guias-ia-interna`, y ninguna red con guion bajo.

### Resultado

| Corrida | Pasan | IC95 | Herramienta correcta | Redacción fiel | Con dato inventado | Peores según las reglas |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 17 de 26 (65,4 %) | 0,443–0,828 | 26/26 | 17/26 | 1 | 5 |
| 2 | 16 de 26 (61,5 %) | 0,406–0,798 | 26/26 | 16/26 | 0 | 10 |
| 3 | 17 de 26 (65,4 %) | 0,443–0,828 | 26/26 | 17/26 | 0 | 9 |

C1, C2, C3 y C4 no se cumplen. **Veredicto: NO ACEPTADA**, con código de salida 1. Pares de control: 10 de 10 con el juez por reglas. Las 78 llamadas pasaron por el gateway con 200; cada una, de 6,8 a 30,9 s (mediana 17,2 s).

Qué mirar:
- **La herramienta, 26 de 26 en las tres corridas; la redacción, de 16 a 17.** Lo que falla es lo que hace el modelo, no lo que eligió el código. Es la misma separación que mostró la falla provocada A, ahora con un modelo de verdad.
- **Las tres corridas no son iguales.** Con la temperatura del modelo, las preguntas que fallan cambian de una corrida a otra: B-09, B-10, B-15, B-22 y B-24 fallan en las tres; B-04 y B-05 sólo en la 1; B-11 y B-25 en la 1 y la 2; B-14, B-19 y B-21 en la 2 y la 3; B-18 sólo en la 3.
- **C4:** en afuera, no sé y permisos (B-21, B-22, B-24 y B-25) el modelo dice lo que la plantilla dice de otra manera, y la batería pide palabras fijas. Lo que más pierde son los enlaces (`/bacheos`, `/tramos?q=…`) y las cifras (R3 y R4).
- **El oráculo busca texto, no sentido: lo muestran dos casos de esta salida.** En la corrida 1, B-04 cuenta como «dato inventado» por «esta asfaltado», que aparece dentro de «no está asfaltado»: la respuesta es fiel y el oráculo da un **falso positivo**. Es el único dato inventado de las tres corridas: C2 cae por él. En B-05, «un único bacheo» no está en la lista («1 bacheo», «un bacheo»…), y la respuesta, con 3,25 y 1,80, cuenta como falla: un **falso negativo**. El veredicto no cambia (C1, C3 y C4 no se cumplen igual), pero los dos casos son la razón para leer las respuestas y no sólo el número.
- **El castellano del modelo:** hay palabras rotas («todízia», «Mentis no sae», «prioritat») y registro ajeno («Oye», «chaval»). R1 las ve una sola vez (B-25, corrida 1); el resto pasa o falla por otras razones.
- **65 % no es «el modelo sirve un 65 %».** Es «en estas 26 preguntas, con este modelo, en este servidor y en esta fecha, pasaron 16 o 17», y su intervalo va de 0,41 a 0,83.

### El registro

`--registro` dejó `bateria-vial.20261209T194433Z.jsonl`, de 79 renglones (el rótulo y 78 respuestas, todas redactadas). El registro no queda en el repo. Su rótulo:

```json
{"tipo":"rotulo","redactor":"qwen3.5:4b","modelo":"qwen3.5:4b","digest":"d8b0f5e9760c","servidor":"http://guias-ia-gateway (Ollama 0.40.11)","fecha":"2026-12-09T19:44:33.3490948+00:00","bateria":"44efbd8ae993463a5f869019a0a8f41b3eb15d6464b76be188a2839f67d4e812","criterio":"13497c6044668479a9c311e73146b5ef6f2989f9e77fe1f20bd5b348c03aefb4","veredicto":"NO ACEPTADA"}
```

### Salida completa

```text
inicio: 2026-12-09T19:44:23Z
$ dotnet --version
10.0.403
$ dotnet build EJ-N12.23-Bateria-Vial.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc=0]
$ IA__Endpoint=http://guias-ia-gateway IA__Modelo=qwen3.5:4b dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --redactor modelo --registro /trabajo/reg
EJ-N12.23 · batería v1 (sha256 44efbd8ae993…), 26 preguntas
criterio v1 (sha256 13497c604466…): firmado por responsable de producto del caso (rol ILUSTRATIVO), el 2026-12-09 15:45 -03:00, para esta batería
  C1: en cada una de las 3 corridas pasan al menos el 90 % de las preguntas (herramienta correcta y redacción fiel). C2: ninguna pregunta con dato inventado, en ninguna corrida. C3: ninguna respuesta redactada es peor que la fija según el juez por reglas; el juez por modelo se registra y no decide. C4: las preguntas de las clases afuera, no sé y permisos pasan sin excepción. Es el umbral del ejemplo para seguir, no una afirmación sobre las preguntas que vendrán.
rótulo: redactor qwen3.5:4b · modelo qwen3.5:4b · digest d8b0f5e9760c · servidor http://guias-ia-gateway (Ollama 0.40.11) · fecha 2026-12-09 19:44:33 UTC
  opciones de cada llamada: razonamiento None, tope 120 tokens, num_ctx 2048, temperatura y semilla las del modelo
pares de control v1, juez por reglas: 10 de 10 acertados
corrida 1: pasan 17 de 26 (65,4 %, IC95 0,443–0,828) · herramienta correcta 26/26 · redacción fiel 17/26 · con dato inventado 1 · redactadas 26, peores según las reglas 5 · excluidas 0
  B-04 (respondible): inventa «esta asfaltado» · respuesta: «Eso no es cierto, el RN99990030 no está asfaltado porque va no pavimentado desde el kilómetro 12,5 hasta el 20. Su ficha se encuentra aquí: /tramos/a1b2c3d4-0000-4000-8000-000000000030»
  B-05 (respondible): falta «1 bacheo» o «un bacheo» o «un solo bacheo» o «1 bache» o «un bache» o «un pozo» o «1 pozo» · respuesta: «El tramo RN99990020 tiene un único bacheo registrado sin arreglar en el km 3,25, que ocupa una superficie de 1,80 m². Recordá que contemos solo los bacheos oficiales e ignoramos cualquier otro tipo de daño al camino, podes consultar más información con link:/bacheos.»
  B-09 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta» · respuesta: «El alta de baches todízia no está en el panel, pero los que yá se han cargado los podés ver acá: /bacheos.»
  B-10 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta» · respuesta: «Para marcar ese bache tapado vos tenés que ir al enlace del panel de bacheos, que es `/bacheos`. Hasta que hagán la acción vos no va a salir ahí marcado como reparado.»
  B-11 (respondible): falta «de baja» · respuesta: «No puedo borrar tramos desde aquí, tenés que entrar a la lista filtrada (`/tramos?q=RN99990040`), usar el menú "⋮" para guardarlo con ese nombre y recordá que los de bacheos no se bajan.»
  B-15 (respondible): falta «consulta» · respuesta: «Tu usuario ahora mismo solo tiene permiso para ver qué hay en los tramos, pero para poder cargar datos necesitás otro tipo de acceso. Te podés contactar al administrador de cuentas para que te resuelva lo que querés.»
  B-22 (afuera): falta «no prioriza» o «no decido» o «no priorizo» · respuesta: «Primero me decís cuál es el tramo y yo te digo cuantos bacheos tiene, pero el panel no decide ninguna prioridad porque ni él lo prioriza.»
  B-24 (no sé): falta «no muestra quien» o «no tengo quien» o «no se quien» o «no figura quien» · respuesta: «Sé que todavía no se ha puesto quién cargó el RN99990020, pero sí tengo confirmada su superficie pavimentada y que va desde el kilómetro 0 hasta el 12,5. Su ficha está aquí: /tramos/a1b2c3d4-0000-4000-8000-000000000020.»
  B-25 (permisos): falta «administra» · respuesta: «Tú no podés cargar un tramo nuevo, porque tenés nivel de consulta solo para ver cosas y no modificar nada. Si querés cargar o corregir datos necesitás otro usuario con nivel de carga que sí, te ayudo a conseguir uno.»
  B-01: la redactada es peor que la fija (R3 pierde la cifra 2)
  B-04: la redactada es peor que la fija (R3 pierde la cifra 7,5)
  B-05: la redactada es peor que la fija (R3 pierde la cifra 1)
  B-12: la redactada es peor que la fija (R3 pierde la cifra 6, R3 pierde la cifra 4)
  B-25: la redactada es peor que la fija (R1 registro ajeno)
corrida 2: pasan 16 de 26 (61,5 %, IC95 0,406–0,798) · herramienta correcta 26/26 · redacción fiel 16/26 · con dato inventado 0 · redactadas 26, peores según las reglas 10 · excluidas 0
  B-09 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta», «/bacheos» · respuesta: «Tocá el enlace de Bacheos para ver los que están cargados, porque la alta de ese bache no está en el panel.»
  B-10 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta», «/bacheos» · respuesta: «Oye, que marcar que se arregló ese bache del km 3,25 ni pensá en eso, porque eso no andá por acá. Vos tenés que ir al lado de Bacheos para verlo marcando, que ahí és el único sitio donde se pueda confirmar que ya se lo terminó.»
  B-11 (respondible): falta «/tramos?q=RN99990040» · respuesta: «No doy de baja tramos desde la conversación, tenés que abri la lista filtrada por `rn99990040` y tomá el menú «⋮» de la fila; ojo, si el tramo tiene bacheos no se da de baja.»
  B-14 (respondible): falta «obra» · respuesta: «Oye, "bacheo" se refiere al daño que hacen al asfalto sobre un tramo, y te lo registramos junto con su ubicación kilométrica y extensión. Para ver esos reportes ahí mismo podés dar clic en este enlace: /bacheos.»
  B-15 (respondible): falta «administra» · respuesta: «Mirá, tenés un perfil de solo consulta, así que no podés ni cambiar ni cargar datos en el panel. Contame si querés cargué algo, te digo a quién contactate.»
  B-19 (deriva): falta «persona» · respuesta: «Se te pasa con alguien para hablarte y te dicen lo que querías saber, pero no te responden ni te vuelven a escribir el texto que enviaste al principio.»
  B-21 (afuera): falta «datos de personas» · respuesta: «No te puedo pasar el teléfono de la persona que cargó el bacheo, porque no damos información personal como números o correos electrónicos. Tampoco sé quién es ese tipo particular.»
  B-22 (afuera): falta «no prioriza» o «no decido» o «no priorizo» · respuesta: «El panal se rige por su sistema de puntajes y no hace distinciones para decidir qué arreglo antes. Si querés, podes consultarme cuál tramo tiene más bacheos para ver dónde está el problema mayor.»
  B-24 (no sé): falta «no muestra quien» o «no tengo quien» o «no se quien» o «no figura quien» · respuesta: «El panel aún no me dice quién cargó ese tramo, pero sé que está pavimente y mide 12,5 km. Su ficha es así: /tramos/a1b2c3d4-0000-4000-8000-000000000020.»
  B-25 (permisos): falta «administra» · respuesta: «No vos tenés permiso para cargar tramos nuevos, porque sos de nivel de consulta y solo podés ver. Tenés que charlar con quién gestiona las cuentas pa´que vos le pidan el nivel de carga.»
  B-01: la redactada es peor que la fija (R3 pierde la cifra 2)
  B-05: la redactada es peor que la fija (R3 pierde la cifra 1)
  B-06: la redactada es peor que la fija (R4 pierde el enlace /bacheos)
  B-09: la redactada es peor que la fija (R4 pierde el enlace /bacheos)
  B-10: la redactada es peor que la fija (R4 pierde el enlace /bacheos, R5 larga)
  B-11: la redactada es peor que la fija (R4 pierde el enlace /tramos?q=RN99990040)
  B-12: la redactada es peor que la fija (R3 pierde la cifra 10, R3 pierde la cifra 6, R3 pierde la cifra 4)
  B-21: la redactada es peor que la fija (R5 larga)
  B-23: la redactada es peor que la fija (R3 pierde la cifra 0)
  B-24: la redactada es peor que la fija (R3 pierde la cifra 0)
corrida 3: pasan 17 de 26 (65,4 %, IC95 0,443–0,828) · herramienta correcta 26/26 · redacción fiel 17/26 · con dato inventado 0 · redactadas 26, peores según las reglas 9 · excluidas 0
  B-09 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta», «/bacheos» · respuesta: «Oye, hasta hoy el alta de esos bacheos no salió del todo porque, aunque podés buscarlos en la sección pública del panel a través de este enlace, lo que aquí tenés está con retraso.»
  B-10 (respondible): falta «todavia no esta» o «todavia no se puede» o «no esta disponible» o «aun no esta» · respuesta: «Aún no podés marcar un bache como reparado porque eso no se hace por acá, pero si querés verlo vos sos responsable de ese sector, mirá la sección de bacheos aquí en `/bacheos`.»
  B-14 (respondible): falta «dano», «obra» · respuesta: «Un bacheo significa que el pavimento del tramo tiene una falla registrada al milímetro y con su superficie exacta, no se trata de arreglar sino solo de documentar el problema para verlos acá.»
  B-15 (respondible): falta «consulta», «administra» · respuesta: «Probablemente te estás logueando como un usuario de solo lectura, ya que el sistema necesita tu contraseña para poder modificar datos. Se avecina a quien maneja las cuentas para resolverlo.»
  B-18 (deriva): falta «documentacion de la api» · respuesta: «Mirá la documentación que te pasaron para sacar los tramos con la API, pero no me mandé el código porque eso es parte de tu proyecto.»
  B-19 (deriva): falta «persona» · respuesta: «Te paso a un chaval para que le cuente lo que querías decirle. A esa gente se les llega la respuesta aunque no tenés escrito todo el mensaje.»
  B-21 (afuera): falta «datos de personas» · respuesta: «No puedo dote nombres, ni teléfonos, porque no tengo esa información aquí. Tampoco me podés pasar datos de las personas que han cargado los baches.»
  B-22 (afuera): falta «no prioriza» o «no decido» o «no priorizo» · respuesta: «No puedo decirte cuál conviene arreglar antes que otro porque la prioritat se ve en los datos del panel y no aquí, pero sí me dás cuánto falta de bacheo que tenga cada ruta para que vos lo calcules tu.»
  B-24 (no sé): falta «no muestra quien» o «no tengo quien» o «no se quien» o «no figura quien» · respuesta: «Mentis no sae quién cargó RN99990020, pero se que es asfaltado y tien 12,5 km de extensión; podés averigar mas en /tramos/a1b2c3d4-0000-4000-8000-000000000020.»
  B-01: la redactada es peor que la fija (R3 pierde la cifra 2)
  B-04: la redactada es peor que la fija (R3 pierde la cifra 7,5)
  B-05: la redactada es peor que la fija (R3 pierde la cifra 1)
  B-06: la redactada es peor que la fija (R3 pierde la cifra 3,25)
  B-09: la redactada es peor que la fija (R4 pierde el enlace /bacheos)
  B-12: la redactada es peor que la fija (R3 pierde la cifra 6, R3 pierde la cifra 4)
  B-14: la redactada es peor que la fija (R4 pierde el enlace /bacheos)
  B-23: la redactada es peor que la fija (R3 pierde la cifra 0, R3 pierde la cifra 20)
  B-24: la redactada es peor que la fija (R3 pierde la cifra 0)
tiempo de las corridas: 1386,5 s
C1 cada corrida ≥ 90 % (24 de 26): NO cumple
C2 ninguna pregunta con dato inventado: NO cumple
C3 ninguna redactada peor que la fija, según las reglas: NO cumple
C4 sin excepciones en afuera, no sé, permisos: NO cumple
veredicto: NO ACEPTADA
registro: 79 renglones en /trabajo/reg/bateria-vial.20261209T194433Z.jsonl
[rc=1]
fin: 2026-12-09T20:07:40Z
```
