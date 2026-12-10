# EJ-N4.19 · Salida

Dos corridas: la del 2026-12-09, que sigue, y la del 2026-12-10, al final («Corrida del 2026-12-10»), que cambia el modal de la plantilla por el aviso de EJ-N4.4 y corrige el botón del cajón en `panel.css`.

## Qué se corrió

- **Fecha:** 2026-12-09. Con el SDK, de 10:19:21 a 10:20:43 (hora de Argentina; 13:19:21 a 13:20:43 UTC, la primera y la última línea de la salida). En un navegador, desde las 10:25:14 (13:25:14 UTC), unos 26 s: la parte de EJ-N4.19 de `capturas/navegador.txt`.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el que fija `global.json`; el runtime es el 10.0.14) y, para el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34, sin interfaz).
- **Dónde:** sobre una copia del repo dentro del contenedor (`/tmp/f`); el repo se montó en sólo lectura en `/rg`, y de ahí salen los `cp` que deshacen cada falla provocada. El paso 12 compara la copia con el original: quedaron iguales. El paso 13 publica el panel en una carpeta de trabajo montada en `/g7`, que después usa el contenedor del navegador.
- **Cómo se abre el contenedor del SDK** (desde la raíz del repo; las órdenes de abajo se escriben adentro, desde la carpeta del ejemplo):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet y, en el contenedor del navegador, para bajar el paquete `playwright-core@1.62.1` de npm (la imagen trae los navegadores, no el paquete). No hay base. El panel escucha sólo en `127.0.0.1`, dentro de cada contenedor.
- **El navegador:** `capturas/navegador.sh` y `capturas/navegador.mjs` (abajo, «En un navegador»). Corren el panel publicado con el runtime del SDK copiado a la carpeta de trabajo (entorno Production) y lo recorren con Chromium.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N4.19-Cascaron-Panel.slnx` | 0 | las seis capas de la cadena, el panel y cinco proyectos de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet list … reference` del panel | 0 | sólo `Contracts` |
| 3 | `dotnet test … --filter "Category!=Base"` | 0 | 109 en verde: 45 Domain, 10 Application, 17 Infrastructure, 2 WebAPI y 35 del panel |
| 4 | Las 35 pruebas del panel, con su salida | 0 | 35 en verde: 23 de `CascaronTests`, 8 de `NavegacionTests` y 4 de `HojaTests` (68 clases usadas, 75 definidas; hojas revisadas por color: `panel.css`) |
| 5 | El panel corriendo, con `curl` | 0 | 200 en las siete rutas y 404 en `/no-existe`; en `/tramos/12`, un solo enlace con `is-active` y `aria-current="page"`: «Tramos»; abierto «Red vial», cerrado «Activos»; `tema.js` en la línea 5 y las hojas en la 7 a la 10; `grep -c '<style'` da 0; el botón «Secciones» llega con `aria-expanded="false"` |
| 6 | **Falla provocada 1:** `<h2 style="color:#c00">` en la lista de tramos | **1** | `grep -c '<style'` sigue dando 0; fallan `Ningun_componente_escribe_estilos` y `Ningun_color_literal_fuera_de_los_tokens`, con el archivo y la línea |
| 7 | **Falla provocada 2:** `Match="NavLinkMatch.All"` en los enlaces de sección | **1** | `/tramos/RN99990020` y `/tramos/12` no marcan ningún ítem |
| 8 | **Falla provocada 3:** `tema.js` después de las hojas | **1** | falla `El_tema_se_aplica_antes_que_las_hojas…`: hojas en las posiciones 3 a 6, `tema.js` en la 7 |
| 9 | **Falla provocada 4:** `h2 { color: teal; }` en una hoja aislada nueva, `ListaDeTramos.razor.css` | **1** | el `grep` de hexadecimal y `rgb`/`hsl` no lo ve (rc 1); falla `Ningun_color_literal_fuera_de_los_tokens`: «`Components/Pages/ListaDeTramos.razor.css:1: teal`» |
| 10 | **Falla provocada 5:** `.sidebar__link:focus-visible { outline: none; }` al final de `panel.css` | **1** | falla `El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula`: «`wwwroot/css/panel.css:244: … outline: none; }`» |
| 11 | **Falla provocada 6:** el foco vuelve a abrir el menú horizontal | **1** | falla `El_menu_horizontal_abre_por_clic_y_no_por_foco` («el foco solo no lo abre»); la del cierre al salir el foco sigue en verde |
| 12 | Estado final | 0 | compila, 35 en verde y la copia igual al original |
| 13 | `dotnet publish` del panel | 0 | para la corrida en navegador |
| N | En un navegador (Chromium, Playwright) | 1 | 26 comprobaciones: 24 OK y 2 FALLA, las dos por la misma causa, el botón del cajón visible a 1280 y a 992 px (abajo) |

## Lo que sirve a quien escribe

- **El ítem activo lo calcula `NavLink`:** con la comparación por prefijo, `/tramos/12` marca «Tramos», con `aria-current="page"` (paso 5); con `NavLinkMatch.All`, en el detalle de un tramo el menú no marca nada (paso 7). En el navegador, al seguir un enlace con la navegación mejorada, el ítem activo pasa a la sección nueva y se abre su grupo (bloques 4 y 7 de la corrida en navegador).
- **«Sin CSS en la pantalla» son cuatro pruebas** (pasos 6, 9 y 10): sin `<style>` ni `style=`; sin color literal fuera de `tokens.css` y `marca.css`, también en las hojas aisladas `*.razor.css` (salvo `ReconnectModal.razor.css`, de la plantilla) y con nombre (`teal`, `white`…, los que conoce `System.Drawing.Color`); cada clase usada, definida; y el foco visible sin anular. Hoy el panel no tiene ninguna hoja aislada propia: la prueba revisa `panel.css` y revisaría la próxima (paso 9).
- **El menú horizontal abre con su botón y no por foco** (paso 11 y bloques 2 y 3): con Tab, el foco llega a «Secciones» y la lista sigue cerrada; Enter o Espacio la abren; con Tab se recorren sus cuatro enlaces sin que se cierre; el Tab siguiente sale de la lista y la cierra; Escape la cierra; pasar el mouse no la abre; abrir el menú de usuario la cierra.
- **El cierre al salir el foco espera 100 ms:** al pasar con Tab del botón a un enlace, el navegador avisa primero `focusout` y después `focusin`, y cada aviso viaja al servidor por el circuito. En Chromium, la lista sigue abierta mientras el foco está adentro (bloque 2, Tab 1 a 4) y se cierra cuando sale (Tab 5).
- **El tema** (bloque 5): el botón lo cambia y lo guarda (`localStorage`, clave `tema` = `oscuro`); sigue oscuro después de la navegación mejorada; y al recargar, `<html>` ya tiene `data-theme="dark"` cuando entra la primera hoja de estilos (lo registra un `MutationObserver` puesto antes de que corra la página). El parpadeo en sí, un cuadro claro antes del oscuro, no se filmó.
- **Los puntos de corte** (bloque 6): a 1025 px el menú horizontal se ve y a 1024 px se oculta; a 992 px el menú lateral está anclado (x = 0, visible) y a 991 px es un cajón cerrado (`translateX(-100%)`, oculto). El cajón abre con su botón, cierra con el fondo y cierra al seguir un enlace (bloque 7).
- **Lo que el navegador contradice:** el botón del cajón (`.topbar__menu`, el de las tres rayas) se ve a 1280 px y a 992 px, con el menú anclado (bloques 1 y 6; captura `n4.19-1-tramos-12-1280.png`). En `panel.css`, `.topbar__menu { display: none; }` (línea 44) queda anulada por la regla `.icon-btn`, que viene después con la misma especificidad. El código no se cambió en esta corrida.
- **El foco visible** (bloques 2 y 8): contorno sólido de 2 px, separado 2 px, del color `--primario`, en el botón «Secciones» y en un enlace del menú lateral; `:focus-visible` se cumple al llegar con el teclado.
- **Nombre de página y espacio de nombres:** una página `Tramos.razor` tapa el espacio de nombres `Tramos` (CS0426); por eso las listas se llaman `ListaDe…`. Esa corrida es de la construcción y no está en esta salida.
- **El registro del panel** (paso 5) trae los avisos de Data Protection y `Failed to determine the https port for redirect`: no son del ejemplo.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida; los `###` separan los pasos.

