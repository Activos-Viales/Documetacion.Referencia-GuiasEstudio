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

## 5. Segunda corrida: EJ-N5.7 con dos pruebas (2026-12-10)

EJ-N5.7 tiene ahora dos pruebas: salió `Un_tramo_sin_codigo_no_tiene_ruta`, la que pasaba siempre. Las tres corridas de arriba son de cuando tenía tres, y quedan como lo que pasó. Éstas son las mismas tres, el 2026-12-10, con las mismas imágenes y las mismas órdenes. Como en la primera, la computadora donde corrió fijó `COMPOSE_PROJECT_NAME` (por eso los nombres empiezan con `guias-g58-ci`; el nombre real llevaba además el número de la corrida, que aquí se quita) y sumó un tercer archivo de Compose, fuera del repositorio, con límites de CPU y memoria, más paciencia para el arranque de la base y una caché de NuGet fuera del repositorio. Las líneas `warning NU1902` de la restauración son nuevas: avisan de una vulnerabilidad moderada conocida en dos paquetes de Identity 10.0.12 que trae EJ-N3.15; no cambian el resultado. La última línea de cada bloque, `quedan: …`, la agrega la computadora donde corrió: cuenta contenedores y volúmenes del proyecto después de `ci.sh`.

| Corrida | Qué | Código | Resultado |
| --- | --- | --- | --- |
| 5a | verde, sin cambios | 0 | 10 con base y **2 unitarias** en verde; `CI: VERDE` |
| 5b | rojo provocado (`EstaIncompleto => false`, sobre una copia del repositorio) | **4** | falla `Un_tramo_sin_codigo_esta_incompleto` (`Expected: True`, `But was: False`); `Un_tramo_con_codigo_no_esta_incompleto` y las 10 con base, en verde; `CI: ROJO en el paso 4 (pruebas)` |
| 5c | sólo unitarias, sin base | 0 | en el proyecto con base, `No test matches`; **2** unitarias en verde |

### 5a. Verde

```text
2026-12-10T06:24:58-03:00

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Network guias-g58-ci_default Creating 
 Volume guias-g58-ci_datos Creating 
 Volume guias-g58-ci_datos Created 
 Network guias-g58-ci_default Created 
 Container guias-g58-ci-db-1 Creating 
 Container guias-g58-ci-db-1 Created 
 Container guias-g58-ci-db-1 Starting 
 Container guias-g58-ci-db-1 Started 
 Container guias-g58-ci-db-1 Waiting 
 Container guias-g58-ci-db-1 Healthy 
 Container guias-g58-ci-db-1 Running 
 Container guias-g58-ci-db-1 Waiting 
 Container guias-g58-ci-db-1 Healthy 
 Container guias-g58-ci-pruebas-run-ab43d7976a4e Creating 
 Container guias-g58-ci-pruebas-run-ab43d7976a4e Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.77 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 2 ms).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 0.7 ms).

==> 3. Compilar
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll

Build succeeded.

/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
    4 Warning(s)
    0 Error(s)

Time Elapsed 00:00:17.62

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [3 s]
Reloj de la base antes del alta:   2026-12-10T09:27:37.5152460+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:27:37.5360530+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:27:37.5360530+00:00
Reloj de la base después del alta: 2026-12-10T09:27:37.7729640+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:27:37.7797360+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:27:37.7797360+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T09:27:38.0414670+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T09:27:38.0414670+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:27:38.2904230+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:27:38.2904230+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:27:38.2904230+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T09:27:38.3115060+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [263 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [247 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [16 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [242 ms]
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [56 ms]
  Passed No_borra_un_tramo [20 ms]
  Passed No_borra_bacheos [1 ms]
  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 5.1718 Seconds
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [172 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.7635 Seconds
CI: VERDE

==> 5. Bajar todo, también el volumen
 Container guias-g58-ci-db-1 Stopping 
 Container guias-g58-ci-db-1 Stopped 
 Container guias-g58-ci-db-1 Removing 
 Container guias-g58-ci-db-1 Removed 
 Volume guias-g58-ci_datos Removing 
 Network guias-g58-ci_default Removing 
 Volume guias-g58-ci_datos Removed 
 Network guias-g58-ci_default Removed 
0
2026-12-10T06:28:09-03:00
```

### 5b. Rojo provocado

El mismo cambio de la sección 2, en una copia del repositorio (las rutas y las órdenes son las mismas):

