# EJ-N4.12 · Salida

La vista por nivel y el estado «sin permiso» sobre la carpeta completa: EJ-N3.11 (los niveles como políticas en la API) más, en el panel, las dos políticas, `AuthorizeRouteView`, el botón del alta por nivel, la página del alta que pasa por la API y el estado «sin permiso».

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:44:47 a 08:46:33 (hora de Argentina; 11:44:47 a 11:46:33 UTC, como la muestra el contenedor), en tres tramos: pasos 1 a 8, paso 9 y pasos 10 a 14.
- **El ingreso con la API detenida** (pasos 15 a 17): 2026-12-10, de 01:12:37 a 01:15:15 (hora de Argentina; 04:12:37 a 04:15:15 UTC), en un contenedor del SDK solo, sin base y sin API, con el repositorio de sólo lectura copiado a `/tmp/repo`. El panel corre desde lo compilado en `localhost:5256` con `Api__Direccion=http://localhost:5071/`, donde no escucha nadie. La falla provocada del paso 17 pone el `EndpointsDeSesion.cs` de antes del cambio (el del paso 1), y `cp` lo deshace (`cmp`, rc 0).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, la misma de EJ-N3.11. Su digest no se midió en esta corrida: SIN VERIFICAR.
- **Paquetes:** ninguno nuevo. `AuthorizeView`, `AuthorizeRouteView` y las políticas del panel vienen con el framework; la API falsa de las pruebas usa `ConfigureTestServices`, de `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, que ya estaba.
- **Ninguna migración nueva:** el paso 2 lo comprueba.
- **Contenedores**, como en EJ-N3.11: la base y el SDK en la misma red, el SDK abierto en esta carpeta. El conjunto de ejemplo se siembra con el `psql` de la misma imagen de la base:

```bash
docker run -d --rm --name ej-n4-12-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n4-12-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