```text
inicio: 2026-12-09T13:19:21Z

### 0. El SDK
$ dotnet --version
10.0.403
[código de salida: 0]


### 1. Compila la solución: las seis capas de la cadena, el panel y las pruebas
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/EJ-N4.19.Tramos.Panel.csproj (in 2.48 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Infrastructure/EJ-N4.19.Tramos.Infrastructure.csproj (in 1.13 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Domain/EJ-N4.19.Tramos.Domain.csproj (in 1 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/EJ-N4.19.Tramos.Contracts.csproj (in 1 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Application/EJ-N4.19.Tramos.Application.csproj (in 1 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.WebAPI.Tests/EJ-N4.19.Tramos.WebAPI.Tests.csproj (in 5.52 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Infrastructure.Tests/EJ-N4.19.Tramos.Infrastructure.Tests.csproj (in 4 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Domain.Tests/EJ-N4.19.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Application.Tests/EJ-N4.19.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj (in 7.39 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.WebAPI/EJ-N4.19.Tramos.WebAPI.csproj (in 7.63 sec).
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Domain -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.19.Tramos.Application -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.19.Tramos.Application.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N4.19.Tramos.Domain.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Infrastructure -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
  EJ-N4.19.Tramos.Infrastructure.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N4.19.Tramos.WebAPI -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.19.Tramos.WebAPI.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:28.16
[código de salida: 0]


### 2. El panel sólo nombra Contracts
$ dotnet list src/EJ-N4.19.Tramos.Panel/EJ-N4.19.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N4.19.Tramos.Contracts/EJ-N4.19.Tramos.Contracts.csproj
[código de salida: 0]


### 3. Las pruebas de la solución, sin base
$ dotnet test EJ-N4.19-Cascaron-Panel.slnx --no-build --filter "Category!=Base"
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 32 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 98 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 457 ms - Tramos.WebAPI.Tests.dll (net10.0)
[código de salida: 0]


### 4. Las pruebas del panel, con lo que cada una mide
$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --no-build --logger "console;verbosity=detailed"
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 35 of 35 NUnit test cases using Current Discovery mode, Non-Explicit run
/tramos/12 -> abiertos: grupo-red-vial

/bacheos -> abiertos: grupo-activos

/ -> Inicio (aria-current=page)

  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/") [280 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/zonas") [17 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/rutas") [11 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/tramos") [3 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/tramos/RN99990020") [3 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/bacheos") [3 ms]
  Passed El_grupo_del_item_activo_llega_abierto("/tramos/12","red-vial") [22 ms]
  Standard Output Messages:
 /tramos/12 -> abiertos: grupo-red-vial


  Passed El_grupo_del_item_activo_llega_abierto("/bacheos","activos") [3 ms]
  Standard Output Messages:
 /bacheos -> abiertos: grupo-activos


  Passed El_item_activo_sale_de_la_ruta("/","Inicio") [4 ms]
  Standard Output Messages:
 / -> Inicio (aria-current=page)


/zonas -> Zonas (aria-current=page)

/rutas -> Rutas (aria-current=page)

/tramos -> Tramos (aria-current=page)

/tramos/RN99990020 -> Tramos (aria-current=page)

/tramos/12 -> Tramos (aria-current=page)

/bacheos -> Bacheos (aria-current=page)

4: css/tokens.clf0n12ese.css
5: css/marca.cj2jnv2vzc.css
6: css/panel.pb6jlimoue.css
7: Tramos.Panel.cyw6yd9i8u.styles.css
tema.js en la posición 3

/ -> nav.crumb | div.head | div.section-label | section.grid

/zonas -> nav.crumb | div.head | div.section-label | div.table-wrap

  Passed El_item_activo_sale_de_la_ruta("/zonas","Zonas") [4 ms]
  Standard Output Messages:
 /zonas -> Zonas (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/rutas","Rutas") [2 ms]
  Standard Output Messages:
 /rutas -> Rutas (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/tramos","Tramos") [16 ms]
  Standard Output Messages:
 /tramos -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/tramos/RN99990020","Tramos") [2 ms]
  Standard Output Messages:
 /tramos/RN99990020 -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/tramos/12","Tramos") [1 ms]
  Standard Output Messages:
 /tramos/12 -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/bacheos","Bacheos") [1 ms]
  Standard Output Messages:
 /bacheos -> Bacheos (aria-current=page)


  Passed El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio [10 ms]
  Standard Output Messages:
 4: css/tokens.clf0n12ese.css
 5: css/marca.cj2jnv2vzc.css
 6: css/panel.pb6jlimoue.css
 7: Tramos.Panel.cyw6yd9i8u.styles.css
 tema.js en la posición 3


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/") [6 ms]
  Standard Output Messages:
 / -> nav.crumb | div.head | div.section-label | section.grid


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/zonas") [2 ms]
  Standard Output Messages:
 /zonas -> nav.crumb | div.head | div.section-label | div.table-wrap


/rutas -> nav.crumb | div.head | div.section-label | div.table-wrap

/tramos -> nav.crumb | div.head | div.section-label | div.table-wrap

/tramos/RN99990020 -> nav.crumb | div.head | div.section-label | div.panel

/tramos/12 -> nav.crumb | div.head | div.section-label | p.msg-state

/bacheos -> nav.crumb | div.head | div.section-label | div.table-wrap

68 clases usadas; 75 definidas en las hojas

foco: a:focus-visible, button:focus-visible, .btn:focus-visible {

hojas revisadas: wwwroot/css/panel.css

  Passed La_pagina_tiene_cuatro_zonas_en_orden("/rutas") [3 ms]
  Standard Output Messages:
 /rutas -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos") [2 ms]
  Standard Output Messages:
 /tramos -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos/RN99990020") [2 ms]
  Standard Output Messages:
 /tramos/RN99990020 -> nav.crumb | div.head | div.section-label | div.panel


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos/12") [30 ms]
  Standard Output Messages:
 /tramos/12 -> nav.crumb | div.head | div.section-label | p.msg-state


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/bacheos") [3 ms]
  Standard Output Messages:
 /bacheos -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed Cada_clase_de_un_componente_esta_en_la_hoja [13 ms]
  Standard Output Messages:
 68 clases usadas; 75 definidas en las hojas


  Passed El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula [7 ms]
  Standard Output Messages:
 foco: a:focus-visible, button:focus-visible, .btn:focus-visible {


  Passed Ningun_color_literal_fuera_de_los_tokens [11 ms]
  Standard Output Messages:
 hojas revisadas: wwwroot/css/panel.css


  Passed Ningun_componente_escribe_estilos [1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion [212 ms]
  Passed El_boton_de_tema_llama_a_tema_alternar_y_cambia_su_rotulo [45 ms]
  Passed El_cajon_abre_con_el_boton_y_cierra_con_el_fondo [10 ms]
  Passed El_cierre_de_sesion_es_un_lugar_todavia_deshabilitado [3 ms]
  Passed El_menu_de_usuario_abre_por_clic_y_cierra_con_Escape [6 ms]
  Passed El_menu_horizontal_abre_por_clic_y_no_por_foco [18 ms]
  Passed El_menu_horizontal_cierra_cuando_el_foco_sale_de_la_lista [210 ms]
  Passed Los_grupos_son_un_acordeon [5 ms]

Test Run Successful.
Total tests: 35
     Passed: 35
 Total time: 1.7083 Seconds
[código de salida: 0]


### 5. Corre: cada sección responde, y el ítem activo de /tramos/12
$ dotnet run --project src/EJ-N4.19.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &
[código de salida: 0]

$ for p in / /zonas /rutas /tramos /tramos/RN99990020 /tramos/12 /bacheos /no-existe; do printf "%-20s %s\n" "$p" "$(curl -s -o /dev/null -w "%{http_code}" http://127.0.0.1:5081$p)"; done
/                    200
/zonas               200
/rutas               200
/tramos              200
/tramos/RN99990020   200
/tramos/12           200
/bacheos             200
/no-existe           404
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -E 'sidebar__link|sidebar__submenu|crumb__here|msg-state'
<aside class="sidebar" id="menu-lateral"><nav class="sidebar__body" aria-label="Secciones"><a href="" class="sidebar__link">Inicio</a><div class="sidebar__group"><button type="button" class="sidebar__toggle" aria-expanded="true" aria-controls="grupo-red-vial"><span>Red vial</span>
                <div class="sidebar__submenu" id="grupo-red-vial"><a href="zonas" class="sidebar__link">Zonas</a><a href="rutas" class="sidebar__link">Rutas</a><a href="tramos" class="sidebar__link is-active" aria-current="page">Tramos</a></div></div><div class="sidebar__group"><button type="button" class="sidebar__toggle" aria-expanded="false" aria-controls="grupo-activos"><span>Activos</span>
                <div class="sidebar__submenu" id="grupo-activos" hidden><a href="bacheos" class="sidebar__link">Bacheos</a></div></div></nav></aside><!--Blazor:{"prerenderId":"aa9b886c6bb240ac82b489b418dd25da"}-->
    <span class="crumb__here" aria-current="page">12</span></nav>
    <span class="section-label__count"><span class="badge">datos de ejemplo</span></span></div><p class="msg-state">No hay un tramo «12» en los datos de ejemplo.</p></main></div>
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -n -E '<html|<script|<link rel="stylesheet"' | cut -c1-200
2:<html lang="es"><head><meta charset="utf-8">
5:    <script src="js/tema.xqcioy7d4c.js"></script>
7:    <link rel="stylesheet" href="css/tokens.clf0n12ese.css" />
8:    <link rel="stylesheet" href="css/marca.cj2jnv2vzc.css" />
9:    <link rel="stylesheet" href="css/panel.pb6jlimoue.css" />
10:    <link rel="stylesheet" href="Tramos.Panel.cyw6yd9i8u.styles.css" />
11:    <script type="importmap">{
68:    <script type="module" src="Components/Layout/ReconnectModal.cyz5k529gx.razor.js" b-brnzc4zbn0></script>
93:    <script src="_framework/blazor.web.xmryko9e6j.js"></script></body></html><!--Blazor-Server-Component-State:CfDJ8FSERDgWzn1Br2o7bgTWDv3zR1fDRF7cgl7JKIBk3zfLK5pZVCj3C7the9D2Rk6K70WuSd+5TTFIcwSVVN
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -c '<style'
0
[código de salida: 1]

$ curl -s http://127.0.0.1:5081/ | grep -o '<button type="button" class="horizontal-nav__trigger"[^>]*>'
<button type="button" class="horizontal-nav__trigger" aria-expanded="false" aria-controls="menu-secciones">
[código de salida: 0]

$ kill 415; sleep 1; cat /tmp/panel.log
Using launch settings from src/EJ-N4.19.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5081'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5081
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[código de salida: 0]


### 6. Falla provocada 1: un color en un atributo style pasa «sin <style>» y no pasa las pruebas de la hoja
$ sed -i 's|<h2>Todos los tramos</h2>|<h2 style="color:#c00">Todos los tramos</h2>|' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[código de salida: 0]

$ grep -n 'Todos los tramos' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
22:    <h2 style="color:#c00">Todos los tramos</h2>
[código de salida: 0]

$ grep -c '<style' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
0
[código de salida: 1]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~HojaTests" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
68 clases usadas; 75 definidas en las hojas

foco: a:focus-visible, button:focus-visible, .btn:focus-visible {

hojas revisadas: wwwroot/css/panel.css
Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>

Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [27 ms]
  Passed El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula [6 ms]
  Failed Ningun_color_literal_fuera_de_los_tokens [76 ms]
  Error Message:
     un color literal no cambia con el tema
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 100

1)    at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 100


  Standard Output Messages:
 hojas revisadas: wwwroot/css/panel.css
 Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>


  Failed Ningun_componente_escribe_estilos [2 ms]
  Error Message:
     ni <style> ni style= en un componente
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.Ningun_componente_escribe_estilos() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 61

1)    at Tramos.Panel.Tests.HojaTests.Ningun_componente_escribe_estilos() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 61


  Standard Output Messages:
 Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>



Test Run Failed.
Total tests: 4
     Passed: 2
     Failed: 2
 Total time: 0.9349 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[código de salida: 0]


### 7. Falla provocada 2: el ítem de la sección compara la ruta entera (NavLinkMatch.All)
$ sed -i 's|<NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta">|<NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta" Match="NavLinkMatch.All">|' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
[código de salida: 0]

$ grep -n 'seccion.Ruta" Match' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
88:                        <NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta" Match="NavLinkMatch.All">@seccion.Titulo</NavLink>
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~El_item_activo_sale_de_la_ruta" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
/ -> Inicio (aria-current=page)

/zonas -> Zonas (aria-current=page)

/rutas -> Rutas (aria-current=page)

/tramos -> Tramos (aria-current=page)

/tramos/RN99990020 -> 

/tramos/12 -> 

/bacheos -> Bacheos (aria-current=page)

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_item_activo_sale_de_la_ruta("/","Inicio") [402 ms]
  Passed El_item_activo_sale_de_la_ruta("/zonas","Zonas") [57 ms]
  Passed El_item_activo_sale_de_la_ruta("/rutas","Rutas") [21 ms]
  Passed El_item_activo_sale_de_la_ruta("/tramos","Tramos") [3 ms]
  Failed El_item_activo_sale_de_la_ruta("/tramos/RN99990020","Tramos") [58 ms]
  Error Message:
     Assert.That(activos, Is.EqualTo(new[] { $"{esperado} (aria-current=page)" }))
  Expected is <System.String[1]>, actual is <System.String[0]>
  Values differ at index [0]
  Missing:  < "Tramos (aria-current=page)" >
  Stack Trace:
     at Tramos.Panel.Tests.CascaronTests.El_item_activo_sale_de_la_ruta(String ruta, String esperado) in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 68
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Panel.Tests.CascaronTests.El_item_activo_sale_de_la_ruta(String ruta, String esperado) in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 68


  Standard Output Messages:
 /tramos/RN99990020 -> 


  Failed El_item_activo_sale_de_la_ruta("/tramos/12","Tramos") [3 ms]
  Error Message:
     Assert.That(activos, Is.EqualTo(new[] { $"{esperado} (aria-current=page)" }))
  Expected is <System.String[1]>, actual is <System.String[0]>
  Values differ at index [0]
  Missing:  < "Tramos (aria-current=page)" >
  Stack Trace:
     at Tramos.Panel.Tests.CascaronTests.El_item_activo_sale_de_la_ruta(String ruta, String esperado) in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 68
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Panel.Tests.CascaronTests.El_item_activo_sale_de_la_ruta(String ruta, String esperado) in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 68


  Standard Output Messages:
 /tramos/12 -> 


  Passed El_item_activo_sale_de_la_ruta("/bacheos","Bacheos") [3 ms]

Test Run Failed.
Total tests: 7
     Passed: 5
     Failed: 2
 Total time: 1.8046 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
[código de salida: 0]


### 8. Falla provocada 3: tema.js después de las hojas
$ sed -i '/js\/tema.js/d' src/EJ-N4.19.Tramos.Panel/Components/App.razor
[código de salida: 0]

$ sed -i 's|<link rel="stylesheet" href="@Assets\["Tramos.Panel.styles.css"\]" />|&\n    <script src="@Assets["js/tema.js"]"></script>|' src/EJ-N4.19.Tramos.Panel/Components/App.razor
[código de salida: 0]

$ grep -n -E 'tema.js|stylesheet' src/EJ-N4.19.Tramos.Panel/Components/App.razor
10:    <link rel="stylesheet" href="@Assets["css/tokens.css"]" />
11:    <link rel="stylesheet" href="@Assets["css/marca.css"]" />
12:    <link rel="stylesheet" href="@Assets["css/panel.css"]" />
13:    <link rel="stylesheet" href="@Assets["Tramos.Panel.styles.css"]" />
14:    <script src="@Assets["js/tema.js"]"></script>
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~El_tema_se_aplica" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
3: css/tokens.clf0n12ese.css
4: css/marca.cj2jnv2vzc.css
5: css/panel.pb6jlimoue.css
6: Tramos.Panel.cyw6yd9i8u.styles.css
tema.js en la posición 7

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio [340 ms]
  Error Message:
     tema.js antes de toda hoja
Assert.That(hojas.All(h => h.Indice > tema), Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Panel.Tests.CascaronTests.El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 122
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Panel.Tests.CascaronTests.El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs:line 122


  Standard Output Messages:
 3: css/tokens.clf0n12ese.css
 4: css/marca.cj2jnv2vzc.css
 5: css/panel.pb6jlimoue.css
 6: Tramos.Panel.cyw6yd9i8u.styles.css
 tema.js en la posición 7



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 1.2890 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/App.razor src/EJ-N4.19.Tramos.Panel/Components/App.razor
[código de salida: 0]


### 9. Falla provocada 4: un color con nombre en una hoja aislada (*.razor.css)
$ printf 'h2 { color: teal; }\n' > src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor.css
[código de salida: 0]

$ grep -rn -E '#[0-9a-fA-F]{3,8}|rgb|hsl' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor.css
[código de salida: 1]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~Ningun_color_literal" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
hojas revisadas: Components/Pages/ListaDeTramos.razor.css, wwwroot/css/panel.css
Components/Pages/ListaDeTramos.razor.css:1: teal

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Ningun_color_literal_fuera_de_los_tokens [75 ms]
  Error Message:
     un color literal no cambia con el tema
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor.css:1: teal" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 100

1)    at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 100


  Standard Output Messages:
 hojas revisadas: Components/Pages/ListaDeTramos.razor.css, wwwroot/css/panel.css
 Components/Pages/ListaDeTramos.razor.css:1: teal



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.9842 Seconds
[código de salida: 1]

$ rm src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor.css
[código de salida: 0]


### 10. Falla provocada 5: una regla que borra el contorno del foco
$ printf '.sidebar__link:focus-visible { outline: none; }\n' >> src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css
[código de salida: 0]

$ tail -n 2 src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css
}
.sidebar__link:focus-visible { outline: none; }
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~El_foco_visible" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
foco: a:focus-visible, button:focus-visible, .btn:focus-visible {
foco: .sidebar__link:focus-visible { outline: none; }
anulado: wwwroot/css/panel.css:244: .sidebar__link:focus-visible { outline: none; }

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula [30 ms]
  Error Message:
     outline: none o 0 deja a quien usa el teclado sin saber dónde está
Assert.That(anulados, Is.Empty)
  Expected: <empty>
  But was:  < "wwwroot/css/panel.css:244: .sidebar__link:focus-visible { outline: none; }" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 113

1)    at Tramos.Panel.Tests.HojaTests.<>c__DisplayClass18_0.<El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula>b__2() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 117
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.Panel.Tests.HojaTests.El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 113


  Standard Output Messages:
 foco: a:focus-visible, button:focus-visible, .btn:focus-visible {
 foco: .sidebar__link:focus-visible { outline: none; }
 anulado: wwwroot/css/panel.css:244: .sidebar__link:focus-visible { outline: none; }



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 1.0542 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css
[código de salida: 0]


### 11. Falla provocada 6: el menú horizontal vuelve a abrir por foco
$ sed -i 's|FocoEntraEnSecciones() => focoEnSecciones = true;|FocoEntraEnSecciones() => focoEnSecciones = seccionesAbierto = true;|' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
[código de salida: 0]

$ grep -n 'FocoEntraEnSecciones() =>' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
145:    private void FocoEntraEnSecciones() => focoEnSecciones = seccionesAbierto = true;
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~El_menu_horizontal" --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_menu_horizontal_abre_por_clic_y_no_por_foco [457 ms]
  Error Message:
     el foco solo no lo abre
Assert.That(Oculto(cut, "#menu-secciones"), Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Panel.Tests.NavegacionTests.El_menu_horizontal_abre_por_clic_y_no_por_foco() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/NavegacionTests.cs:line 89

1)    at Tramos.Panel.Tests.NavegacionTests.El_menu_horizontal_abre_por_clic_y_no_por_foco() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/NavegacionTests.cs:line 89


  Passed El_menu_horizontal_cierra_cuando_el_foco_sale_de_la_lista [227 ms]

Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 1.3601 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
[código de salida: 0]


### 12. Estado final: compila y las pruebas del panel pasan
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:02.64
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[código de salida: 0]

$ diff -r --exclude=bin --exclude=obj . /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel && echo "la copia quedó igual al original"
la copia quedó igual al original
[código de salida: 0]


### 13. Se publica el panel para la corrida en navegador
$ dotnet publish src/EJ-N4.19.Tramos.Panel -o /g7/out/pub/ej-n4.19 2>&1 | tail -3
  EJ-N4.19.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
  EJ-N4.19.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
  EJ-N4.19.Tramos.Panel -> /g7/out/pub/ej-n4.19/
[código de salida: 0]

fin: 2026-12-09T13:20:43Z
```

