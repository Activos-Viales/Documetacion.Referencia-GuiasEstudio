# EJ-N5.12 · SALIDA

Corrida del 2026-12-09, en el equipo, con Docker Engine 29.10.1 y Docker Compose v5.8.1. Las tres corridas usan las mismas imágenes:

| Imagen | Etiqueta | Digest |
| --- | --- | --- |
| PostgreSQL con PostGIS | `postgis/postgis:18-3.7` | `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` |
| SDK de .NET | `mcr.microsoft.com/dotnet/sdk:10.0.403` | `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` |

La base dice de sí misma, en la salida de las pruebas: PostgreSQL 18.7 y PostGIS 3.7.0. Paquetes: los de `Directory.Packages.props` (NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0).

Dos cosas de la corrida que no son del ejemplo:

- Los nombres de la salida empiezan con `guias-g2b-ci` porque la corrida fijó `COMPOSE_PROJECT_NAME`, que `ci.sh` respeta. Sin la variable, empiezan con `guias-ci`.
- El equipo estaba cargado, y se sumó un tercer archivo de Compose, fuera del repositorio, con límites de CPU y memoria y más paciencia para que la base termine de arrancar (más reintentos del chequeo de salud y `PGCTLTIMEOUT`). Sin él, dos intentos se cortaron en el paso 1: `CI: ROJO en el paso 1 (la base no quedó lista)`. En un equipo libre no hace falta.

La corrida en GitHub Actions se captura con la publicación del repositorio.

## 1. Verde: sin cambios

Desde la raíz del repositorio:

```bash
COMPOSE_FILE=compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml \
  bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

Salida completa (el último renglón es el código de salida):

```text

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Volume guias-g2b-ci_datos Creating 
 Network guias-g2b-ci_default Creating 
 Volume guias-g2b-ci_datos Created 
 Network guias-g2b-ci_default Created 
 Container guias-g2b-ci-db-1 Creating 
 Container guias-g2b-ci-db-1 Created 
 Container guias-g2b-ci-db-1 Starting 
 Container guias-g2b-ci-db-1 Started 
 Container guias-g2b-ci-db-1 Waiting 
 Container guias-g2b-ci-db-1 Healthy 
 Container guias-g2b-ci-db-1 Running 
 Container guias-g2b-ci-db-1 Waiting 
 Container guias-g2b-ci-db-1 Healthy 
 Container guias-g2b-ci-pruebas-run-2210d524937c Creating 
 Container guias-g2b-ci-pruebas-run-2210d524937c Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 45.83 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).

