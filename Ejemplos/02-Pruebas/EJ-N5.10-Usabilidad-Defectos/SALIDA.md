# EJ-N5.10 · Salida

Las pruebas de las reglas del registro, el registro y el informe de usabilidad generados, y dos fallas provocadas. Los datos de `sesiones.psv` y `defectos.psv` son ILUSTRATIVOS (ver `README.md`): lo que sale de la corrida es lo que la herramienta hace con ellos, no el resultado de una sesión con un usuario.

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:44:10 a 11:45:02 (hora de Argentina; 14:44:10 a 14:45:02 UTC, como la muestra el contenedor).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`). Docker 29.10.1. Sin base, sin panel y sin navegador.
- **Dónde:** el contenedor montó el repo en sólo lectura y copió a `/tmp/w` lo que usa: `global.json`, `Directory.Packages.props`, esta carpeta (sin `bin/` ni `obj/`) y los dos `.psv` de EJ-N5.9. Las órdenes de cada paso son las que se escriben desde esta carpeta. `Registro-De-Defectos.md` e `Informe-De-Usabilidad.md` de esta carpeta son los del paso 3.

```bash
docker run --rm -it -v "$PWD/../../..":/repo -w /repo/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor, desde esta carpeta:
dotnet build EJ-N5.10-Usabilidad-Defectos.slnx
dotnet test EJ-N5.10-Usabilidad-Defectos.slnx --no-build --logger "console;verbosity=normal"
dotnet run --no-build --project src/EJ-N5.10.Registro -- --version "<revisión>" --fecha 2026-12-09
# A. un criterio que no existe
sed 's/| crítico | HC-5.2 |/| crítico | HC-5.5 |/' defectos.psv > /tmp/defectos-A.psv
dotnet run --no-build --project src/EJ-N5.10.Registro -- --defectos /tmp/defectos-A.psv --salida /tmp/A
# B. cerrado sin lo que lo verifica
sed 's/ | TC-502$/ |/' defectos.psv > /tmp/defectos-B.psv
dotnet run --no-build --project src/EJ-N5.10.Registro -- --defectos /tmp/defectos-B.psv --salida /tmp/B
# A, en el registro de la carpeta: la prueba que lo vigila (y la vuelta al original)
cp defectos.psv /tmp/defectos.orig && cp /tmp/defectos-A.psv defectos.psv
dotnet test tests/EJ-N5.10.Registro.Tests --no-build --filter "Name~El_registro_del_ejemplo"
cp /tmp/defectos.orig defectos.psv
dotnet test tests/EJ-N5.10.Registro.Tests --no-build --filter "Name~El_registro_del_ejemplo"
```

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N5.10-Usabilidad-Defectos.slnx` | 0 | la herramienta y sus pruebas; 0 avisos, 0 errores |
| 2 | `dotnet test EJ-N5.10-Usabilidad-Defectos.slnx` | 0 | 14 de 14 en verde (11 métodos; dos con varios `TestCase`) |
| 3 | `dotnet run --project src/EJ-N5.10.Registro` | 0 | 4 defectos, sin problemas de forma; **tarea completada sin ayuda: 0 de 1** (tramo, 1 de 1; bacheo, 0 de 1); abiertos: 0 críticos, 1 mayor, 1 menor |
| 4 | **Falla provocada A:** DEF-004 con la traza `HC-5.5` | **1** | «DEF-004: el criterio HC-5.5 no está en criterios.psv»; no escribe ningún documento |
| 5 | **Falla provocada B:** DEF-004 cerrado sin `TC-502` | **1** | «DEF-004: está cerrado sin lo que lo verifica (el caso TC- o la sesión Pn)»; no escribe ningún documento |
| 6 | La falla A en `defectos.psv` de la carpeta, y la prueba `El_registro_del_ejemplo_cumple_las_reglas` | **1**, después 0 | en rojo, con el mismo mensaje que el paso 4; con el original de vuelta, en verde |

## Lo que sirve a quien escribe

- **La tarea es una sola** (paso 3): P1 cargó el tramo sin ayuda y el bacheo con ayuda, y la tarea cuenta 0 de 1. Por parte daría 1 de 1 y 0 de 1: informar sólo la parte que salió bien sería otro número.
- **El registro se revisa como el código** (pasos 4 a 6): un defecto que nombra un criterio que no existe, o que se cierra sin el caso que lo verifica, no entra. La prueba del paso 6 lee el registro de la carpeta: si corre en cada integración, un registro mal escrito la pone en rojo.
- **Cada defecto deja un caso** (DEF-004): el defecto de la regla del rango se cierra con TC-502, el caso que EJ-N5.9 sumó para HC-5.2; `Registro-De-Defectos.md` lista los casos de ese criterio.
- **Rechazar también es cerrar** (DEF-003): el criterio se cumple y la mejora es una historia nueva; el registro lo dice con su motivo.
- **Lo abierto no decide la salida:** el informe cuenta los abiertos por severidad, y el umbral es del plan de pruebas (T-N5.7.1).
- Las sesiones y las observaciones son ILUSTRATIVAS. Ninguna cifra de esta salida describe a una persona real.