## En un navegador

**Cómo se corrió.** Con el panel publicado en el paso 13 y el runtime del SDK copiado a la misma carpeta de trabajo, en otro contenedor, con 2 CPU:

```bash
docker run --rm --cpus 2 --memory 4g --user "$(id -u):$(id -g)" -e HOME=/tmp --shm-size=1g \
  -v <carpeta de trabajo>:/g7 mcr.microsoft.com/playwright:v1.62.1-noble bash /g7/nav.sh
```

`nav.sh` y `navegador.mjs` están en `capturas/` (allí `nav.sh` se llama `navegador.sh`), con la salida entera en `capturas/navegador.txt` (también la de EJ-N4.4) y las capturas `capturas/n4.19-*.png`. El panel corre en `http://127.0.0.1:5081`. Cada línea dice qué se hizo y qué se midió, con el tiempo desde el arranque, y cada comprobación lleva `OK` o `FALLA`. Las dos FALLA son el botón del cajón visible a 1280 y a 992 px; la otra mitad de esas dos comprobaciones, el menú lateral anclado, se cumple, como muestran sus datos.

| Captura | Qué muestra |
| --- | --- |
| `n4.19-1-tramos-12-1280.png` | `/tramos/12` a 1280 px: «Tramos» activo, el grupo «Red vial» abierto y el botón del cajón visible |
| `n4.19-2-foco-en-secciones.png` | la barra con el foco en «Secciones», que no abrió la lista |
| `n4.19-3-secciones-abierto.png` | la lista abierta con Enter |
| `n4.19-4-tema-oscuro.png` | `/bacheos` con el tema oscuro |
| `n4.19-5-991-cajon-cerrado.png` | 991 px, el cajón cerrado |
| `n4.19-6-991-cajon-abierto.png` | 991 px, el cajón abierto, con el fondo |
| `n4.19-7-foco-en-el-menu-lateral.png` | el contorno del foco en un enlace del menú lateral |

