# ID-1 · I3, la porción B: el bacheo sobre el tramo — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

La salida de I2, la porción A, es `SALIDA-I2.md` en esta carpeta; la de I1, `SALIDA-I1.md`.

## 1. Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina). Compilar y probar, de 19:20 a 19:23; el sistema, de 19:25 a 19:33. En un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Código:** desde I3, la solución `ID-1-Compromiso-Desde-Cero.slnx` tiene proyectos propios en `src/` y `tests/`, que compilan por su ruta, sin copiarlos, los archivos de dos ejemplos de la guía 1: el ABM del tramo (EJ-N4.20, `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`) y el alta del bacheo (EJ-N4.11, `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/`), que trae las reglas del bacheo de EJ-N2.14 con las precisiones del diccionario. `Directory.Build.props` nombra las dos carpetas una sola vez, y cada `.csproj` dice qué archivos toma de cada una. En la carpeta viven sólo los archivos que juntan los dos ejemplos (los dos puertos, los dos repositorios, `Program.cs` de la API y del panel, `App.razor`, `_Imports.razor`) y lo que ningún ejemplo tiene todavía: la modificación del bacheo (HC-6), con su caso de uso, su endpoint, su pantalla y sus pruebas.
- **Compilar y probar:** `pruebas/compilar.sh`, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura y el usuario del equipo (`--user`), no `root`.
- **El sistema:** `compose.yaml` tal cual, con las imágenes construidas por los Dockerfile de `imagenes/` y etiquetadas `i3` (`ETIQUETA_ID1=i3`). La base nació con las cuentas (`db/20-cuentas.sh`), el esquema de las migraciones (`db/30-esquema.sh` y `db/esquema.sql`, sin cambios: la tabla `Bacheos` ya estaba desde EJ-N3.16) y el conjunto de datos de ejemplo, el `sembrar.sql` de EJ-N4.20: 2 zonas, 3 rutas, los 2 tramos del caso, 21 tramos de RN9998 y el bacheo del km 3,25 de `RN99990020`, con 1,80 m². Todo ILUSTRATIVO. Lo único nuevo en la base es un `GRANT`: la cuenta de la API puede dar de alta y modificar bacheos, y no borrarlos.
- **Las claves** se generaron al azar para esta corrida, en un archivo fuera del clon, y no aparecen en esta salida: en las órdenes, el archivo se nombra como en `.env.example` (`../../../viales.env`). La API y el panel se publicaron en los puertos 8280 y 8281, por variable.
- **Lo único que se sumó a Compose:** un archivo `-f` más, fuera del repositorio, con límites de CPU y memoria y etiquetas del equipo donde corrió, y el nombre del proyecto por variable (`COMPOSE_PROJECT_NAME=guias-id1-4b`), para no chocar con otras corridas del mismo equipo. Por eso los contenedores, la red y el volumen se llaman `guias-id1-4b-…`; con el `compose.yaml` tal cual se llaman `guias-id1-…`. No cambia ningún servicio.
- **Desde cero:** antes de empezar no había contenedores ni volumen `guias-id1*`; las imágenes se construyeron con `--no-cache`; al terminar, `down -v` dejó todo como al principio.
- **El orden:** primero la API (secciones 1 a 7 de `probar.sh`) y después la pantalla (8 y 9). Para el bacheo, la API se probó primero por sí sola (secciones 5 y 6) y contra la base en las pruebas de integración (paso 8).