dotnet tool restore      # dotnet ef, la versión del .config de la raíz
docker stop ej-n4-12-pg  # al terminar
```

- **Las pruebas con base:** las de EJ-N3.11, sin cambios. Las pruebas nuevas son del panel y no usan base ni API: piden páginas al panel dentro de la prueba con una cookie de sesión que lleva el rol, o le ponen al panel una API falsa que responde 201, 403 o 422.
- **De punta a punta** (pasos 10 a 12): la API en `localhost:5071` y el panel en `localhost:5256`, los dos en `Development`, con el mismo directorio de claves; `curl` hace de navegador, con un archivo de cookies por cuenta. La base de la aplicación se borra, se migra (paso 8) y se siembra con `sembrar.sql` (paso 9). El primer arranque crea `admin` (nivel 4) y las cuentas de ejemplo `consulta` (nivel 1) y `carga` (nivel 2). Las claves se inventaron en la corrida, dentro del contenedor, fuera del repositorio. Las aplicaciones se levantan desde lo compilado (`dotnet bin/Debug/net10.0/….dll`) para poder pararlas y volver a levantarlas en las fallas.
- **Lo tapado:** las claves, el valor de las cookies de sesión y de antifalsificación, y el token del formulario. La hora de las cabeceras `Date:` va como `…`.
- **Las fallas provocadas** cambian el código con `sed`; el `diff` muestra el cambio y `cp` lo deshace (`cmp` lo confirma, rc 0). En las pruebas: paso 6, se borra el `[Authorize(Policy = …)]` de la página del alta del panel; paso 7, se reemplaza el `AuthorizeView` de la lista por el botón solo. De punta a punta: paso 11, la página del alta sin su política, con la API intacta; paso 12, el alta de la API sin su política, con el panel intacto.
- **Las líneas `$`** muestran cada orden; cuando la orden termina en `grep`, la salida es sólo lo que el `grep` deja pasar. Con `pipefail`, el `[rc=…]` es el de la primera orden que falló de la tubería. Del paso 5 se sacan del registro las líneas `info:` y `warn:` del panel que corre dentro de las pruebas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 2 | `has-pending-model-changes`, con `--context` para cada contexto | 0 y 0 | ningún cambio sin migrar |
| 3 | pruebas sin base | 0 | 145 en verde y 65 ignoradas (las de base): 10 de Application, 45 de Domain, 17 de Infrastructure, 7 de la API y 66 del panel (47 de EJ-N3.11 y 19 nuevas) |
| 4 | pruebas con base | 0 | 210 en verde: 10, 45, 66, 34 y 55 |
| 5 | lo que imprimen las 19 pruebas nuevas del panel | 0 | La lista: el nivel 1 no ve «Nuevo tramo» y ve «sólo consulta»; los niveles 2 y 4 ven el botón. `/tramos/nuevo`: el nivel 1 recibe **302 a `/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo`**, sin cuerpo; sin sesión, 302 a `/ingreso`; los niveles 2 y 4, el formulario. `/sin-permiso` dice el nivel y qué hacer, con `role="alert"`. Con la API falsa: el panel le manda `POST /api/tramos` con la cookie de sesión y lo escrito; 201 da el acuse «Tramo RN99990040 guardado.»; **403 da el estado «sin permiso», sin el formulario**; 422 muestra el `detail` con lo escrito intacto. Con bUnit, el enrutador dibuja `NotAuthorized` («sin permiso») al nivel 1. El menú de usuario dice el nivel |
| 6 | **falla provocada:** la página del alta sin su política | **1** | 4 en rojo: el nivel 1 y una cuenta sin rol **abren el formulario** (200); con bUnit, el enrutador ya no dibuja «sin permiso» y, sin sesión, no manda a ingresar. La lista sigue sin el botón para el nivel 1: la vista no se enteró. Sin sesión, el servidor sigue mandando a ingresar: lo cubre la política de respaldo |
| 7 | **falla provocada:** la lista sin la vista por nivel | **1** | 1 en rojo: el nivel 1 ve «Nuevo tramo». La página del alta lo sigue mandando a `/sin-permiso`: el botón y la página son dos defensas distintas, y ninguna es la de la API |
| 8 | la base de la aplicación desde cero | 0 | borrada y migrada en los dos contextos |
| 9 | `sembrar.sql` | 0 | 2 zonas, 3 rutas, 2 tramos y 1 bacheo |
| 10.1 | `consulta` en el panel | 0 | ingreso 302 a `/tramos` con la cookie; el menú dice «nivel 1 · Consulta»; la lista, «sólo consulta» y sin el botón; `/tramos/nuevo`, 302 a `/sin-permiso`, y la página dice el nivel y qué hacer |
| 10.2 | `consulta`, con la misma cookie, directo a la API | 0 | el alta, **403**; los tramos de RN9999 siguen siendo dos |
| 10.3 | `carga` en el panel | 0 | el menú dice «nivel 2 · Carga»; la lista trae el botón; el formulario (`Pedido.Codigo`, `Pedido.Superficie`, `Pedido.ProgresivaOrigenKm`, `Pedido.ProgresivaDestinoKm`); el alta por el panel da «Tramo RN99990040 guardado.» y la API lo lista; la segunda vez, «Ya existe un tramo con el código RN99990040.» |
| 11 | **falla provocada:** la página del alta sin su política, la API intacta | 0 | el nivel 1 abre el formulario (200) y envía RN99990050: el panel muestra **«sin permiso»**, porque la API respondió 403, y RN99990050 no está en la API. Es el tercer criterio de HC-7: la misma negativa en el panel, porque el panel pasa por la API |
| 12 | **falla provocada:** el alta de la API sin su política, el panel intacto | 0 | el panel sigue igual para el nivel 1 («sólo consulta», sin botón, `/tramos/nuevo` a `/sin-permiso`), pero con la misma cookie el nivel 1 llama a la API y **da de alta RN99990060 (201)**, que queda en la lista. La pantalla no protegió nada |
| 13 | estado final | 0 | los dos archivos, iguales al original (`cmp`); compila |
| 14 | los registros | 0 | las cuentas del primer arranque y, en el segundo arranque de la API, «Ya hay cuentas: no se crea el administrador inicial.»; avisos de Data Protection, del puerto y del puerto https |
| 15 | compilación y pruebas sin base, con el ingreso corregido | 0 y 0 | 0 avisos, 0 errores; 145 en verde y 65 ignoradas, como en el paso 3 |
| 16 | el ingreso por el panel **con la API detenida** | 0 | la API no contesta (`curl` da 000, rc 7, lo esperado); el ingreso de `carga` da **302 a `/ingreso?estado=sin-api&ReturnUrl=%2Ftramos`**, y esa página dice «El panel no pudo comunicarse con el sistema. Probá de nuevo en unos minutos.» |
| 17 | **falla provocada:** el ingreso de antes, sin el `catch` | 0 | el mismo ingreso da **500 Internal Server Error**, con `System.Net.Http.HttpRequestException: Connection refused` en el registro del panel. Al volver el archivo, `cmp` da 0 y compila. El rc 1 de la primera orden es el de `diff`, que encuentra las 35 líneas cambiadas (con `pipefail`) |

## Lo que sirve a quien escribe

- **Ocultar el botón no protege nada, medido** (paso 12): con la pantalla perfecta y la API sin su política, el nivel 1 escribe. Con la pantalla rota y la API intacta (paso 11), no escribe y ve «sin permiso». Quien protege es la API.
- **La vista por nivel sirve a la persona, no a la seguridad:** evita que alguien vea una acción que va a ser rechazada. Ver un botón que después da 403 es el «muestra acciones deshabilitadas que igual se ejecutan» del otro lado.
- **En el SSR estático, `NotAuthorized` no aparece** (pasos 5 y 10.1): el nivel 1 en `/tramos/nuevo` recibe un 302 sin cuerpo, de `AccessDeniedPath`, antes de que el enrutador dibuje nada. Es lo que dice Microsoft Learn ([ASP.NET Core Blazor authentication and authorization](https://learn.microsoft.com/aspnet/core/blazor/security/), consultada el 2026-12-09): el contenido de `NotAuthorized` no actúa en el SSR estático; hay que usar las técnicas del servidor, como `LoginPath`. `NotAuthorized` se vio sólo con bUnit, sin pipeline, como en el ruteo interactivo.
- **Sin el `[Authorize]` de la página, el enrutador tampoco protege** (paso 6): `AuthorizeRouteView` sólo mira la política que la página declara.
- **El estado «sin permiso» sale de dos lugares:** de la política de la página (la redirección a `/sin-permiso`) y de la respuesta de la API (el 403 en el alta). El panel no lo confunde con un rechazo de regla (422) ni muestra el código crudo.
- **Las mismas políticas en las dos aplicaciones:** el panel las arma con los roles de `Contracts`, como la API. Si una cambia y la otra no, la vista miente; lo que se cumple es lo de la API.
- **La lista del panel sigue mostrando los datos de ejemplo escritos en el panel:** el tramo dado de alta se ve en la API, no en la lista.
- El ruido que no es del ejemplo: «An issue was encountered verifying workloads» del SDK, y los avisos de Data Protection, del puerto https y de `HTTP_PORTS`.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea de cada tramo es la hora de inicio, y la última, la de fin.

```text
2026-12-09T11:44:47+00:00
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore >/dev/null
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
[rc=0]