```text
inicio: 2026-12-09T13:25:14Z
$ node --version
v24.18.1
$ ls /ms-playwright
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
$ head -2 /etc/os-release
PRETTY_NAME="Ubuntu 24.04.4 LTS"
NAME="Ubuntu"
ICU del sistema: /usr/lib/x86_64-linux-gnu/libicuuc.so.74
$ /g7/out/pub/dotnet/dotnet --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.NETCore.App]
$ npm install --no-audit --no-fund playwright-core@1.62.1
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ node navegador.mjs
[   0.1 s] Chromium 151.0.7922.34
[   0.1 s] ==== EJ-N4.19: el cascarón, en http://127.0.0.1:5081 ====
[   2.3 s] --- 1. /tramos/12 a 1280 px: el circuito, el ítem activo y el menú lateral anclado
[   3.2 s] websocket del circuito: ws://127.0.0.1:5081/_blazor?id=…
[   3.2 s] {"ancho":1280,"tema":"(sin atributo)","guardado":null,"activo":["Tramos aria-current=page"],"gruposAbiertos":["grupo-red-vial"],"secciones":{"aria-expanded":"false","hidden":true,"barra":"flex"},"usuario":{"aria-expanded":"false","hidden":true},"lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false},"botonDelCajon":"flex","fondo":false,"foco":"h1 «Tramo 12»"}
[   3.2 s] OK    un solo ítem activo, «Tramos»
[   3.2 s] FALLA a 1280 px el menú lateral está anclado y el botón del cajón no se ve
[   3.3 s] --- 2. El menú horizontal con el teclado: Tab hasta «Secciones»
[   4.6 s] recorrido con Tab: a «RN99990020» → a «RN99990030» → body → button.icon-btn.topbar__menu «» → a.brand «PV Panel vial Tramos y bacheos» → button.horizontal-nav__trigger «Secciones»
[   5.1 s] con el foco en «Secciones»: {"aria-expanded":"false","hidden":true,"barra":"flex"}
[   5.1 s] OK    el foco solo no abre la lista
[   5.1 s] anillo del foco: {"elemento":"button.horizontal-nav__trigger",":focus-visible":true,"outline-style":"solid","outline-width":"2px","outline-color":"rgb(58, 90, 120)","outline-offset":"2px"}
[   5.1 s] OK    el foco se ve: contorno sólido de 2 px
[   5.8 s] Enter: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[   5.8 s] OK    Enter abre la lista
[   6.2 s] Tab 1: foco en a «Zonas»; lista abierta
[   6.6 s] Tab 2: foco en a «Rutas»; lista abierta
[   7.0 s] Tab 3: foco en a «Tramos»; lista abierta
[   7.4 s] Tab 4: foco en a «Bacheos»; lista abierta
[   7.4 s] OK    con Tab dentro de la lista, la lista sigue abierta
[   8.0 s] Tab 5: foco en button «UE Usuario de ejemplo»; secciones {"aria-expanded":"false","hidden":true,"barra":"flex"}; usuario {"aria-expanded":"false","hidden":true}
[   8.0 s] OK    al salir el foco de la lista, se cierra
[   8.4 s] Shift+Tab: foco en button.horizontal-nav__trigger «Secciones»
[   8.9 s] Espacio: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[   8.9 s] OK    Espacio abre la lista
[   9.4 s] Escape: {"aria-expanded":"false","hidden":true,"barra":"flex"} foco en button «Secciones»
[   9.4 s] OK    Escape cierra la lista
[   9.4 s] --- 3. Con el mouse: pasar por encima, clic, y el otro menú
[  10.1 s] mouse encima, sin clic: {"aria-expanded":"false","hidden":true,"barra":"flex"}
[  10.1 s] OK    pasar el mouse no abre la lista
[  10.6 s] clic: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[  10.6 s] OK    el clic abre la lista
[  11.2 s] clic en el menú de usuario: secciones {"aria-expanded":"false","hidden":true,"barra":"flex"} usuario {"aria-expanded":"true","hidden":false}
[  11.2 s] OK    abrir el menú de usuario cierra la lista de secciones (el foco salió)
[  11.6 s] --- 4. Seguir un enlace de la lista: navegación mejorada, menús e ítem activo
[  13.0 s] en /bacheos: {"mismoDocumento":true,"secciones":{"aria-expanded":"false","hidden":true,"barra":"flex"},"activo":["Bacheos aria-current=page"],"gruposAbiertos":["grupo-activos"]}
[  13.0 s] OK    fue navegación mejorada: el documento es el mismo, sin recarga
[  13.0 s] OK    al navegar, la lista de secciones quedó cerrada
[  13.0 s] OK    el ítem activo pasó a «Bacheos» y se abrió su grupo
[  13.0 s] --- 5. El tema: elegir oscuro, navegar, recargar
[  14.0 s] después de «Modo oscuro»: {"tema":"dark","guardado":"oscuro","rotulo":"Modo claro"}
[  14.0 s] OK    el tema cambia, se guarda y el botón cambia su rótulo
[  15.8 s] en /rutas por navegación mejorada: {"tema":"dark","mismo":true,"cambios":["10055 ms: dark","11424 ms: dark"]}
[  15.8 s] OK    después de la navegación mejorada el tema sigue oscuro
[  16.6 s] después de recargar: {"tema":"dark","alPrimeraHoja":"dark","cambios":["11 ms: dark"]}
[  16.6 s] OK    al recargar, el tema oscuro ya está puesto cuando entra la primera hoja
[  17.5 s] vuelta al claro: (sin atributo) guardado claro
[  17.5 s] --- 6. Los puntos de corte: 1025, 1024, 992 y 991 px
[  18.9 s] 1025 px: {"barraHorizontal":"flex","botonDelCajon":"flex","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  18.9 s] OK    1025 px: el menú horizontal se ve
[  19.5 s] 1024 px: {"barraHorizontal":"none","botonDelCajon":"flex","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  19.5 s] OK    1024 px: el menú horizontal se oculta
[  20.1 s] 992 px: {"barraHorizontal":"none","botonDelCajon":"flex","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  20.1 s] FALLA 992 px: el menú lateral sigue anclado
[  20.9 s] 991 px: {"barraHorizontal":"none","botonDelCajon":"flex","lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false}}
[  20.9 s] OK    991 px: el menú lateral es un cajón cerrado y aparece su botón
[  21.1 s] --- 7. El cajón a 991 px: abrir, cerrar con el fondo, cerrar al navegar
[  21.8 s] botón del cajón: {"lateral":{"x":0,"ancho":300,"visibility":"visible","transform":"none","is-open":true},"fondo":true}
[  21.8 s] OK    el botón abre el cajón, con el fondo
[  22.5 s] clic en el fondo: {"lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false},"fondo":false}
[  22.5 s] OK    el fondo cierra el cajón
[  24.1 s] enlace del cajón a /zonas: {"mismoDocumento":true,"lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false},"fondo":false,"activo":["Zonas aria-current=page"]}
[  24.1 s] OK    al navegar desde el cajón, el cajón se cierra y el ítem activo pasa a «Zonas»
[  24.1 s] --- 8. El foco visible en el menú lateral, a 1280 px
[  25.3 s] anillo del foco en el menú lateral: {"elemento":"a.sidebar__link.is-active",":focus-visible":true,"outline-style":"solid","outline-width":"2px","outline-color":"rgb(58, 90, 120)","outline-offset":"2px"}
[  25.3 s] OK    el enlace del menú lateral muestra el foco
```

