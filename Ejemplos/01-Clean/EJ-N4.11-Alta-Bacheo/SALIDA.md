# EJ-N4.11 · Salida

El alta de un bacheo: el formulario del panel manda lo escrito a la API, la API llega al caso de uso y al dominio, y el rechazo vuelve con su dato y queda al lado del campo. Sobre la carpeta completa: EJ-N3.16, el panel de EJ-N4.19 y lo que suma este ejemplo (ver `README.md`).

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:19:29 a 08:23:13 (hora de Argentina; 11:19:29 a 11:23:13 UTC, como la muestra el contenedor). Este ejemplo, de 08:19:31 a 08:20:31; sus fallas provocadas y el estado final, después.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403) y `postgis/postgis:18-3.7` (PostgreSQL 18.7, PostGIS 3.7.0 disponible, leídos con `psql` dentro de la base). El digest de la imagen de PostGIS no se midió en esta corrida: SIN VERIFICAR.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben dentro del SDK, desde la carpeta del ejemplo):

```bash
docker run -d --name ej-pg -e POSTGRES_PASSWORD=guias -v ej-pg:/var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:ej-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# la semilla, desde otra terminal, en la raíz del ejemplo:
docker exec -i ej-pg psql -U postgres -d tramos < sembrar.sql
```