==> 3. Compilar
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.52

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-09T17:55:22.3570340+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T17:55:22.3720450+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T17:55:22.3720450+00:00
Reloj de la base después del alta: 2026-12-09T17:55:22.3731890+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T17:55:22.3799250+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T17:55:22.3799250+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T17:55:22.4511330+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T17:55:22.4511330+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T17:55:22.5001010+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T17:55:22.5001010+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T17:55:22.5001010+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T17:55:22.5041430+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [21 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [56 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [16 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [44 ms]
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [11 ms]
  Passed No_borra_un_tramo [13 ms]
  Passed No_borra_bacheos [1 ms]
  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 2.4852 Seconds
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [15 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]
  Passed Un_tramo_sin_codigo_no_tiene_ruta [< 1 ms]

Test Run Successful.
Total tests: 3
     Passed: 3
 Total time: 0.5965 Seconds
CI: VERDE

==> 5. Bajar todo, también el volumen
 Container guias-g2b-ci-db-1 Stopping 
 Container guias-g2b-ci-db-1 Stopped 
 Container guias-g2b-ci-db-1 Removing 
 Container guias-g2b-ci-db-1 Removed 
 Volume guias-g2b-ci_datos Removing 
 Network guias-g2b-ci_default Removing 
 Volume guias-g2b-ci_datos Removed 
 Network guias-g2b-ci_default Removed 
0
```

Resultado: en el paso 2 se restauran los dos proyectos de pruebas (el de EJ-N5.8 y el de EJ-N5.7) y los que referencian; en el paso 3 compilan los seis; en el paso 4 corren dos suites: las 10 con base (`Total tests: 10`) y las 3 unitarias (`Total tests: 3`). `CI: VERDE` y código 0.

El filtro se ve en dos renglones. Con él, NUnit dice `Running selected tests` y `discovered 10 of 10`: la variante con Testcontainers ni siquiera entra. En la salida de EJ-N6.15, sin el filtro, dice `Running all tests`, `discovered 10 of 11` y la muestra como `Skipped`.

## 2. Rojo provocado: la regla del tramo rota a propósito

En el árbol de trabajo, sin commit, el cambio:

```diff
--- a/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
+++ b/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
@@ -25,7 +25,7 @@
 
     public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
 
-    public bool EstaIncompleto => Codigo is null;
+    public bool EstaIncompleto => false;
 
     /// <summary>
     /// La progresiva más grande que admite el diccionario de datos v1: precisión 9,3, es decir, hasta
```

Las mismas órdenes, con el cambio aplicado (la corrida se hizo sobre una copia del repositorio, para no tocar el `Tramo.cs` del disco; las rutas y las órdenes son las mismas):

```text

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Volume guias-g2b-ci_datos Creating 
 Network guias-g2b-ci_default Creating 
 Volume guias-g2b-ci_datos Created 
 Network guias-g2b-ci_default Created 
 Container guias-g2b-ci-db-1 Creating 
 Container guias-g2b-ci-db-1 Created 
 Container guias-g2b-ci-db-1 Starting 
 Container guias-g2b-ci-db-1 Started 
 Container guias-g2b-ci-db-1 Waiting 
 Container guias-g2b-ci-db-1 Healthy 
 Container guias-g2b-ci-db-1 Running 
 Container guias-g2b-ci-db-1 Waiting 
 Container guias-g2b-ci-db-1 Healthy 
 Container guias-g2b-ci-pruebas-run-c6ffdf556512 Creating 
 Container guias-g2b-ci-pruebas-run-c6ffdf556512 Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 33.55 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).

==> 3. Compilar
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.18

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [4 s]
Reloj de la base antes del alta:   2026-12-09T18:02:26.5887540+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T18:02:26.6000040+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T18:02:26.6000040+00:00
Reloj de la base después del alta: 2026-12-09T18:02:26.7567280+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T18:02:26.7639570+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T18:02:26.7639570+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T18:02:26.8637750+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T18:02:26.8637750+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T18:02:26.9566730+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T18:02:26.9566730+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T18:02:26.9566730+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T18:02:27.0433450+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [174 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [86 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [14 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [90 ms]
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [134 ms]
  Passed No_borra_un_tramo [17 ms]
  Passed No_borra_bacheos [1 ms]
  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [10 ms]
  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 5.2143 Seconds
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [3 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [15 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19

1)    at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19


  Passed Un_tramo_sin_codigo_no_tiene_ruta [< 1 ms]

Test Run Failed.
Total tests: 3
     Passed: 2
     Failed: 1
 Total time: 0.6562 Seconds
CI: ROJO en el paso 4 (pruebas)

==> 5. Bajar todo, también el volumen
 Container guias-g2b-ci-db-1 Stopping 
 Container guias-g2b-ci-db-1 Stopped 
 Container guias-g2b-ci-db-1 Removing 
 Container guias-g2b-ci-db-1 Removed 
 Volume guias-g2b-ci_datos Removing 
 Network guias-g2b-ci_default Removing 
 Volume guias-g2b-ci_datos Removed 
 Network guias-g2b-ci_default Removed 
4
```

Resultado: compila sin avisos ni errores (paso 3 en verde). En el paso 4, las 10 con base siguen en verde: no usan el `Domain` de EJ-N3.16. En la suite unitaria falla `Un_tramo_sin_codigo_esta_incompleto` (`Expected: True`, `But was: False`) y pasan las otras dos. `ci.sh` dice `CI: ROJO en el paso 4 (pruebas)` y sale con 4: en GitHub, ese código pone el PR en rojo. La falla dice qué suite la encontró y qué regla se rompió.

Para volver al verde: `git restore` sobre `Tramo.cs`.

## 3. Sólo las unitarias, sin base

Desde la raíz del repositorio, en el contenedor del SDK y sin base:

```bash
docker run --rm -v "$PWD":/repo:ro -w /repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet test EJ-N5.12-Suites-En-CI.slnx --filter "Category!=Base&Category!=E2E&Category!=Testcontainers" \
    --artifacts-path /tmp/artefactos
echo $?
```

Salida completa:

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 26.96 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 8 ms - Tramos.Domain.UnitTests.dll (net10.0)
0
```

Resultado: en el proyecto con base, `No test matches the given testcase filter`; en el unitario, 3 en verde. Código 0. La solución también se abre desde su propia carpeta.

## 4. Lo que queda encendido

En las corridas 1 y 2, el paso 5 (`down -v`) borró el contenedor de la base, el volumen y la red; los contenedores de las pruebas salen con `--rm`. Después de las tres:

```bash
docker ps -a --filter name=guias-g2b-ci --format '{{.Names}}'
docker volume ls --filter name=guias-g2b-ci --format '{{.Name}}'
```

Las dos órdenes no devuelven nada.