### 1. Compilación
$ dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.98
[rc=0]

### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 3. Pruebas sin base
$ dotnet test EJ-N4.12-Consulta-Sin-Permiso.slnx --no-build 2>&1 | grep -E '^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 54 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 40 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:    17, Total:    34, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     7, Skipped:    48, Total:    55, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    66, Skipped:     0, Total:    66, Duration: 3 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

### 4. Pruebas con base
$ export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
$ dotnet test EJ-N4.12-Consulta-Sin-Permiso.slnx --no-build 2>&1 | grep -E '^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 27 msPassed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 22 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    66, Skipped:     0, Total:    66, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    55, Skipped:     0, Total:    55, Duration: 14 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. Lo que imprimen las pruebas nuevas del panel
$ dotnet test tests/EJ-N4.12.Tramos.Panel.Tests --no-build --filter "FullyQualifiedName~VistaPorNivelTests|FullyQualifiedName~AltaDesdeElPanelTests|FullyQualifiedName~RutaProtegidaTests|FullyQualifiedName~El_menu_de_usuario_muestra_el_nivel" --logger 'console;verbosity=normal' 2>&1 | grep -vE '^\s*$|^(info|warn|dbug): |^      |Standard Output Messages:' 
Test run for /repo/Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/tests/EJ-N4.12.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/tests/EJ-N4.12.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
API 201 -> Tramo RN99990040 guardado.
API 403 -> #sin-permiso: sí; formulario: no; acuse: no
API 422 -> Ya existe un tramo con el código RN99990040.; código: RN99990040
a la API: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
consulta (Consulta) -> nivel 1 · Consulta
carga (Carga) -> nivel 2 · Carga
admin (Administrador) -> nivel 4 · Administrador
tramos/nuevo · Carga -> #sin-permiso: no; formulario del alta: sí
tramos/nuevo · Consulta -> #sin-permiso: sí; formulario del alta: no
  Passed Con_201_el_acuse_dice_el_tramo [692 ms]
  Passed Con_403_el_panel_muestra_sin_permiso_aunque_haya_dibujado_el_formulario [151 ms]
  Passed Con_422_el_rechazo_dice_el_motivo_y_lo_escrito_queda [92 ms]
  Passed El_panel_le_pasa_a_la_API_la_cookie_y_lo_escrito [67 ms]
  Passed El_menu_de_usuario_muestra_el_nivel("consulta","Consulta","nivel 1 · Consulta") [161 ms]
  Passed El_menu_de_usuario_muestra_el_nivel("carga","Carga","nivel 2 · Carga") [6 ms]
  Passed El_menu_de_usuario_muestra_el_nivel("admin","Administrador","nivel 4 · Administrador") [3 ms]
  Passed Con_la_politica_el_enrutador_dibuja_el_formulario [11 ms]
  Passed Con_sesion_y_sin_la_politica_el_enrutador_dibuja_sin_permiso [6 ms]