- **Dónde:** sobre una copia del repo dentro del contenedor; el repo se montó en sólo lectura y de ahí salen los `cp` que deshacen cada falla provocada. El último paso compara la copia con el original: quedaron iguales.
- **Las bases:** `tramos` es la de la aplicación (la API que usa el panel); las pruebas con base usan `tramos_pruebas` y `tramos_pruebas_api`, que cada prueba borra, migra y siembra.
- **Loopback:** la API escucha en `http://127.0.0.1:5080` y el panel en `http://127.0.0.1:5081`, los dos dentro del mismo contenedor. Las pruebas de la categoría `Api` dibujan el formulario con bUnit y lo hacen hablar con esa API de verdad.
- **Segunda corrida (paso 14):** 2026-12-09, de 10:20:15 a 10:21:33 (13:20:15 a 13:21:33 UTC), con las mismas imágenes; la de PostGIS es `postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18.7). Cambió el formulario (el aviso después de limpiar el almacén y la región viva del aviso general, siempre dibujada) y la lista (la región viva del acuse); las pruebas del formulario y de la lista se ajustaron y se sumó una. Los pasos 1 a 13 son de la primera corrida, con el código de antes: sus diffs y números de línea son los de entonces. Las 3 pruebas de la categoría `Api` (paso 8) no se volvieron a correr: sólo cambió en ellas el selector del aviso (`[data-aviso]`).
- **Sin navegador:** lo que se ve es el HTML que manda el panel (`curl`) y el que dibuja bUnit.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N4.11-Alta-Bacheo.slnx` | 0 | las seis capas, el panel y cinco proyectos de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet list … reference` del panel | 0 | sólo `Contracts` |
| 3 | `dotnet test … --filter "Category!=Base&Category!=Api"` | 0 | 133 en verde: 52 Domain, 17 Application, 17 Infrastructure, 2 WebAPI y 45 del panel |
| 4 | Las pruebas del panel, con su salida | 0 | 45 en verde; aquí, la salida de las 13 nuevas (formulario, lista y hoja) |
| 5 | `dotnet test … --filter "Category=Base"` | 0 | 45 en verde: 17 Infrastructure y 28 WebAPI; aquí, la salida de las 7 del alta del bacheo |
| 6 | `dotnet ef database update` | 0 | crea `tramos` y le aplica `Inicial` y `Bacheos` |
| 7 | `sembrar.sql` | 0 | 2 zonas, 3 rutas, 2 tramos y el bacheo del km 3,25 |
| 8 | La API en 5080 y las 3 pruebas del panel contra ella | 0 | la progresiva fuera del tramo y el tramo que no existe, como mensajes de su campo; el alta válida va a la lista y la lista del servidor la trae |
| 9 | `curl` a la API | 0 | los dos bacheos (el sembrado y el del paso 8) |
| 10 | `curl` al panel | 0 | 200 en `/bacheos`, `/bacheos?nuevo=…` (con el acuse) y `/bacheos/nuevo` (el formulario, ya dibujado) |
| 11 | **Falla provocada 1:** el dominio sin las dos reglas de precisión del área | **1** | la API responde **201** con un área de 1.234 y **500** con 100000; las otras 5 pruebas siguen en verde |
| 12 | **Falla provocada 2:** el rechazo con dato mostrado como mensaje general | **1** | fallan las dos pruebas del rechazo: ningún mensaje queda al lado de su campo |
| 13 | Estado final, sin la categoría `Api` | 0 | 178 en verde (52, 17, 34, 30 y 45); la copia, igual al original |
| 14 | **Segunda corrida:** el aviso a la pantalla y las regiones vivas, con una prueba nueva y tres fallas provocadas | 0 | 179 en verde sin la categoría `Api` (52, 17, 34, 30 y 46); la prueba nueva pasa también sin el aviso (A y B); con el formulario y la lista de antes fallan 4 de las 11 (C) |

## Lo que sirve a quien escribe

- **El rechazo trae su dato** (paso 5): `"dato":"progresivaKm"`, `"dato":"areaM2"` o `"dato":"tramo"`, con el nombre que el campo tiene en el JSON del pedido, junto al `detail` que escribió el dominio. El 400 del contrato trae `errors`, con la clave en mayúscula (`AreaM2`); el panel compara sin importar mayúsculas.
- **El mensaje del centro llega tal cual al campo** (pasos 4 y 8): debajo de la progresiva, «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.». Los números salen con tres decimales porque el tramo se leyó de la base (`numeric(9,3)`); en las pruebas sin base el mismo mensaje dice «entre 0 y 12.5». Blazor marca el campo con la clase `invalid` y `aria-invalid="true"`.
- **El formulario no decide las reglas, y la API las cumple igual** (paso 11): sin las dos reglas del área en el dominio, la misma API acepta 1.234 (201) y con 100000 responde 500 (la columna es `numeric(7,2)`; el registro de la API no está en esta salida). El formulario no cambió y no lo habría evitado: la regla vive en el centro.
- **Un error general no dice qué corregir** (paso 12): con el rechazo mostrado arriba, en un solo mensaje, las pruebas del 422 y del 400 esperan 10 s un mensaje al lado del campo y no lo encuentran.
- **El acuse sale de la lista del servidor** (paso 10): `/bacheos?nuevo=<id>` muestra «Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.» porque ese Id está en la lista que devolvió la API; con un Id que no está (paso 4, `ListaDeBacheosTests`), no hay acuse.
- **La API de mentira de las pruebas sin servidor responde en la misma dirección** (`127.0.0.1:5080`): el registro del panel en el paso 4 muestra esa dirección, pero el manejador es el de la prueba.
- **Una espera en las pruebas de bUnit con NUnit 4.** `WaitForAssertion` deja la prueba en rojo aunque el último intento pase, porque NUnit 4 anota cada `Assert.That` fallido aunque se lo atrape. Las pruebas esperan con `WaitForState` y afirman después (`Espera.cs`). Las corridas anteriores a este cambio no están en esta salida.

- **El aviso después de limpiar el almacén no se ve en esta prueba** (paso 14, A y B): Microsoft pide llamar a `NotifyValidationStateChanged` después de limpiar, y el formulario ahora lo hace; pero la prueba nueva (el 422 al lado de la progresiva, y se cambia la progresiva) pasa igual sin esa línea, y aun sin `DataAnnotationsValidator`: el mensaje se va de la pantalla. La prueba no distingue el formulario con la línea del formulario sin ella. Por qué se vuelve a dibujar sin el aviso no se midió (SIN VERIFICAR).
- **La región viva está antes del aviso** (paso 14): el contenedor con `role="alert"` está en el formulario desde el principio, vacío, y el de `role="status"` en la lista, vacío cuando no hay acuse. Con los archivos de antes (C), las pruebas que lo miran fallan.

## Salida completa

### 1. La solución compila

```text
$ dotnet build EJ-N4.11-Alta-Bacheo.slnx
  Determining projects to restore...
  Restored EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj (in 863 ms).
  Restored EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Infrastructure.Tests/EJ-N4.11.Tramos.Infrastructure.Tests.csproj (in 863 ms).
  Restored EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/EJ-N4.11.Tramos.Application.Tests.csproj (in 4 ms).
  Restored EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/EJ-N4.11.Tramos.Domain.Tests.csproj (in 5 ms).
  Restored EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj (in 11 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/EJ-N4.11.Tramos.Panel.csproj (in 2 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/EJ-N4.11.Tramos.Infrastructure.csproj (in 3 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/EJ-N4.11.Tramos.Domain.csproj (in 0.8 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/EJ-N4.11.Tramos.Contracts.csproj (in 0.9 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/EJ-N4.11.Tramos.Application.csproj (in 2 ms).
  Restored EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/EJ-N4.11.Tramos.WebAPI.csproj (in 60 ms).
  EJ-N4.11.Tramos.Domain -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Contracts -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Application -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N4.11.Tramos.Domain.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N4.11.Tramos.Panel -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.11.Tramos.Infrastructure -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Panel.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
  EJ-N4.11.Tramos.Infrastructure.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N4.11.Tramos.WebAPI -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:14.40
[rc=0]
```

### 2. El panel referencia sólo Contracts

```text
$ dotnet list src/EJ-N4.11.Tramos.Panel/EJ-N4.11.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N4.11.Tramos.Contracts/EJ-N4.11.Tramos.Contracts.csproj
[rc=0]
```

### 3. Las pruebas que no piden base ni API

```text
$ dotnet test EJ-N4.11-Alta-Bacheo.slnx --no-build --filter Category\!=Base\&Category\!=Api
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 78 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 78 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.


Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 511 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
```

### 4. Las pruebas del panel: el formulario, la lista con su acuse y la hoja

```text
$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --no-build --filter Category\!=Api --logger console\;verbosity=detailed
… (salida de las 32 pruebas heredadas de EJ-N3.16 y EJ-N4.19 omitida: 32 en verde, 0 en rojo)
  Passed Con_201_la_pantalla_va_a_la_lista_con_el_id_que_dio_el_servidor [336 ms]
  Standard Output Messages:
 POST /api/bacheos {"tramo":"rn99990020","progresivaKm":3.25,"areaM2":1.80}
  Passed Mientras_espera_el_boton_queda_deshabilitado_con_su_rotulo [52 ms]
  Standard Output Messages:
 <button type="submit" class="btn btn--primario" disabled="" aria-busy="true">Guardando…</button>
  Passed Si_la_API_no_responde_no_hay_acuse_y_lo_escrito_queda [5 ms]
  Standard Output Messages:
 No se pudo guardar: el servidor no respondió. Lo escrito sigue aquí; pruebe de nuevo.
  Passed Sin_datos_no_se_llama_a_la_API_y_cada_campo_dice_que_falta [3 ms]
  Standard Output Messages:
 Escriba el código del tramo. | Escriba la progresiva, en km. | Escriba el área, en m².
  Passed Un_400_del_contrato_tambien_va_a_su_campo [9 ms]
  Passed Un_422_del_centro_va_al_campo_que_nombra_y_lo_escrito_queda [19 ms]
  Standard Output Messages:
 POST /api/bacheos {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 <div class="form__row"><label class="form__label" for="progresiva">Progresiva (km)</label>
         <input step="any" type="number" id="progresiva" aria-invalid="true" name="formulario.ProgresivaKm" class="form__input modified invalid" value="13" blazor:onchange="27" blazor:elementreference="">
         <span class="form__hint">Dentro del tramo, con hasta tres decimales.</span>
         <div class="validation-message">El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.</div></div>
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [23 ms]
  Standard Output Messages:
 78 clases usadas; 87 definidas en las hojas
  Passed Ningun_color_literal_fuera_de_los_tokens [5 ms]
  Passed Ningun_componente_escribe_estilos [1 ms]
  Passed Con_el_id_que_esta_en_la_lista_hay_acuse [119 ms]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel
 warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
       Failed to determine the https port for redirect.
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[100]
       Start processing HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[100]
       Sending HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[101]
       Received HTTP response headers after 0.14ms - 200
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[101]
       End processing HTTP request after 0.2617ms - 200
 GET /bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325
   el panel pidió: GET /api/bacheos
   Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.         TramoProgresivaÁreaEstado                 RN99990020                             3,25 km                             1,80 m²                             Detectado
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...
  Passed Con_un_id_que_no_esta_no_hay_acuse [126 ms]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel
 warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
       Failed to determine the https port for redirect.
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[100]
       Start processing HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[100]
       Sending HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[101]
       Received HTTP response headers after 0.0661ms - 200
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[101]
       End processing HTTP request after 0.1082ms - 200
 GET /bacheos?nuevo=00000000-0000-0000-0000-000000000000
   el panel pidió: GET /api/bacheos
   TramoProgresivaÁreaEstado                 RN99990020                             3,25 km                             1,80 m²                             Detectado
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...
  Passed Si_la_API_no_responde_lo_dice_y_no_muestra_una_lista_vacia [384 ms]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel
 warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
       Failed to determine the https port for redirect.
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[100]
       Start processing HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[100]
       Sending HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[104]
       HTTP request failed after 0.1661ms
       System.Net.Http.HttpRequestException: Conexión rechazada (API de prueba apagada).
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[104]
       HTTP request failed after 38.7178ms
       System.Net.Http.HttpRequestException: Conexión rechazada (API de prueba apagada).
 GET /bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325
   el panel pidió: GET /api/bacheos
   No se pudo leer la lista: el servidor no respondió. Reintentar
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...
  Passed Sin_bacheos_el_vacio_dice_que_todavia_no_hay [76 ms]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel
 warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
       Failed to determine the https port for redirect.
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[100]
       Start processing HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[100]
       Sending HTTP request GET http://127.0.0.1:5080/api/bacheos
 info: System.Net.Http.HttpClient.ClienteDeBacheos.ClientHandler[101]
       Received HTTP response headers after 0.1167ms - 200
 info: System.Net.Http.HttpClient.ClienteDeBacheos.LogicalHandler[101]
       End processing HTTP request after 0.1625ms - 200
 GET /bacheos
   el panel pidió: GET /api/bacheos
   Todavía no hay bacheos cargados. Registre el primero con «Nuevo bacheo».
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...

Total tests: 45
Passed: 45
[rc=0]
```

### 5. Con base: el alta del bacheo por la API, con cada código de respuesta

```text
$ dotnet test EJ-N4.11-Alta-Bacheo.slnx --no-build --filter Category=Base --logger console\;verbosity=detailed
… (salida de las 38 pruebas heredadas de EJ-N3.16 y EJ-N4.19 omitida: 38 en verde, 0 en rojo)
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [2 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.80}
 < 201 Created
 < Location: http://localhost/api/bacheos/6e18c0fe-c547-476e-8eda-e193fe15be35

 > GET /api/bacheos/6e18c0fe-c547-476e-8eda-e193fe15be35
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"6e18c0fe-c547-476e-8eda-e193fe15be35","tramo":"RN99990020","progresivaKm":3.250,"areaM2":1.80,"estado":"Detectado"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"6e18c0fe-c547-476e-8eda-e193fe15be35","tramo":"RN99990020","progresivaKm":3.250,"areaM2":1.80,"estado":"Detectado"}]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [1 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"AreaM2":["The AreaM2 field is required."]},"traceId":"00-117be4101b526a3642282e8c710737f7-7d8c8f50f380d308-00"}
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [1 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-633ff9fce17711860b811e0fc1bad746-90cc463d82276d92-00","dato":"progresivaKm"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [702 ms]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":0}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-2922a30fd11c7a1f1f07ef98888b6111-88d92e5d0d23b068-00","dato":"areaM2"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [528 ms]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.234}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo admite hasta dos decimales.","traceId":"00-1abb54e48432d30288549f37598806e2-0e507fd44d84c83a-00","dato":"areaM2"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [275 ms]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":100000}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo no puede pasar de 99999.99 m².","traceId":"00-f1c1c962281940db93e1d9db562603a1-3178c0471cb165d1-00","dato":"areaM2"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [461 ms]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990099","progresivaKm":3.25,"areaM2":1.80}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"No existe el tramo RN99990099.","traceId":"00-d85ea170c444c1bb33fa595535b8859c-4e7d10494ce31633-00","dato":"tramo"}

 > GET /api/bacheos
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []

Total tests: 17
Passed: 17
Total tests: 28
Passed: 28
[rc=0]
```

### 6. La base de la aplicación: dotnet ef database update

```text
$ dotnet ef database update --project src/EJ-N4.11.Tramos.Infrastructure --startup-project src/EJ-N4.11.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (204ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209052518_Inicial'.
Applying migration '20261209052518_Inicial'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Rutas" (
          "Codigo" character varying(6) NOT NULL,
          "Nombre" character varying(100) NOT NULL,
          "ZonaId" integer NOT NULL,
          CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
          CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Tramos" (
          "Id" uuid NOT NULL,
          "Codigo" character varying(10),
          "Superficie" integer NOT NULL,
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
          CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
          CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209052518_Inicial', '10.0.12');
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209054648_Bacheos'.
Applying migration '20261209054648_Bacheos'.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Bacheos" (
          "Id" uuid NOT NULL,
          "TramoId" uuid NOT NULL,
          "ProgresivaKm" numeric(9,3) NOT NULL,
          "AreaM2" numeric(7,2) NOT NULL,
          "Estado" integer NOT NULL,
          CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
          CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209054648_Bacheos', '10.0.12');
Done.
[rc=0]
```

### 7. El conjunto de ejemplo: sembrar.sql

```text
$ psql -U postgres -d tramos -f sembrar.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
COMMIT
[rc=0]
```

### 8. El formulario contra la API de verdad, por loopback (Api__BaseUrl=http://127.0.0.1:5080/)

```text
$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger console\;verbosity=detailed
  Passed El_alta_valida_va_a_la_lista_y_la_lista_del_servidor_la_trae [1 s]
  Standard Output Messages:
 El panel fue a: http://localhost/bacheos?nuevo=10b50fa7-b905-4acd-8192-d9a54e538f73
   BacheoResponse { Id = 0b1c2d3e-0000-4000-8000-000000000325, Tramo = RN99990020, ProgresivaKm = 3.250, AreaM2 = 1.80, Estado = Detectado }
   BacheoResponse { Id = 10b50fa7-b905-4acd-8192-d9a54e538f73, Tramo = RN99990020, ProgresivaKm = 3.750, AreaM2 = 2.40, Estado = Detectado }
  Passed La_progresiva_fuera_del_tramo_la_rechaza_la_API_y_el_mensaje_queda_en_su_campo [67 ms]
  Standard Output Messages:
 Mensaje al lado de la progresiva: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.
  Passed Un_tramo_que_no_existe_lo_rechaza_la_API_y_el_mensaje_queda_en_el_tramo [17 ms]
  Standard Output Messages:
 Mensaje al lado del tramo: No existe el tramo RN99990099.

Total tests: 3
Passed: 3
[rc=0]
```

### 9. La lista de la API después del paso 8

```text
$ curl -s http://127.0.0.1:5080/api/bacheos
[{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":1.80,"estado":"Detectado"},{"id":"10b50fa7-b905-4acd-8192-d9a54e538f73","tramo":"RN99990020","progresivaKm":3.750,"areaM2":2.40,"estado":"Detectado"}][rc=0]
```

### 10. Lo que manda el panel (el HTML de cada página, resumido: cuenta, mensajes, filas y campos)

```text
200 /bacheos
200 /bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325
200 /bacheos/nuevo

pagina_bacheos.html
  cuenta: 2 bacheos
  título: Bacheos en la red
  fila: Tramo | Progresiva | Área | Estado
  fila: RN99990020 | 3,25 km | 1,80 m² | Detectado
  fila: RN99990020 | 3,75 km | 2,40 m² | Detectado

pagina_bacheos_nuevo.html
  título: Nuevo bacheo
  campo #tramo: «Tramo»
  campo #progresiva: «Progresiva (km)»
  campo #area: «Área (m²)»
  botón de envío: «Guardar bacheo»

pagina_bacheos_nuevo_0b1c2d3e-0000-4000-8000-000000000325.html
  cuenta: 2 bacheos
  mensaje: Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.
  título: Bacheos en la red
  fila: Tramo | Progresiva | Área | Estado
  fila: RN99990020 | 3,25 km | 1,80 m² | Detectado
  fila: RN99990020 | 3,75 km | 2,40 m² | Detectado
```

### 11. Falla provocada 1: el dominio sin las reglas de precisión del área

```text
$ diff -u src/EJ-N4.11.Tramos.Domain/Bacheo.cs src/EJ-N4.11.Tramos.Domain/Bacheo.cs
--- original
+++ src/EJ-N4.11.Tramos.Domain/Bacheo.cs
@@ -88,9 +88,5 @@
     {
         if (areaM2 <= 0)
             throw new DomainException("El área del bacheo tiene que ser mayor que cero.", nameof(AreaM2));
-        if (areaM2 > AreaMaximaM2)
-            throw new DomainException("El área del bacheo no puede pasar de 99999.99 m².", nameof(AreaM2));
-        if (decimal.Round(areaM2, DecimalesDelArea) != areaM2)
-            throw new DomainException("El área del bacheo admite hasta dos decimales.", nameof(AreaM2));
     }
 }
```

### 11. (sigue) Las pruebas del alta por la API, con la falla

```text
$ dotnet test tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~AltaDeBacheoTests --logger console\;verbosity=detailed
… (la salida de las otras 5, en verde, omitida)
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [170 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  Created
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [173 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

Total tests: 7
Passed: 5
Failed: 2
[rc=1]
```

Se deshace con `cp` del original.

### 12. Falla provocada 2: el rechazo con dato, mostrado como mensaje general

```text
$ diff -u src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor
--- original
+++ src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor
@@ -96,7 +96,7 @@
                     if (propiedad is null)
                         general = rechazo.Mensaje;
                     else
-                        delServidor.Add(contexto.Field(propiedad.Name), mensajes);
+                        general = rechazo.Mensaje;
                 }
                 if (rechazo.PorCampo.Count == 0)
                     general = rechazo.Mensaje;
```

### 12. (sigue) Las pruebas del formulario, con la falla

```text
$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --no-build --filter FullyQualifiedName~FormularioDeBacheoTests --logger console\;verbosity=detailed
… (la salida de las otras 4, en verde, omitida)
  Failed Un_400_del_contrato_tambien_va_a_su_campo [10 s]
  Error Message:
     Assert.That(actual(), restriccion)
  Expected: property Count equal to 1
  But was:  0
  Failed Un_422_del_centro_va_al_campo_que_nombra_y_lo_escrito_queda [10 s]
  Error Message:
     Assert.That(actual(), restriccion)
  Expected: property Count equal to 1
  But was:  0

Total tests: 6
Passed: 4
Failed: 2
[rc=1]
```

Se deshace con `cp` del original.

### 13. Estado final: todas las pruebas salvo las de la API en marcha

```text
$ dotnet test EJ-N4.11-Alta-Bacheo.slnx --filter Category\!=Api
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Contracts -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Domain -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 53 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N4.11.Tramos.Infrastructure -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Domain.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 90 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N4.11.Tramos.Infrastructure.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 6 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N4.11.Tramos.WebAPI -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.Panel -> EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    30, Skipped:     0, Total:    30, Duration: 9 s - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N4.11.Tramos.Panel.Tests -> EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]
```

### 13. (sigue) La copia, igual al original

```text
$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo .
[rc=0]
```

### 14. Segunda corrida: el aviso a la pantalla y las regiones vivas

Sobre una copia de la carpeta (el repo montado en sólo lectura). Del registro del anfitrión de pruebas se quitaron las líneas repetidas (las llaves de protección de datos, el arranque, las trazas de la API caída y las de `HttpClient`). La salida detallada del primer `dotnet test` va recortada a sus últimas 80 líneas: las 11 pruebas son las 7 del formulario (con la nueva) y las 4 de la lista. En C, el filtro deja ver qué pruebas fallan, no sus mensajes.

````text
2026-12-09T13:20:15+00:00
### EJ-N4.11. El aviso a la pantalla y las regiones vivas
$ dotnet build EJ-N4.11-Alta-Bacheo.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:20.23
[rc=0]

$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --no-build --filter 'Category!=Api&(FullyQualifiedName~FormularioDeBacheoTests|FullyQualifiedName~ListaDeBacheosTests)' --logger "console;verbosity=detailed" 2>&1 | grep -vE '^\s*$|Microsoft.Hosting|Content root|Hosting environment|info: |warn: ' | tail -n 80
GET /bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325
  el panel pidió: GET /api/bacheos
  No se pudo leer la lista: el servidor no respondió. Reintentar
GET /bacheos
  el panel pidió: GET /api/bacheos
  Todavía no hay bacheos cargados. Registre el primero con «Nuevo bacheo».
  Passed Con_un_id_que_no_esta_no_hay_acuse [260 ms]
 GET /bacheos?nuevo=00000000-0000-0000-0000-000000000000
   el panel pidió: GET /api/bacheos
   TramoProgresivaÁreaEstado                 RN99990020                             3,25 km                             1,80 m²                             Detectado
  Passed Si_la_API_no_responde_lo_dice_y_no_muestra_una_lista_vacia [205 ms]
 GET /bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325
   el panel pidió: GET /api/bacheos
   No se pudo leer la lista: el servidor no respondió. Reintentar
  Passed Sin_bacheos_el_vacio_dice_que_todavia_no_hay [109 ms]
 GET /bacheos
   el panel pidió: GET /api/bacheos
   Todavía no hay bacheos cargados. Registre el primero con «Nuevo bacheo».
Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 2.9638 Seconds
[rc=0]

#### Falla provocada A: sin la línea del aviso (el validador de anotaciones sigue)
$ diff -u /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor
--- /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor	2026-12-09 13:02:16.066356049 +0000
+++ src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor	2026-12-09 13:20:39.833588519 +0000
@@ -74,7 +74,6 @@
         contexto.OnFieldChanged += (_, e) =>
         {
             delServidor.Clear(e.FieldIdentifier);
-            contexto.NotifyValidationStateChanged();
         };
     }
 
[rc=1]

$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~El_mensaje_del_servidor_se_borra' --logger "console;verbosity=detailed" 2>&1 | grep -E 'después|Passed|Failed|Total|Expected|But was|Assert' | tail -n 20
después del 422: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.
después de cambiar la progresiva: []
  Passed El_mensaje_del_servidor_se_borra_cuando_se_cambia_su_campo [604 ms]
 después del 422: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.
 después de cambiar la progresiva: []
Total tests: 1
     Passed: 1
 Total time: 1.4998 Seconds
[rc=0]

#### Falla provocada B: sin la línea del aviso y sin DataAnnotationsValidator
$ diff -u /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor
--- /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor	2026-12-09 13:02:16.066356049 +0000
+++ src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor	2026-12-09 13:20:45.105796320 +0000
@@ -6,7 +6,6 @@
    del otro lado de la API, y lo que responde se muestra al lado del campo que nombra. *@
 <EditForm EditContext="contexto" OnValidSubmit="GuardarAsync" class="form panel">
     @* El formulario sólo anticipa que no falte nada. Las reglas del bacheo las decide el centro, del otro lado de la API. *@
-    <DataAnnotationsValidator />
 
     <div class="form__row">
         <label class="form__label" for="tramo">Tramo</label>
@@ -74,7 +73,6 @@
         contexto.OnFieldChanged += (_, e) =>
         {
             delServidor.Clear(e.FieldIdentifier);
-            contexto.NotifyValidationStateChanged();
         };
     }
 
[rc=1]

$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~El_mensaje_del_servidor_se_borra' --logger "console;verbosity=detailed" 2>&1 | grep -E 'después|Passed|Failed|Total|Expected|But was|Assert' | tail -n 20
después del 422: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.
después de cambiar la progresiva: []
  Passed El_mensaje_del_servidor_se_borra_cuando_se_cambia_su_campo [697 ms]
 después del 422: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.
 después de cambiar la progresiva: []
Total tests: 1
     Passed: 1
 Total time: 1.5589 Seconds
[rc=0]

#### Falla provocada C: el formulario y la lista como estaban antes (HEAD), con las pruebas nuevas
$ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --filter 'Category!=Api&(FullyQualifiedName~FormularioDeBacheoTests|FullyQualifiedName~ListaDeBacheosTests)' 2>&1 | grep -E '^\s+(Failed|Passed) |región viva|Expected|But was|Total|Failed!|Passed!' | tail -n 30
  Failed Si_la_API_no_responde_no_hay_acuse_y_lo_escrito_queda [10 s]
  Expected: property Count equal to 1
  But was:  0
  Failed Un_422_del_centro_va_al_campo_que_nombra_y_lo_escrito_queda [12 ms]
  Failed Con_el_id_que_esta_en_la_lista_hay_acuse [411 ms]
  Failed Con_un_id_que_no_esta_no_hay_acuse [116 ms]
Failed!  - Failed:     4, Passed:     7, Skipped:     0, Total:    11, Duration: 11 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

#### Estado final, sin la categoría Api
$ dotnet test EJ-N4.11-Alta-Bacheo.slnx --filter 'Category!=Api' 2>&1 | grep -E 'Passed!|Failed!|error' | tail -n 10
Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 48 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 66 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 7 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    30, Skipped:     0, Total:    30, Duration: 9 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    46, Skipped:     0, Total:    46, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ diff -r -q --exclude=bin --exclude=obj /rg/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo . && echo iguales
iguales
[rc=0]

2026-12-09T13:21:33+00:00
````
