# EJ-N4.14 · Salida

Los dos requisitos de accesibilidad del alta de un tramo, comprobados sin API y contra la API de verdad, y una falla provocada para cada uno. Cada prueba imprime lo que miró: qué elementos tienen un manejador de evento, y qué atributos y textos lleva el campo rechazado.

La prueba con un usuario de carga (`USABILIDAD/Guion.md`) **no se condujo**: no hay salida de ella, y `USABILIDAD/Registro.md` es la planilla vacía.

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:12:20 a 08:14:15 (hora de Argentina; 11:12:20 a 11:14:15 UTC, como la muestra el contenedor). La base quedó lista a las 08:11:57.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el que fija `global.json`) y `postgis/postgis:18-3.7`, con su volumen en `/var/lib/postgresql`. El digest de la imagen de PostGIS es `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (imagen creada el 2026-12-07T16:54:38Z): se leyó después, con `docker image inspect --format '{{index .RepoDigests 0}}' postgis/postgis:18-3.7`, sobre la misma imagen local.
- **Cómo:** como en EJ-N4.10. Dos contenedores en la misma red: la base escucha en `127.0.0.1:5432` y el SDK se une a su red (`--network container:<base>`), así que la base, la API (`127.0.0.1:5071`) y el panel (`127.0.0.1:5081`) se hablan por loopback, sin publicar puertos. La base deja la hora en que quedó lista en `/senal/listo` (paso 4). Dentro del SDK, el repo está montado en sólo lectura en `/rg`, y las órdenes corren sobre una copia (`/tmp/w`, con `global.json`, `Directory.Packages.props` y `.config` de la raíz); el último paso compara la copia con el original.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben dentro del SDK, desde la carpeta del ejemplo):

```bash
docker run --rm --name tramos-pg -e POSTGRES_PASSWORD=guias \
  -v tramos-pg:/var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:tramos-pg -v "$PWD":/rg:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# adentro:
