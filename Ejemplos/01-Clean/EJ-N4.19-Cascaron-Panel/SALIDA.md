# EJ-N4.19 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, entre las 06:59 y las 07:02 (hora de Argentina).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Dónde:** sobre una copia del repo dentro del contenedor (`/tmp/f`); el repo se montó en sólo lectura en `/rg`, y de ahí salen los `cp` que deshacen cada falla provocada. El último paso compara la copia con el original: quedaron iguales.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro, desde la carpeta del ejemplo):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base. El panel escucha sólo en `127.0.0.1`, dentro del contenedor.
- **Sin navegador:** la imagen no trae ninguno. Lo que el navegador hace (pintar a 800 px, guardar el tema, recorrer con Tab) no está en esta salida; lo que sí está es el HTML que manda el servidor y el que dibuja bUnit al hacer clic.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N4.19-Cascaron-Panel.slnx` | 0 | las seis capas de la cadena, el panel y cinco proyectos de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet list … reference` del panel | 0 | sólo `Contracts` |
| 3 | `dotnet test … --filter "Category!=Base"` | 0 | 107 en verde: 45 Domain, 10 Application, 17 Infrastructure, 2 WebAPI y 33 del panel |
| 4 | Las 33 pruebas del panel, con su salida | 0 | 33 en verde: 23 de `CascaronTests`, 7 de `NavegacionTests` y 3 de `HojaTests` (68 clases usadas, 75 definidas) |
| 5 | El panel corriendo, con `curl` | 0 | 200 en las siete rutas y 404 en `/no-existe`; en `/tramos/12`, un solo enlace con `is-active` y `aria-current="page"`: «Tramos»; abierto el grupo «Red vial», cerrado «Activos»; `tema.js` en la línea 5 y las hojas en la 7 a la 10; `grep -c '<style'` da 0 |
| 6 | **Falla provocada 1:** `<h2 style="color:#c00">` en la lista de tramos | **1** | `grep -c '<style'` sigue dando 0; fallan `Ningun_componente_escribe_estilos` y `Ningun_color_literal_fuera_de_los_tokens`, con el archivo y la línea |
| 7 | **Falla provocada 2:** `Match="NavLinkMatch.All"` en los enlaces de sección | **1** | `/tramos` sigue marcando «Tramos»; `/tramos/RN99990020` y `/tramos/12` no marcan ningún ítem (`actual is <System.String[0]>`) |
| 8 | **Falla provocada 3:** `tema.js` después de las hojas | **1** | falla `El_tema_se_aplica_antes_que_las_hojas…`: hojas en las posiciones 3 a 6, `tema.js` en la 7 |
| 9 | Estado final | 0 | compila, 33 en verde y la copia igual al original |

## Lo que sirve a quien escribe

- **El ítem activo lo calcula `NavLink`, no el que escribe la página:** con la comparación por prefijo (la que trae `NavLink` si no se le dice otra cosa), `/tramos/12` marca «Tramos». `NavLink` pone también `aria-current="page"` sin que se lo pida (paso 5, medido en el HTML). Con `NavLinkMatch.All` sólo marca la ruta exacta, y en el detalle de un tramo el menú no dice dónde estás (paso 7). «Inicio» sí lleva `NavLinkMatch.All`: con prefijo, `""` marcaría todas las rutas.
- **«Sin `<style>`» no alcanza solo** (paso 6): un atributo `style` con un color pasa ese criterio. Lo atajan dos pruebas más: ningún `style=` y ningún color literal fuera de `tokens.css` y `marca.css`. La tercera prueba de la hoja mira que cada clase usada esté definida: una clase inventada también es CSS que alguien va a escribir.
- **El orden del `<head>` se prueba** (paso 8): `tema.js` antes de las hojas es lo que evita que la página se pinte clara y después cambie a oscura. La prueba ve el orden; el parpadeo en sí no se vio, porque no hubo navegador.
- **Un componente interactivo dentro de un layout estático:** sólo `Navegacion` declara `InteractiveServer` (desde el layout); las páginas son estáticas porque sólo muestran. El servidor igual manda el HTML del menú ya armado (prerender), y por eso `curl` y las pruebas ven el ítem activo.
- **El menú horizontal abre por foco y por clic:** la prueba de bUnit da foco y después hace clic, como hace el mouse (el foco llega antes que el clic), y el menú sigue abierto; otro clic lo cierra y Escape también.
- **Nombre de página y espacio de nombres:** una página `Tramos.razor` se llama `Tramos` y tapa el espacio de nombres `Tramos` dentro del panel: el primer build de este ejemplo falló con 42 errores CS0426 (`The type name 'Panel' does not exist in the type 'Tramos'`). Por eso las listas se llaman `ListaDeTramos`, `ListaDeZonas`, etc. Esa corrida no está en esta salida.
- **SIN VERIFICAR** (necesitan un navegador): que a 991 px el menú lateral pase a cajón y a 992 px quede anclado; que el tema se guarde y sobreviva a una recarga y a la navegación mejorada; el foco visible.
- **El registro del panel** (paso 5) trae los avisos de Data Protection y `Failed to determine the https port for redirect`, como en EJ-N1.11: no son del ejemplo.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida; los `###` separan los pasos.