## 2. Resultado, paso por paso

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | La solución compila | `Build succeeded`, 0 avisos, 0 errores |
| 1 | Las pruebas que no piden base ni API | 176 en verde: Domain 57, Application 31, Infrastructure 17, Panel 69, WebAPI 2 |
| 1 | Las pruebas nuevas de la modificación del bacheo, con su nombre | 9 del caso de uso (Application) y 4 de la pantalla (Panel), en verde |
| 1 | El panel referencia sólo Contracts y la biblioteca de componentes | `dotnet list … reference`: `ID-1.Tramos.Contracts` y `EJ-N4.20.Componentes` |
| 3 | Antes: nada de `guias-id1` | 0 contenedores, 0 volúmenes |
| 4 | Las imágenes se construyen con los proyectos de ID-1 | `tramos-api:i3` y `tramos-panel:i3`, `Built` |
| 5 | `up -d --wait` desde cero | crea red y volumen; la API arranca cuando la base está `healthy` |
| 6 | La base nació una sola vez, con el volumen vacío | `10_postgis.sh`, `20-cuentas.sh` (2 roles), `30-esquema.sh` (tablas y 3 `GRANT`) y `50-datos.sql` (2 zonas, 3 rutas, 2 tramos, 1 bacheo, 21 tramos) |
| 7 · HC-1 a HC-4 | La porción A, como en I2 | las mismas comprobaciones de I2, todas bien (secciones 1 a 4 de `probar.sh`) |
| 7 · HC-5 | El alta de un bacheo en el km 3,75 de `RN99990020`, con 2,40 m² | 201 con `Location`; la consulta lo trae colgado de `RN99990020` y `Detectado` |
| 7 · HC-5 | Progresiva fuera del tramo (km 13) | 422 «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.», con `"dato":"progresivaKm"` |
| 7 · HC-5 | Área de cero, negativa o con tres decimales | 422 cada una, con `"dato":"areaM2"`: «tiene que ser mayor que cero» y «admite hasta dos decimales» |
| 7 · HC-5 | Un tramo que no existe (`RN99990099`) | 422 «No existe el tramo RN99990099.», con `"dato":"tramo"` |
| 7 · HC-5 | Sin área | 400: lo rechaza el contrato, antes del caso de uso |
| 7 · HC-5 | Los rechazos no guardan nada | 1 bacheo antes, 2 después: sólo el alta buena |
| 7 · HC-6 | El bacheo del conjunto de ejemplo | 1,80 m², `Detectado` |
| 7 · HC-6 | Corregir su área a 2,10 m² | 204; la consulta muestra 2.10 |
| 7 · HC-6 | Marcarlo reparado | 204; la consulta muestra `Reparado` |
| 7 · HC-6 | Marcarlo reparado otra vez | 422 «El bacheo ya está reparado.», con `"dato":"estado"` |
| 7 · HC-6 | Corregir el área a cero | 422; en la base quedó `2.10` y el estado `2` (reparado, en el catálogo de estado) |
| 7 · HC-6 | Un bacheo que no existe | 404 |
| 7 | La cuenta de la API | `tramos_app` puede `INSERT` y `UPDATE` en `Tramos` y en `Bacheos`, y no `DELETE` en ninguna |
| 7 | La pantalla lee de la API | `/tramos`: «24 tramos · página 1 de 3», con `RN99990040` en la 3; `/bacheos`: «2 bacheos», cada fila con el enlace a su detalle; el detalle del bacheo del caso muestra «2,10 m²» y «Reparado», los cambios hechos por la API; `/bacheos/nuevo` tiene el formulario con tramo, progresiva y área |
| 7 | Sin la API, el panel no lee | con la API detenida, «No se pudo leer el tramo: el servidor no respondió.» y «No se pudo leer la lista de tramos…»; con la API de vuelta, lee otra vez |
| 7 | La cuenta | 65 comprobaciones bien, 0 mal |
| 8 | Las pruebas de integración contra PostgreSQL con PostGIS | 67 en verde: Infrastructure 22, WebAPI 45. De las de WebAPI, 7 son del alta del bacheo (EJ-N4.11) y 7 de su modificación (propias), listadas con su nombre |
| 9 | Fallas en la API | 0 líneas con `fail` o `exception` en el registro de la API |
| 10 | Las claves no están en las imágenes | cada clave aparece 0 veces en la configuración y el historial de `tramos-api:i3` y `tramos-panel:i3` |
| 12 | Al terminar | `down -v`: 0 contenedores y 0 volúmenes `guias-id1` |

## 3. Lo que esta corrida no prueba