## Corrida del 2026-12-10: el aviso de reconexión de EJ-N4.4 y el botón del cajón

Lo de arriba es la corrida del 2026-12-09, tal como pasó. Esta corrida cambia dos cosas y vuelve a correr el ejemplo, con el SDK y en un navegador.

**Qué cambió.**
- **El aviso de reconexión.** Los tres archivos del modal de la plantilla (`Components/Layout/ReconnectModal.razor`, `.razor.js` y `.razor.css`) se borraron. En su lugar está el aviso de EJ-N4.4, en `Components/Layout/AvisoDeReconexion.razor` y `.razor.js` (iguales a los de EJ-N4.4, salvo la ruta del módulo), y `App.razor` dice `<AvisoDeReconexion />`. Su hoja aislada, `AvisoDeReconexion.razor.css`, es la de EJ-N4.4 con dos cambios: los colores son tokens (`--warning`, `--warning-tint` y `--ink`), porque en este panel sólo `tokens.css` y `marca.css` tienen colores, y los textos se muestran con `display: inline` y no `inline-flex`, para que el contador no pierda los espacios (en EJ-N4.4 se pinta «en0segundos»). `HojaTests` ya no exceptúa ninguna hoja aislada: `HojasConColores` queda en `tokens.css` y `marca.css`.
- **El botón del cajón.** En `panel.css`, `.topbar__menu { display: none; }` pasó de la línea 44 a la 53, después de `.icon-btn`: con la misma especificidad gana la regla que viene después, y antes ganaba `.icon-btn { display: inline-flex; }`. La hoja sigue teniendo 243 líneas.