tramos/nuevo · sin sesión -> http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
GET /tramos/nuevo · Carga -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Administrador -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Consulta -> 302 http://localhost/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
GET /tramos · Consulta -> 200; «Nuevo tramo»: no; «sólo consulta»: sí
GET /tramos · Carga -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /tramos · Administrador -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /sin-permiso · Consulta -> 200: Tu cuenta (nivel 1 · Consulta) no tiene permiso para esta acción. Con el nivel de consulta se ve todo lo que muestra el panel, pero no se cargan ni se cambian datos. Si lo necesitás, pedile el nivel de carga a quien administra el panel.
GET /tramos/nuevo · sin sesión -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
  Passed Sin_sesion_el_enrutador_manda_a_ingresar [7 ms]
  Passed Al_nivel_2_y_al_4_la_pagina_del_alta_les_dibuja_el_formulario("carga","Carga") [18 ms]
  Passed Al_nivel_2_y_al_4_la_pagina_del_alta_les_dibuja_el_formulario("admin","Administrador") [13 ms]
  Passed El_nivel_1_que_escribe_la_direccion_del_alta_va_a_sin_permiso [4 ms]
  Passed La_lista_muestra_el_alta_solo_a_quien_puede_hacerla("consulta","Consulta",False) [18 ms]
  Passed La_lista_muestra_el_alta_solo_a_quien_puede_hacerla("carga","Carga",True) [3 ms]
  Passed La_lista_muestra_el_alta_solo_a_quien_puede_hacerla("admin","Administrador",True) [2 ms]
  Passed La_pagina_sin_permiso_dice_el_nivel_y_que_hacer [18 ms]
  Passed Sin_sesion_la_direccion_del_alta_manda_a_ingresar [1 ms]
sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 302 /sin-permiso
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_cuenta_sin_rol_lee_pero_no_ve_el_alta [2 ms]
Test Run Successful.
Total tests: 19
     Passed: 19
 Total time: 1.9050 Seconds
[rc=0]