- **HC-1 por la API**, como en I2: la API no publica la consulta de zonas y rutas.
- **El ingreso, los niveles, la fecha y el autor.** La API y el panel no piden cuenta: no hay 401 ni 403, y ni el tramo ni el bacheo guardan quién ni cuándo. Es lo que suma I4.
- **El catálogo de estado en la base.** El estado del bacheo se guarda como su código (1, detectado; 2, reparado), que sale del `enum` del dominio, y la API lo publica como palabra. La base no tiene la tabla del catálogo ni restringe sus valores, como dice el diccionario para el estado. Las tablas del catálogo con su semilla (EJ-N2.9) no entran aquí: su migración siembra las mismas zonas, rutas y tramos que `sembrar.sql`, y las dos juntas chocarían. Llegan con el esquema por migraciones y semilla de EJ-N2.I, en I5.
- **Las escrituras desde la pantalla.** `curl` ve el HTML que manda el panel, pero no maneja sus formularios interactivos. El alta del bacheo desde el panel (la de EJ-N4.11) y su modificación están probadas en las pruebas del panel, contra una API falsa (paso 1). Lo que se ve aquí, contra la API de verdad, es que el formulario del alta está y que la lista y el detalle muestran lo que se escribió por la API.
- **La baja.** El bacheo no tiene baja, y la cuenta de la API no puede borrar bacheos (paso 7). Que un tramo con bacheos no se pueda dar de baja (diccionario, «Tramo» del bacheo) no se corrió en este sistema: SIN VERIFICAR aquí.
- **Las referencias del panel** con la prueba de dependencias: en I3 el panel sigue referenciando sólo `Contracts` y la biblioteca de componentes (paso 1), pero la prueba que lo vigila no corrió sobre este panel.
- **Otra computadora:** la corrida es en un solo equipo. **El navegador:** no se abrió ninguno.

La respuesta `Healthy` que Compose da para la API y el panel en el paso 5 no viene de una prueba: esos servicios no tienen `healthcheck`. Por eso `probar.sh` espera a que `/capas` conteste.

## 4. Salida completa

### 1. compilar y correr las pruebas que no piden base ni API · 19:20

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
$ dotnet --version
10.0.403
$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Project(s)
----------
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
src/ID-1.Tramos.Application/ID-1.Tramos.Application.csproj
src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj
src/ID-1.Tramos.Domain/ID-1.Tramos.Domain.csproj
src/ID-1.Tramos.Infrastructure/ID-1.Tramos.Infrastructure.csproj
src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj
src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj
tests/ID-1.Tramos.Application.Tests/ID-1.Tramos.Application.Tests.csproj
tests/ID-1.Tramos.Domain.Tests/ID-1.Tramos.Domain.Tests.csproj
tests/ID-1.Tramos.Infrastructure.Tests/ID-1.Tramos.Infrastructure.Tests.csproj
tests/ID-1.Tramos.Panel.Tests/ID-1.Tramos.Panel.Tests.csproj
tests/ID-1.Tramos.WebAPI.Tests/ID-1.Tramos.WebAPI.Tests.csproj
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:01:23.29
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter "Category!=Base&Category!=Api"
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 78 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 317 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 533 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    69, Skipped:     0, Total:    69, Duration: 4 s - Tramos.Panel.Tests.dll (net10.0)
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter "(FullyQualifiedName~ModificarBacheo|FullyQualifiedName~ModificacionDelBacheo)&Category!=Base" --logger "console;verbosity=normal"
  Passed Corregir_el_area_a_2_10_la_cambia_y_confirma_una_vez [12 ms]
  Passed Marcar_reparado_otra_vez_lo_rechaza_el_dominio_y_no_confirma [11 ms]
  Passed Marcar_reparado_un_bacheo_detectado_lo_pasa_a_reparado [< 1 ms]
  Passed Un_area_que_rompe_el_diccionario_la_rechaza_el_dominio_y_el_bacheo_queda_como_estaba("0","El área del bacheo tiene que ser mayor que cero.") [1 ms]
  Passed Un_area_que_rompe_el_diccionario_la_rechaza_el_dominio_y_el_bacheo_queda_como_estaba("-1","El área del bacheo tiene que ser mayor que cero.") [< 1 ms]
  Passed Un_area_que_rompe_el_diccionario_la_rechaza_el_dominio_y_el_bacheo_queda_como_estaba("1.234","El área del bacheo admite hasta dos decimales.") [< 1 ms]
  Passed Un_area_que_rompe_el_diccionario_la_rechaza_el_dominio_y_el_bacheo_queda_como_estaba("100000","El área del bacheo no puede pasar de 99999.99 m².") [< 1 ms]
  Passed Un_bacheo_que_no_existe_devuelve_false_sin_confirmar [< 1 ms]
  Passed Un_bacheo_reparado_admite_que_se_corrija_su_area [< 1 ms]
Total tests: 9
 Total time: 0.6827 Seconds
  Passed Corregir_el_area_da_el_acuse_con_el_area_que_devolvio_la_API [929 ms]
  Passed El_area_que_rechaza_la_API_queda_al_lado_del_campo_y_no_hay_acuse [49 ms]
      Failed to determine the https port for redirect.
  Passed El_detalle_pedido_por_HTTP_muestra_el_bacheo_como_lo_publica_la_API [535 ms]
  Passed Marcar_reparado_pasa_a_reparado_y_la_segunda_vez_muestra_el_rechazo_del_servidor [10 ms]