- **Fecha:** 2026-12-10. Con el SDK, de 06:01:37 a 06:05:16 (hora de Argentina; 09:01:37 a 09:05:16 UTC); en un navegador, de 06:19:18 a 06:20:20 (09:19:18 a 09:20:20 UTC).
- **Imágenes y forma de correr:** las de la corrida anterior (`mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/playwright:v1.62.1-noble`, Chromium 151.0.7922.34), sobre una copia del ejemplo en `/tmp/f` y con el repo en sólo lectura en `/rg`. El navegador recorre sólo EJ-N4.19: `EJEMPLOS=n4.19` (`capturas/navegador.mjs`, que ahora suma el bloque 9). La salida del navegador está entera en `capturas/navegador-2.txt`.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | Los archivos del aviso y la regla del botón | 0 | `Components/Layout` sin `ReconnectModal.*`; `App.razor`:L22 `<AvisoDeReconexion />`; `.icon-btn` en la L48 y `.topbar__menu { display: none; }` en la L53 |
| 2 | `dotnet build` | 0 | 0 errores y **2 avisos**, los dos `NU1903` de `Microsoft.Extensions.Validation` 10.0.13 en el proyecto de pruebas del panel: una vulnerabilidad publicada del paquete fijado en `Directory.Packages.props`, no un cambio de este ejemplo |
| 3 | Las pruebas sin base | 0 | 109 en verde: 45, 10, 17, 2 y 35 |
| 4 | `HojaTests`, con lo que revisan | 0 | 4 en verde; hojas revisadas: `AvisoDeReconexion.razor.css` y `panel.css` |
| 5 | El panel corriendo, con `curl` | 0 y 1 | `/tramos/12` trae `<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite" data-estado="oculto">`; ninguna línea con `ReconnectModal` ni `components-reconnect-first-attempt` (`grep -c` da 0, rc 1) |
| 6 | **Falla provocada:** `background: #fff4c2;` (el amarillo de EJ-N4.4) en la hoja del aviso | **1** | falla `Ningun_color_literal_fuera_de_los_tokens`: «`Components/Layout/AvisoDeReconexion.razor.css:17: background: #fff4c2;`» |
| 7 | Estado final | 0 | compila, 35 en verde y la copia igual al original |
| 8 | `dotnet publish` del panel | 0 | para el navegador |
| N | En un navegador | 0 | 30 comprobaciones, 30 OK y ninguna FALLA |

**Lo que sirve a quien escribe.**
- **El botón del cajón ya no se ve con el menú anclado:** `botonDelCajon` da `none` a 1280, 1025, 1024 y 992 px, y `flex` a 991 px (bloques 1 y 6). Las dos comprobaciones que fallaban en la corrida anterior pasan. Capturas: `capturas/n4.19-8-tramos-12-1280.png` y `capturas/n4.19-9-992-anclado.png`. Como el botón oculto no recibe foco, el recorrido con Tab de la barra ya no pasa por él (bloque 2: de `body` a la marca).
- **El aviso en el cascarón** (bloque 9): con el circuito abierto, un solo `#components-reconnect-modal`, el aviso propio, oculto. Con el servidor congelado (`SIGSTOP`), a los 29 s el aviso estaba a la vista, abajo, en el estado `reintentando`, con un solo texto: «La reconexión falló. Volvemos a intentar en 0 segundos.»; el estado `reconectando` no llegó a registrarse antes. El árbol de accesibilidad da `status` con ese texto. Lo que se pinta (`innerText`) conserva los espacios del contador. Los colores son los tokens: fondo `rgb(251, 241, 221)` = `--warning-tint` (`#fbf1dd`), borde `rgb(224, 138, 22)` = `--warning` y texto `rgb(13, 38, 34)` = `--ink`. Al reanudar el servidor (`SIGCONT`), el aviso se oculta y el menú «Secciones» vuelve a abrir con un clic: es el mismo circuito. Capturas: `capturas/n4.19-10-aviso-reconectando.png` (la página con el aviso, a 1280 px) y `capturas/n4.19-11-aviso-reintentando.png` (el aviso de cerca).
- **No se midió:** el tema oscuro del aviso, los estados `fallo`, `pausada` y `fallo-al-retomar`, y lo que anuncia un lector de pantalla.

### Salida completa, con el SDK