```text

### 0. El SDK
$ dotnet --version
10.0.403
[código de salida: 0]


### 1. Compila la solución: las seis capas de la cadena, el panel y las pruebas
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Infrastructure.Tests/EJ-N4.19.Tramos.Infrastructure.Tests.csproj (in 11.8 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj (in 12.1 sec).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Domain.Tests/EJ-N4.19.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Application.Tests/EJ-N4.19.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.WebAPI.Tests/EJ-N4.19.Tramos.WebAPI.Tests.csproj (in 12 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/EJ-N4.19.Tramos.Panel.csproj (in 202 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Infrastructure/EJ-N4.19.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Domain/EJ-N4.19.Tramos.Domain.csproj (in 0.8 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Contracts/EJ-N4.19.Tramos.Contracts.csproj (in 0.6 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Application/EJ-N4.19.Tramos.Application.csproj (in 1 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.WebAPI/EJ-N4.19.Tramos.WebAPI.csproj (in 3.58 sec).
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

Time Elapsed 00:00:28.35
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

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 92 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 23 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 478 ms - Tramos.WebAPI.Tests.dll (net10.0)
[código de salida: 0]


### 4. Las pruebas del panel, con lo que cada una mide
$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --no-build --logger "console;verbosity=detailed"
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 33 of 33 NUnit test cases using Current Discovery mode, Non-Explicit run
/tramos/12 -> abiertos: grupo-red-vial

/bacheos -> abiertos: grupo-activos

/ -> Inicio (aria-current=page)

  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/") [272 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/zonas") [30 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/rutas") [21 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/tramos") [7 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/tramos/RN99990020") [7 ms]
  Passed Cada_seccion_trae_la_barra_el_menu_y_la_pagina("/bacheos") [6 ms]
  Passed El_grupo_del_item_activo_llega_abierto("/tramos/12","red-vial") [20 ms]
  Standard Output Messages:
 /tramos/12 -> abiertos: grupo-red-vial


  Passed El_grupo_del_item_activo_llega_abierto("/bacheos","activos") [4 ms]
  Standard Output Messages:
 /bacheos -> abiertos: grupo-activos


  Passed El_item_activo_sale_de_la_ruta("/","Inicio") [6 ms]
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


  Passed El_item_activo_sale_de_la_ruta("/tramos","Tramos") [4 ms]
  Standard Output Messages:
 /tramos -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/tramos/RN99990020","Tramos") [18 ms]
  Standard Output Messages:
 /tramos/RN99990020 -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/tramos/12","Tramos") [3 ms]
  Standard Output Messages:
 /tramos/12 -> Tramos (aria-current=page)


  Passed El_item_activo_sale_de_la_ruta("/bacheos","Bacheos") [3 ms]
  Standard Output Messages:
 /bacheos -> Bacheos (aria-current=page)


  Passed El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio [20 ms]
  Standard Output Messages:
 4: css/tokens.clf0n12ese.css
 5: css/marca.cj2jnv2vzc.css
 6: css/panel.pb6jlimoue.css
 7: Tramos.Panel.cyw6yd9i8u.styles.css
 tema.js en la posición 3


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/") [9 ms]
  Standard Output Messages:
 / -> nav.crumb | div.head | div.section-label | section.grid


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/zonas") [4 ms]
  Standard Output Messages:
 /zonas -> nav.crumb | div.head | div.section-label | div.table-wrap


/rutas -> nav.crumb | div.head | div.section-label | div.table-wrap

/tramos -> nav.crumb | div.head | div.section-label | div.table-wrap

/tramos/RN99990020 -> nav.crumb | div.head | div.section-label | div.panel

/tramos/12 -> nav.crumb | div.head | div.section-label | p.msg-state

/bacheos -> nav.crumb | div.head | div.section-label | div.table-wrap

68 clases usadas; 75 definidas en las hojas

  Passed La_pagina_tiene_cuatro_zonas_en_orden("/rutas") [3 ms]
  Standard Output Messages:
 /rutas -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos") [4 ms]
  Standard Output Messages:
 /tramos -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos/RN99990020") [5 ms]
  Standard Output Messages:
 /tramos/RN99990020 -> nav.crumb | div.head | div.section-label | div.panel


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/tramos/12") [4 ms]
  Standard Output Messages:
 /tramos/12 -> nav.crumb | div.head | div.section-label | p.msg-state


  Passed La_pagina_tiene_cuatro_zonas_en_orden("/bacheos") [3 ms]
  Standard Output Messages:
 /bacheos -> nav.crumb | div.head | div.section-label | div.table-wrap


  Passed Cada_clase_de_un_componente_esta_en_la_hoja [24 ms]
  Standard Output Messages:
 68 clases usadas; 75 definidas en las hojas


  Passed Ningun_color_literal_fuera_de_los_tokens [8 ms]
  Passed Ningun_componente_escribe_estilos [2 ms]
  Passed Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion [212 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_boton_de_tema_llama_a_tema_alternar_y_cambia_su_rotulo [6 ms]
  Passed El_cajon_abre_con_el_boton_y_cierra_con_el_fondo [5 ms]
  Passed El_cierre_de_sesion_es_un_lugar_todavia_deshabilitado [1 ms]
  Passed El_menu_de_usuario_abre_por_clic_y_cierra_con_Escape [2 ms]
  Passed El_menu_horizontal_abre_por_foco_y_por_clic [4 ms]
  Passed Los_grupos_son_un_acordeon [2 ms]

Test Run Successful.
Total tests: 33
     Passed: 33
 Total time: 1.4816 Seconds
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
                <div class="sidebar__submenu" id="grupo-activos" hidden><a href="bacheos" class="sidebar__link">Bacheos</a></div></div></nav></aside><!--Blazor:{"prerenderId":"ab339666d8fa474db205a240c61c5310"}-->
    <span class="crumb__here" aria-current="page">12</span></nav>
    <span class="section-label__count"><span class="badge">datos de ejemplo</span></span></div><p class="msg-state">No hay un tramo «12» en los datos de ejemplo.</p></main></div>
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -n -E '<html|<script|<link rel="stylesheet"'
2:<html lang="es"><head><meta charset="utf-8">
5:    <script src="js/tema.xqcioy7d4c.js"></script>
7:    <link rel="stylesheet" href="css/tokens.clf0n12ese.css" />
8:    <link rel="stylesheet" href="css/marca.cj2jnv2vzc.css" />
9:    <link rel="stylesheet" href="css/panel.pb6jlimoue.css" />
10:    <link rel="stylesheet" href="Tramos.Panel.cyw6yd9i8u.styles.css" />
11:    <script type="importmap">{
68:    <script type="module" src="Components/Layout/ReconnectModal.cyz5k529gx.razor.js" b-brnzc4zbn0></script>
93:    <script src="_framework/blazor.web.xmryko9e6j.js"></script></body></html><!--Blazor-Server-Component-State:CfDJ8Ie91f7yaHNGpp9dSGGDd0Z3Sm2LG+5F+in1JqoVTpxfLR5RilmGuoT6y1p9G+hxx2p26vxAx4FGGEG52VX9TQQib5ci4icrsNFshJXzJ+mDZmKDGbKjUO4UghWVthm2Efv89xmM4IFK9Y6Y2ZnlZ6MGyrd/nj30z+MLZZBjnt6OeCArz/+fhK9QwuX3YaBF02UvFxdUTwxo4Y+hI2z3lI3KqtunTg11DzRwlN/5RbNcDCCXriabjOZxCBW1sKJ2zMb4lQ2fv5sapJ/e3WTZkoq2wSknHpO6FKAL3dqKFIsiO9qC8Dh0us8WPbB2Mw1lemAX5V/Q6YzNJC4YgD7clEVlHd31s6avtFgwSQ1A1aCEvrXopBHCUQNc3fvik5HcuJDKN2drOMgDPkq+W1vx4/UiaJcc3Wh6m8lbCTfZKIedDWQWOCXqqSEmhGNgN0m40FV9FOvIh0SBZdzZFRkiF35frPs5S1bAiN+5RwtlEli/uTWVEcywveDtIUEvhaEG2z6FQ++jDa4XSy7rBZ0MMYvnhROxDty0trrvzNQh7FH0OAoN0TcllDeipPNyadhKHVF1HVHLsntQ/qfp+qCCFyn1PC4e7arWDhb7E7NGAI9aNHKJgd5ey6bIQPc2b2t0pn98weM7Ovkrd6kAv8XB9JRLhGiCXoNmEqT4PKKf+5Pl9I9sF7n+1DvR+GK8getFYes9wKdhKnIxyTzKaZcI+uFPBjuf3EJtLU8y7TLPZmjfsvCflqbTtCyaxWy74lNRSSTH0W6jhWxFFX0yU4HIwFHDEc+R2uo/cfSg5NjFB5fykQROQqk+dyXp9skcHe2pS9e/6j4kIkfos29ewEWOuxz0vUHgw6x4gdljrtCnESVTScNzPnMk+CLg5FcFyQM1HlU3fz4PJ2VONVw/2JzJSooOuhJGZsf6zCIHsYoPB3v5XO1UPCFnfE0FHcV8V3HhPWnKE4NaPBL1EiusbceJj7sR2nqp2KV96YJvUfgsMZt3xtQeV86PJ/vkD51r4OPcoHpqg1vGOpfq6M/W34HJJ4OIfr8pOOTLBKR6shUf6aNeYiyk2vmPMDBgMqiPnsnqH8U4gw538RdXyjXRoZk/yRBwCcwU9AW5eXe0BKzxX0au+Zu924WlndhyBl37oAYIrA==-->
[código de salida: 0]

$ curl -s http://127.0.0.1:5081/tramos/12 | grep -c '<style'
0
[código de salida: 1]

$ kill 436; sleep 1; cat /tmp/panel.log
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
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
68 clases usadas; 75 definidas en las hojas

Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>

Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [28 ms]
  Failed Ningun_color_literal_fuera_de_los_tokens [70 ms]
  Error Message:
     un color literal no cambia con el tema
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 53

1)    at Tramos.Panel.Tests.HojaTests.Ningun_color_literal_fuera_de_los_tokens() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 53


  Standard Output Messages:
 Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>


  Failed Ningun_componente_escribe_estilos [3 ms]
  Error Message:
     ni <style> ni style= en un componente
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >

  Stack Trace:
     at Tramos.Panel.Tests.HojaTests.Ningun_componente_escribe_estilos() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 42

1)    at Tramos.Panel.Tests.HojaTests.Ningun_componente_escribe_estilos() in /tmp/f/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs:line 42


  Standard Output Messages:
 Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>



Test Run Failed.
Total tests: 3
     Passed: 1
     Failed: 2
 Total time: 0.9395 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[código de salida: 0]


### 7. Falla provocada 2: el ítem de la sección compara la ruta entera (NavLinkMatch.All)
$ sed -i 's|<NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta">|<NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta" Match="NavLinkMatch.All">|' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
[código de salida: 0]

$ grep -n 'seccion.Ruta" Match' src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor
87:                        <NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta" Match="NavLinkMatch.All">@seccion.Titulo</NavLink>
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
  Passed El_item_activo_sale_de_la_ruta("/","Inicio") [441 ms]
  Passed El_item_activo_sale_de_la_ruta("/zonas","Zonas") [63 ms]
  Passed El_item_activo_sale_de_la_ruta("/rutas","Rutas") [20 ms]
  Passed El_item_activo_sale_de_la_ruta("/tramos","Tramos") [5 ms]
  Failed El_item_activo_sale_de_la_ruta("/tramos/RN99990020","Tramos") [19 ms]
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


  Failed El_item_activo_sale_de_la_ruta("/tramos/12","Tramos") [4 ms]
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


  Passed El_item_activo_sale_de_la_ruta("/bacheos","Bacheos") [6 ms]

Test Run Failed.
Total tests: 7
     Passed: 5
     Failed: 2
 Total time: 2.0150 Seconds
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
  Failed El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio [423 ms]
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
 Total time: 1.7215 Seconds
[código de salida: 1]

$ cp /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/Components/App.razor src/EJ-N4.19.Tramos.Panel/Components/App.razor
[código de salida: 0]


### 9. Estado final: compila y las pruebas del panel pasan
$ dotnet build EJ-N4.19-Cascaron-Panel.slnx 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:03.02
[código de salida: 0]

$ dotnet test tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 770 ms - Tramos.Panel.Tests.dll (net10.0)
[código de salida: 0]

$ diff -r --exclude=bin --exclude=obj . /rg/Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel && echo "la copia quedó igual al original"
la copia quedó igual al original
[código de salida: 0]

```