export BASE="Host=127.0.0.1;Port=5432;Username=postgres;Password=guias"
```

- **Sin navegador:** la imagen no trae ninguno. Lo que se mira es el HTML que dibuja bUnit (pasos 3, 5, 6 y 7) y el que manda el servidor (paso 5). Ni el recorrido con Tab ni lo que anuncia un lector de pantalla se comprobaron (SIN VERIFICAR).
- **`[rc=…]`** es el código de salida de la orden, o del último programa del tubo cuando la orden filtra con `grep`: en las fallas provocadas sale 0 aunque las pruebas fallen. Lo que cuenta es el resumen de la prueba («Failed: 3»).

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 avisos, 0 errores |
| 2 | Pruebas sin base | 135 en verde (45 de dominio, 10 de aplicación, 17 de infraestructura, 61 del panel, 2 de la API) |
| 3 | Accesibilidad sin API | 10 en verde: A11Y-ALTA-1 en el formulario vacío, después de un 422, después del 201 y en la barra con el menú abierto, con el fondo del menú como única excepción y su equivalente de teclado; A11Y-ALTA-2 con cuatro 422 y el 400, y la marca que se va al corregir |
| 4 | La base, la semilla y la API | migraciones `Inicial` y `Bacheos`; 2 zonas, 3 rutas y 2 tramos; el 422 de la ruta que no existe, con `errors.Codigo` |
| 5 | A11Y-ALTA-2 contra la API, y el HTML del panel | 4 en verde: la ruta que no existe, la progresiva fuera del diccionario, el destino igual al origen y la superficie que falta. El servidor manda cada campo con su `aria-describedby` y sus contenedores `…-error` |
| 6 | **Falla 1:** el Código pierde su `aria-describedby` | 3 de 14 fallan (los dos 422 del código sin API y la ruta que no existe contra la API): el campo sigue marcado, pero su descripción queda vacía. Las 15 del flujo (`FlujoDelAltaTests`) siguen en verde |
| 7 | **Falla 2:** «Cargar otro tramo» con `tabindex="-1"` | 1 de 3 falla: `<button.btn>: tabindex="-1" lo saca del orden del teclado`. La prueba del flujo que hace clic en ese botón sigue en verde |
| 8 | Estado final, con base y con la API | 194 en verde (72 del panel, 34 de infraestructura, 45 de dominio, 10 de aplicación, 33 de la API); la copia, igual al original |

## Lo que sirve a quien escribe

- **Una pantalla que se ve bien puede fallar el requisito.** En la falla 1 el mensaje sigue debajo del código, el borde sigue rojo y las 15 pruebas del flujo pasan; lo único que cambia es que el campo ya no dice dónde está su descripción, y eso lo ve sólo la prueba de accesibilidad (paso 6). Lo mismo en la falla 2: el clic de bUnit no usa el teclado, así que la prueba del flujo no se entera (paso 7).
- **`aria-invalid` lo pone Blazor;** la asociación del texto, no. El campo rechazado lleva `aria-invalid="true"` sin que el ejemplo lo escriba (pasos 3 y 6, donde sigue aunque se borre el `aria-describedby`). El `aria-describedby` hacia el mensaje lo agrega este ejemplo (paso 5).
- **El código lee la ayuda y el error.** Su `aria-describedby` nombra dos elementos, y lo que se le asocia es «Por ejemplo, RN99990040. | La ruta RN1234 no existe.» (pasos 3 y 5).
- **La comprobación del teclado se corrigió una vez, antes de esta corrida.** La primera versión marcaba todo manejador fuera de un control nativo, y falló con los `onkeydown` de dos contenedores de la barra, que son justamente los que cierran los menús con Escape. Ahora mira sólo los eventos del puntero (`onclick`, `onmouse…`, `onpointer…`, `ontouch…`), que es lo que el teclado no alcanza.
- **El ejemplo pasó por la prueba de la hoja.** Una primera corrida sumó la clase `form__error` a los contenedores de error y `HojaTests` la rechazó (una clase que no está en la hoja); los contenedores quedaron sólo con su `id`.
- **Lo que no se ve aquí** (SIN VERIFICAR): el recorrido con Tab en un navegador, el foco visible y lo que anuncia un lector de pantalla; la prueba con un usuario de carga.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con `[rc=…]`; los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin. Las órdenes que arrancan la API y el panel en segundo plano (pasos 4, 5 y 8) y las que esperan a que respondan no se imprimen: son las de `README.md`, con `--no-build`; antes del paso 8 la API se para.

````text
2026-12-09T11:12:20+00:00
### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila la solución: las seis capas, el panel con el alta accesible, la semilla y las pruebas
$ dotnet build EJ-N4.14-Usabilidad-Alta.slnx 2>&1 | tail -n 5
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:26.48
[rc=0]

### 2. Las pruebas sin base
$ dotnet test EJ-N4.14-Usabilidad-Alta.slnx --no-build --filter "Category!=Base" 2>&1 | grep -E "^(Passed|Failed)!"
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 106 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 95 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    61, Skipped:     0, Total:    61, Duration: 3 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 538 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 3. Los dos requisitos de accesibilidad, sin API (con lo que miró cada prueba)
$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Accesibilidad&Category!=Base" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace"
/tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
después del 422: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
después del 201: 1 elementos con manejador
  <button> onclick
formulario vacío: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
barra y menú, con el cajón abierto: 9 elementos con manejador
  <button> onclick
  <div> onkeydown
  <button> onclick,onfocus,onfocusout
  <div> onkeydown
  <button> onclick
  <button#tema> onclick
  <button> onclick
  <button> onclick
  <div> onclick
  excepción: <div.sidebar__backdrop> [blazor:onclick]; con teclado: el botón «Cerrar menú» (.topbar__menu) hace lo mismo
después de corregir: aria-invalid="", #codigo-error «»
400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | Ya existe un tramo con el código RN99990040.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaOrigenKm: #origen aria-invalid="true", aria-describedby="origen-error" -> «La progresiva de origen no puede pasar de 999999.999 km.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaDestinoKm: #destino aria-invalid="true", aria-describedby="destino-error" -> «La progresiva de destino tiene que ser mayor que la de origen.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [438 ms]
  Standard Output Messages:
 después del 422: 5 elementos con manejador
   <form> onsubmit
   <input#codigo> onchange
   <select#superficie> onchange
   <input#origen> onchange
   <input#destino> onchange
 después del 201: 1 elementos con manejador
   <button> onclick
  Passed A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado [7 ms]
  Standard Output Messages:
 formulario vacío: 5 elementos con manejador
   <form> onsubmit
   <input#codigo> onchange
   <select#superficie> onchange
   <input#origen> onchange
   <input#destino> onchange
  Passed A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado [28 ms]
  Standard Output Messages:
 barra y menú, con el cajón abierto: 9 elementos con manejador
   <button> onclick
   <div> onkeydown
   <button> onclick,onfocus,onfocusout
   <div> onkeydown
   <button> onclick
   <button#tema> onclick
   <button> onclick
   <button> onclick
   <div> onclick
   excepción: <div.sidebar__backdrop> [blazor:onclick]; con teclado: el botón «Cerrar menú» (.topbar__menu) hace lo mismo
  Passed A11Y_ALTA_2_al_corregir_el_campo_deja_de_estar_marcado [10 ms]
  Standard Output Messages:
 después de corregir: aria-invalid="", #codigo-error «»
  Passed A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel [19 ms]
  Standard Output Messages:
 400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","La ruta RN1234 no existe.") [5 ms]
  Standard Output Messages:
 422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","Ya existe un tramo con el código RN99990040.") [4 ms]
  Standard Output Messages:
 422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | Ya existe un tramo con el código RN99990040.»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaOrigenKm","origen","La progresiva de origen no puede pasar de 999999.999 km.") [7 ms]
  Standard Output Messages:
 422 en ProgresivaOrigenKm: #origen aria-invalid="true", aria-describedby="origen-error" -> «La progresiva de origen no puede pasar de 999999.999 km.»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaDestinoKm","destino","La progresiva de destino tiene que ser mayor que la de origen.") [6 ms]
  Standard Output Messages:
 422 en ProgresivaDestinoKm: #destino aria-invalid="true", aria-describedby="destino-error" -> «La progresiva de destino tiene que ser mayor que la de origen.»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
el botón del menú abre y cierra el cajón: el fondo no es la única forma de cerrarlo
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado [6 ms]
  Standard Output Messages:
 el botón del menú abre y cierra el cajón: el fondo no es la única forma de cerrarlo
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 1.1584 Seconds
[rc=0]

### 4. La base, la semilla y la API (127.0.0.1:5071, sobre la base sembrada)
$ cat /senal/listo
2026-12-09T11:11:57+00:00
[rc=0]

$ ConnectionStrings__Tramos="$BASE;Database=tramos" dotnet run --no-build --project tests/EJ-N4.14.Tramos.Semilla 2>&1 | grep -v "^warn\|^info\|^      "
Base «tramos»: migraciones 20261209052518_Inicial, 20261209054648_Bacheos.
Sembrado: 2 zonas, 3 rutas y 2 tramos.
[rc=0]

$ curl -s http://127.0.0.1:5071/capas
["Domain","Application","Infrastructure","Contracts"][rc=0]

$ curl -s -X POST http://127.0.0.1:5071/api/tramos -H "Content-Type: application/json" -d "{\"codigo\":\"RN12340010\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0,\"progresivaDestinoKm\":5}"
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","errors":{"Codigo":["La ruta RN1234 no existe."]},"traceId":"00-7a7e2eac3b6e3fddb14f0a55c63f01ab-4377bc5945949dd3-00"}[rc=0]

### 5. A11Y-ALTA-2 con los rechazos de la API de verdad, y el HTML que manda el panel
$ Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~AccesibilidadContraLaApi" --logger "console;verbosity=detailed" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace"
/tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»: #origen aria-invalid="true" -> «La progresiva de origen no puede pasar de 999999.999 km.»
alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»: #destino aria-invalid="true" -> «La progresiva de destino tiene que ser mayor que la de origen.»
alta de «RN99990050», «», de «31.5» a «40»: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
NUnit Adapter 5.0.0.0: Test execution complete
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN12340010","Pavimentada","0","5","codigo","La ruta RN1234 no existe.") [405 ms]
  Standard Output Messages:
 alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","NoPavimentada","1000000","1000001","origen","La progresiva de origen no puede pasar de 999999.999 km.") [49 ms]
  Standard Output Messages:
 alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»: #origen aria-invalid="true" -> «La progresiva de origen no puede pasar de 999999.999 km.»
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","NoPavimentada","31.5","31.5","destino","La progresiva de destino tiene que ser mayor que la de origen.") [20 ms]
  Standard Output Messages:
 alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»: #destino aria-invalid="true" -> «La progresiva de destino tiene que ser mayor que la de origen.»
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","","31.5","40","superficie","Elegí la superficie: pavimentada o no pavimentada.") [9 ms]
  Standard Output Messages:
 alta de «RN99990050», «», de «31.5» a «40»: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 1.0487 Seconds
[rc=0]

$ curl -s http://127.0.0.1:5081/tramos/nuevo | grep -o "<label[^>]*>[^<]*</label>\|<input[^>]*>\|<select[^>]*>\|<p id=[^>]*>[^<]*</p>\|<div id=\"[a-z]*-error\">"
<input type="hidden" name="__RequestVerificationToken" value="CfDJ8FDiC-LPIARPlhyCR83lciL3DyAes87sFLlB8AaC79YbyleNv62oun8uVSj6yz05RtHq_JeQ3VKZnS90xvMAD0NkI0t0Si7PyxrZJCt19S4IMfo4PIUkpsNqyabdaE6sAkTwKjJOiOIY5nOOFTShlAY" />
<label class="form__label" for="codigo">Código</label>
<input id="codigo" autocomplete="off" aria-describedby="codigo-ayuda codigo-error" name="modelo.Codigo" class="form__input valid" />
<p id="codigo-ayuda" class="form__hint">Por ejemplo, RN99990040.</p>
<div id="codigo-error">
<label class="form__label" for="superficie">Superficie</label>
<select id="superficie" aria-describedby="superficie-error" name="modelo.Superficie" class="form__input valid">
<div id="superficie-error">
<label class="form__label" for="origen">Progresiva de origen (km)</label>
<input type="number" id="origen" step="0.001" aria-describedby="origen-error" name="modelo.ProgresivaOrigenKm" class="form__input valid" />
<div id="origen-error">
<label class="form__label" for="destino">Progresiva de destino (km)</label>
<input type="number" id="destino" step="0.001" aria-describedby="destino-error" name="modelo.ProgresivaDestinoKm" class="form__input valid" />
<div id="destino-error">
[rc=0]

### 6. Falla provocada 1 (A11Y-ALTA-2): el Código pierde su aria-describedby; el mensaje se sigue viendo debajo
$ cp src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor /tmp/AltaDeTramo.razor
[rc=0]

$ sed -i 's/aria-describedby="codigo-ayuda codigo-error" //' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

$ diff /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
67c67
<                            aria-describedby="codigo-ayuda codigo-error" />
---
>                            />
[rc=1]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj 2>&1 | grep -E "Warn|Error" | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Accesibilidad" --logger "console;verbosity=normal" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 14 of 14 NUnit test cases using Current Discovery mode, Non-Explicit run
alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «»
alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»: #origen aria-invalid="true" -> «La progresiva de origen no puede pasar de 999999.999 km.»
alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»: #destino aria-invalid="true" -> «La progresiva de destino tiene que ser mayor que la de origen.»
alta de «RN99990050», «», de «31.5» a «40»: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
después del 422: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
después del 201: 1 elementos con manejador
  <button> onclick
formulario vacío: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
barra y menú, con el cajón abierto: 9 elementos con manejador
  <button> onclick
  <div> onkeydown
  <button> onclick,onfocus,onfocusout
  <div> onkeydown
  <button> onclick
  <button#tema> onclick
  <button> onclick
  <button> onclick
  <div> onclick
  excepción: <div.sidebar__backdrop> [blazor:onclick]; con teclado: el botón «Cerrar menú» (.topbar__menu) hace lo mismo
después de corregir: aria-invalid="", #codigo-error «»
400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
  Failed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN12340010","Pavimentada","0","5","codigo","La ruta RN1234 no existe.") [447 ms]
  Error Message:
     Assert.That(faltas, Is.Empty)
  Expected: <empty>
  But was:  < "#codigo: su aria-describedby no lleva al texto «La ruta RN1234 no existe.» (lleva a: «»)" >
1)    at Tramos.Panel.Tests.Accesibilidad.AccesibilidadContraLaApiTests.A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto(String codigo, String superficie, String origen, String destino, String id, String mensaje) in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadContraLaApiTests.cs:line 60
  Standard Output Messages:
 alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «»
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","NoPavimentada","1000000","1000001","origen","La progresiva de origen no puede pasar de 999999.999 km.") [36 ms]
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","NoPavimentada","31.5","31.5","destino","La progresiva de destino tiene que ser mayor que la de origen.") [23 ms]
  Passed A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto("RN99990050","","31.5","40","superficie","Elegí la superficie: pavimentada o no pavimentada.") [9 ms]
  Passed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [44 ms]
  Passed A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado [2 ms]
  Passed A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado [18 ms]
  Passed A11Y_ALTA_2_al_corregir_el_campo_deja_de_estar_marcado [9 ms]
  Passed A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel [5 ms]
422 en Codigo: #codigo aria-invalid="true", aria-describedby="" -> «»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en Codigo: #codigo aria-invalid="true", aria-describedby="" -> «»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaOrigenKm: #origen aria-invalid="true", aria-describedby="origen-error" -> «La progresiva de origen no puede pasar de 999999.999 km.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaDestinoKm: #destino aria-invalid="true", aria-describedby="destino-error" -> «La progresiva de destino tiene que ser mayor que la de origen.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
el botón del menú abre y cierra el cajón: el fondo no es la única forma de cerrarlo
NUnit Adapter 5.0.0.0: Test execution complete
  Failed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","La ruta RN1234 no existe.") [10 ms]
  Error Message:
     Assert.That(faltas, Is.Empty)
  Expected: <empty>
  But was:  < "#codigo: su aria-describedby no lleva al texto «La ruta RN1234 no existe.» (lleva a: «»)" >
1)    at Tramos.Panel.Tests.Accesibilidad.AccesibilidadDelAltaTests.A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto(String campo, String id, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs:line 149
  Standard Output Messages:
 422 en Codigo: #codigo aria-invalid="true", aria-describedby="" -> «»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Failed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","Ya existe un tramo con el código RN99990040.") [5 ms]
  Error Message:
     Assert.That(faltas, Is.Empty)
  Expected: <empty>
  But was:  < "#codigo: su aria-describedby no lleva al texto «Ya existe un tramo con el código RN99990040.» (lleva a: «»)" >
1)    at Tramos.Panel.Tests.Accesibilidad.AccesibilidadDelAltaTests.A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto(String campo, String id, String regla) in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs:line 149
  Standard Output Messages:
 422 en Codigo: #codigo aria-invalid="true", aria-describedby="" -> «»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaOrigenKm","origen","La progresiva de origen no puede pasar de 999999.999 km.") [4 ms]
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaDestinoKm","destino","La progresiva de destino tiene que ser mayor que la de origen.") [9 ms]
  Passed El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado [7 ms]
Test Run Failed.
Total tests: 14
     Passed: 11
     Failed: 3
 Total time: 1.1343 Seconds
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~FlujoDelAlta" 2>&1 | grep -E "^(Passed|Failed)!"
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 546 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 7. Falla provocada 2 (A11Y-ALTA-1): «Cargar otro tramo» con tabindex="-1"; el clic sigue andando
$ sed -i 's/<button type="button" class="btn btn--primario" @onclick="CargarOtro">/<button type="button" class="btn btn--primario" tabindex="-1" @onclick="CargarOtro">/' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

$ diff /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
42c42
<             <button type="button" class="btn btn--primario" @onclick="CargarOtro">Cargar otro tramo</button>
---
>             <button type="button" class="btn btn--primario" tabindex="-1" @onclick="CargarOtro">Cargar otro tramo</button>
[rc=1]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj 2>&1 | grep -E "Warn|Error" | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~A11Y_ALTA_1" --logger "console;verbosity=normal" 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
después del 422: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
después del 201: 1 elementos con manejador
  <button> onclick
formulario vacío: 5 elementos con manejador
  <form> onsubmit
  <input#codigo> onchange
  <select#superficie> onchange
  <input#origen> onchange
  <input#destino> onchange
barra y menú, con el cajón abierto: 9 elementos con manejador
  <button> onclick
  <div> onkeydown
  <button> onclick,onfocus,onfocusout
  <div> onkeydown
  <button> onclick
  <button#tema> onclick
  <button> onclick
  <button> onclick
  <div> onclick
  excepción: <div.sidebar__backdrop> [blazor:onclick]; con teclado: el botón «Cerrar menú» (.topbar__menu) hace lo mismo
NUnit Adapter 5.0.0.0: Test execution complete
  Failed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [385 ms]
  Error Message:
     Assert.That(Requisitos.SoloConTeclado(exito.FindAll("*")), Is.Empty)
  Expected: <empty>
  But was:  < "<button.btn>: tabindex="-1" lo saca del orden del teclado" >
1)    at Tramos.Panel.Tests.Accesibilidad.AccesibilidadDelAltaTests.A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien() in /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs:line 97
  Standard Output Messages:
 después del 422: 5 elementos con manejador
   <form> onsubmit
   <input#codigo> onchange
   <select#superficie> onchange
   <input#origen> onchange
   <input#destino> onchange
 después del 201: 1 elementos con manejador
   <button> onclick
  Passed A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado [4 ms]
  Passed A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado [18 ms]
Test Run Failed.
Total tests: 3
     Passed: 2
     Failed: 1
 Total time: 0.9051 Seconds
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Cargar_otro" 2>&1 | grep -E "^(Passed|Failed)!"
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 356 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 8. Estado final: con la API parada, la base sembrada otra vez; la API de nuevo y todas las pruebas, con base y con la API
$ dotnet build EJ-N4.14-Usabilidad-Alta.slnx 2>&1 | grep -E "Warn|Error" | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ ConnectionStrings__Tramos="$BASE;Database=tramos" dotnet run --no-build --project tests/EJ-N4.14.Tramos.Semilla 2>&1 | grep -v "^warn\|^info\|^      " | tail -n 2
Base «tramos»: migraciones 20261209052518_Inicial, 20261209054648_Bacheos.
Sembrado: 2 zonas, 3 rutas y 2 tramos.
[rc=0]

$ ConnectionStrings__TramosPruebas="$BASE;Database=pruebas" Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test EJ-N4.14-Usabilidad-Alta.slnx --no-build 2>&1 | grep -E "^(Passed|Failed|Skipped)!|^\s+Failed |error"
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 38 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 25 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    72, Skipped:     0, Total:    72, Duration: 4 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 15 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 31 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

$ diff -r -x bin -x obj /rg/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta . && echo "la copia quedó igual al original"
la copia quedó igual al original
[rc=0]

2026-12-09T11:14:15+00:00
````

## Segunda corrida · la comprobación de teclado acotada y la prueba del 400 completa

### Qué se corrió

- **Fecha:** 2026-12-09, de 10:30:36 a 10:31:26 (hora de Argentina; 13:30:36 a 13:31:26 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. Sin base y sin API: sólo el proyecto de pruebas del panel.
- **Qué cambió en el ejemplo antes de correr:**
  - `Requisitos.cs`: el `tabindex` negativo cuenta sólo en un control (un control nativo, un enlace con `href` o un elemento con un manejador del puntero). El destino de un foco programático, como un aviso al que se lleva el foco, puede llevar `tabindex="-1"`. El comentario de `DelPuntero` distingue el botón (Enter o Espacio) del enlace (Enter).
  - `ACCESIBILIDAD.md`, punto 2 de A11Y-ALTA-1: «Ningún control lleva `tabindex` negativo».
  - `AccesibilidadDelAltaTests.cs`: la prueba del 400 suma las dos condiciones que ya tenían las del 422: ningún otro campo marcado y el aviso con `role="alert"`.
- **Cómo:** como la primera corrida: el repo montado en sólo lectura en `/rg` y las órdenes sobre una copia en `/tmp/w`. Los pasos 9.2 a 9.4 cambian un archivo de la copia y lo reponen; el último compara la copia con el original.

### Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 9.1 | Accesibilidad sin API, con la comprobación acotada | 10 en verde. El 400 deja marcada sólo la superficie y muestra el aviso «No se guardó el tramo: revisá los datos marcados y volvé a guardar.» |
| 9.2 | **Falla 2** otra vez: «Cargar otro tramo» con `tabindex="-1"` | 1 de 3 falla, con el mismo mensaje: `<button.btn>: tabindex="-1" lo saca del orden del teclado`. La comprobación acotada la sigue viendo: es un `button` |
| 9.3 | El aviso con `role="alert"` y `tabindex="-1"` (el destino de un foco programático) | 3 de 3 en verde: el aviso no es un control |
| 9.4 | El mismo aviso con la comprobación de antes | 1 de 3 falla: `<div.alerta>: tabindex="-1" lo saca del orden del teclado`. Es el falso positivo que la versión acotada saca |
| 9.5 | Estado final | 61 del panel en verde, sin base; la copia, igual al original |

### Salida completa

Como la de arriba: cada orden empieza con `$` y termina con `[rc=…]`, y la primera y la última línea son la hora de inicio y de fin. En 9.1, el registro detallado imprime dos veces lo que escribe cada prueba.

````text
2026-12-09T13:30:36+00:00
### 9.0 El SDK
$ dotnet --version
10.0.403
[rc=0]

### 9.1 La comprobación acotada y la prueba del 400 con sus dos aserciones
$ grep -n 'nativo || eventos.Length' tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs
55:            if ((nativo || eventos.Length > 0) && tabindex is not null && int.TryParse(tabindex, out var t) && t < 0)
[rc=0]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj -nologo 2>&1 | grep -E 'Warn|Error' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~Accesibilidad&Category!=Base' --logger 'console;verbosity=detailed' 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace|^NUnit Adapter|^Running selected|NUnit3TestExecutor" | grep -E '400 en|aviso \(role|^\s+(Passed|Failed) |^(Passed|Failed)!|Total tests|Passed:|Failed:'
400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [438 ms]
  Passed A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado [7 ms]
  Passed A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado [29 ms]
  Passed A11Y_ALTA_2_al_corregir_el_campo_deja_de_estar_marcado [15 ms]
  Passed A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel [14 ms]
 400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","La ruta RN1234 no existe.") [8 ms]
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("Codigo","codigo","Ya existe un tramo con el código RN99990040.") [6 ms]
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaOrigenKm","origen","La progresiva de origen no puede pasar de 999999.999 km.") [6 ms]
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto("ProgresivaDestinoKm","destino","La progresiva de destino tiene que ser mayor que la de origen.") [5 ms]
   aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado [6 ms]
Total tests: 10
     Passed: 10
[rc=0]

### 9.2 La falla provocada 2, con la comprobación acotada: «Cargar otro tramo» con tabindex="-1"
$ cp src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor /tmp/AltaDeTramo.razor
[rc=0]

$ sed -i 's/<button type="button" class="btn btn--primario" @onclick="CargarOtro">/<button type="button" class="btn btn--primario" tabindex="-1" @onclick="CargarOtro">/' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

$ diff /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
42c42
<             <button type="button" class="btn btn--primario" @onclick="CargarOtro">Cargar otro tramo</button>
---
>             <button type="button" class="btn btn--primario" tabindex="-1" @onclick="CargarOtro">Cargar otro tramo</button>
[rc=1]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj -nologo 2>&1 | grep -E 'Warn|Error' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~A11Y_ALTA_1' 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace|^NUnit Adapter|^Running selected|NUnit3TestExecutor" | grep -E 'tabindex|^\s+(Passed|Failed) |^(Passed|Failed)!'
  Failed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [538 ms]
  But was:  < "<button.btn>: tabindex="-1" lo saca del orden del teclado" >
Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3, Duration: 572 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 9.3 El destino de un foco programático: el aviso con role="alert" y tabindex="-1"
$ sed -i 's/ role="alert">/ role="alert" tabindex="-1">/' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

$ diff /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
50c50
<             <div class="@(estado == EstadoDelAlta.Indisponible ? "alerta alerta--aviso" : "alerta alerta--error")" role="alert">
---
>             <div class="@(estado == EstadoDelAlta.Indisponible ? "alerta alerta--aviso" : "alerta alerta--error")" role="alert" tabindex="-1">
[rc=1]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj -nologo 2>&1 | grep -E 'Warn|Error' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~A11Y_ALTA_1' 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace|^NUnit Adapter|^Running selected|NUnit3TestExecutor" | grep -E 'tabindex|^\s+(Passed|Failed) |^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 459 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

### 9.4 El mismo aviso con la comprobación de antes (tabindex negativo en cualquier elemento)
$ cp tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs /tmp/Requisitos.cs
[rc=0]

$ sed -i 's/if ((nativo || eventos.Length > 0) \&\& tabindex is not null/if (tabindex is not null/' tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs
[rc=0]

$ diff /tmp/Requisitos.cs tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs
55c55
<             if ((nativo || eventos.Length > 0) && tabindex is not null && int.TryParse(tabindex, out var t) && t < 0)
---
>             if (tabindex is not null && int.TryParse(tabindex, out var t) && t < 0)
[rc=1]

$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj -nologo 2>&1 | grep -E 'Warn|Error' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~A11Y_ALTA_1' 2>&1 | grep -vE "^\s*$|^Test run for|^VSTest|^A total of|^Results File|^\s+at |^\s+--- En|^\s+--- End|^Stack Trace|^\s*Stack Trace|^NUnit Adapter|^Running selected|NUnit3TestExecutor" | grep -E 'tabindex|^\s+(Passed|Failed) |^(Passed|Failed)!'
  Failed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [501 ms]
  But was:  < "<div.alerta>: tabindex="-1" lo saca del orden del teclado" >
Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3, Duration: 534 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/Requisitos.cs tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs && cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 9.5 Estado final: las pruebas del panel sin base, y la copia igual al original
$ dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj -nologo 2>&1 | grep -E 'Warn|Error' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]

$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'Category!=Base' 2>&1 | grep -E '^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:    61, Skipped:     0, Total:    61, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

$ diff -r -x bin -x obj /rg/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta /tmp/w/Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta && echo iguales
iguales
[rc=0]

2026-12-09T13:31:26+00:00
````