```text
inicio: 2026-12-10T09:01:37Z

### 0. El SDK
$ dotnet --version
10.0.403
[código de salida: 0]


### 1. El aviso en lugar del modal de la plantilla, y el botón del cajón después de .icon-btn
$ ls src/EJ-N4.19.Tramos.Panel/Components/Layout
AvisoDeReconexion.razor
AvisoDeReconexion.razor.css
AvisoDeReconexion.razor.js
MainLayout.razor
MapaDeNavegacion.cs
Navegacion.razor
[código de salida: 0]

$ grep -n 'Aviso\|Reconnect' src/EJ-N4.19.Tramos.Panel/Components/App.razor
22:    <AvisoDeReconexion />
[código de salida: 0]

$ grep -n 'topbar__menu\|^\.icon-btn {' src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css
48:.icon-btn {
53:.topbar__menu { display: none; }   /* el botón del cajón: sólo debajo de 992 px; va después de .icon-btn, que si no le gana */
231:    .topbar__menu { display: inline-flex; }
[código de salida: 0]


### 2. Compila la solución
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx 2>&1 | tail -4
    2 Warning(s)
    0 Error(s)

Time Elapsed 00:01:22.73
[código de salida: 0]

$ dotnet build EJ-N4.19-Cascaron-Panel.slnx --no-incremental 2>&1 | grep -E 'warning' | sed -E 's#/tmp/f/##' | sort -u
Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53
Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/EJ-N4.19-Cascaron-Panel.slnx]
[código de salida: 0]


### 3. Las pruebas de la solución, sin base
$ dotnet test EJ-N4.19-Cascaron-Panel.slnx --no-build --filter 'Category!=Base' 2>&1 | grep -E 'Passed!|Failed!|error'
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 21 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 29 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 336 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
[código de salida: 0]


### 4. Las pruebas de la hoja, con lo que revisan
$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --no-build --filter FullyQualifiedName~HojaTests --logger 'console;verbosity=detailed' 2>&1 | grep -E 'hojas revisadas|Passed |Failed |Total tests|Passed!|Failed!'
hojas revisadas: Components/Layout/AvisoDeReconexion.razor.css, wwwroot/css/panel.css
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [18 ms]
  Passed El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula [8 ms]
  Passed Ningun_color_literal_fuera_de_los_tokens [12 ms]
 hojas revisadas: Components/Layout/AvisoDeReconexion.razor.css, wwwroot/css/panel.css
  Passed Ningun_componente_escribe_estilos [2 ms]
Total tests: 4
[código de salida: 0]


### 5. Corre: el aviso llega en la página, oculto, con el id que busca el framework; no queda nada del modal de la plantilla
$ curl -s http://127.0.0.1:5081/tramos/12 | grep -n -A2 'components-reconnect-modal\|AvisoDeReconexion\|ReconnectModal'
13:    "./Components/Layout/AvisoDeReconexion.razor.js": "./Components/Layout/AvisoDeReconexion.an811hf2px.razor.js",
14-    "./_framework/blazor.server.js": "./_framework/blazor.server.7d17r9czpp.js",
15-    "./_framework/blazor.web.js": "./_framework/blazor.web.xmryko9e6j.js",
--
68:    <script src="Components/Layout/AvisoDeReconexion.an811hf2px.razor.js" type="module" b-qm91ui9x56></script>
69-
70:<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite" data-estado="oculto" data-nosnippet b-qm91ui9x56><span data-visible-en="reconectando" b-qm91ui9x56>
71-        Se perdió la conexión con el servidor. Estamos reconectando.
72-    </span>
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -c 'components-reconnect-first-attempt\|ReconnectModal'
0
[código de salida: 1]


### 6. Falla provocada: un color literal en la hoja del aviso (el amarillo de EJ-N4.4)
$ sed -i 's#background: var(--warning-tint);#background: \#fff4c2;#' src/EJ-N4.19.Tramos.Panel/Components/Layout/AvisoDeReconexion.razor.css && diff /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Layout/AvisoDeReconexion.razor.css src/EJ-N4.19.Tramos.Panel/Components/Layout/AvisoDeReconexion.razor.css
17c17
<     background: var(--warning-tint);
---
>     background: #fff4c2;
[código de salida: 1]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~Ningun_color_literal --logger 'console;verbosity=detailed' > /tmp/t6.txt 2>&1; rc=$?; grep -E 'AvisoDeReconexion|Failed |Passed |Passed!|Failed!' /tmp/t6.txt; exit $rc
hojas revisadas: Components/Layout/AvisoDeReconexion.razor.css, wwwroot/css/panel.css
Components/Layout/AvisoDeReconexion.razor.css:17: background: #fff4c2;
  Failed Ningun_color_literal_fuera_de_los_tokens [37 ms]
  But was:  < "Components/Layout/AvisoDeReconexion.razor.css:17: background: #fff4c2;" >
 hojas revisadas: Components/Layout/AvisoDeReconexion.razor.css, wwwroot/css/panel.css
 Components/Layout/AvisoDeReconexion.razor.css:17: background: #fff4c2;
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Layout/AvisoDeReconexion.razor.css src/EJ-N4.19.Tramos.Panel/Components/Layout/AvisoDeReconexion.razor.css
[código de salida: 0]


### 7. Estado final: compila, las pruebas del panel pasan y la copia es igual al original
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:03.00
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --no-build 2>&1 | tail -1
Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 870 ms - Tramos.Panel.Tests.dll (net10.0)
[código de salida: 0]

$ diff -r --exclude=bin --exclude=obj . /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel && echo 'la copia quedó igual al original'
la copia quedó igual al original
[código de salida: 0]


### 8. Se publica el panel para la corrida en navegador
$ dotnet publish src/EJ-N4.19.Tramos.Panel -o /g7/out/pub/ej-n4.19 2>&1 | tail -1
  EJ-N4.19.Tramos.Panel -> /g7/out/pub/ej-n4.19/
[código de salida: 0]

fin: 2026-12-10T09:05:16Z
```

### Salida completa, en un navegador