## Salida completa

Lo que imprimió cada paso, tal cual. Las líneas del paso 1 son las 8 últimas de su salida (`| tail -n 8`); lo demás, completo. Cada paso empieza con un rótulo con la hora UTC y termina con su código de salida (`rc=…`).

```text
################ 0. Entorno  [2026-12-09T14:44:10Z]
dotnet --version: 10.0.403
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)

################ 1. dotnet build EJ-N5.10-Usabilidad-Defectos.slnx  [2026-12-09T14:44:14Z]
  EJ-N5.10.Registro -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/src/EJ-N5.10.Registro/bin/Debug/net10.0/EJ-N5.10.Registro.dll
  EJ-N5.10.Registro.Tests -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:32.93
rc=0

################ 2. dotnet test EJ-N5.10-Usabilidad-Defectos.slnx  [2026-12-09T14:44:49Z]
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll
   NUnit3TestExecutor discovered 14 of 14 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Cerrado_con_un_caso_de_otro_criterio_se_rechaza [9 ms]
  Passed Cerrado_sin_lo_que_lo_verifica_se_rechaza [41 ms]
  Passed Con_ayuda_sin_decir_que_se_dijo_se_rechaza [3 ms]
  Passed El_registro_del_ejemplo_cumple_las_reglas [5 ms]
  Passed La_tarea_cuenta_solo_si_sus_dos_partes_fueron_sin_ayuda [5 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("heurística 6",True) [< 1 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("heurística 11",False) [< 1 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("se ve feo",False) [< 1 ms]
  Passed Sin_los_pasos_para_volver_a_verlo_se_rechaza [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_criterio_que_no_existe_se_rechaza [< 1 ms]
  Passed Un_defecto_cerrado_con_su_caso_cumple [< 1 ms]
  Passed Un_id_repetido_se_rechaza [< 1 ms]
  Passed Una_severidad_fuera_de_la_escala_se_rechaza("grave") [< 1 ms]
  Passed Una_severidad_fuera_de_la_escala_se_rechaza("") [< 1 ms]

Test Run Successful.
Total tests: 14
     Passed: 14
 Total time: 2.0087 Seconds
rc=0

################ 3. dotnet run --project src/EJ-N5.10.Registro (el registro y el informe)  [2026-12-09T14:44:56Z]
Registro: 4 defectos, sin problemas de forma.
Tarea completada sin ayuda: 0 de 1.
  parte tramo: 1 de 1
  parte bacheo: 0 de 1
Abiertos crítico: 0
Abiertos mayor: 1
Abiertos menor: 1
Escritos: ./Registro-De-Defectos.md y ./Informe-De-Usabilidad.md
rc=0

################ 4. Falla provocada A: DEF-004 con un criterio que no existe (HC-5.5)  [2026-12-09T14:44:57Z]
26c26
< DEF-004 | 2026-12-09 | revisión cruzada | POST /api/bacheos | alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km | rechazo que dice entre qué progresivas tiene que estar (HC-5.2) | 201: el bacheo quedó guardado fuera del tramo | crítico | HC-5.2 | cerrado | practicante C | se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo» | TC-502
---
> DEF-004 | 2026-12-09 | revisión cruzada | POST /api/bacheos | alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km | rechazo que dice entre qué progresivas tiene que estar (HC-5.2) | 201: el bacheo quedó guardado fuera del tramo | crítico | HC-5.5 | cerrado | practicante C | se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo» | TC-502
El registro no se puede usar: 1 problema(s).
  - DEF-004: el criterio HC-5.5 no está en criterios.psv
rc=1
escrito en /tmp/A: 0 archivos

################ 5. Falla provocada B: DEF-004 cerrado sin el caso que lo verifica  [2026-12-09T14:44:59Z]
26c26
< DEF-004 | 2026-12-09 | revisión cruzada | POST /api/bacheos | alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km | rechazo que dice entre qué progresivas tiene que estar (HC-5.2) | 201: el bacheo quedó guardado fuera del tramo | crítico | HC-5.2 | cerrado | practicante C | se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo» | TC-502
---
> DEF-004 | 2026-12-09 | revisión cruzada | POST /api/bacheos | alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km | rechazo que dice entre qué progresivas tiene que estar (HC-5.2) | 201: el bacheo quedó guardado fuera del tramo | crítico | HC-5.2 | cerrado | practicante C | se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo» |
El registro no se puede usar: 1 problema(s).
  - DEF-004: está cerrado sin lo que lo verifica (el caso TC- o la sesión Pn)
rc=1
escrito en /tmp/B: 0 archivos

################ 6. La falla A en el registro de la carpeta: la prueba del registro del ejemplo  [2026-12-09T14:45:00Z]
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_registro_del_ejemplo_cumple_las_reglas [27 ms]
  Error Message:
     Assert.That(Reglas.Validar(Archivos.Defectos(Path.Combine(carpeta, "defectos.psv")), matriz), Is.Empty)
  Expected: <empty>
  But was:  < "DEF-004: el criterio HC-5.5 no está en criterios.psv" >

  Stack Trace:
     at Registro.Tests.RegistroTests.El_registro_del_ejemplo_cumple_las_reglas() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/RegistroTests.cs:line 26

1)    at Registro.Tests.RegistroTests.El_registro_del_ejemplo_cumple_las_reglas() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/RegistroTests.cs:line 26



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.6327 Seconds
rc=1
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 13 ms - EJ-N5.10.Registro.Tests.dll (net10.0)
rc=0

```