### 6. Falla provocada: la página del alta sin su política
$ sed -i '/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]
$ diff /tmp/AltaDeTramo.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
2d1
< @attribute [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet build tests/EJ-N4.12.Tramos.Panel.Tests -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet test tests/EJ-N4.12.Tramos.Panel.Tests --no-build --filter 'FullyQualifiedName~VistaPorNivelTests|FullyQualifiedName~RutaProtegidaTests' --logger 'console;verbosity=normal' 2>&1 | grep -E 'GET |tramos/nuevo|Failed |Passed!|Failed!|Expected|But was|Error Message' | grep -v 'https port'
tramos/nuevo · Carga -> #sin-permiso: no; formulario del alta: sí
tramos/nuevo · Consulta -> #sin-permiso: no; formulario del alta: sí
tramos/nuevo · sin sesión -> http://localhost/tramos/nuevo
GET /tramos/nuevo · Carga -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Administrador -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Consulta -> 200 
GET /tramos · Consulta -> 200; «Nuevo tramo»: no; «sólo consulta»: sí
GET /tramos · Carga -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /tramos · Administrador -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
  Failed Con_sesion_y_sin_la_politica_el_enrutador_dibuja_sin_permiso [32 ms]
  Error Message:
  Expected: property Count equal to 1
  But was:  0
 tramos/nuevo · Consulta -> #sin-permiso: no; formulario del alta: sí
  Failed Sin_sesion_el_enrutador_manda_a_ingresar [2 ms]
  Error Message:
  Expected: String ending with "/ingreso?ReturnUrl=%2Ftramos%2Fnuevo"
  But was:  "http://localhost/tramos/nuevo"
 tramos/nuevo · sin sesión -> http://localhost/tramos/nuevo
  Failed El_nivel_1_que_escribe_la_direccion_del_alta_va_a_sin_permiso [15 ms]
  Error Message:
  Expected: 302
  But was:  200
 GET /tramos/nuevo · Consulta -> 200 
GET /sin-permiso · Consulta -> 200: Tu cuenta (nivel 1 · Consulta) no tiene permiso para esta acción. Con el nivel de consulta se ve todo lo que muestra el panel, pero no se cargan ni se cambian datos. Si lo necesitás, pedile el nivel de carga a quien administra el panel.
GET /tramos/nuevo · sin sesión -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 200 
  Failed Una_cuenta_sin_rol_lee_pero_no_ve_el_alta [3 ms]
  Error Message:
  Expected: 302
  But was:  200
 sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 200 
[rc=1]
$ cp /tmp/AltaDeTramo.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor && cmp /tmp/AltaDeTramo.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 7. Falla provocada: la lista sin la vista por nivel
$ sed -i -e '/<AuthorizeView Policy="@Politicas.AltaYModificacion">/,/<\/AuthorizeView>/c\        <a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>' src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[rc=0]
$ diff /tmp/ListaDeTramos.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor
19,26c19
<         <AuthorizeView Policy="@Politicas.AltaYModificacion">
<             <Authorized>
<                 <a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>
<             </Authorized>
<             <NotAuthorized>
<                 <span class="badge" id="solo-consulta">sólo consulta</span>
<             </NotAuthorized>
<         </AuthorizeView>
---
>         <a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>
[rc=1]
$ dotnet build tests/EJ-N4.12.Tramos.Panel.Tests -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet test tests/EJ-N4.12.Tramos.Panel.Tests --no-build --filter 'FullyQualifiedName~VistaPorNivelTests' --logger 'console;verbosity=normal' 2>&1 | grep -E 'GET |Failed |Passed!|Failed!|Expected|But was|Error Message' | grep -v 'https port'
GET /tramos/nuevo · Carga -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Administrador -> 200; formulario: alta-de-tramo
GET /tramos/nuevo · Consulta -> 302 http://localhost/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
GET /tramos · Consulta -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /tramos · Carga -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /tramos · Administrador -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /sin-permiso · Consulta -> 200: Tu cuenta (nivel 1 · Consulta) no tiene permiso para esta acción. Con el nivel de consulta se ve todo lo que muestra el panel, pero no se cargan ni se cambian datos. Si lo necesitás, pedile el nivel de carga a quien administra el panel.
GET /tramos/nuevo · sin sesión -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 302 /sin-permiso
  Failed La_lista_muestra_el_alta_solo_a_quien_puede_hacerla("consulta","Consulta",False) [49 ms]
  Error Message:
  Expected: False
  But was:  True
 GET /tramos · Consulta -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
[rc=1]
$ cp /tmp/ListaDeTramos.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor && cmp /tmp/ListaDeTramos.razor.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[rc=0]
$ dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]

### 8. La base de la aplicación, desde cero: migrada y vacía (el conjunto de ejemplo lo siembra sembrar.sql, paso 9)
$ dotnet ef database drop --force --context TramosDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build 2>&1 | tail -1
Successfully dropped database 'tramos'.
[rc=0]
$ dotnet ef database update --context TramosDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build 2>&1 | tail -1
Done.
[rc=0]
$ dotnet ef database update --context CuentasDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build 2>&1 | tail -1
Done.
[rc=0]
2026-12-09T11:45:53+00:00