Total tests: 4
 Total time: 2.5844 Seconds
$ dotnet list src/ID-1.Tramos.Panel reference
Project reference(s)
--------------------
../ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj
/tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
```
### 2. el motor · 19:25:06

```text
Docker Engine 29.10.1
Docker Compose version v5.8.1

```

### 3. antes: contenedores y volumen de guias-id1 · 19:25:06

```text
$ docker ps -a --filter name=guias-id1 --format "{{.Names}}" | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0

```

### 4. las imágenes de la API y del panel · 19:25:06

```text
$ docker compose build --no-cache
 Image tramos-panel:i3 Building 
 Image tramos-api:i3 Building 
#1 [internal] load local bake definitions
#1 reading from stdin 1.43kB done
#1 DONE 0.0s

#2 [panel internal] load build definition from Dockerfile
#2 DONE 0.0s

#3 [api internal] load build definition from Dockerfile
#3 transferring dockerfile: 3.36kB done
#3 DONE 0.0s

#2 [panel internal] load build definition from Dockerfile
#2 transferring dockerfile: 2.30kB done
#2 DONE 0.1s

#4 [panel internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#4 DONE 0.1s

#5 [api internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#5 DONE 0.1s

#6 [panel internal] load build context
#6 DONE 0.0s

#7 [api internal] load build context
#7 DONE 0.0s

#8 [api build 1/5] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#8 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 0.0s done
#8 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 0.0s done
#8 DONE 0.0s

#9 [api build 2/5] WORKDIR /src
#9 CACHED

#10 [api stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#10 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 0.1s done
#10 DONE 0.1s

#11 [api stage-1 2/3] WORKDIR /app
#11 CACHED

#7 [api internal] load build context
#7 transferring context: 181.99kB 0.0s done
#7 DONE 0.0s

#6 [panel internal] load build context
#6 transferring context: 193.45kB 0.0s done
#6 DONE 0.1s

#12 [api build 3/5] COPY . .
#12 ...

#13 [panel build 3/5] COPY . .
#13 ...

#12 [api build 3/5] COPY . .
#12 DONE 24.3s

#13 [panel build 3/5] COPY . .
#13 DONE 24.1s

#14 [panel build 4/5] RUN dotnet restore Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj
#14 2.227   Determining projects to restore...
#14 4.816   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj (in 83 ms).
#14 4.871   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 83 ms).
#14 6.436   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj (in 3.25 sec).
#14 ...

#15 [api build 4/5] RUN dotnet restore Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj
#15 2.258   Determining projects to restore...
#15 4.844   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/ID-1.Tramos.Domain.csproj (in 74 ms).
#15 4.901   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj (in 74 ms).
#15 4.903   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/ID-1.Tramos.Application.csproj (in 83 ms).
#15 12.24   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/ID-1.Tramos.Infrastructure.csproj (in 8.27 sec).
#15 16.49   Restored /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj (in 12.91 sec).
#15 ...

#14 [panel build 4/5] RUN dotnet restore Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj
#14 DONE 41.4s

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 ...

#15 [api build 4/5] RUN dotnet restore Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj
#15 DONE 42.0s

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 ...

#17 [api build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 ...

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 16.92   ID-1.Tramos.Contracts -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#16 ...

#17 [api build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 17.39   ID-1.Tramos.Domain -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#17 17.39   ID-1.Tramos.Contracts -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#17 26.85   ID-1.Tramos.Application -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#17 ...

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 30.50   EJ-N4.20.Componentes -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Release/net10.0/Componentes.dll
#16 36.55   ID-1.Tramos.Panel -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#16 ...

#17 [api build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 30.95   ID-1.Tramos.Infrastructure -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#17 35.86   ID-1.Tramos.WebAPI -> /src/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/bin/Release/net10.0/Tramos.WebAPI.dll
#17 36.48   ID-1.Tramos.WebAPI -> /app/
#17 ...

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 39.25   ID-1.Tramos.Panel -> /app/
#16 ...

#17 [api build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 DONE 48.1s

#16 [panel build 5/5] RUN dotnet publish Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj -c Release -o /app --no-restore
#16 DONE 49.0s

#18 [panel stage-1 3/3] COPY --from=build /app .
#18 ...

#19 [api stage-1 3/3] COPY --from=build /app .
#19 DONE 6.2s