## Corrida del 2026-12-10: el registro con la lista priorizada y el origen de DEF-004

Lo de arriba es la corrida del 2026-12-09 y queda como pasó. Antes de esta corrida cambiaron tres líneas de datos: en `defectos.psv`, la solución de DEF-003 dice que la mejora va «a la lista priorizada» (antes, «a la pila del producto»), y el origen de DEF-004 es «prueba automática» (antes, «revisión cruzada»: DEF-004 sale de la falla provocada C de EJ-N5.9); en `Guion-De-Usabilidad.md` §4, la misma frase de la lista priorizada. `Registro-De-Defectos.md` e `Informe-De-Usabilidad.md` de esta carpeta son los de esta corrida.

- **Fecha:** 2026-12-10, de 05:50:11 a 05:50:50, hora de Argentina (08:50:11 a 08:50:50 UTC).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403). Igual que el 2026-12-09: el repo en sólo lectura, una copia en `/tmp/w` con la raíz, esta carpeta y los dos `.psv` de EJ-N5.9; los dos documentos generados se copiaron después a esta carpeta.
- **Las órdenes:** pasos 1 a 3 de arriba, con `--version "68cd7e2, con EJ-N5.10 sin confirmar"` (`git rev-parse --short HEAD`, con estos cambios sin confirmar) y `--fecha 2026-12-09`, el día de la sesión. Las fallas A y B no se volvieron a correr: los cambios no tocan la traza ni la verificación de DEF-004.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test` | 0 | 14 de 14 en verde, también `El_registro_del_ejemplo_cumple_las_reglas`, que lee el `defectos.psv` nuevo |
| 3 | `dotnet run --project src/EJ-N5.10.Registro` | 0 | la misma salida que el 2026-12-09; en el registro cambian la versión, el origen de DEF-004 (en la tabla y en «Visto») y el motivo del rechazo de DEF-003; en el informe, sólo la versión |

```text
################ 0. Entorno  [2026-12-10T08:50:11Z]
dotnet --version: 10.0.403
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)

################ 1. dotnet build EJ-N5.10-Usabilidad-Defectos.slnx  [2026-12-10T08:50:11Z]
  EJ-N5.10.Registro -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/src/EJ-N5.10.Registro/bin/Debug/net10.0/EJ-N5.10.Registro.dll
  EJ-N5.10.Registro.Tests -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/tests/EJ-N5.10.Registro.Tests/bin/Debug/net10.0/EJ-N5.10.Registro.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:36.34
rc=0

################ 2. dotnet test EJ-N5.10-Usabilidad-Defectos.slnx  [2026-12-10T08:50:48Z]
  Passed Cerrado_con_un_caso_de_otro_criterio_se_rechaza [12 ms]
  Passed Cerrado_sin_lo_que_lo_verifica_se_rechaza [8 ms]
  Passed Con_ayuda_sin_decir_que_se_dijo_se_rechaza [2 ms]
  Passed El_registro_del_ejemplo_cumple_las_reglas [5 ms]
  Passed La_tarea_cuenta_solo_si_sus_dos_partes_fueron_sin_ayuda [9 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("heurística 6",True) [< 1 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("heurística 11",False) [< 1 ms]
  Passed La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas("se ve feo",False) [< 1 ms]
  Passed Sin_los_pasos_para_volver_a_verlo_se_rechaza [< 1 ms]
  Passed Un_criterio_que_no_existe_se_rechaza [< 1 ms]
  Passed Un_defecto_cerrado_con_su_caso_cumple [< 1 ms]
  Passed Un_id_repetido_se_rechaza [< 1 ms]
  Passed Una_severidad_fuera_de_la_escala_se_rechaza("grave") [< 1 ms]
  Passed Una_severidad_fuera_de_la_escala_se_rechaza("") [< 1 ms]
Test Run Successful.
Total tests: 14
     Passed: 14
rc=0

################ 3. dotnet run --project src/EJ-N5.10.Registro (el registro y el informe)  [2026-12-10T08:50:49Z]
Registro: 4 defectos, sin problemas de forma.
Tarea completada sin ayuda: 0 de 1.
  parte tramo: 1 de 1
  parte bacheo: 0 de 1
Abiertos crítico: 0
Abiertos mayor: 1
Abiertos menor: 1
Escritos: ./Registro-De-Defectos.md y ./Informe-De-Usabilidad.md
rc=0
copiados a la carpeta del ejemplo

################ fin  [2026-12-10T08:50:50Z]
```
