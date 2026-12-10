# ID-1 · I5, el cierre desde cero — salida (parcial)

**Estado: compilado y probado sin base. PENDIENTE DE CORRIDA: el sistema desde cero, sus pruebas, la aceptación del compromiso y PdC-1.** La corrida del sistema se cortó en la aceptación, durante la suite de la API, y desde entonces el motor de contenedores del equipo no crea ni borra contenedores: lo demás no se pudo correr. Lo que sigue es sólo lo que corrió. Ninguna afirmación sobre el sistema levantado sale de aquí.

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado](#2-resultado)
3. [Lo que falta correr](#3-lo-que-falta-correr)
4. [Salida](#4-salida)

## 1. Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina), de 20:29 a 20:56. Docker Engine 29.10.1.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con la herramienta `dotnet-ef` 10.0.12 del manifiesto de la raíz.
- **Código:** la solución de I4 más lo de I5: el catálogo v1 de EJ-N2.I por su ruta, con sus claves foráneas y la migración `CatalogoV1`; la consulta de zonas y rutas (HC-1); las pruebas de I5 y los casos de aceptación de EJ-N5.9, por su ruta.
- **Pasos:** (1) generar la migración `CatalogoV1` y volver a generar `db/esquema.sql` y `db/cuentas.sql`; (2) compilar la solución y correr las pruebas que no piden base; (3) en el contenedor de pruebas del compose, la compilación de `pruebas/aceptacion.sh` y sus tres primeras suites. El `build` y el `up` de esa corrida no están capturados: esta salida no muestra el sistema levantado.

## 2. Resultado

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet ef migrations add CatalogoV1` | La migración y su instantánea; `esquema.sql` pasa de 250 a 363 líneas, todas agregadas (las tres tablas del catálogo, sus filas y las dos claves foráneas). `cuentas.sql`, igual |
| 2 | Las pruebas sin base, primera vuelta | Domain 57, Application 31, Panel 69 y WebAPI 11 verdes; Infrastructure, 18 verdes y 3 rojas (abajo) |
| 3 | `dotnet build` de la solución, en el contenedor de pruebas | 0 advertencias, 0 errores |
| 3 | Las suites sin base de la aceptación | Domain 57, Application 31 e Infrastructure 13, verdes |

**Las tres rojas del paso 2** son de `ModeloSinBaseTests` de EJ-N4.20: describen su modelo, de cuatro entidades y una clave foránea por entidad (`Salen_cuatro_entidades_del_diccionario` y las dos que toman «la» clave foránea del tramo y del bacheo con `Single`). Con el catálogo, el modelo de ID-1 tiene siete tablas, y el tramo y el bacheo tienen, cada uno, una clave más. Desde I5 esa clase no se compila en ID-1; la reemplaza `ModeloDeI5Tests`, que mira el modelo con el catálogo. En el paso 3 las 13 de Infrastructure son las 11 que quedan de EJ-N4.20 y de I4, más las 3 de `ModeloDeI5Tests`, menos las de `ModeloSinBaseTests`: `MigracionesDeI5Tests` (las cinco migraciones en orden, la semilla del catálogo en el modelo, las dos claves foráneas, la trazabilidad y el modelo sin cambios pendientes) está entre ellas.

## 3. Lo que falta correr

Con el sistema levantado desde cero (`build --no-cache`, `up -d --wait`):
- `pruebas/probar.sh`, con la sección 1 nueva (HC-1 por la API: las rutas de la zona 1, las zonas, 401 sin sesión, 405 al crear una zona o borrar una ruta);
- `pruebas/aceptacion.sh`: las suites WebAPI, Panel y PostGIS, y el informe de aceptación de HC-1 a HC-9 con la herramienta de EJ-N5.9;
- PdC-1 (`Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/pruebas/desde-cero.sh`), desde un clon limpio y con otro nombre de proyecto.

Hasta entonces, el terminado de I5 no se da por cumplido.

## 4. Salida

### 1. la migración y el esquema · 20:29

```text
$ dotnet --version
10.0.403
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef
Restore was successful.
$ dotnet build src/ID-1.Tramos.WebAPI
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ dotnet ef migrations add CatalogoV1 --context TramosDbContext --project src/ID-1.Tramos.Infrastructure --startup-project src/ID-1.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
archivos nuevos o cambiados:
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/20261209233015_CatalogoV1.cs
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/20261209233015_CatalogoV1.Designer.cs
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/TramosDbContextModelSnapshot.cs
$ dotnet ef migrations script --idempotent --context TramosDbContext ... -o /salida/esquema.sql
$ dotnet ef migrations script --idempotent --context CuentasDbContext ... -o /salida/cuentas.sql
  363 /salida/esquema.sql
  187 /salida/cuentas.sql
  550 total
```

### 2. compilar y las pruebas sin base, primera vuelta · 20:31

```text
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ dotnet test (sin base)
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 55 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 67 ms - Tramos.Domain.Tests.dll (net10.0)
  Failed El_bacheo_pertenece_a_un_tramo_por_su_clave_foranea_y_navega_hasta_el [5 ms]
  Failed El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene [< 1 ms]
  Failed Salen_cuatro_entidades_del_diccionario [68 ms]
Failed!  - Failed:     3, Passed:    18, Skipped:     0, Total:    21, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    69, Skipped:     0, Total:    69, Duration: 4 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 853 ms - Tramos.WebAPI.Tests.dll (net10.0)
```

### 3. la aceptación, en el contenedor de pruebas, hasta donde llegó · 20:53

```text
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
Time Elapsed 00:02:10.40
$ dotnet test tests/ID-1.Tramos.Domain.Tests --no-build --logger "trx;LogFileName=ID1-Domain.trx"
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 56 ms - Tramos.Domain.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Application.Tests --no-build --logger "trx;LogFileName=ID1-Application.trx"
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 88 ms - Tramos.Application.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Infrastructure.Tests --no-build --logger "trx;LogFileName=ID1-Infrastructure.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --logger "trx;LogFileName=ID1-WebAPI.trx"
(la corrida se cortó aquí)
```