#20 [api] exporting to image
#20 exporting layers
#20 ...

#18 [panel stage-1 3/3] COPY --from=build /app .
#18 DONE 6.3s

#20 [api] exporting to image
#20 exporting layers 2.3s done
#20 exporting manifest sha256:3652e254d5e91546ff7229f50246f43960d498f49dda70532215757f96334575 0.0s done
#20 exporting config sha256:901d6537394a5503117eef5fea33f84222bcc5b73723874ef78bb5abf51a157e
#20 ...

#21 [panel] exporting to image
#21 exporting layers 0.6s done
#21 exporting manifest sha256:94ee96e04a9a692523136c1830f019bbfd7a14b35255c6014de4d10592284adf 0.0s done
#21 exporting config sha256:b93aedafb25c53d3769d936d37d0c142ef6c42cd26eaa44d0586ad49071ff96e 0.9s done
#21 exporting attestation manifest sha256:5426a4c34f9b5dd1db1b303e088d6ef6b12bae803f724dd7597ee9bf67be196c 0.0s done
#21 exporting manifest list sha256:069def41282a8924e1417583fcb951369fb6acd7bb4b4f66256146cbd6f14250 0.0s done
#21 naming to docker.io/library/tramos-panel:i3 done
#21 unpacking to docker.io/library/tramos-panel:i3 0.1s done
#21 DONE 1.6s

#20 [api] exporting to image
#20 exporting config sha256:901d6537394a5503117eef5fea33f84222bcc5b73723874ef78bb5abf51a157e 0.0s done
#20 exporting attestation manifest sha256:2858bec0a38146e2e0f0571da43e1c910c6012f15a67874978866bc6bc798de7 0.0s done
#20 exporting manifest list sha256:d7a603947d83083287d5e219916c51cfa9b6b63536bfed37511a736b60f7bda0 0.0s done
#20 naming to docker.io/library/tramos-api:i3
#20 naming to docker.io/library/tramos-api:i3 0.0s done
#20 unpacking to docker.io/library/tramos-api:i3
#20 unpacking to docker.io/library/tramos-api:i3 0.4s done
#20 DONE 2.9s

#22 [panel] resolving provenance for metadata file
#22 DONE 0.0s

#23 [api] resolving provenance for metadata file
#23 DONE 0.0s
 Image tramos-api:i3 Built 
 Image tramos-panel:i3 Built 
rc=0

```

### 5. el sistema desde cero · 19:27:11

```text
$ docker compose up -d --wait
 Network guias-id1-4b_default Creating 
 Volume guias-id1-4b_datos Creating 
 Volume guias-id1-4b_datos Created 
 Network guias-id1-4b_default Created 
 Container guias-id1-4b-db-1 Creating 
 Container guias-id1-4b-db-1 Created 
 Container guias-id1-4b-api-1 Creating 
 Container guias-id1-4b-api-1 Created 
 Container guias-id1-4b-panel-1 Creating 
 Container guias-id1-4b-panel-1 Created 
 Container guias-id1-4b-db-1 Starting 
 Container guias-id1-4b-db-1 Started 
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-api-1 Starting 
 Container guias-id1-4b-api-1 Started 
 Container guias-id1-4b-panel-1 Starting 
 Container guias-id1-4b-panel-1 Started 
 Container guias-id1-4b-panel-1 Waiting 
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-api-1 Waiting 
 Container guias-id1-4b-api-1 Healthy 
 Container guias-id1-4b-panel-1 Healthy 
 Container guias-id1-4b-db-1 Healthy 
rc=0
$ docker compose ps
SERVICE   IMAGE                    STATUS
api       tramos-api:i3            Up 1 second
db        postgis/postgis:18-3.7   Up 12 seconds (healthy)
panel     tramos-panel:i3          Up 1 second

```

### 6. la base nació con las cuentas, el esquema y los datos · 19:27:43

```text
$ docker compose logs db  (los guiones de inicio y lo que respondieron)
CREATE DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
CREATE DATABASE
CREATE EXTENSION
CREATE EXTENSION
DO
CREATE EXTENSION
CREATE EXTENSION
DO
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
CREATE ROLE
CREATE ROLE
ALTER DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
SET
CREATE TABLE
DO
DO
DO
DO
DO
DO
DO
DO
COMMIT
DO
DO
DO
COMMIT
GRANT
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT

```

### 7. las pruebas del sistema · 19:27:43

```text
$ bash pruebas/probar.sh 8280 8281 ../../../viales.env
$ curl http://127.0.0.1:8280/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
RN9998
RN9999
  bien: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:8280/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-972683c037cb0174dddbb01bd0feeb27-ff12769c3a1825b1-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:8280/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7c981c011a434943712e729c7a3e86c0-8090281e57586764-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
2
  bien: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
23

$ curl -i -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 22:27:48 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/tramos/6a2a01be-2e18-4c1e-b475-2eae6817c365


HTTP 201
  bien: el alta de RN99990040 responde 201
  bien: y trae la ubicación del tramo nuevo

$ curl http://127.0.0.1:8280/api/tramos/6a2a01be-2e18-4c1e-b475-2eae6817c365
{"id":"6a2a01be-2e18-4c1e-b475-2eae6817c365","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
HTTP 200
  bien: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-e21f527486c45eda9b5417a96f23b1d3-8ce31bc296335f5f-00","dato":"codigo"}
HTTP 422
  bien: el mismo código otra vez: 422
  bien: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-b063c9cd6e9808c4d8297e83fa3808ae-3bf86820fa7db5d7-00","dato":"codigo"}
HTTP 422
  bien: un código fuera de formato: 422
  bien: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-220a2e01d93dcaa2448ec6eb1f1aa45b-0aaa77851f19e2fb-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-2af71d2f92320c396709a4cb4b9115ff-2ef386b8cb7da41f-00"}
HTTP 400
  bien: sin superficie: 400

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-305c7fe1ae4a821339fa4ca1819180e8-1c880c011ad1f69b-00"}
HTTP 400
  bien: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-db43aaa04f25a8ca3ac1f494e240d521-f50d9459f1a8ae3a-00","dato":"codigo"}
HTTP 422
  bien: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24
  bien: los rechazos no guardaron nada: un tramo más que al principio (23 + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
HTTP 200
  bien: RN99990020: 200
  bien: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:8280/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-bbde9e734bd46d365b0e5e2c0e10cdbd-21cd87f63b9567db-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:8280/api/tramos?ruta=RN9999
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"6a2a01be-2e18-4c1e-b475-2eae6817c365","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200
  bien: los tramos de RN9999 traen RN99990020
  bien: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}

HTTP 204
  bien: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-36213595d43f0cd42a2a5bd0f36e043f-6d911a021d8ffde3-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: un destino menor que el origen: 422

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: y el tramo quedó como estaba

=== 5. HC-5 · el alta de un bacheo sobre un tramo

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
1

$ curl -i -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.75,"areaM2":2.40}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 22:27:49 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/bacheos/43f7d67e-5711-468a-8ece-90da7274cd4d


HTTP 201
  bien: el alta de un bacheo en el km 3,75 de RN99990020 responde 201
  bien: y trae la ubicación del bacheo nuevo

$ curl http://127.0.0.1:8280/api/bacheos/43f7d67e-5711-468a-8ece-90da7274cd4d
{"id":"43f7d67e-5711-468a-8ece-90da7274cd4d","tramo":"RN99990020","progresivaKm":3.750,"areaM2":2.40,"estado":"Detectado"}
HTTP 200
  bien: el bacheo nuevo queda colgado de RN99990020
  bien: y registrado como detectado

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-ed565704f6c84638e5cd862f63a5e1de-6be9c710e103c3b9-00","dato":"progresivaKm"}
HTTP 422
  bien: una progresiva fuera del tramo (km 13): 422
  bien: y dice entre qué progresivas tiene que estar
  bien: y nombra el dato: progresivaKm

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":0}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-f6a7edf25672850eca5e0022ac92495d-99656e73f014abb3-00","dato":"areaM2"}
HTTP 422
  bien: un área de cero: 422, con el dato areaM2

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":-1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-f593f72dcccd9a2c26b20c6f58fa5b77-fe92714b6bcb4938-00","dato":"areaM2"}
HTTP 422
  bien: un área negativa: 422

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.234}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo admite hasta dos decimales.","traceId":"00-4c2e3046bfa9bb5d790e6a6b7a74298d-afebe1694920da55-00","dato":"areaM2"}
HTTP 422
  bien: un área con tres decimales (el diccionario dice 7,2): 422

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990099","progresivaKm":3.25,"areaM2":1.80}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"No existe el tramo RN99990099.","traceId":"00-7b73a99cf0b15d5ca7cd4a73b7b6a527-3408ed418902ba10-00","dato":"tramo"}
HTTP 422
  bien: un tramo que no existe: 422
  bien: y dice cuál

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"AreaM2":["The AreaM2 field is required."]},"traceId":"00-1943e2abd6db6868696247a45210b153-42818f51a78ca58b-00"}
HTTP 400
  bien: sin área: 400, lo rechaza el contrato

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
2
  bien: los rechazos no guardaron nada: un bacheo más que al principio (1 + 1)