### 9. El conjunto de ejemplo en la base de la aplicación
$ docker run --rm --network container:ej-n4-12-pg -e PGPASSWORD=guias -v "$PWD/sembrar.sql":/sembrar.sql:ro postgis/postgis:18-3.7 psql -h localhost -U postgres -d tramos -v ON_ERROR_STOP=1 -f /sembrar.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
COMMIT
[rc=0]

2026-12-09T11:46:07+00:00
### 10. De punta a punta: la API y el panel, con la base sembrada
$ (cd src/EJ-N4.12.Tramos.WebAPI && AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<tapada> CuentasDeEjemplo__Clave=<tapada> dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://localhost:5071) &
(la API responde en http://localhost:5071)
$ (cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
(el panel responde en http://localhost:5256)

### 10.1 «consulta» (nivel 1) en el panel
$ curl -s -i -b consulta.txt -c consulta.txt --data-urlencode __RequestVerificationToken=<token> -d usuario=consulta --data-urlencode clave=<tapada> -d returnUrl=/tramos http://localhost:5256/cuenta/ingreso | grep -E '^(HTTP|Location|Set-Cookie)'
HTTP/1.1 302 Found
Location: /tramos
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly
[rc=0]
$ curl -s -b consulta.txt http://localhost:5256/tramos | grep -oE 'id="nivel"[^>]*>[^<]*|href="tramos/nuevo"[^>]*>[^<]*|id="solo-consulta"[^>]*>[^<]*'
id="nivel">nivel 1 &#xB7; Consulta
id="solo-consulta">sólo consulta
[rc=0]
$ curl -s -i -b consulta.txt http://localhost:5256/tramos/nuevo | grep -E '^(HTTP|Location|Content-Length)'
HTTP/1.1 302 Found
Content-Length: 0
Location: http://localhost:5256/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
[rc=0]
$ curl -s -b consulta.txt 'http://localhost:5256/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo' | tr -s ' \n' ' ' | grep -oE '<h1>.*</h1>|id="sin-permiso"[^>]*>[^<]*'
<h1>Sin <em>permiso</em></h1>
id="sin-permiso" role="alert"> Tu cuenta (nivel 1 &#xB7; Consulta) no tiene permiso para esta acción. Con el nivel de consulta se ve todo lo que muestra el panel, pero no se cargan ni se cambian datos. Si lo necesitás, pedile el nivel de carga a quien administra el panel. 
[rc=0]

### 10.2 «consulta» con la misma cookie, directo a la API: lo que el botón oculto no impide intentar
$ curl -s -i -b consulta.txt -X POST -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos | grep -E '^(HTTP|Location)|^\{'
HTTP/1.1 403 Forbidden
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-88d01c6c46289d05dde666be586f5c62-1951520db9934c33-00"}
[rc=0]
$ curl -s -b consulta.txt 'http://localhost:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"'
"codigo":"RN99990020"
"codigo":"RN99990030"
[rc=0]

### 10.3 «carga» (nivel 2) en el panel: el botón, el formulario, el alta y el rechazo
$ curl -s -i -b carga.txt -c carga.txt --data-urlencode __RequestVerificationToken=<token> -d usuario=carga --data-urlencode clave=<tapada> -d returnUrl=/tramos http://localhost:5256/cuenta/ingreso | grep -E '^(HTTP|Location|Set-Cookie)'
HTTP/1.1 302 Found
Location: /tramos
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly
[rc=0]
$ curl -s -b carga.txt http://localhost:5256/tramos | grep -oE 'id="nivel"[^>]*>[^<]*|href="tramos/nuevo"[^>]*>[^<]*|id="solo-consulta"[^>]*>[^<]*'
id="nivel">nivel 2 &#xB7; Carga
href="tramos/nuevo">Nuevo tramo
[rc=0]
$ curl -s -b carga.txt http://localhost:5256/tramos/nuevo | grep -oE '<input [^>]*name="[^"]+"|<select [^>]*name="[^"]+"' | grep -oE 'name="[^"]+"'
name="__RequestVerificationToken"
name="_handler"
name="__RequestVerificationToken"
name="Pedido.Codigo"
name="Pedido.Superficie"
name="Pedido.ProgresivaOrigenKm"
name="Pedido.ProgresivaDestinoKm"
[rc=0]
$ curl -s -b carga.txt -c carga.txt -d _handler=alta-de-tramo --data-urlencode __RequestVerificationToken=<token> -d Pedido.Codigo=RN99990040 -d Pedido.Superficie=Pavimentada -d Pedido.ProgresivaOrigenKm=20 -d Pedido.ProgresivaDestinoKm=31.5 -w '\nHTTP %{http_code}\n' http://localhost:5256/tramos/nuevo | grep -oE 'id="(acuse|rechazo|sin-permiso)"[^>]*>[^<]*|HTTP [0-9]+' | sed -E 's/ +/ /g'
id="acuse" role="status">Tramo RN99990040 guardado.
HTTP 200
[rc=0]
$ curl -s -b carga.txt 'http://localhost:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"'
"codigo":"RN99990020"
"codigo":"RN99990030"
"codigo":"RN99990040"
[rc=0]
$ curl -s -b carga.txt -c carga.txt -d _handler=alta-de-tramo --data-urlencode __RequestVerificationToken=<token> -d Pedido.Codigo=RN99990040 -d Pedido.Superficie=Pavimentada -d Pedido.ProgresivaOrigenKm=20 -d Pedido.ProgresivaDestinoKm=31.5 -w '\nHTTP %{http_code}\n' http://localhost:5256/tramos/nuevo | grep -oE 'id="(acuse|rechazo|sin-permiso)"[^>]*>[^<]*|HTTP [0-9]+' | sed -E 's/ +/ /g'
id="rechazo" role="alert">Ya existe un tramo con el c&#xF3;digo RN99990040.
HTTP 200
[rc=0]

### 11. Falla provocada: la página del alta sin su política, con la API intacta
$ sed -i '/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor && diff /tmp/A.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
2d1
< @attribute [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet build src/EJ-N4.12.Tramos.Panel -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ (cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
(el panel responde en http://localhost:5256)
$ curl -s -i -b consulta.txt http://localhost:5256/tramos/nuevo | grep -E '^HTTP|name="_handler"' | grep -oE '^HTTP[^\r]*|value="alta-de-tramo"'
HTTP/1.1 200 OK
value="alta-de-tramo"
[rc=0]
$ curl -s -b consulta.txt -c consulta.txt -d _handler=alta-de-tramo --data-urlencode __RequestVerificationToken=<token> -d Pedido.Codigo=RN99990050 -d Pedido.Superficie=Pavimentada -d Pedido.ProgresivaOrigenKm=20 -d Pedido.ProgresivaDestinoKm=31.5 -w '\nHTTP %{http_code}\n' http://localhost:5256/tramos/nuevo | grep -oE 'id="(acuse|rechazo|sin-permiso)"[^>]*>[^<]*|HTTP [0-9]+' | sed -E 's/ +/ /g'
id="sin-permiso" role="alert">
HTTP 200
[rc=0]
$ curl -s -b consulta.txt 'http://localhost:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"'
"codigo":"RN99990020"
"codigo":"RN99990030"
"codigo":"RN99990040"
[rc=0]
$ cp /tmp/A.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor && cmp /tmp/A.orig src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
[rc=0]

### 12. Falla provocada: el alta de la API sin su política, con el panel intacto
$ sed -i '/\[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.WebAPI/Controllers/TramosController.cs && diff /tmp/C.orig src/EJ-N4.12.Tramos.WebAPI/Controllers/TramosController.cs
39d38
<     [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ (cd src/EJ-N4.12.Tramos.WebAPI && AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<tapada> CuentasDeEjemplo__Clave=<tapada> dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://localhost:5071) &
(la API responde en http://localhost:5071)
$ (cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
(el panel responde en http://localhost:5256)
$ curl -s -b consulta.txt http://localhost:5256/tramos | grep -oE 'href="tramos/nuevo"[^>]*>[^<]*|id="solo-consulta"[^>]*>[^<]*'
id="solo-consulta">sólo consulta
[rc=0]
$ curl -s -i -b consulta.txt http://localhost:5256/tramos/nuevo | grep -E '^(HTTP|Location)'
HTTP/1.1 302 Found
Location: http://localhost:5256/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
[rc=0]
$ curl -s -i -b consulta.txt -X POST -H 'Content-Type: application/json' -d '{"codigo":"RN99990060","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos | grep -E '^(HTTP|Location)|^\{'
HTTP/1.1 201 Created
Location: http://localhost:5071/api/tramos/5947af5f-1224-42b8-8ef1-0668425bcbe0
[rc=0]
$ curl -s -b consulta.txt 'http://localhost:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"'
"codigo":"RN99990020"
"codigo":"RN99990030"
"codigo":"RN99990040"
"codigo":"RN99990060"
[rc=0]
$ cp /tmp/C.orig src/EJ-N4.12.Tramos.WebAPI/Controllers/TramosController.cs && cmp /tmp/C.orig src/EJ-N4.12.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

### 13. Estado final: los archivos como el original, compila
$ dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]

### 14. Los registros
$ grep -A1 -E 'Tramos.Cuentas|^(warn|fail)' /tmp/api.log | grep -v -- '^--' | sort -u | head -20
      Cuenta de ejemplo «carga», con el nivel Carga.
      Cuenta de ejemplo «consulta», con el nivel Consulta.
      No XML encryptor configured. Key {a0278175-7541-4c92-bc15-f0543c32ee26} may be persisted to storage in unencrypted form.
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
      Se creó la primera cuenta, «admin», con el nivel Administrador.
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
      Ya hay cuentas: no se crea el administrador inicial.
info: Tramos.Cuentas[0]
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
[rc=0]
$ grep -A1 -E '^(warn|fail)' /tmp/panel.log | grep -v -- '^--' | sort -u | head -20
      Failed to determine the https port for redirect.
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5256'.
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
[rc=0]
2026-12-09T11:46:33+00:00
```

### 15 a 17. El ingreso con la API detenida (2026-12-10)

```text
2026-12-10T04:12:37+00:00
$ dotnet --version
10.0.403
[rc=0]

### 15. Compilación y pruebas sin base, con el ingreso corregido
$ dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet test EJ-N4.12-Consulta-Sin-Permiso.slnx --no-build 2>&1 | grep -E '^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 37 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 61 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:    17, Total:    34, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     7, Skipped:    48, Total:    55, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    66, Skipped:     0, Total:    66, Duration: 3 s - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

### 16. El ingreso por el panel con la API detenida (nadie escucha en localhost:5071)
$ curl -s -o /dev/null -w "API 5071: %{http_code}\n" http://localhost:5071/capas
API 5071: 000
[rc=7]
$ arrancar
[rc=0]
$ ingresar
HTTP/1.1 302 Found
Location: /ingreso?estado=sin-api&ReturnUrl=%2Ftramos
[rc=0]
$ curl -s 'http://localhost:5256/ingreso?estado=sin-api&ReturnUrl=%2Ftramos' | grep -oE '<p class="msg-state"[^>]*>[^<]*' | acentos
<p class="msg-state" role="alert">El panel no pudo comunicarse con el sistema. Probá de nuevo en unos minutos.
[rc=0]
$ grep -c 'HttpRequestException' /tmp/panel.log
2
[rc=0]
$ parar
[rc=0]

### 17. Falla provocada: el ingreso de antes, sin el catch
$ cp src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs /tmp/E.corregido && cp /control/EndpointsDeSesion.orig.cs src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs && diff /tmp/E.corregido src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs | grep -c '^[<>]'
35
[rc=1]
$ dotnet build src/EJ-N4.12.Tramos.Panel -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
$ arrancar
[rc=0]
$ ingresar
HTTP/1.1 500 Internal Server Error
[rc=0]
$ grep -m1 -oE 'System.Net.Http.HttpRequestException: [^(]*' /tmp/panel.log
System.Net.Http.HttpRequestException: Connection refused 
[rc=0]
$ parar
[rc=0]
$ cp /tmp/E.corregido src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs && cmp /tmp/E.corregido src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs
[rc=0]
$ dotnet build src/EJ-N4.12.Tramos.Panel -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]
2026-12-10T04:15:15+00:00
```