```text
2026-12-10T06:28:09-03:00

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Network guias-g58-ci_default Creating 
 Volume guias-g58-ci_datos Creating 
 Volume guias-g58-ci_datos Created 
 Network guias-g58-ci_default Created 
 Container guias-g58-ci-db-1 Creating 
 Container guias-g58-ci-db-1 Created 
 Container guias-g58-ci-db-1 Starting 
 Container guias-g58-ci-db-1 Started 
 Container guias-g58-ci-db-1 Waiting 
 Container guias-g58-ci-db-1 Healthy 
 Container guias-g58-ci-db-1 Running 
 Container guias-g58-ci-db-1 Waiting 
 Container guias-g58-ci-db-1 Healthy 
 Container guias-g58-ci-pruebas-run-bc3bea0ec077 Creating 
 Container guias-g58-ci-pruebas-run-bc3bea0ec077 Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.29 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 0.9 ms).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 0.8 ms).

==> 3. Compilar
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll

Build succeeded.

/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
    4 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.28

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-10T09:29:22.4417600+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:29:22.4603000+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:29:22.4603000+00:00
Reloj de la base después del alta: 2026-12-10T09:29:22.4615220+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:29:22.4687380+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:29:22.4687380+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T09:29:22.4881660+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T09:29:22.4881660+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:29:22.4965830+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:29:22.4965830+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:29:22.4965830+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T09:29:22.4976880+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [27 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [6 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [14 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [5 ms]
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [7 ms]
  Passed No_borra_un_tramo [9 ms]
  Passed No_borra_bacheos [1 ms]
  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 2.3281 Seconds
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [4 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [18 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19

1)    at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19



Total tests: 2
     Passed: 1
     Failed: 1
Test Run Failed.
 Total time: 0.5247 Seconds
CI: ROJO en el paso 4 (pruebas)

==> 5. Bajar todo, también el volumen
 Container guias-g58-ci-db-1 Stopping 
 Container guias-g58-ci-db-1 Stopped 
 Container guias-g58-ci-db-1 Removing 
 Container guias-g58-ci-db-1 Removed 
 Volume guias-g58-ci_datos Removing 
 Network guias-g58-ci_default Removing 
 Volume guias-g58-ci_datos Removed 
 Network guias-g58-ci_default Removed 
4
2026-12-10T06:29:38-03:00
```

### 5c. Sólo las unitarias

```text
2026-12-10T06:29:59-03:00
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 1.12 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 1 ms).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.13 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 23 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 2 ms).
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 4 ms - Tramos.Domain.UnitTests.dll (net10.0)
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

0
2026-12-10T06:30:32-03:00
```

Después de las tres: `quedan: 0 contenedores, 0 volúmenes`.

## 6. La suite E2E, sumada a la solución: el filtro la deja afuera (2026-12-10)

La solución de las suites no trae EJ-N5.11, la prueba de navegador con `[Category("E2E")]`. Para ver qué hace el filtro si se la suma, la corrida puso en el lugar de `EJ-N5.12-Suites-En-CI.slnx`, sólo dentro del contenedor (como hace `compose.suites.yaml`), una solución con un tercer proyecto, el de EJ-N5.11; en el disco no cambia nada. Sin base ni navegador, con el filtro de la sección 3 (el de la CI más `Category!=Base`), y después la lista de las pruebas de EJ-N5.11, para ver que el proyecto sí tiene una. Desde la raíz del repositorio, el contenedor del SDK, con la solución montada y el repositorio en sólo lectura (en la computadora donde corrió, la orden llevó además un nombre de contenedor, límites de CPU y memoria y una caché de NuGet fuera del repositorio):

```bash
docker run --rm -v "$PWD":/repo:ro -v "$PWD/../suites-con-e2e.slnx":/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx:ro \
  -w /repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c '
    cat EJ-N5.12-Suites-En-CI.slnx
    dotnet test EJ-N5.12-Suites-En-CI.slnx --filter "Category!=Base&Category!=E2E&Category!=Testcontainers" --artifacts-path /tmp/artefactos; echo "[rc=$?]"
    dotnet test ../EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj --list-tests --artifacts-path /tmp/artefactos2; echo "[rc=$?]"'
```

(`../suites-con-e2e.slnx` es una copia de la solución, fuera del repositorio, con la carpeta `/e2e/` sumada; su contenido es lo primero que muestra la salida.)

```text
2026-12-10T06:30:35-03:00
<Solution>
  <Folder Name="/unitarias/">
    <Project Path="../EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj" />
  </Folder>
  <Folder Name="/con-base/">
    <Project Path="../EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj" />
  </Folder>
  <Folder Name="/e2e/">
    <Project Path="../EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj" />
  </Folder>
</Solution>
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 1.07 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 3 ms).
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 62 ms).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj (in 13.54 sec).
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.11.Tramos.E2E -> /tmp/artefactos/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll
Test run for /tmp/artefactos/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll

No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

  EJ-N3.16.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.16.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 3 ms - Tramos.Domain.UnitTests.dll (net10.0)
[rc=0]
--- la misma solución, sólo la lista de las pruebas E2E del proyecto de EJ-N5.11
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj (in 253 ms).
  EJ-N5.11.Tramos.E2E -> /tmp/artefactos2/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll
Test run for /tmp/artefactos2/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
The following Tests are available:
    ElTramoGuardadoSigueEnLaConsulta
[rc=0]
[rc=0]
2026-12-10T06:31:24-03:00
```

Se lee así: el proyecto de EJ-N5.11 compila y entra en la corrida (`Test run for …/Tramos.E2E.dll`), y el filtro no elige ninguna de sus pruebas (`No test matches the given testcase filter … in …/Tramos.E2E.dll`), aunque tiene una, `ElTramoGuardadoSigueEnLaConsulta`. No hizo falta un navegador. El código de salida es 0.