=== 6. HC-6 · modificar un bacheo

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":1.80,"estado":"Detectado"}
HTTP 200
  bien: el bacheo del conjunto de ejemplo: 1,80 m², detectado

$ curl -X PUT http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/area -H Content-Type: application/json -d {"areaM2":2.10}

HTTP 204
  bien: corregir su área a 2,10 m²: 204

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":2.10,"estado":"Detectado"}
HTTP 200
  bien: la consulta muestra el área nueva

$ curl -X POST http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/reparacion

HTTP 204
  bien: marcarlo reparado: 204

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":2.10,"estado":"Reparado"}
HTTP 200
  bien: su estado pasa a reparado

$ curl -X POST http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/reparacion
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El bacheo ya está reparado.","traceId":"00-fb84b629cd87dd11af2b9d674cfbc7bb-f8c229d1c39b51d8-00","dato":"estado"}
HTTP 422
  bien: marcarlo reparado otra vez: 422
  bien: y dice que ya está reparado
  bien: y nombra el dato: estado

$ curl -X PUT http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/area -H Content-Type: application/json -d {"areaM2":0}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-c50e0c428e119ba6f7559010fd7ac478-2d3db20ceb3e8780-00","dato":"areaM2"}
HTTP 422
  bien: corregir el área a cero: 422

$ psql -U tramos_app -d tramos -A -t -c 'select "AreaM2", "Estado" from "Bacheos" where "Id" = '0b1c2d3e-0000-4000-8000-000000000325''
2.10|2
  bien: en la base quedó 2,10 m² y el estado 2 (reparado, catálogo de estado)

$ curl -X POST http://127.0.0.1:8280/api/bacheos/00000000-0000-4000-8000-000000000001/reparacion
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-01c5a1e2eb79d6afc2e4ff050f897bd7-33ee3b53946bbf6b-00"}
HTTP 404
  bien: un bacheo que no existe: 404

=== 7. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
t|t|f
  bien: tramos_app da de alta y modifica tramos, y no borra

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Bacheos"', 'INSERT'), has_table_privilege('tramos_app', '"Bacheos"', 'UPDATE'), has_table_privilege('tramos_app', '"Bacheos"', 'DELETE')'
t|t|f
  bien: y también bacheos: alta y modificación, sin borrar

=== 8. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:8281/tramos
HTTP 200
24 tramos · página 1 de 3
  bien: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:8281/tramos?page=3&size=10&orden=codigo'
HTTP 200
24 tramos · página 3 de 3
RN99990020
RN99990030
RN99990040
  bien: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:8281/zonas
HTTP 200
2 zonas · <span class="badge">datos de ejemplo
  bien: las zonas del panel son datos de ejemplo del propio panel, no de la API

$ curl -s http://127.0.0.1:8281/bacheos
HTTP 200
2 bacheos
  bien: la lista del panel trae los dos bacheos, el del caso y el nuevo
  bien: y cada fila lleva al detalle del bacheo

$ curl -s http://127.0.0.1:8281/bacheos/0b1c2d3e-0000-4000-8000-000000000325
HTTP 200
data-area>2,10 m&#xB2;
data-estado>Reparado
  bien: el detalle muestra el área que se corrigió por la API
  bien: y el estado reparado

$ curl -s http://127.0.0.1:8281/bacheos/nuevo
HTTP 200
  bien: el alta del bacheo tiene su formulario: tramo, progresiva y área

=== 9. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id1-4b-api-1 Stopping 
 Container guias-id1-4b-api-1 Stopped 

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
No se pudo leer el tramo: el servidor no respondió.
  bien: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:8281/tramos
HTTP 200
No se pudo leer la lista de tramos: el servidor no respondió. 
  bien: y la lista, tampoco

$ docker compose start api
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-api-1 Starting 
 Container guias-id1-4b-api-1 Started 
la API volvió a contestar al intento 2

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: con la API de vuelta, el panel lee otra vez

comprobaciones: 65 bien, 0 mal
rc=0