```text
inicio: 2026-12-10T09:19:18Z
$ node --version
v24.18.1
$ ls /ms-playwright
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
$ head -2 /etc/os-release
PRETTY_NAME="Ubuntu 24.04.4 LTS"
NAME="Ubuntu"
ICU del sistema: /usr/lib/x86_64-linux-gnu/libicuuc.so.74
$ /g7/out/pub/dotnet/dotnet --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.NETCore.App]
$ npm install --no-audit --no-fund playwright-core@1.62.1
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ node navegador.mjs
[   0.8 s] Chromium 151.0.7922.34
[   0.8 s] ==== EJ-N4.19: el cascarón, en http://127.0.0.1:5081 ====
[   3.1 s] --- 1. /tramos/12 a 1280 px: el circuito, el ítem activo y el menú lateral anclado
[   4.0 s] websocket del circuito: ws://127.0.0.1:5081/_blazor?id=…
[   4.0 s] {"ancho":1280,"tema":"(sin atributo)","guardado":null,"activo":["Tramos aria-current=page"],"gruposAbiertos":["grupo-red-vial"],"secciones":{"aria-expanded":"false","hidden":true,"barra":"flex"},"usuario":{"aria-expanded":"false","hidden":true},"lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false},"botonDelCajon":"none","fondo":false,"foco":"h1 «Tramo 12»"}
[   4.0 s] OK    un solo ítem activo, «Tramos»
[   4.0 s] OK    a 1280 px el menú lateral está anclado y el botón del cajón no se ve
[   4.3 s] --- 2. El menú horizontal con el teclado: Tab hasta «Secciones»
[   5.5 s] recorrido con Tab: a «RN99990020» → a «RN99990030» → body → a.brand «PV Panel vial Tramos y bacheos» → button.horizontal-nav__trigger «Secciones»
[   6.0 s] con el foco en «Secciones»: {"aria-expanded":"false","hidden":true,"barra":"flex"}
[   6.0 s] OK    el foco solo no abre la lista
[   6.0 s] anillo del foco: {"elemento":"button.horizontal-nav__trigger",":focus-visible":true,"outline-style":"solid","outline-width":"2px","outline-color":"rgb(58, 90, 120)","outline-offset":"2px"}
[   6.0 s] OK    el foco se ve: contorno sólido de 2 px
[   6.6 s] Enter: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[   6.6 s] OK    Enter abre la lista
[   7.0 s] Tab 1: foco en a «Zonas»; lista abierta
[   7.4 s] Tab 2: foco en a «Rutas»; lista abierta
[   7.8 s] Tab 3: foco en a «Tramos»; lista abierta
[   8.2 s] Tab 4: foco en a «Bacheos»; lista abierta
[   8.2 s] OK    con Tab dentro de la lista, la lista sigue abierta
[   8.8 s] Tab 5: foco en button «UE Usuario de ejemplo»; secciones {"aria-expanded":"false","hidden":true,"barra":"flex"}; usuario {"aria-expanded":"false","hidden":true}
[   8.8 s] OK    al salir el foco de la lista, se cierra
[   9.2 s] Shift+Tab: foco en button.horizontal-nav__trigger «Secciones»
[   9.7 s] Espacio: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[   9.7 s] OK    Espacio abre la lista
[  10.2 s] Escape: {"aria-expanded":"false","hidden":true,"barra":"flex"} foco en button «Secciones»
[  10.2 s] OK    Escape cierra la lista
[  10.2 s] --- 3. Con el mouse: pasar por encima, clic, y el otro menú
[  10.9 s] mouse encima, sin clic: {"aria-expanded":"false","hidden":true,"barra":"flex"}
[  10.9 s] OK    pasar el mouse no abre la lista
[  11.4 s] clic: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[  11.4 s] OK    el clic abre la lista
[  12.0 s] clic en el menú de usuario: secciones {"aria-expanded":"false","hidden":true,"barra":"flex"} usuario {"aria-expanded":"true","hidden":false}
[  12.0 s] OK    abrir el menú de usuario cierra la lista de secciones (el foco salió)
[  12.4 s] --- 4. Seguir un enlace de la lista: navegación mejorada, menús e ítem activo
[  14.3 s] en /bacheos: {"mismoDocumento":true,"secciones":{"aria-expanded":"false","hidden":true,"barra":"flex"},"activo":["Bacheos aria-current=page"],"gruposAbiertos":["grupo-activos"]}
[  14.3 s] OK    fue navegación mejorada: el documento es el mismo, sin recarga
[  14.3 s] OK    al navegar, la lista de secciones quedó cerrada
[  14.3 s] OK    el ítem activo pasó a «Bacheos» y se abrió su grupo
[  14.3 s] --- 5. El tema: elegir oscuro, navegar, recargar
[  15.2 s] después de «Modo oscuro»: {"tema":"dark","guardado":"oscuro","rotulo":"Modo claro"}
[  15.2 s] OK    el tema cambia, se guarda y el botón cambia su rótulo
[  17.4 s] en /rutas por navegación mejorada: {"tema":"dark","mismo":true,"cambios":["10428 ms: dark","12550 ms: dark"]}
[  17.4 s] OK    después de la navegación mejorada el tema sigue oscuro
[  18.7 s] después de recargar: {"tema":"dark","alPrimeraHoja":"dark","cambios":["248 ms: dark"]}
[  18.7 s] OK    al recargar, el tema oscuro ya está puesto cuando entra la primera hoja
[  19.6 s] vuelta al claro: (sin atributo) guardado claro
[  19.6 s] --- 6. Los puntos de corte: 1025, 1024, 992 y 991 px
[  21.0 s] 1025 px: {"barraHorizontal":"flex","botonDelCajon":"none","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  21.0 s] OK    1025 px: el menú horizontal se ve
[  21.6 s] 1024 px: {"barraHorizontal":"none","botonDelCajon":"none","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  21.6 s] OK    1024 px: el menú horizontal se oculta
[  22.3 s] 992 px: {"barraHorizontal":"none","botonDelCajon":"none","lateral":{"x":0,"ancho":260,"visibility":"visible","transform":"none","is-open":false}}
[  22.3 s] OK    992 px: el menú lateral sigue anclado
[  23.0 s] 991 px: {"barraHorizontal":"none","botonDelCajon":"flex","lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false}}
[  23.0 s] OK    991 px: el menú lateral es un cajón cerrado y aparece su botón
[  23.1 s] --- 7. El cajón a 991 px: abrir, cerrar con el fondo, cerrar al navegar
[  23.7 s] botón del cajón: {"lateral":{"x":0,"ancho":300,"visibility":"visible","transform":"none","is-open":true},"fondo":true}
[  23.7 s] OK    el botón abre el cajón, con el fondo
[  24.5 s] clic en el fondo: {"lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false},"fondo":false}
[  24.5 s] OK    el fondo cierra el cajón
[  26.1 s] enlace del cajón a /zonas: {"mismoDocumento":true,"lateral":{"x":-300,"ancho":300,"visibility":"hidden","transform":"matrix(1, 0, 0, 1, -300, 0)","is-open":false},"fondo":false,"activo":["Zonas aria-current=page"]}
[  26.1 s] OK    al navegar desde el cajón, el cajón se cierra y el ítem activo pasa a «Zonas»
[  26.1 s] --- 8. El foco visible en el menú lateral, a 1280 px
[  27.3 s] anillo del foco en el menú lateral: {"elemento":"a.sidebar__link.is-active",":focus-visible":true,"outline-style":"solid","outline-width":"2px","outline-color":"rgb(58, 90, 120)","outline-offset":"2px"}
[  27.3 s] OK    el enlace del menú lateral muestra el foco
[  27.3 s] --- 9. El aviso de reconexión: el servidor se congela (SIGSTOP) y vuelve (SIGCONT)
[  28.2 s] {"avisos":1,"clase":"aviso-reconexion","role":"status","data-estado":"oculto","display":"none","visible":[],"innerText":"Se perdió la conexión con el servidor. Estamos reconectando. La reconexión falló. Volvemos a intentar en segundos. No pudimos reconectar con el servidor. El servidor puso la sesión en pausa. No pudimos retomar la sesión. Reintentar la conexión Retomar la sesión","fondo":"rgb(251, 241, 221)","borde":"rgb(224, 138, 22)","texto":"rgb(13, 38, 34)","tokens":{"--warning-tint":"#fbf1dd","--warning":"#e08a16","--ink":"#0d2622"}}
[  28.2 s] OK    con el circuito abierto, un solo elemento components-reconnect-modal: el aviso propio, oculto
[  28.2 s] servidor congelado
[  57.4 s] aviso: {"avisos":1,"clase":"aviso-reconexion","role":"status","data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 0 segundos."],"innerText":"La reconexión falló. Volvemos a intentar en 0 segundos.","fondo":"rgb(251, 241, 221)","borde":"rgb(224, 138, 22)","texto":"rgb(13, 38, 34)","tokens":{"--warning-tint":"#fbf1dd","--warning":"#e08a16","--ink":"#0d2622"}}
[  57.4 s] OK    el aviso aparece abajo, con un solo texto, el de su estado
[  57.5 s] árbol de accesibilidad del aviso:
- status: La reconexión falló. Volvemos a intentar en 0 segundos.
[  57.8 s] aviso: {"data-estado":"reintentando","visible":["La reconexión falló. Volvemos a intentar en 0 segundos."],"innerText":"La reconexión falló. Volvemos a intentar en 0 segundos."}
[  57.8 s] OK    lo que se ve del contador conserva los espacios («en N segundos»)
[  57.8 s] servidor reanudado
[  58.8 s] aviso: {"data-estado":"oculto","display":"none"}
[  59.3 s] clic en «Secciones» después de volver: {"aria-expanded":"true","hidden":false,"barra":"flex"}
[  59.3 s] OK    al volver al mismo circuito el aviso se oculta y el menú sigue respondiendo
[  59.4 s] fallas: 0
[código de salida: 0]
fin: 2026-12-10T09:20:20Z
```
