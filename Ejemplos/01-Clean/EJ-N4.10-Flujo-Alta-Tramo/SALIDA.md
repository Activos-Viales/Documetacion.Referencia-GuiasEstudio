# EJ-N4.10 · Salida

El alta de un tramo desde el panel, rama por rama: sin API (con un manejador falso) y contra la API de verdad, que corre aparte sobre PostgreSQL. Cada prueba imprime lo que ve la persona: el estado, el aviso, cada campo con su valor y su mensaje, y el botón.

## Qué se corrió

- **Fecha:** 2026-12-09, de 10:32:51 a 10:35:47 (hora de Argentina; 13:32:51 a 13:35:47 UTC, como la muestra el contenedor). Reemplaza la corrida de las 07:49, después de tres cambios: la región del aviso está siempre en la página, vacía cuando no hay aviso; el manejador de `OnFieldChanged` llama a `NotifyValidationStateChanged`; y en la prueba de los cuatro 422 sin API, el código tipeado es el que nombra el mensaje.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el que fija `global.json`) y `postgis/postgis:18-3.7`, con `/var/lib/postgresql` en memoria (`--tmpfs`). Los digest, leídos con `docker image inspect` el 2026-12-09: `postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` y `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. Una corrida anterior del mismo día, con la base en un volumen, se descartó: en el paso 13, con el equipo muy cargado, un `DROP DATABASE` de las pruebas se canceló a los 30 s esperando al disco, la base quedó inválida y las pruebas con base fallaron al conectarse. Los pasos 1 a 12 habían dado lo mismo que aquí.
- **Cómo:** dos contenedores en la misma red. La base escucha en `127.0.0.1:5432` y el SDK se une a su red (`--network container:<base>`), así que la base, la API (`127.0.0.1:5071`) y el panel (`127.0.0.1:5081`) se hablan por loopback, sin publicar puertos. El SDK espera a que la base acepte conexiones en el puerto 5432 y anota la hora (paso 5). Dentro del SDK, el repo está montado en sólo lectura en `/rg`, y las órdenes corren sobre una copia (`/tmp/w`, con `global.json`, `Directory.Packages.props` y `.config` de la raíz); el último paso compara la copia con el original.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben dentro del SDK, desde la carpeta del ejemplo):

```bash
docker run --rm --name tramos-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:tramos-pg -v "$PWD":/rg:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# adentro:
export BASE="Host=127.0.0.1;Port=5432;Username=postgres;Password=guias"
```

- **Las bases:** `tramos` es la de la API (la siembra la semilla); `pruebas` y `pruebas_api` son las de las pruebas de Infrastructure y de la API, que se borran y se migran solas.
- **Sin navegador:** la imagen no trae ninguno. Lo que se mira es el HTML que manda el servidor (paso 10) y el que dibuja bUnit cuando se carga el formulario y se envía (pasos 4, 9, 11 y 12).
- **`[rc=…]`** es el código de salida de la orden, o del último programa del tubo cuando la orden filtra con `grep` o `tail`: en las fallas provocadas sale 0 aunque las pruebas fallen. Lo que cuenta es el resumen de la prueba («Failed: 4»).

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 avisos, 0 errores |
| 2 | Referencias del panel | sólo `Contracts` |
| 3 | Pruebas sin base | 123 en verde (45 de dominio, 10 de aplicación, 17 de infraestructura, 51 del panel, 2 de la API) |
| 4 | El flujo sin API, `FlujoDelAltaTests` | 15 en verde: vacío, enviando, éxito, cuatro 422, el 400, corregir el campo, 403 y 401, sin respuesta, 503 y 500, cargar otro |
| 5 y 6 | La base y la semilla | migraciones `Inicial` y `Bacheos`; 2 zonas, 3 rutas y 2 tramos |
| 7 | La API, `RechazoPorCampoTests` | 10 en verde: cada 422 y cada 400 nombran su campo en `errors` |
| 8 | La API aparte, y un 422 con `curl` | `{"errors":{"Codigo":["La ruta RN1234 no existe."]}}`, además de `title`, `detail` y `status` |
| 9 | La pantalla contra la API, `AltaContraLaApiTests` | 7 en verde |
| 10 | El panel corre | `/tramos` lleva a `tramos/nuevo`; `/tramos/nuevo` da 200 con `data-estado="Vacio"`, la región del aviso vacía (`<div role="alert" aria-atomic="true"></div>`), los cuatro campos y «Guardar» |
| 11 | **Falla 1:** se borra `case HttpStatusCode.UnprocessableEntity:` | 4 de 4 fallan sin API y 1 de 1 contra la API: el 422 cae en `ErrorInesperado` («respuesta 422») y ningún campo queda marcado |
| 12 | **Falla 2:** se borra la guarda de `Enviando` | falla: dos `POST` en vez de uno, aunque el botón está deshabilitado |
| 13 | Estado final, con base y con la API | 180 en verde (58 del panel, 34 de infraestructura, 45 de dominio, 10 de aplicación, 33 de la API); la copia, igual al original |

## Lo que sirve a quien escribe

- **El 422 en el campo, medido de punta a punta.** La regla la rompe el dominio o el caso de uso; la API la publica en `errors` bajo el nombre del campo (paso 8); el panel pone el texto debajo de ese campo, marca el campo y deja lo tipeado (paso 9). Sin la línea del 422 en `ClienteDeTramos`, la misma respuesta se vuelve «No se pudo guardar por un error del servicio de tramos (respuesta 422)…»: el error genérico que el tema pide evitar (paso 11).
- **El 400 de la superficie trae dos mensajes en inglés** («The Superficie field is required.» y «…does not equal any of the values specified in AllowedValuesAttribute.», paso 7): el panel no los muestra y pone «Elegí la superficie: pavimentada o no pavimentada.» (pasos 4 y 9).
- **El acuse sale del resultado:** «Tramo RN99990040 guardado.» aparece sólo con el 201, y los datos que se muestran son los que la API devuelve al leer la ubicación del 201 (`GET /api/tramos/{id}`), no los tipeados: con `rn99990040` tipeado, el aviso dice `RN99990040` (paso 4).
- **Deshabilitar el botón no alcanza:** con la guarda borrada, el botón sigue deshabilitado y el segundo envío del formulario manda un segundo `POST` (paso 12). La guarda está en el código, no en el marcado.
- **Volver a sembrar con la API corriendo dio un 500** en una corrida anterior a esta (el alta válida, con la API arrancada antes de la semilla). La causa probable es que la semilla borra la base y corta la conexión que la API guardaba: no se midió (SIN VERIFICAR). Aquí el paso 13 para la API antes de sembrar, y las 7 pasan.
- **Lo que no se ve aquí** (SIN VERIFICAR): el foco, el anuncio del aviso por un lector de pantalla y el aspecto de los avisos, que piden navegador; el circuito cortado durante `Enviando` (`FLU-ALTA-TRAMO.md`, «Lo que este flujo no decide»).

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con `[rc=…]`; los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin. Las órdenes que arrancan la API y el panel en segundo plano (pasos 8, 10 y 13) no se imprimen: son las de `README.md`, con `--no-build`.

````text
2026-12-09T13:32:51+00:00
### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila la solución: las seis capas, el panel con el alta, la semilla y las pruebas
$ dotnet build EJ-N4.10-Flujo-Alta-Tramo.slnx 2>&1 | tail -n 5
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:01:55.01
[rc=0]

### 2. El panel sigue nombrando sólo Contracts
$ dotnet list src/EJ-N4.10.Tramos.Panel/EJ-N4.10.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N4.10.Tramos.Contracts/EJ-N4.10.Tramos.Contracts.csproj
[rc=0]

### 3. Las pruebas sin base
$ dotnet test EJ-N4.10-Flujo-Alta-Tramo.slnx --no-build --filter "Category!=Base" 2>&1 | grep -E "^(Passed|Failed)!"
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 25 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 583 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    51, Skipped:     0, Total:    51, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 230 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 4. El flujo del alta, estado por estado, sin API (con lo que ve la persona en cada prueba)
$ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~FlujoDelAlta" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File"
/tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 15 of 15 NUnit test cases using Current Discovery mode, Non-Explicit run
después de corregir el código:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después de «Cargar otro tramo»:
  estado: Vacio
  codigo = «»
  superficie = «»
  origen = «»
  destino = «»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
mientras la API no contesta:
  estado: Enviando
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardando…» (deshabilitado)
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
cuando contesta 201:
  estado: Exito
  aviso (alerta alerta--exito): Tramo RN99990040 guardado.
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
después del 201:
  estado: Exito
  aviso (alerta alerta--exito): Tramo RN99990040 guardado.
  pedido: POST /api/tramos {"codigo":"rn99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
  datos: RN99990040 | Pavimentada | 20 km | 31,5 km
después del 403:
  estado: SinPermiso
  aviso (alerta alerta--error): No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 401:
  estado: SinPermiso
  aviso (alerta alerta--error): No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
sin respuesta de la API:
  estado: Indisponible
  aviso (alerta alerta--aviso): No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 400:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040»
  superficie = «» [marcado] -> Elegí la superficie: pavimentada o no pavimentada.
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 422 (Codigo):
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN12340010» [marcado] -> La ruta RN1234 no existe.
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Al_cambiar_el_campo_marcado_su_mensaje_se_va [348 ms]
  Standard Output Messages:
 después de corregir el código:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Cargar_otro_vuelve_al_formulario_vacio [22 ms]
  Standard Output Messages:
 después de «Cargar otro tramo»:
   estado: Vacio
   codigo = «»
   superficie = «»
   origen = «»
   destino = «»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
  Passed Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido [16 ms]
  Standard Output Messages:
 mientras la API no contesta:
   estado: Enviando
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardando…» (deshabilitado)
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 cuando contesta 201:
   estado: Exito
   aviso (alerta alerta--exito): Tramo RN99990040 guardado.
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
  Passed Exito_201_dice_Tramo_guardado_y_muestra_el_tramo_que_publica_la_API [15 ms]
  Standard Output Messages:
 después del 201:
   estado: Exito
   aviso (alerta alerta--exito): Tramo RN99990040 guardado.
   pedido: POST /api/tramos {"codigo":"rn99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   pedido: GET /api/tramos/6f1c2b8e-0000-4000-8000-000000000040
   datos: RN99990040 | Pavimentada | 20 km | 31,5 km
  Passed Sin_permiso_dice_quien_lo_da(Forbidden) [5 ms]
  Standard Output Messages:
 después del 403:
   estado: SinPermiso
   aviso (alerta alerta--error): No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Sin_permiso_dice_quien_lo_da(Unauthorized) [8 ms]
  Standard Output Messages:
 después del 401:
   estado: SinPermiso
   aviso (alerta alerta--error): No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Sin_respuesta_indisponible_lo_cargado_queda_y_se_puede_volver_a_guardar [6 ms]
  Standard Output Messages:
 sin respuesta de la API:
   estado: Indisponible
   aviso (alerta alerta--aviso): No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_400_por_la_superficie_que_falta_pone_el_texto_del_panel_no_el_del_framework [11 ms]
  Standard Output Messages:
 después del 400:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040»
   superficie = «» [marcado] -> Elegí la superficie: pavimentada o no pavimentada.
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("Codigo","codigo","RN12340010","La ruta RN1234 no existe.") [5 ms]
  Standard Output Messages:
 después del 422 (Codigo):
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN12340010» [marcado] -> La ruta RN1234 no existe.
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 422 (Codigo):
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040» [marcado] -> Ya existe un tramo con el código RN99990040.
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 422 (ProgresivaOrigenKm):
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20» [marcado] -> La progresiva de origen no puede pasar de 999999.999 km.
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 422 (ProgresivaDestinoKm):
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5» [marcado] -> La progresiva de destino tiene que ser mayor que la de origen.
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 503:
  estado: Indisponible
  aviso (alerta alerta--aviso): No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
después del 500:
  estado: ErrorInesperado
  aviso (alerta alerta--error): No se pudo guardar por un error del servicio de tramos (respuesta 500). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
al abrir:
  estado: Vacio
  codigo = «»
  superficie = «»
  origen = «»
  destino = «»
  botón: «Guardar»
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("Codigo","codigo","RN99990040","Ya existe un tramo con el código RN99990040.") [11 ms]
  Standard Output Messages:
 después del 422 (Codigo):
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040» [marcado] -> Ya existe un tramo con el código RN99990040.
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("ProgresivaOrigenKm","origen","RN99990040","La progresiva de origen no puede pasar de 999999.999 km.") [5 ms]
  Standard Output Messages:
 después del 422 (ProgresivaOrigenKm):
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20» [marcado] -> La progresiva de origen no puede pasar de 999999.999 km.
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("ProgresivaDestinoKm","destino","RN99990040","La progresiva de destino tiene que ser mayor que la de origen.") [4 ms]
  Standard Output Messages:
 después del 422 (ProgresivaDestinoKm):
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5» [marcado] -> La progresiva de destino tiene que ser mayor que la de origen.
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_5xx_es_indisponible_o_inesperado(ServiceUnavailable,"Indisponible") [5 ms]
  Standard Output Messages:
 después del 503:
   estado: Indisponible
   aviso (alerta alerta--aviso): No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Un_5xx_es_indisponible_o_inesperado(InternalServerError,"ErrorInesperado") [5 ms]
  Standard Output Messages:
 después del 500:
   estado: ErrorInesperado
   aviso (alerta alerta--error): No se pudo guardar por un error del servicio de tramos (respuesta 500). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Passed Vacio_el_formulario_sin_avisos_y_Guardar_habilitado [1 ms]
  Standard Output Messages:
 al abrir:
   estado: Vacio
   codigo = «»
   superficie = «»
   origen = «»
   destino = «»
   botón: «Guardar»
Test Run Successful.
Total tests: 15
     Passed: 15
 Total time: 0.9780 Seconds
[rc=0]

### 5. La base: PostgreSQL con PostGIS, en otro contenedor que comparte la red (127.0.0.1:5432)
$ until (echo > /dev/tcp/127.0.0.1/5432) 2>/dev/null; do sleep 1; done; date -u +%Y-%m-%dT%H:%M:%S+00:00
2026-12-09T13:34:55+00:00
[rc=0]

### 6. La semilla: la base de la API, migrada y con el conjunto de ejemplo del caso
$ ConnectionStrings__Tramos="$BASE;Database=tramos" dotnet run --no-build --project tests/EJ-N4.10.Tramos.Semilla 2>&1 | grep -v "^warn\|^info\|^      "
Base «tramos»: migraciones 20261209052518_Inicial, 20261209054648_Bacheos.
Sembrado: 2 zonas, 3 rutas y 2 tramos.
[rc=0]

### 7. La API: cada rechazo nombra su campo en errors (422 de una regla, 400 del contrato)
$ ConnectionStrings__TramosPruebas="$BASE;Database=pruebas" dotnet test tests/EJ-N4.10.Tramos.WebAPI.Tests/EJ-N4.10.Tramos.WebAPI.Tests.csproj --no-build --filter "FullyQualifiedName~RechazoPorCampo" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File"
/tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","errors":{"Codigo":["La ruta RN1234 no existe."]},"traceId":"00-531d0ff6ce0f32ba2ff2af4fa9867cfd-f6a29e4fffbc2ced-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN12340010\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}",422,"Codigo") [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","errors":{"Codigo":["La ruta RN1234 no existe."]},"traceId":"00-531d0ff6ce0f32ba2ff2af4fa9867cfd-f6a29e4fffbc2ced-00"}
> POST /api/tramos
> {"codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990020.","errors":{"Codigo":["Ya existe un tramo con el código RN99990020."]},"traceId":"00-68058c25fc82beb5a70386467e1a31c7-c67b9d6e7a60ff29-00"}
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","errors":{"Codigo":["El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020)."]},"traceId":"00-193471191bf695b635423fd85052979b-baf6cfe3fb38075e-00"}
> POST /api/tramos
> {"superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","errors":{"Codigo":["El código de tramo es obligatorio."]},"traceId":"00-6e28dcdf7e80705384dd96c0b6872c4f-c034bb91285311b2-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":-0.5,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de origen no puede ser negativa.","errors":{"ProgresivaOrigenKm":["La progresiva de origen no puede ser negativa."]},"traceId":"00-9fbdde24568078e820b1cc8a344128ea-f9c8332b95f4826a-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":1000000,"progresivaDestinoKm":1000001}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de origen no puede pasar de 999999.999 km.","errors":{"ProgresivaOrigenKm":["La progresiva de origen no puede pasar de 999999.999 km."]},"traceId":"00-23057dcc17620824c717f216c1a8f5fe-e4c6db4cf66e3a62-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.3456}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","errors":{"ProgresivaDestinoKm":["La progresiva de destino admite hasta tres decimales: un metro."]},"traceId":"00-bb2ea1b4ce9f63a001353c8adee6539f-4f321f2af8cbf0f5-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":20}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","errors":{"ProgresivaDestinoKm":["La progresiva de destino tiene que ser mayor que la de origen."]},"traceId":"00-90d3146b07eaeb064743d30c30de511c-65820342d1161ced-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-9cd0c1348ecc26015284c54c0e14146e-b7e10f75f44f5350-00"}
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-8ff8190ec0f374d8c0ce1ccfb0475e46-787cd7a095afde59-00"}
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990020\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}",422,"Codigo") [164 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990020.","errors":{"Codigo":["Ya existe un tramo con el código RN99990020."]},"traceId":"00-68058c25fc82beb5a70386467e1a31c7-c67b9d6e7a60ff29-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RX12\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}",422,"Codigo") [60 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","errors":{"Codigo":["El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020)."]},"traceId":"00-193471191bf695b635423fd85052979b-baf6cfe3fb38075e-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}",422,"Codigo") [44 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","errors":{"Codigo":["El código de tramo es obligatorio."]},"traceId":"00-6e28dcdf7e80705384dd96c0b6872c4f-c034bb91285311b2-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":-0.5,\"progresivaDestinoKm\":5}",422,"ProgresivaOrigenKm") [50 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":-0.5,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de origen no puede ser negativa.","errors":{"ProgresivaOrigenKm":["La progresiva de origen no puede ser negativa."]},"traceId":"00-9fbdde24568078e820b1cc8a344128ea-f9c8332b95f4826a-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":1000000,\"progresivaDestinoKm\":1000001}",422,"ProgresivaOrigenKm") [53 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":1000000,"progresivaDestinoKm":1000001}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de origen no puede pasar de 999999.999 km.","errors":{"ProgresivaOrigenKm":["La progresiva de origen no puede pasar de 999999.999 km."]},"traceId":"00-23057dcc17620824c717f216c1a8f5fe-e4c6db4cf66e3a62-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":12.3456}",422,"ProgresivaDestinoKm") [46 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.3456}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","errors":{"ProgresivaDestinoKm":["La progresiva de destino admite hasta tres decimales: un metro."]},"traceId":"00-bb2ea1b4ce9f63a001353c8adee6539f-4f321f2af8cbf0f5-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":20}",422,"ProgresivaDestinoKm") [61 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":20}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","errors":{"ProgresivaDestinoKm":["La progresiva de destino tiene que ser mayor que la de origen."]},"traceId":"00-90d3146b07eaeb064743d30c30de511c-65820342d1161ced-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":null,\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}",400,"Superficie") [92 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-9cd0c1348ecc26015284c54c0e14146e-b7e10f75f44f5350-00"}
  Passed El_rechazo_nombra_el_campo_en_errors("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}",400,"ProgresivaDestinoKm") [63 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-8ff8190ec0f374d8c0ce1ccfb0475e46-787cd7a095afde59-00"}
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 2.3937 Seconds
[rc=0]

### 8. La API corre aparte, en 127.0.0.1:5071, sobre la base sembrada
$ curl -s http://127.0.0.1:5071/capas
["Domain","Application","Infrastructure","Contracts"][rc=0]

$ curl -s -i -X POST http://127.0.0.1:5071/api/tramos -H "Content-Type: application/json" -d "{\"codigo\":\"RN12340010\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}"
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 13:35:02 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","errors":{"Codigo":["La ruta RN1234 no existe."]},"traceId":"00-af4a1ade295b1eac70ee72c9e8f50633-9628a8a141981e47-00"}[rc=0]

### 9. La pantalla de alta contra la API, por loopback
$ Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~AltaContraLaApi" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File"
/tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
alta de «RN99990040», «Pavimentada», de «20» a «31.5»:
  estado: Exito
  aviso (alerta alerta--exito): Tramo RN99990040 guardado.
alta de «RN99990040», «Pavimentada», de «20» a «31.5»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040» [marcado] -> Ya existe un tramo con el código RN99990040.
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardar»
alta de «RN12340010», «Pavimentada», de «0» a «5»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN12340010» [marcado] -> La ruta RN1234 no existe.
  superficie = «Pavimentada»
  origen = «0»
  destino = «5»
  botón: «Guardar»
alta de «RX12», «Pavimentada», de «0» a «5»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RX12» [marcado] -> El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
  superficie = «Pavimentada»
  origen = «0»
  destino = «5»
  botón: «Guardar»
alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990050»
  superficie = «NoPavimentada»
  origen = «31.5»
  destino = «31.5» [marcado] -> La progresiva de destino tiene que ser mayor que la de origen.
  botón: «Guardar»
alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990050»
  superficie = «NoPavimentada»
  origen = «1000000» [marcado] -> La progresiva de origen no puede pasar de 999999.999 km.
  destino = «1000001»
  botón: «Guardar»
alta de «RN99990050», «», de «31.5» a «40»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990050»
  superficie = «» [marcado] -> Elegí la superficie: pavimentada o no pavimentada.
  origen = «31.5»
  destino = «40»
  botón: «Guardar»
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Alta_valida_la_API_la_guarda_y_la_pantalla_muestra_lo_que_publico [593 ms]
  Standard Output Messages:
 alta de «RN99990040», «Pavimentada», de «20» a «31.5»:
   estado: Exito
   aviso (alerta alerta--exito): Tramo RN99990040 guardado.
  Passed El_mismo_codigo_otra_vez_el_mensaje_va_debajo_del_codigo [40 ms]
  Standard Output Messages:
 alta de «RN99990040», «Pavimentada», de «20» a «31.5»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990040» [marcado] -> Ya existe un tramo con el código RN99990040.
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardar»
  Passed Una_ruta_que_no_existe_el_mensaje_va_debajo_del_codigo [22 ms]
  Standard Output Messages:
 alta de «RN12340010», «Pavimentada», de «0» a «5»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN12340010» [marcado] -> La ruta RN1234 no existe.
   superficie = «Pavimentada»
   origen = «0»
   destino = «5»
   botón: «Guardar»
  Passed Un_codigo_con_otro_formato_el_mensaje_dice_el_formato_esperado [12 ms]
  Standard Output Messages:
 alta de «RX12», «Pavimentada», de «0» a «5»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RX12» [marcado] -> El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
   superficie = «Pavimentada»
   origen = «0»
   destino = «5»
   botón: «Guardar»
  Passed Destino_igual_al_origen_el_mensaje_va_debajo_del_destino [17 ms]
  Standard Output Messages:
 alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990050»
   superficie = «NoPavimentada»
   origen = «31.5»
   destino = «31.5» [marcado] -> La progresiva de destino tiene que ser mayor que la de origen.
   botón: «Guardar»
  Passed Una_progresiva_fuera_del_diccionario_el_mensaje_va_debajo_del_origen [13 ms]
  Standard Output Messages:
 alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990050»
   superficie = «NoPavimentada»
   origen = «1000000» [marcado] -> La progresiva de origen no puede pasar de 999999.999 km.
   destino = «1000001»
   botón: «Guardar»
  Passed Sin_superficie_la_API_responde_400_y_el_panel_pone_su_texto [20 ms]
  Standard Output Messages:
 alta de «RN99990050», «», de «31.5» a «40»:
   estado: ErrorDeEntrada
   aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
   codigo = «RN99990050»
   superficie = «» [marcado] -> Elegí la superficie: pavimentada o no pavimentada.
   origen = «31.5»
   destino = «40»
   botón: «Guardar»
Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 1.2641 Seconds
[rc=0]

### 10. El panel corre, en 127.0.0.1:5081: /tramos lleva a /tramos/nuevo, que llega con el formulario vacío y la región del aviso ya puesta
$ curl -s http://127.0.0.1:5081/tramos | grep -o "<a class=\"btn btn--primario\"[^>]*>[^<]*</a>"
<a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>
[rc=0]

$ curl -s -o /tmp/nuevo.html -w "%{http_code}\n" http://127.0.0.1:5081/tramos/nuevo; grep -o "data-estado=\"[A-Za-z]*\"\|<div[^>]*role=\"alert\"[^>]*></div>\|<label[^>]*>[^<]*</label>\|<button type=\"submit\"[^>]*>\|<option value=\"[^\"]*\">[^<]*</option>" /tmp/nuevo.html
200
data-estado="Vacio"
<div role="alert" aria-atomic="true"></div>
<label class="form__label" for="codigo">Código</label>
<label class="form__label" for="superficie">Superficie</label>
<option value="Pavimentada">Pavimentada</option>
<option value="NoPavimentada">No pavimentada</option>
<label class="form__label" for="origen">Progresiva de origen (km)</label>
<label class="form__label" for="destino">Progresiva de destino (km)</label>
<button type="submit" class="btn btn--primario" aria-busy="false">
[rc=0]

### 11. Falla provocada 1: el panel trata el 422 como cualquier error (no lo distingue del 500)
$ sed -i "/case HttpStatusCode.UnprocessableEntity:/d" src/EJ-N4.10.Tramos.Panel/Alta/ClienteDeTramos.cs
[rc=0]

$ diff /tmp/ClienteDeTramos.cs src/EJ-N4.10.Tramos.Panel/Alta/ClienteDeTramos.cs
44d43
<                 case HttpStatusCode.UnprocessableEntity:
[rc=1]

$ dotnet build tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj 2>&1 | grep -E "Warn|Error" | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Un_422" --logger "console;verbosity=normal" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- End"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("Codigo","codigo","RN12340010","La ruta RN1234 no existe.") [359 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
  ----------------^
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.FlujoDelAltaTests.Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda(String campo, String id, String codigo, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/FlujoDelAltaTests.cs:line 120
  Failed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("Codigo","codigo","RN99990040","Ya existe un tramo con el código RN99990040.") [18 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
  ----------------^
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.FlujoDelAltaTests.Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda(String campo, String id, String codigo, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/FlujoDelAltaTests.cs:line 120
  Failed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("ProgresivaOrigenKm","origen","RN99990040","La progresiva de origen no puede pasar de 999999.999 km.") [7 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
  ----------------^
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.FlujoDelAltaTests.Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda(String campo, String id, String codigo, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/FlujoDelAltaTests.cs:line 120
  Failed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("ProgresivaDestinoKm","destino","RN99990040","La progresiva de destino tiene que ser mayor que la de origen.") [12 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
  ----------------^
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.FlujoDelAltaTests.Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda(String campo, String id, String codigo, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/FlujoDelAltaTests.cs:line 120
Test Run Failed.
Total tests: 4
     Failed: 4
 Total time: 0.8561 Seconds
[rc=0]

$ Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Una_ruta_que_no_existe" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- End"
/tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
alta de «RN12340010», «Pavimentada», de «0» a «5»:
  estado: ErrorInesperado
  aviso (alerta alerta--error): No se pudo guardar por un error del servicio de tramos (respuesta 422). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.
  codigo = «RN12340010»
  superficie = «Pavimentada»
  origen = «0»
  destino = «5»
  botón: «Guardar»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Una_ruta_que_no_existe_el_mensaje_va_debajo_del_codigo [358 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo(esperado))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
  ----------------^
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.AltaContraLaApiTests.Intentar(String codigo, String superficie, String origen, String destino, String esperado) in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/AltaContraLaApiTests.cs:line 57
  Standard Output Messages:
 alta de «RN12340010», «Pavimentada», de «0» a «5»:
   estado: ErrorInesperado
   aviso (alerta alerta--error): No se pudo guardar por un error del servicio de tramos (respuesta 422). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.
   codigo = «RN12340010»
   superficie = «Pavimentada»
   origen = «0»
   destino = «5»
   botón: «Guardar»
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.8899 Seconds
[rc=0]

$ cp /tmp/ClienteDeTramos.cs src/EJ-N4.10.Tramos.Panel/Alta/ClienteDeTramos.cs
[rc=0]

### 12. Falla provocada 2: sin la guarda de Enviando, un segundo envío manda un segundo pedido
$ sed -i "/if (estado == EstadoDelAlta.Enviando) return;/d" src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

$ diff /tmp/AltaDeTramo.razor src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor
125d124
<         if (estado == EstadoDelAlta.Enviando) return;   // un segundo clic no manda un segundo pedido
[rc=1]

$ dotnet build tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj 2>&1 | grep -E "Warn|Error" | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Enviando" --logger "console;verbosity=normal" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- End"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
mientras la API no contesta:
  estado: Enviando
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardando…» (deshabilitado)
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido [373 ms]
  Error Message:
     un solo POST
Assert.That(manejador.Pedidos, Has.Count.EqualTo(1))
  Expected: property Count equal to 1
  But was:  2
  Stack Trace:
1)    at Tramos.Panel.Tests.Alta.FlujoDelAltaTests.Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido() in /tmp/w/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/FlujoDelAltaTests.cs:line 77
  Standard Output Messages:
 mientras la API no contesta:
   estado: Enviando
   codigo = «RN99990040»
   superficie = «Pavimentada»
   origen = «20»
   destino = «31.5»
   botón: «Guardando…» (deshabilitado)
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.9058 Seconds
[rc=0]

$ cp /tmp/AltaDeTramo.razor src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 13. Estado final: con la API parada, la base sembrada otra vez; la API de nuevo y todas las pruebas, con base y con la API
$ ConnectionStrings__Tramos="$BASE;Database=tramos" dotnet run --project tests/EJ-N4.10.Tramos.Semilla 2>&1 | grep -v "^warn\|^info\|^      " | tail -n 2
Base «tramos»: migraciones 20261209052518_Inicial, 20261209054648_Bacheos.
Sembrado: 2 zonas, 3 rutas y 2 tramos.
[rc=0]

$ ConnectionStrings__TramosPruebas="$BASE;Database=pruebas" Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test EJ-N4.10-Flujo-Alta-Tramo.slnx 2>&1 | grep -E "^(Passed|Failed|Skipped)!|^\s+Failed |error"
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 70 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 21 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    58, Skipped:     0, Total:    58, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 3 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

$ diff -r -x bin -x obj /rg/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo . && echo "la copia quedó igual al original"
la copia quedó igual al original
[rc=0]

2026-12-09T13:35:47+00:00
````