```

### 8. las pruebas de integración contra PostGIS · 19:28:09

```text
$ docker compose -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
 Container guias-id1-4b-db-1 Running 
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-integracion-run-13d7fae14be1 Creating 
 Container guias-id1-4b-integracion-run-13d7fae14be1 Created 
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/ID-1.Tramos.WebAPI.Tests.csproj (in 37.21 sec).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/ID-1.Tramos.Panel.Tests.csproj (in 28.58 sec).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/ID-1.Tramos.Infrastructure.Tests.csproj (in 4 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/ID-1.Tramos.Domain.Tests.csproj (in 4 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/ID-1.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj (in 18.1 sec).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj (in 342 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/ID-1.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/ID-1.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/ID-1.Tramos.Application.csproj (in 1 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 0.8 ms).
  ID-1.Tramos.Domain -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  ID-1.Tramos.Application -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  ID-1.Tramos.Application.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll

  ID-1.Tramos.Domain.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll

  ID-1.Tramos.Infrastructure -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  ID-1.Tramos.Infrastructure.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 45 s - Tramos.Infrastructure.Tests.dll (net10.0)
  ID-1.Tramos.Contracts -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.20.Componentes -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  ID-1.Tramos.Panel -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  ID-1.Tramos.Panel.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

  ID-1.Tramos.WebAPI -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  ID-1.Tramos.WebAPI.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 27 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [2 s]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [385 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [451 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [295 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [451 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [2 s]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [4 s]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [618 ms]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [209 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato [421 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [198 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [453 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [308 ms]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [202 ms]
rc=0

```

### 9. los pedidos de la API: errores · 19:32:53

```text
$ docker compose logs api | grep -ci -E "fail|exception"
0

```

### 10. las claves no están en las imágenes · 19:32:53

```text
POSTGRES_PASSWORD en tramos-api:i3: 0 veces
POSTGRES_PASSWORD en tramos-panel:i3: 0 veces
TRAMOS_DUENIO_CLAVE en tramos-api:i3: 0 veces
TRAMOS_DUENIO_CLAVE en tramos-panel:i3: 0 veces
TRAMOS_APP_CLAVE en tramos-api:i3: 0 veces
TRAMOS_APP_CLAVE en tramos-panel:i3: 0 veces

```

### 11. las imágenes usadas · 19:32:53

```text
tramos-api:i3 sha256:d7a603947d83083287d5e219916c51cfa9b6b63536bfed37511a736b60f7bda0 d7a603947d83
tramos-panel:i3 sha256:069def41282a8924e1417583fcb951369fb6acd7bb4b4f66256146cbd6f14250 069def41282a
postgis/postgis:18-3.7 sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269 d15ce4957381
mcr.microsoft.com/dotnet/sdk:10.0.403 sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 212fe4cb7462
mcr.microsoft.com/dotnet/aspnet:10.0.14 sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 1a48394b6f29

```

### 12. al terminar · 19:32:53

```text
$ docker compose down -v
 Container guias-id1-4b-panel-1 Stopping 
 Container guias-id1-4b-panel-1 Stopped 
 Container guias-id1-4b-panel-1 Removing 
 Container guias-id1-4b-panel-1 Removed 
 Container guias-id1-4b-api-1 Stopping 
 Container guias-id1-4b-api-1 Stopped 
 Container guias-id1-4b-api-1 Removing 
 Container guias-id1-4b-api-1 Removed 
 Container guias-id1-4b-db-1 Stopping 
 Container guias-id1-4b-db-1 Stopped 
 Container guias-id1-4b-db-1 Removing 
 Container guias-id1-4b-db-1 Removed 
 Volume guias-id1-4b_datos Removing 
 Network guias-id1-4b_default Removing 
 Volume guias-id1-4b_datos Removed 
 Network guias-id1-4b_default Removed 
$ docker ps -a --filter name=guias-id1 --format "{{.Names}}" | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0
```

## 5. Cómo se reproduce

Desde la raíz del clon, compilar y correr las pruebas que no piden base ni API:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Desde `Integracion/ID-1-Compromiso-Desde-Cero`, el sistema (con las claves en `../../../viales.env`, copia de `.env.example`, y `UID_GID` con el valor de `$(id -u):$(id -g)` si no es `1000:1000`):

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
```

`probar.sh` escribe en la base (da de alta `RN99990040` y un bacheo en el km 3,75 de `RN99990020`, cambia `RN99990030`, y al bacheo del km 3,25 le corrige el área y lo marca reparado): para repetirlo, `down -v` y otra vez `up`.
