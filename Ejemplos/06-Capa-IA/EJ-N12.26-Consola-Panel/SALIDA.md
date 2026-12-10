# EJ-N12.26 · Salida

La consola conversacional montada en el layout del panel de EJ-N4.20, sin modelo: las pruebas de componente (una por estado y una por regla), dos fallas provocadas en el SDK, una en el navegador, y una captura por estado a 1280, 768 y 390 px. La corrida con modelo (el adaptador de EJ-N12.25) es otra, y está en su propia sección, «Con modelo».

## Qué se corrió

- **Fecha:** SDK (A): 2026-12-10, de 07:51:14 a 07:52:18 UTC; navegador (B): 2026-12-09, de 18:54:52 a 18:55:48 UTC (hora del contenedor; en Argentina, tres horas menos). Las horas de las tarjetas de las capturas son las del contenedor (UTC).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y, para el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34, sin interfaz; digest `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`). El panel corre publicado con el runtime del SDK (ASP.NET Core 10.0.14) copiado a la carpeta de trabajo.
- **Paquetes:** los de `Directory.Packages.props` de la raíz: `Microsoft.Extensions.AI` 10.11.0 (la consola), `bunit` 2.15.2, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0 (las pruebas). En el navegador, `playwright-core` 1.62.1 de npm (la imagen trae los navegadores, no el paquete).
- **Cómo se abren los contenedores** (desde la raíz del repo; `<trabajo>` es una carpeta vacía fuera del repo):

```bash
# el SDK: compila, prueba, provoca las fallas, publica el panel y copia el runtime a <trabajo>/pub
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro -v <trabajo>:/trabajo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/corrida/sdk.sh

# el navegador: copiá antes capturas/navegador.sh y capturas/navegador.mjs a <trabajo>
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp --ipc=host -v <trabajo>:/trabajo \
  mcr.microsoft.com/playwright:v1.62.1-noble bash /trabajo/navegador.sh
```

- **Dónde:** el SDK trabaja sobre una copia del repo dentro del contenedor (la raíz, EJ-N4.20, EJ-N12.20 y EJ-N12.25, que el csproj del panel referencia por `Consola:Redaccion=modelo`, y esta carpeta, sin `bin` ni `obj`); el repo se monta en sólo lectura, y de la copia salen los `cp` que deshacen cada falla provocada. El paso 10 compara la copia con el original. La salida A ya es con esas cinco copias.
- **Sin base, sin API y sin modelo.** Las pruebas de componente no necesitan nada más. En el navegador, el panel corre cuatro veces con configuraciones distintas (A: redacción guionada y rol de carga; B: IA apagada y rol de carga; C: consola apagada; D: IA apagada y rol de consulta), con `Consola__EsperaMaxima=00:00:08`, y la API de tramos es un doble de sólo lectura en Node, con los dos tramos del conjunto de ejemplo (ILUSTRATIVOS). La consola no usa la API: el doble está para que la lista de tramos se dibuje detrás del alta.
- **La redacción por partes** del panel A la hace `ChatGuionado`, un `IChatClient` sin red que devuelve fragmentos escritos de antemano cada 700 ms. No es un modelo: está para que se vea el estado «Redactando».

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| A1 | `dotnet --version` | 0 | 10.0.403 |
| A2 | `dotnet build EJ-N12.26-Consola-Panel.slnx` | 0 | la consola, el panel, Contracts y la biblioteca de EJ-N4.20, EJ-N12.20, EJ-N12.25 y las pruebas; 0 errores y 2 avisos `NU1903`: `Microsoft.Extensions.Validation` 10.0.13, con una vulnerabilidad de severidad alta (GHSA-rqwp-67g9-2w53), en el proyecto de pruebas |
| A3 | `dotnet test` (con la salida de cada prueba) | 0 | 18 en verde: 11 de estados (E01 a E10, más E05b, el error por corte de espera) y 7 de reglas |
| A4 | `diff -ru` del panel contra el de EJ-N4.20 | 1 | cambian `AbmDeTramos.razor`, `App.razor`, `MainLayout.razor`, `ListaDeTramos.razor`, `_Imports.razor`, `Program.cs`, `appsettings.json` y `panel.css`; se suma `Datos/ConsolaDelPanel.cs`, y el `.csproj` cambia de nombre (con las referencias a EJ-N4.20 y a la consola). Las líneas «Only in … bin» y «… obj» son de la compilación del paso A2 (rc 1: hay diferencias) |
| A5 | `grep` de `localStorage`, `sessionStorage`, `MarkupString`, `<form` y `EditForm` en la consola | 1 | no hay ninguno; las dos capas de la hoja usan `var(--capa-consola)` |
| A6 | **Falla provocada 1:** el texto de la respuesta como HTML crudo (`MarkupString`) | **1** | falla 1 de 18: la marca `<a href="https://ejemplo.test/robar">` se vuelve un enlace y deja de verse como texto |
| A7 | **Falla provocada 2:** al detener, queda lo provisional en lugar de la respuesta fija | **1** | falla 1 de 18 (E03): queda «Una progresiva » en lugar de la respuesta fija |
| A8 | Estado final | 0 | 18 en verde |
| A9 | `dotnet publish` del panel y el runtime para el navegador | 0 | ASP.NET Core 10.0.14 |
| A10 | La copia de trabajo contra el original | 0 | iguales al terminar la corrida (después se escribieron `README.md`, `SALIDA.md` y las capturas) |
| B | El navegador, a 1280, 768 y 390 px | 0 | 85 comprobaciones `OK`, 0 `FALLA`; 40 capturas en `capturas/`: los diez estados a los tres anchos (`n12.26-01` a `n12.26-10`), el menú de sesión con la consola abierta (`11`), la falla provocada 3 (`11b`) y «Revisar y registrar» antes y después de ir (`12a`, `12b`) |
| B, falla provocada 3 | A 1280, la barra sin la regla que la sube a la capa de menú | — | el punto del ítem «Modo oscuro» cae en la consola, no en el menú de sesión (`n12.26-11b-falla-menu-tapado-1280.png`) |
| C | **La primera corrida en el navegador** (una falla que no se buscó) | 1 | con el alto de la barra escrito a mano (65 px), la consola tapaba el borde de abajo de la barra a 1280 (la barra mide 68,19 px) y 22 px a 390 (la barra mide 87,38 px, porque la marca ocupa dos líneas). Se cambió por la medida del navegador (`SelectorDeLaBarra`, `consola.js`), y la corrida B lo comprueba |

## Qué mirar

- **Una consola, tres superficies, un estado** (B, «superficie:»): el mismo `section#consola` es lateral de 380 px a 1280, hoja inferior a 768 (empieza cerca del 40 % del alto) y pantalla completa a 390, siempre debajo de la barra; su `z-index` es 100, el valor de `--capa-consola`. Cambiar el ancho no crea otra conversación: no hay otra.
- **El menú de sesión gana** (B, paso 11, y la falla provocada 3): la barra crea su propio contexto de apilamiento, y un menú que vive adentro no puede quedar arriba de algo que está arriba de la barra. Con la regla `.topbar:has(.is-open) { z-index: var(--capa-menu); }`, el ítem del menú es lo que está en ese punto; sin ella, es la consola.
- **Un número escrito a mano no sirve para el alto de la barra** (C): 65 px era el alto supuesto; el navegador midió 68,19 px a 1280 y 87,38 px a 390. La consola lo mide ella (`consola.js`, `seguirBarra`).
- **Lo provisional no queda** (A7, `n12.26-03-redactando-*.png`): el borrador va marcado «Borrador, sin verificar», con `aria-hidden="true"` y «Detener» arriba; al detener queda la respuesta fija con «Detuviste la redacción; esta es la respuesta fija.». Si la redacción trae un número que la respuesta fija no tiene (el guion de «¿Qué es un bacheo?» dice «340»), tampoco queda: «La redacción no pasó la verificación; esta es la respuesta fija.» (A3).
- **El texto se escribe como texto** (A6): una marca dentro de la respuesta se ve tal cual; un destino que no está en el catálogo o al que le falta un argumento no se dibuja, y un argumento con `../` va escapado (`tramos?q=..%2F..%2Fadmin%3Fx%3D1`).
- **El error repone lo escrito** (B, paso 05): la consulta que tarda más de 8 s pasa por «Buscando…» y «Sigue buscando…» (a los 5 s), y termina en «No pudimos responder ahora. Tu texto quedó en el campo.», con el texto en el campo y el foco ahí.
- **El foco** (B): al abrir, el compositor; con Escape, el botón que la abrió; en el error, el campo.
- **El foco cuando el control se va** («El foco cuando el control se va», al final): después de «Detener» y de una sugerencia, el campo; cuando la conversación vence, el título. El respaldo decide por el estado: una variante que pregunta por la referencia al compositor deja el foco en `body`, porque Blazor no anula el `@ref` del componente que salió de la página.
- **Lo que se anuncia** (A3 y B): un resumen de una línea («RN9999 tiene 2 tramos.»), «Buscando…», «Sigue buscando…», «Elegí una opción.», el error y el no disponible; nunca el texto entero ni los fragmentos.
- **Nada en el almacenamiento de la pestaña** (B, paso 04): `localStorage` y `sessionStorage` vacíos después de una conversación.
- **«Revisar y registrar»** (A3 y B, paso 12): la consola arma `tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32` desde el catálogo (D-06); el panel abre el asistente del alta con el código y la superficie puestos, y la persona sigue con «Siguiente» y «Dar de alta». A 390 la consola se cierra al ir; a 1280 y 768 queda abierta, debajo del modal (capa 800 contra 100).
- **Sin permiso** (B, paso 06): al rol de consulta no se le sugiere el alta y, si la pide, recibe la negativa útil sin destino.
- **IA apagada** (B, paso 08): la cabecera dice «Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.», no hay «Detener», y la respuesta lleva «Respuesta fija».
- **Consola apagada** (B, paso 09): con `Consola__Encendida=false` no hay `.consola-raiz` en la página.

## Salida completa

### A. En el SDK: `corrida/sdk.sh` (pasos 1 a 10)

Corrida del 2026-12-10, con `corrida/sdk.sh` tal como está (las cinco copias) y la prueba `La_redaccion_que_inventa_un_numero_no_queda_y_vuelve_la_respuesta_fija` mirando el texto de la tarjeta, no el marcado: el «340» que encontraba a veces era la hora del atributo `datetime`.

```text
inicio: 2026-12-10T07:51:14Z

################ 1. dotnet --version
10.0.403

################ 2. dotnet build EJ-N12.26-Consola-Panel.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj (in 68 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj (in 24 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 1 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj (in 8.57 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/EJ-N12.26.Consola.csproj (in 3 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/EJ-N12.25.Proveedores.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj (in 2 ms).
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/EJ-N12.26-Consola-Panel.slnx]
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj (in 11.52 sec).
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53
  EJ-N12.26.Consola -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/bin/Debug/net10.0/Consola.dll
  EJ-N4.20.Componentes -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  EJ-N4.20.Tramos.Contracts -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N12.26.Consola.Tests -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/bin/Debug/net10.0/Consola.Tests.dll
  EJ-N12.20.Tramos.Domain -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N12.20.Tramos.Application -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N12.20.Tramos.Infrastructure -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N12.25.Proveedores -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Debug/net10.0/Tramos.Proveedores.dll
  EJ-N12.26.Tramos.Panel -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
Build succeeded.
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/EJ-N12.26-Consola-Panel.slnx]
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53
    2 Warning(s)
    0 Error(s)
Time Elapsed 00:00:27.46
[rc=0]

################ 3. dotnet test EJ-N12.26-Consola-Panel.slnx (con la salida de cada prueba)
Test run for /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/bin/Debug/net10.0/Consola.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/bin/Debug/net10.0/Consola.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/bin/Debug/net10.0/Consola.Tests.dll
   NUnit3TestExecutor discovered 18 of 18 NUnit test cases using Current Discovery mode, Non-Explicit run
  <div class="consola__vacio" data-vacio=""><p class="consola__vacio-titulo">¿Qué querés saber de los tramos y los bacheos?</p>                             <p class="consola__vacio-bajada">Contesto sobre lo que muestra el panel y te llevo a la pantalla. No cargo ni borro datos.</p>                             <div class="consola__sugerencias consola__sugerencias--tarjetas" role="group" aria-label="Sugerencias"><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="5">¿Qué tramos tiene la RN9999?</button><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="6">¿Qué es una progresiva?</button><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="7">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</button></div></div>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="true" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__buscando" data-buscando="">Buscando…</p></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="true" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es una progresiva?</p><button type="button" class="btn btn--secundario consola__detener" data-accion="detener" blazor:onclick="16">Detener</button>                         <p class="consola__borrador" aria-hidden="true" data-borrador=""><span class="consola__marca">Borrador, sin verificar</span>                             Una progresiva </p></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es una progresiva?</p><p class="consola__texto" data-texto="">Progresiva: el kilómetro de la ruta donde empieza o termina un tramo.</p><p class="consola__aviso" data-aviso="">Detuviste la redacción; esta es la respuesta fija.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:48.8591201+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto" data-texto="">La ruta RN9999 tiene 2 tramos: RN99990020, pavimentado, del km 0 al 12,5; y RN99990030, no pavimentado, del km 12,5 al 20.</p><div class="consola__destinos"><a class="consola__destino" href="tramos?q=RN9999" data-destino="" blazor:onclick="15">Ver los tramos de RN9999</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.2858150+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto consola__texto--error" data-texto="">No pudimos responder ahora. Tu texto quedó en el campo.</p></article>
  Passed E01_Vacio_dice_que_sabe_contestar_y_ofrece_sugerencias_como_tarjetas [461 ms]
  Standard Output Messages:
   <div class="consola__vacio" data-vacio=""><p class="consola__vacio-titulo">¿Qué querés saber de los tramos y los bacheos?</p>                             <p class="consola__vacio-bajada">Contesto sobre lo que muestra el panel y te llevo a la pantalla. No cargo ni borro datos.</p>                             <div class="consola__sugerencias consola__sugerencias--tarjetas" role="group" aria-label="Sugerencias"><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="5">¿Qué tramos tiene la RN9999?</button><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="6">¿Qué es una progresiva?</button><button type="button" class="consola__pildora" data-sugerencia="" blazor:onclick="7">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</button></div></div>
  Passed E02_Pensando_vacia_el_campo_no_deja_mandar_otra_y_avisa_la_demora [328 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="true" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__buscando" data-buscando="">Buscando…</p></article>
  Passed E03_Redactando_muestra_el_borrador_oculto_al_lector_y_al_detener_queda_la_respuesta_fija [425 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="true" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es una progresiva?</p><button type="button" class="btn btn--secundario consola__detener" data-accion="detener" blazor:onclick="16">Detener</button>                         <p class="consola__borrador" aria-hidden="true" data-borrador=""><span class="consola__marca">Borrador, sin verificar</span>                             Una progresiva </p></article>
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es una progresiva?</p><p class="consola__texto" data-texto="">Progresiva: el kilómetro de la ruta donde empieza o termina un tramo.</p><p class="consola__aviso" data-aviso="">Detuviste la redacción; esta es la respuesta fija.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:48.8591201+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed E04_Respuesta_lleva_rotulo_de_origen_enlaces_del_catalogo_y_anuncia_solo_el_resumen [12 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto" data-texto="">La ruta RN9999 tiene 2 tramos: RN99990020, pavimentado, del km 0 al 12,5; y RN99990030, no pavimentado, del km 12,5 al 20.</p><div class="consola__destinos"><a class="consola__destino" href="tramos?q=RN9999" data-destino="" blazor:onclick="15">Ver los tramos de RN9999</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.2858150+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed E05_Error_repone_lo_escrito_y_no_ofrece_destino_ni_rotulo [8 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto consola__texto--error" data-texto="">No pudimos responder ahora. Tu texto quedó en el campo.</p></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</p><p class="consola__bloqueo" data-bloqueo="">Tu cuenta es de consulta: podés ver tramos y bacheos, pero no cargarlos. Si necesitás cargar, pedí el permiso a quien administra las cuentas.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9125400+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Cómo está el bache?</p><p class="consola__texto" data-texto="">¿De qué bache hablás?</p><div class="consola__sugerencias" role="group" aria-label="Opciones para aclarar"><button type="button" class="consola__pildora" data-opcion="" blazor:onclick="19">RN99990020, km 3,2</button><button type="button" class="consola__pildora" data-opcion="" blazor:onclick="20">RN99990020, km 8</button></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9159212+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <header class="consola__cabecera"><h2 id="consola-titulo" class="consola__titulo" tabindex="-1" blazor:elementreference="796a1672-cd49-4835-bfaa-58cd3ce5db06">Asistente del panel</h2>     <span class="consola__alcance">Consulta y te lleva: no guarda ni borra nada</span><p class="consola__motivo" data-motivo="">Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.</p><div class="consola__acciones"><button type="button" class="consola__icono" aria-label="Nueva conversación" data-accion="nueva" blazor:onclick="3"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="12" y1="5" x2="12" y2="19"></line><line x1="5" y1="12" x2="19" y2="12"></line></svg></button>         <button type="button" class="consola__icono" aria-label="Cerrar el asistente" data-accion="cerrar" blazor:onclick="4"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="6" y1="6" x2="18" y2="18"></line><line x1="18" y1="6" x2="6" y2="18"></line></svg></button></div></header>
  markup: «»
  <div class="consola__no-disponible" data-no-disponible=""><p>Esta conversación ya no está disponible.</p>                         <button type="button" class="btn btn--primario" data-accion="empezar" blazor:onclick="15">Empezar una nueva</button></div>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto" data-texto="">Mirá &lt;a href="https://ejemplo.test/robar"&gt;acá&lt;/a&gt; o en /admin.</p><div class="consola__destinos"><a class="consola__destino" href="tramos?q=..%2F..%2Fadmin%3Fx%3D1" data-destino="" blazor:onclick="19">Ver los tramos de ../../admin?x=1</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9652408+00:00">07:51</time>
        <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed E05b_Error_por_corte_de_espera [608 ms]
  Passed E06_Sin_permiso_da_la_negativa_util_y_no_arma_el_alta [3 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</p><p class="consola__bloqueo" data-bloqueo="">Tu cuenta es de consulta: podés ver tramos y bacheos, pero no cargarlos. Si necesitás cargar, pedí el permiso a quien administra las cuentas.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9125400+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed E07_Aclaracion_ofrece_rotulos_humanos_y_la_burbuja_muestra_la_eleccion [11 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Cómo está el bache?</p><p class="consola__texto" data-texto="">¿De qué bache hablás?</p><div class="consola__sugerencias" role="group" aria-label="Opciones para aclarar"><button type="button" class="consola__pildora" data-opcion="" blazor:onclick="19">RN99990020, km 3,2</button><button type="button" class="consola__pildora" data-opcion="" blazor:onclick="20">RN99990020, km 8</button></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9159212+00:00">07:51</time>         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed E08_IA_apagada_dice_el_motivo_y_sigue_con_respuestas_fijas_sin_controles_muertos [13 ms]
  Standard Output Messages:
   <header class="consola__cabecera"><h2 id="consola-titulo" class="consola__titulo" tabindex="-1" blazor:elementreference="796a1672-cd49-4835-bfaa-58cd3ce5db06">Asistente del panel</h2>     <span class="consola__alcance">Consulta y te lleva: no guarda ni borra nada</span><p class="consola__motivo" data-motivo="">Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.</p><div class="consola__acciones"><button type="button" class="consola__icono" aria-label="Nueva conversación" data-accion="nueva" blazor:onclick="3"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="12" y1="5" x2="12" y2="19"></line><line x1="5" y1="12" x2="19" y2="12"></line></svg></button>         <button type="button" class="consola__icono" aria-label="Cerrar el asistente" data-accion="cerrar" blazor:onclick="4"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="6" y1="6" x2="18" y2="18"></line><line x1="18" y1="6" x2="6" y2="18"></line></svg></button></div></header>
  Passed E09_Consola_apagada_no_deja_rastro [1 ms]
  Standard Output Messages:
   markup: «»
  Passed E10_Conversacion_no_disponible_lo_dice_y_ofrece_empezar_una_nueva [9 ms]
  Standard Output Messages:
   <div class="consola__no-disponible" data-no-disponible=""><p>Esta conversación ya no está disponible.</p>                         <button type="button" class="btn btn--primario" data-accion="empezar" blazor:onclick="15">Empezar una nueva</button></div>
  Passed El_campo_no_corta_lo_tecleado_y_dice_cuantos_sobran [3 ms]
  Passed El_chip_dice_la_pantalla_y_se_puede_quitar_y_reponer [5 ms]
  Passed El_texto_que_trae_una_marca_se_ve_como_texto_y_solo_hay_enlaces_del_catalogo [6 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué tramos tiene la RN9999?</p><p class="consola__texto" data-texto="">Mirá &lt;a href="https://ejemplo.test/robar"&gt;acá&lt;/a&gt; o en /admin.</p><div class="consola__destinos"><a class="consola__destino" href="tramos?q=..%2F..%2Fadmin%3Fx%3D1" data-destino="" blazor:onclick="19">Ver los tramos de ../../admin?x=1</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:49.9652408+00:00">07:51</time>
         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es un bacheo?</p><p class="consola__texto" data-texto="">Bacheo: un daño del pavimento registrado sobre un tramo.</p><p class="consola__aviso" data-aviso="">La redacción no pasó la verificación; esta es la respuesta fija.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:50.0068632+00:00">07:51</time>
        <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</p><p class="consola__texto" data-texto="">Armé el alta del tramo RN99990040: no pavimentado, del km 20 al 32. Revisala y confirmala en el formulario: la consola no guarda nada.</p><div class="consola__destinos"><a class="btn btn--primario consola__destino" href="tramos?alta=1&amp;codigo=RN99990040&amp;superficie=NoPavimentada&amp;desde=20&amp;hasta=32" data-destino="" blazor:onclick="15">Revisar y registrar</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:50.2033633+00:00">07:51</time>
        <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consola_es_un_dialogo_no_modal_con_nombre_y_una_region_viva [4 ms]
  Passed La_redaccion_que_inventa_un_numero_no_queda_y_vuelve_la_respuesta_fija [110 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">¿Qué es un bacheo?</p><p class="consola__texto" data-texto="">Bacheo: un daño del pavimento registrado sobre un tramo.</p><p class="consola__aviso" data-aviso="">La redacción no pasó la verificación; esta es la respuesta fija.</p><footer class="consola__pie"><time datetime="2026-12-10T07:51:50.0068632+00:00">07:51</time>
         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
  Passed La_redaccion_valida_queda_con_el_rotulo_de_la_IA [85 ms]
  Passed Revisar_y_registrar_abre_el_alta_del_panel_con_los_datos_que_armo_el_codigo [4 ms]
  Standard Output Messages:
   <article class="consola__turno" aria-labelledby="turno-1-pregunta" aria-busy="false" data-turno="1"><p class="consola__pregunta" id="turno-1-pregunta">Cargá el tramo RN99990040, no pavimentado, del km 20 al 32</p><p class="consola__texto" data-texto="">Armé el alta del tramo RN99990040: no pavimentado, del km 20 al 32. Revisala y confirmala en el formulario: la consola no guarda nada.</p><div class="consola__destinos"><a class="btn btn--primario consola__destino" href="tramos?alta=1&amp;codigo=RN99990040&amp;superficie=NoPavimentada&amp;desde=20&amp;hasta=32" data-destino="" blazor:onclick="15">Revisar y registrar</a></div><footer class="consola__pie"><time datetime="2026-12-10T07:51:50.2033633+00:00">07:51</time>
         <span class="consola__origen" data-origen="">Respuesta fija</span></footer></article>
Test Run Successful.
Total tests: 18
     Passed: 18
 Total time: 2.7299 Seconds
[rc=0]

################ 4. Lo que cambió en el panel: diff -ru contra el de EJ-N4.20
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor src/EJ-N12.26.Tramos.Panel/Components/Abm/AbmDeTramos.razor
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-09 13:02:16.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Components/Abm/AbmDeTramos.razor	2026-12-09 18:44:15.000000000 +0000
@@ -255,6 +255,17 @@
     [Parameter] public string? Q { get; set; }
     [Parameter] public string? Orden { get; set; }
 
+    /// <summary>
+    /// El alta abierta con los campos puestos: «alta=1» y los datos que armó el código de la consola (EJ-N12.26).
+    /// Los campos sólo se proponen: la persona los revisa, puede cambiarlos y confirma con «Dar de alta».
+    /// </summary>
+    [Parameter] public string? Alta { get; set; }
+    [Parameter] public string? Codigo { get; set; }
+    [Parameter] public string? Superficie { get; set; }
+    [Parameter] public string? Desde { get; set; }
+    [Parameter] public string? Hasta { get; set; }
+    private bool altaPropuestaAbierta;
+
     private static readonly IReadOnlyList<string> PasosDelAlta = ["Código y superficie", "Progresivas"];
 
     /// <summary>Los datos que tienen campo en esta pantalla, con su nombre en el JSON de la API.</summary>
@@ -297,6 +308,15 @@
     {
         estado = EstadoDeLaLista.Desde(Page, Size, Q, Orden);
         await LeerAsync();
+        if (Alta == "1" && !altaPropuestaAbierta)
+        {
+            altaPropuestaAbierta = true;
+            AbrirAlta();
+            alta!.Codigo = Codigo;
+            alta.Superficie = Superficies.Catalogo.Any(c => c.Valor == Superficie) ? Superficie! : "";
+            alta.Origen = Km(Desde);
+            alta.Destino = Km(Hasta);
+        }
     }
 
     /// <summary>La lista se lee del servidor: al llegar y después de cada acción. Nunca se filtra la página recibida.</summary>
@@ -320,6 +340,9 @@
         menuAbierto = null;
     }
 
+    private static decimal? Km(string? texto) =>
+        decimal.TryParse(texto, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var km) ? km : null;
+
     private void AbrirAlta()
     {
         Limpiar();
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/App.razor src/EJ-N12.26.Tramos.Panel/Components/App.razor
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/App.razor	2026-12-09 10:48:09.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Components/App.razor	2026-12-09 18:44:03.000000000 +0000
@@ -14,6 +14,8 @@
     <link rel="stylesheet" href="@Assets["css/tokens.css"]" />
     <link rel="stylesheet" href="@Assets["css/marca.css"]" />
     <link rel="stylesheet" href="@Assets["css/panel.css"]" />
+    @* La hoja de la consola va después de la del panel: usa sus tokens y no redefine ninguno. *@
+    <link rel="stylesheet" href="@Assets["_content/Consola/consola.css"]" />
     <link rel="stylesheet" href="@Assets["Tramos.Panel.styles.css"]" />
     <ImportMap />
     <HeadOutlet />
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Layout/MainLayout.razor src/EJ-N12.26.Tramos.Panel/Components/Layout/MainLayout.razor
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Layout/MainLayout.razor	2026-12-09 08:51:22.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Components/Layout/MainLayout.razor	2026-12-09 18:52:53.000000000 +0000
@@ -8,6 +8,10 @@
     </main>
 </div>
 
+@* La consola conversacional (EJ-N12.26): una sola vez, en el layout, para que se vea en todas las pantallas.
+   Se pone debajo de la barra: el menú de sesión y el principal quedan siempre alcanzables. *@
+<ConsolaConversacional @rendermode="InteractiveServer" SelectorDeLaBarra=".topbar" />
+
 <div id="blazor-error-ui" data-nosnippet>
     Ocurrió un error que la aplicación no manejó.
     <a href="." class="reload">Recargar</a>
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages/ListaDeTramos.razor src/EJ-N12.26.Tramos.Panel/Components/Pages/ListaDeTramos.razor
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages/ListaDeTramos.razor	2026-12-09 10:47:52.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Components/Pages/ListaDeTramos.razor	2026-12-09 18:44:15.000000000 +0000
@@ -9,11 +9,20 @@
 
 @* La página lee la dirección y se la pasa al ABM tal como llegó. Cada parámetro es string?: la conversión, con sus
    valores por omisión, es de EstadoDeLaLista. El ABM es interactivo (abre modales); la página no. *@
-<AbmDeTramos @rendermode="InteractiveServer" Page="@Page" Size="@Size" Q="@Q" Orden="@Orden" />
+<AbmDeTramos @rendermode="InteractiveServer" Page="@Page" Size="@Size" Q="@Q" Orden="@Orden"
+             Alta="@Alta" Codigo="@Codigo" Superficie="@Superficie" Desde="@Desde" Hasta="@Hasta" />
 
 @code {
     [SupplyParameterFromQuery(Name = "page")] public string? Page { get; set; }
     [SupplyParameterFromQuery(Name = "size")] public string? Size { get; set; }
     [SupplyParameterFromQuery(Name = "q")] public string? Q { get; set; }
     [SupplyParameterFromQuery(Name = "orden")] public string? Orden { get; set; }
+
+    // El alta abierta con los campos puestos (destino D-06 de la consola, EJ-N12.26). Nada se guarda hasta que la
+    // persona confirma en el asistente del alta.
+    [SupplyParameterFromQuery(Name = "alta")] public string? Alta { get; set; }
+    [SupplyParameterFromQuery(Name = "codigo")] public string? Codigo { get; set; }
+    [SupplyParameterFromQuery(Name = "superficie")] public string? Superficie { get; set; }
+    [SupplyParameterFromQuery(Name = "desde")] public string? Desde { get; set; }
+    [SupplyParameterFromQuery(Name = "hasta")] public string? Hasta { get; set; }
 }
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/_Imports.razor src/EJ-N12.26.Tramos.Panel/Components/_Imports.razor
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/_Imports.razor	2026-12-09 10:46:06.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Components/_Imports.razor	2026-12-09 18:44:03.000000000 +0000
@@ -14,3 +14,4 @@
 @using Tramos.Panel.Api
 @using Tramos.Panel.Components.Abm
 @using Componentes
+@using Consola
Only in src/EJ-N12.26.Tramos.Panel/Datos: ConsolaDelPanel.cs
Only in src/EJ-N12.26.Tramos.Panel: EJ-N12.26.Tramos.Panel.csproj
Only in /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel: EJ-N4.20.Tramos.Panel.csproj
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Program.cs src/EJ-N12.26.Tramos.Panel/Program.cs
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Program.cs	2026-12-09 10:45:57.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/Program.cs	2026-12-09 19:38:43.000000000 +0000
@@ -1,5 +1,8 @@
+using Consola;
+using Tramos.Panel.Datos;
 using Tramos.Panel.Api;
 using Tramos.Panel.Components;
+using Tramos.Proveedores;
 
 var builder = WebApplication.CreateBuilder(args);
 
@@ -12,6 +15,31 @@
     http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]
         ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»).")));
 
+// La consola conversacional (EJ-N12.26). Sin modelo: las respuestas son las del guion (RespuestasFijas) y la redacción
+// con IA está apagada, salvo que la configuración pida la redacción guionada (sin red), para ver «Redactando».
+// Con modelo, aquí se registra un Redactor sobre el adaptador del proveedor (EJ-N12.25): la consola no cambia.
+var opcionesDeLaConsola = builder.Configuration.GetSection("Consola").Get<OpcionesDeLaConsola>() ?? new();
+var redaccion = builder.Configuration["Consola:Redaccion"];
+builder.Services.AddSingleton(opcionesDeLaConsola);
+builder.Services.AddSingleton(ConsolaDelPanel.Catalogo);
+builder.Services.AddSingleton(ConsolaDelPanel.Pantallas);
+builder.Services.AddSingleton<IRespondedor>(new RespuestasFijas(RespuestasFijas.GuionDeDemostracion(TimeSpan.FromMinutes(2))));
+if (redaccion == "guionada")
+    builder.Services.AddSingleton(new Redactor(new ChatGuionado(ChatGuionado.GuionDeDemostracion, TimeSpan.FromMilliseconds(700))));
+else if (redaccion == "modelo")
+{
+    // Con modelo: el cliente de chat sale de la raíz de IA de EJ-N12.25 (IA__Proveedor, IA__Endpoint, IA__Modelo…).
+    // La consola y el Redactor no cambian: sólo conocen IChatClient.
+    var ia = builder.Configuration.GetSection(OpcionesDeProveedor.Seccion).Get<OpcionesDeProveedor>()
+        ?? throw new InvalidOperationException("Con «Consola:Redaccion=modelo», falta la sección «IA» (IA__Proveedor, IA__Endpoint, IA__Modelo).");
+    builder.Services.AddSingleton(new Redactor(RaizDeIA.CrearCliente(ia)));
+}
+else
+    opcionesDeLaConsola.MotivoIaApagada ??= "no hay un modelo configurado.";
+builder.Services.AddScoped(sp => new ConversacionDeLaConsola(
+    sp.GetRequiredService<IRespondedor>(), sp.GetRequiredService<CatalogoDeDestinos>(),
+    sp.GetRequiredService<OpcionesDeLaConsola>(), sp.GetService<Redactor>()));
+
 var app = builder.Build();
 
 // Configure the HTTP request pipeline.
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/appsettings.json src/EJ-N12.26.Tramos.Panel/appsettings.json
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/appsettings.json	2026-12-09 10:45:57.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/appsettings.json	2026-12-09 18:44:30.000000000 +0000
@@ -8,5 +8,10 @@
   "AllowedHosts": "*",
   "Api": {
     "BaseUrl": "http://127.0.0.1:5080/"
+  },
+  "Consola": {
+    "Encendida": true,
+    "Rol": "carga",
+    "EsperaMaxima": "00:00:20"
   }
 }
Only in src/EJ-N12.26.Tramos.Panel: bin
Only in src/EJ-N12.26.Tramos.Panel: obj
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/wwwroot/css/panel.css src/EJ-N12.26.Tramos.Panel/wwwroot/css/panel.css
--- /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/wwwroot/css/panel.css	2026-12-09 10:48:09.000000000 +0000
+++ src/EJ-N12.26.Tramos.Panel/wwwroot/css/panel.css	2026-12-09 18:44:03.000000000 +0000
@@ -32,10 +32,14 @@
 /* ---------- Barra superior ---------- */
 .topbar {
     grid-column: 1 / -1;
-    position: sticky; top: 0; z-index: 50;
+    position: sticky; top: 0; z-index: var(--capa-barra);
     background: var(--surface);
     border-bottom: 1px solid var(--line);
 }
+/* La barra crea su propio contexto de apilamiento: un menú que se abre dentro de ella no puede quedar por encima
+   de lo que está por encima de la barra. Mientras tiene un menú abierto, la barra entera sube a la capa de menú,
+   y el menú de sesión queda arriba de la consola (EJ-N12.26). */
+.topbar:has(.is-open) { z-index: var(--capa-menu); }
 .topbar__inner {
     display: flex; align-items: center; gap: 16px;
     padding: 12px 24px;
[rc=1]

################ 5. Lo que la consola no tiene: almacenamiento del navegador, HTML crudo, formularios
[rc=1 (1 = no hay)]
$ grep -c 'z-index' src/EJ-N12.26.Consola/wwwroot/consola.css; grep -n 'z-index' …
15:    position: fixed; right: var(--espacio-6); bottom: var(--espacio-6); z-index: var(--capa-consola);
23:    position: fixed; z-index: var(--capa-consola);

################ 6. Falla provocada 1: el texto de la respuesta como HTML crudo (MarkupString)
11:    <p class="@(Turno.Fallo ? "consola__texto consola__texto--error" : "consola__texto")" data-texto>@((MarkupString)Turno.Texto)</p>
  Failed El_texto_que_trae_una_marca_se_ve_como_texto_y_solo_hay_enlaces_del_catalogo [19 ms]
  Expected: String containing "<a href="https://ejemplo.test/robar">"
  But was:  "Mirá acá o en /admin."
Failed!  - Failed:     1, Passed:    17, Skipped:     0, Total:    18, Duration: 2 s - Consola.Tests.dll (net10.0)
[rc=1]

################ 7. Falla provocada 2: al detener, queda lo provisional en lugar de la respuesta fija
165:            turno.Texto = texto.ToString();
  Failed E03_Redactando_muestra_el_borrador_oculto_al_lector_y_al_detener_queda_la_respuesta_fija [449 ms]
  Expected string length 69 but was 15. Strings differ at index 0.
  Expected: "Progresiva: el kilómetro de la ruta donde empieza o termina u..."
  But was:  "Una progresiva "
Failed!  - Failed:     1, Passed:    17, Skipped:     0, Total:    18, Duration: 2 s - Consola.Tests.dll (net10.0)
[rc=1]

################ 8. Estado final: build y pruebas
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/EJ-N12.26-Consola-Panel.slnx]
/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj : warning NU1903: Package 'Microsoft.Extensions.Validation' 10.0.13 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 2 s - Consola.Tests.dll (net10.0)
[rc=0]

################ 9. dotnet publish del panel y el runtime para el navegador
  EJ-N12.25.Proveedores -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Release/net10.0/Tramos.Proveedores.dll
  EJ-N12.26.Tramos.Panel -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
  EJ-N12.26.Tramos.Panel -> /trabajo/pub/panel/
[rc=0]
Microsoft.AspNetCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.NETCore.App]

################ 10. La copia de trabajo y el original, iguales (salvo bin y obj)
[rc=0]
fin: 2026-12-10T07:52:18Z
```

### B. En el navegador: `capturas/navegador.sh` y `capturas/navegador.mjs` (corrida final)

```text
inicio: 2026-12-09T18:54:52Z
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
$ /trabajo/pub/dotnet/dotnet --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.NETCore.App]
$ npm install --no-audit --no-fund playwright-core@1.62.1
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ node navegador.mjs
[   0.0 s] el doble de la API escucha en http://127.0.0.1:5090
[   0.0 s] panel A (redacción guionada (sin red), rol carga) en http://127.0.0.1:5081 {"Consola__Redaccion":"guionada"}
[   0.0 s] panel B (IA apagada, rol carga) en http://127.0.0.1:5082 {}
[   0.0 s] panel C (consola apagada) en http://127.0.0.1:5083 {"Consola__Encendida":"false"}
[   0.0 s] panel D (IA apagada, rol consulta) en http://127.0.0.1:5084 {"Consola__Rol":"consulta"}
[   1.6 s] los cuatro paneles responden
[   1.8 s] Chromium 151.0.7922.34
[   1.8 s] ===== 1280 × 800 =====
[   2.7 s] OK    1280 vacío: data-estado Vacio
[   2.7 s] OK    1280 vacío: al abrir, el foco va al compositor textarea#consola-campo
[   2.7 s] 1280 superficie: {"barraAbajo":68.1875,"consola":{"top":69,"left":900,"width":380,"height":731},"zIndex":"100"}
[   2.7 s] OK    1280 la consola no tapa la barra (su borde de arriba está debajo de la barra) 
[   2.7 s] OK    1280 la capa de la consola es --capa-consola 100
[   2.7 s] OK    1280 la superficie es lateral 
[   2.8 s] captura capturas/n12.26-01-vacio-1280.png
[   3.1 s] OK    1280 Escape cierra y el foco vuelve al botón que la abrió button[data-accion=abrir]
[   3.7 s] OK    1280 pensando: data-estado 
[   3.7 s] OK    1280 pensando: el campo se vació 
[   3.7 s] OK    1280 pensando: Enviar con aria-disabled 
[   3.7 s] captura capturas/n12.26-02-pensando-1280.png
[   8.7 s] 1280 a los 5 s: «Sigue buscando…»
[  12.0 s] OK    1280 error: lo escrito volvió al campo 
[  12.0 s] OK    1280 error: el foco queda en el campo textarea#consola-campo
[  12.0 s] OK    1280 error: sin destino 
[  12.0 s] captura capturas/n12.26-05-error-1280.png
[  13.1 s] OK    1280 redactando: data-estado 
[  13.1 s] OK    1280 redactando: el borrador está oculto al lector 
[  13.2 s] captura capturas/n12.26-03-redactando-1280.png
[  15.4 s] 1280 redactado: Una progresiva es el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo. · Redactado con IA: verificá
[  15.9 s] OK    1280 respuesta: data-estado 
[  15.9 s] OK    1280 respuesta: rótulo de origen 
[  15.9 s] OK    1280 respuesta: el destino sale del catálogo 
[  15.9 s] 1280 región viva: «RN9999 tiene 2 tramos.»
[  15.9 s] 1280 almacenamiento de la pestaña: {"local":[],"sesion":[]}
[  15.9 s] OK    1280 el almacenamiento no guarda texto de la conversación 
[  15.9 s] captura capturas/n12.26-04-respuesta-1280.png
[  16.5 s] OK    1280 sin permiso: data-estado 
[  16.5 s] OK    1280 sin permiso: no arma el alta 
[  16.6 s] captura capturas/n12.26-06-sin-permiso-1280.png
[  17.0 s] OK    1280 aclaración: data-estado 
[  17.1 s] captura capturas/n12.26-07-aclaracion-1280.png
[  17.5 s] OK    1280 IA apagada: data-ia 
[  17.5 s] 1280 motivo: «Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.»
[  17.5 s] OK    1280 IA apagada: no hay Detener 
[  17.5 s] captura capturas/n12.26-08-ia-apagada-1280.png
[  18.2 s] OK    1280 consola apagada: no hay rastro 
[  18.2 s] captura capturas/n12.26-09-consola-apagada-1280.png
[  18.7 s] OK    1280 no disponible: data-estado 
[  18.7 s] captura capturas/n12.26-10-no-disponible-1280.png
[  19.1 s] OK    1280 con la consola abierta, el menú de sesión queda arriba {"punto":[1136,162],"enElMenu":true,"elemento":"user-menu__item"}
[  19.2 s] captura capturas/n12.26-11-menu-de-sesion-1280.png
[  19.4 s] FALLA PROVOCADA 1280 sin la regla de la barra, el menú de sesión queda debajo de la consola {"enElMenu":false,"elemento":"consola__vacio"}
[  19.4 s] captura capturas/n12.26-11b-falla-menu-tapado-1280.png
[  19.9 s] captura capturas/n12.26-12a-revisar-y-registrar-1280.png
[  20.4 s] 1280 dirección: /tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32
[  20.4 s] OK    1280 el alta se abrió con el código puesto 
[  20.4 s] OK    1280 y con la superficie 
[  20.4 s] 1280 consola abierta después de ir: sí
[  20.4 s] captura capturas/n12.26-12b-alta-abierta-1280.png
[  20.4 s] ===== 768 × 1024 =====
[  20.8 s] OK    768 vacío: data-estado Vacio
[  20.8 s] OK    768 vacío: al abrir, el foco va al compositor textarea#consola-campo
[  20.8 s] 768 superficie: {"barraAbajo":68.1875,"consola":{"top":409.609375,"left":0,"width":768,"height":614.390625},"zIndex":"100"}
[  20.8 s] OK    768 la consola no tapa la barra (su borde de arriba está debajo de la barra) 
[  20.8 s] OK    768 la capa de la consola es --capa-consola 100
[  20.8 s] OK    768 la superficie es hoja inferior 
[  20.8 s] captura capturas/n12.26-01-vacio-768.png
[  21.1 s] OK    768 Escape cierra y el foco vuelve al botón que la abrió button[data-accion=abrir]
[  21.5 s] OK    768 pensando: data-estado 
[  21.5 s] OK    768 pensando: el campo se vació 
[  21.5 s] OK    768 pensando: Enviar con aria-disabled 
[  21.6 s] captura capturas/n12.26-02-pensando-768.png
[  26.5 s] 768 a los 5 s: «Sigue buscando…»
[  29.8 s] OK    768 error: lo escrito volvió al campo 
[  29.8 s] OK    768 error: el foco queda en el campo textarea#consola-campo
[  29.8 s] OK    768 error: sin destino 
[  29.8 s] captura capturas/n12.26-05-error-768.png
[  30.9 s] OK    768 redactando: data-estado 
[  30.9 s] OK    768 redactando: el borrador está oculto al lector 
[  31.0 s] captura capturas/n12.26-03-redactando-768.png
[  33.3 s] 768 redactado: Una progresiva es el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo. · Redactado con IA: verificá
[  33.6 s] OK    768 respuesta: data-estado 
[  33.6 s] OK    768 respuesta: rótulo de origen 
[  33.6 s] OK    768 respuesta: el destino sale del catálogo 
[  33.6 s] 768 región viva: «RN9999 tiene 2 tramos.»
[  33.6 s] 768 almacenamiento de la pestaña: {"local":[],"sesion":[]}
[  33.6 s] OK    768 el almacenamiento no guarda texto de la conversación 
[  33.7 s] captura capturas/n12.26-04-respuesta-768.png
[  34.1 s] OK    768 sin permiso: data-estado 
[  34.1 s] OK    768 sin permiso: no arma el alta 
[  34.1 s] captura capturas/n12.26-06-sin-permiso-768.png
[  34.5 s] OK    768 aclaración: data-estado 
[  34.5 s] captura capturas/n12.26-07-aclaracion-768.png
[  35.0 s] OK    768 IA apagada: data-ia 
[  35.0 s] 768 motivo: «Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.»
[  35.0 s] OK    768 IA apagada: no hay Detener 
[  35.1 s] captura capturas/n12.26-08-ia-apagada-768.png
[  35.7 s] OK    768 consola apagada: no hay rastro 
[  35.8 s] captura capturas/n12.26-09-consola-apagada-768.png
[  36.1 s] OK    768 no disponible: data-estado 
[  36.1 s] captura capturas/n12.26-10-no-disponible-768.png
[  36.6 s] OK    768 con la consola abierta, el menú de sesión queda arriba {"punto":[624,162],"enElMenu":true,"elemento":"user-menu__item"}
[  36.7 s] captura capturas/n12.26-11-menu-de-sesion-768.png
[  37.1 s] captura capturas/n12.26-12a-revisar-y-registrar-768.png
[  37.6 s] 768 dirección: /tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32
[  37.6 s] OK    768 el alta se abrió con el código puesto 
[  37.6 s] OK    768 y con la superficie 
[  37.6 s] 768 consola abierta después de ir: sí
[  37.6 s] captura capturas/n12.26-12b-alta-abierta-768.png
[  37.6 s] ===== 390 × 844 =====
[  38.0 s] OK    390 vacío: data-estado Vacio
[  38.0 s] OK    390 vacío: al abrir, el foco va al compositor textarea#consola-campo
[  38.0 s] 390 superficie: {"barraAbajo":87.375,"consola":{"top":88,"left":0,"width":390,"height":756},"zIndex":"100"}
[  38.0 s] OK    390 la consola no tapa la barra (su borde de arriba está debajo de la barra) 
[  38.0 s] OK    390 la capa de la consola es --capa-consola 100
[  38.0 s] OK    390 la superficie es pantalla completa 
[  38.0 s] captura capturas/n12.26-01-vacio-390.png
[  38.3 s] OK    390 Escape cierra y el foco vuelve al botón que la abrió button[data-accion=abrir]
[  38.7 s] OK    390 pensando: data-estado 
[  38.7 s] OK    390 pensando: el campo se vació 
[  38.7 s] OK    390 pensando: Enviar con aria-disabled 
[  38.7 s] captura capturas/n12.26-02-pensando-390.png
[  43.7 s] 390 a los 5 s: «Sigue buscando…»
[  47.0 s] OK    390 error: lo escrito volvió al campo 
[  47.0 s] OK    390 error: el foco queda en el campo textarea#consola-campo
[  47.0 s] OK    390 error: sin destino 
[  47.0 s] captura capturas/n12.26-05-error-390.png
[  48.0 s] OK    390 redactando: data-estado 
[  48.0 s] OK    390 redactando: el borrador está oculto al lector 
[  48.1 s] captura capturas/n12.26-03-redactando-390.png
[  50.4 s] 390 redactado: Una progresiva es el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo. · Redactado con IA: verificá
[  50.7 s] OK    390 respuesta: data-estado 
[  50.7 s] OK    390 respuesta: rótulo de origen 
[  50.7 s] OK    390 respuesta: el destino sale del catálogo 
[  50.7 s] 390 región viva: «RN9999 tiene 2 tramos.»
[  50.7 s] 390 almacenamiento de la pestaña: {"local":[],"sesion":[]}
[  50.7 s] OK    390 el almacenamiento no guarda texto de la conversación 
[  50.7 s] captura capturas/n12.26-04-respuesta-390.png
[  51.1 s] OK    390 sin permiso: data-estado 
[  51.1 s] OK    390 sin permiso: no arma el alta 
[  51.1 s] captura capturas/n12.26-06-sin-permiso-390.png
[  51.5 s] OK    390 aclaración: data-estado 
[  51.5 s] captura capturas/n12.26-07-aclaracion-390.png
[  51.9 s] OK    390 IA apagada: data-ia 
[  51.9 s] 390 motivo: «Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.»
[  51.9 s] OK    390 IA apagada: no hay Detener 
[  51.9 s] captura capturas/n12.26-08-ia-apagada-390.png
[  52.5 s] OK    390 consola apagada: no hay rastro 
[  52.5 s] captura capturas/n12.26-09-consola-apagada-390.png
[  52.9 s] OK    390 no disponible: data-estado 
[  53.0 s] captura capturas/n12.26-10-no-disponible-390.png
[  53.3 s] OK    390 con la consola abierta, el menú de sesión queda arriba {"punto":[246,180],"enElMenu":true,"elemento":"user-menu__item"}
[  53.4 s] captura capturas/n12.26-11-menu-de-sesion-390.png
[  53.8 s] captura capturas/n12.26-12a-revisar-y-registrar-390.png
[  54.3 s] 390 dirección: /tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32
[  54.3 s] OK    390 el alta se abrió con el código puesto 
[  54.3 s] OK    390 y con la superficie 
[  54.3 s] 390 consola abierta después de ir: no
[  54.3 s] OK    390 en pantalla completa, ir a un destino cierra la consola 
[  54.3 s] captura capturas/n12.26-12b-alta-abierta-390.png
[  54.4 s] fallas: 0
[código de salida: 0]
fin: 2026-12-09T18:55:48Z
```

### C. La primera corrida en el navegador: la barra tapada (sólo las líneas de la superficie y de las fallas)

```text
inicio: 2026-12-09T18:51:59Z
[   5.3 s] 1280 superficie: {"barraAbajo":68.1875,"consola":{"top":65,"left":900,"width":380,"height":735},"zIndex":"100"}
[   5.3 s] FALLA 1280 la consola no tapa la barra (su borde de arriba está debajo de la barra) 
[  25.4 s] FALLA PROVOCADA 1280 sin la regla de la barra, el menú de sesión queda debajo de la consola {"enElMenu":false,"elemento":"consola__vacio"}
[  27.3 s] 768 superficie: {"barraAbajo":68.1875,"consola":{"top":409.609375,"left":0,"width":768,"height":614.390625},"zIndex":"100"}
[  45.0 s] 390 superficie: {"barraAbajo":87.375,"consola":{"top":65,"left":0,"width":390,"height":779},"zIndex":"100"}
[  45.0 s] FALLA 390 la consola no tapa la barra (su borde de arriba está debajo de la barra) 
[  62.5 s] fallas: 2
[código de salida: 1]
fin: 2026-12-09T18:53:05Z
```

## Con modelo: el servidor Ollama local

La misma consola, con la redacción hecha por un modelo de verdad: `qwen3.5:4b` en el servidor Ollama local de EJ-N12.25 (`../EJ-N12.25-Tres-Proveedores/servidor-local/`), por el adaptador de su raíz de IA. Las secciones A, B y C quedan como estaban.

### Lo que se suma al ejemplo

- **`Program.cs` del panel:** un tercer valor de `Consola:Redaccion`, `modelo`, que arma el cliente de chat con `RaizDeIA.CrearCliente` de EJ-N12.25 a partir de la sección `IA` (`IA__Proveedor`, `IA__Endpoint`, `IA__Modelo`, `IA__Contexto`) y registra `new Redactor(<ese cliente>)`. La consola y el `Redactor` no cambian: sólo conocen `IChatClient`.
- **El csproj del panel:** una referencia a `EJ-N12.25.Proveedores` (que trae, por debajo, el puerto de EJ-N12.20).
- **Dos guiones:** `corrida/sdk-modelo.sh` (compila, repite las pruebas y publica; no llama al modelo) y `capturas/navegador-modelo.sh` con `capturas/navegador-modelo.mjs` (el panel con `Consola__Redaccion=modelo`, las dos preguntas redactables a 1280 y a 390 px).

### Qué se corrió

- **Fecha:** 2026-12-09. SDK: de 19:39:10 a 19:39:40 UTC; navegador, primera vuelta de 19:41:20 a 19:42:27 UTC y segunda de 19:42:56 a 19:43:54 UTC (en Argentina, tres horas menos). Las horas de las tarjetas son las del contenedor (UTC).
- **Servidor:** `ollama/ollama:0.40.11` detrás de `nginx:1.27.5-alpine`, con los valores por omisión del `compose.yaml` (4 CPU, 8 GB, contexto 8192, un pedido por vez). `GET /api/version`: `0.40.11`. Modelo `qwen3.5:4b`, digest `d8b0f5e9760cd1682034f292d7ef72ec46f432149be0df7574bf2d6e92e38c04`, 3.324.173.934 bytes. En CPU, sin GPU.
- **Lo que viaja en cada pedido:** la instrucción y la pregunta con su respuesta fija (`Redactor`), temperatura 0,2, tope de 120 tokens, `num_ctx` 2048 y sin razonamiento (lo pone la raíz de IA).
- **Imágenes:** las de A y B, con los mismos digest.
- **Las órdenes,** desde la raíz del repo (`<trabajo>` es una carpeta vacía fuera del repo, con los dos guiones del navegador copiados):

```bash
# 1. el servidor, desde su carpeta
(cd Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local && docker compose -p guias-ia up -d)

# 2. el SDK: compila con el adaptador, repite las pruebas y publica el panel en <trabajo>/pub
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro -v <trabajo>:/trabajo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/corrida/sdk-modelo.sh

# 3. el navegador, en la red del compose: llega al gateway por su nombre
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp --ipc=host --network guias-ia-publica \
  -e IA__Endpoint=http://guias-ia-gateway -e IA__Modelo=qwen3.5:4b -v <trabajo>:/trabajo \
  mcr.microsoft.com/playwright:v1.62.1-noble bash /trabajo/navegador-modelo.sh

# 4. al terminar, sin -v: el modelo queda en su volumen
(cd Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local && docker compose -p guias-ia down)
```

La red se llama `guias-ia-publica`: es el `name:` que le da el `compose.yaml`.

### Resultado

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` con el adaptador | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test` (las pruebas sin modelo, otra vez) | 0 | 18 de 18 |
| 3 | `dotnet publish` | 0 | en el panel publicado están `Tramos.Proveedores.dll` y `OllamaSharp.dll` |
| 4 | navegador, primera vuelta (el modelo recién cargado) | 0 | 4 de 4 redactadas y rotuladas «Redactado con IA: verificá»; 37,7 s la primera, de 6,1 a 9,2 s las otras |
| 5 | navegador, segunda vuelta | 0 | 4 de 4 redactadas; la primera parte, a los 1,7–2,1 s; el final, de 9,2 a 15,2 s; 0 comprobaciones con FALLA |

Las ocho redacciones pasaron `Redactor.EsValida`: ninguna trae números, códigos, marcas ni direcciones, y por eso se muestran. Lo que pasa la verificación no es lo mismo que lo que dice la respuesta fija:

| Vuelta y ancho | Pregunta | Lo que mostró la consola | Frente a la fija |
| --- | --- | --- | --- |
| 1 · 1280 y 390 | bacheo | «El bacheo se refiere al daño existente en el pavimento que debe ser reparado mediante una obra específica.» | **Contradice** «No es la obra de repararlo» y pierde «en un kilómetro y con su área» |
| 1 · 1280 | progresiva | «… o donde se ubica un bache.» | «bache» por «bacheo» |
| 2 · 1280 | progresiva | suma «Este dato permite a los técnicos identificar con precisión la posición del defecto en la carretera para su reparación.» | agrega una afirmación que la fija no trae |
| 2 · 390 | bacheo | «… dentro de un tramo específico de un kilómetro y una determinada área …» | cambia «en un kilómetro» por «de un kilómetro» |
| 2 · 1280 y 390 | bacheo | «… y no la acción de arreglarlo» / «… y no hace referencia a la ejecución de las obras …» | fiel en el sentido, más larga |

Qué mirar:
- **La verificación por números y códigos no ve el sentido.** La redacción que dice lo contrario de la fija (vuelta 1, bacheo) pasó igual, porque no trae ninguna cifra. Lo que queda entre esa redacción y el lector es el rótulo «Redactado con IA: verificá» y la respuesta fija, que la consola no muestra al lado. Medir la fidelidad de lo redactado es otra herramienta: la batería de EJ-N12.23.
- **La misma pregunta, otra respuesta.** Con temperatura 0,2, las dos redacciones de «¿Qué es un bacheo?» de la primera vuelta salieron iguales (las dos con el error), y las dos de la segunda, distintas entre sí y de las primeras. Una redacción buena en una vuelta no dice nada de la siguiente.
- **El primer pedido tarda más:** 37,7 s, con el modelo recién cargado. Los siguientes, de 6 a 15 s. La consola no corta la redacción por tiempo (`EsperaMaxima` vale para la respuesta fija): la persona tiene «Detener».
- **«Más de 20 caracteres a los 1,7–2,1 s»** es lo que tarda en verse el borrador. En la primera vuelta, la espera miraba sólo que el borrador apareciera, y aparece con su marca antes de la primera parte: por eso las capturas «redactando» de esa vuelta no quedaron, y sus tiempos de la primera parte (0,0–0,1 s) no valen. Las ocho capturas `n12.26-m1` a `m4` son de la segunda vuelta.
- **Del gateway,** un renglón por pedido en la primera vuelta: `pedido=37.705 s`, `9.235 s`, `8.455 s` y `6.131 s`, todos con 200.

Capturas: `capturas/n12.26-m1-…-progresiva-1280`, `m2-…-bacheo-1280`, `m3-…-progresiva-390` y `m4-…-bacheo-390`, cada una en `redactando` y `resultado`. La salida del navegador también está en `capturas/navegador-modelo.txt`.

### D. Salida completa del SDK: `corrida/sdk-modelo.sh`

```text
inicio: 2026-12-09T19:39:10Z

################ 1. dotnet --version
10.0.403

################ 2. Lo que se suma para la corrida con modelo (Program.cs y el csproj del panel)
src/EJ-N12.26.Tramos.Panel/Program.cs:5:using Tramos.Proveedores;
src/EJ-N12.26.Tramos.Panel/Program.cs:29:else if (redaccion == "modelo")
src/EJ-N12.26.Tramos.Panel/Program.cs:35:    builder.Services.AddSingleton(new Redactor(RaizDeIA.CrearCliente(ia)));
src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj:11:    <ProjectReference Include="..\..\..\EJ-N12.25-Tres-Proveedores\src\EJ-N12.25.Proveedores\EJ-N12.25.Proveedores.csproj" />

################ 3. dotnet build EJ-N12.26-Consola-Panel.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/EJ-N12.26.Consola.csproj (in 2.88 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/EJ-N12.25.Proveedores.csproj (in 3.72 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/EJ-N12.26.Consola.Tests.csproj (in 6.63 sec).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj (in 1 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj (in 1 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 0.7 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 0.7 ms).
  Restored /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj (in 445 ms).
  EJ-N12.26.Consola -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/bin/Debug/net10.0/Consola.dll
  EJ-N4.20.Componentes -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  EJ-N4.20.Tramos.Contracts -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N12.20.Tramos.Domain -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N12.26.Consola.Tests -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/tests/EJ-N12.26.Consola.Tests/bin/Debug/net10.0/Consola.Tests.dll
  EJ-N12.20.Tramos.Application -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N12.20.Tramos.Infrastructure -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N12.25.Proveedores -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Debug/net10.0/Tramos.Proveedores.dll
  EJ-N12.26.Tramos.Panel -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
Build succeeded.
    0 Warning(s)
    0 Error(s)
Time Elapsed 00:00:16.53
[rc=0]

################ 4. dotnet test EJ-N12.26-Consola-Panel.slnx (las pruebas sin modelo, otra vez)
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 2 s - Consola.Tests.dll (net10.0)
[rc=0]

################ 5. dotnet publish del panel y el runtime para el navegador
  EJ-N12.25.Proveedores -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Release/net10.0/Tramos.Proveedores.dll
  EJ-N12.26.Tramos.Panel -> /tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
  EJ-N12.26.Tramos.Panel -> /trabajo/pub/panel/
[rc=0]
Consola.dll
Microsoft.Extensions.AI.Abstractions.dll
Microsoft.Extensions.AI.OpenAI.dll
Microsoft.Extensions.AI.dll
OllamaSharp.dll
Tramos.Application.dll
Tramos.Contracts.dll
Tramos.Domain.dll
Tramos.Infrastructure.dll
Tramos.Panel.dll
Tramos.Proveedores.dll
Microsoft.AspNetCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/trabajo/pub/dotnet/shared/Microsoft.NETCore.App]

################ 6. La copia de trabajo y el original, iguales (salvo bin y obj)
[rc=0]
fin: 2026-12-09T19:39:40Z
```

### E. Salida completa del navegador, segunda vuelta: `capturas/navegador-modelo.sh`

```text
inicio: 2026-12-09T19:42:56Z
$ node --version
v24.18.1
IA__Endpoint=http://guias-ia-gateway IA__Modelo=qwen3.5:4b
$ npm install --no-audit --no-fund playwright-core@1.62.1
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ node navegador-modelo.mjs
[   0.0 s] GET /api/version 200 {"version":"0.40.11"}
[   0.0 s] GET /api/tags 200 [{"nombre":"qwen3.5:4b","digest":"d8b0f5e9760cd1682034f292d7ef72ec46f432149be0df7574bf2d6e92e38c04","tamano":3324173934}]
[   0.0 s] panel M (redacción con modelo) en http://127.0.0.1:5085 {"Consola__Redaccion":"modelo","IA__Proveedor":"ollama","IA__Endpoint":"http://guias-ia-gateway","IA__Modelo":"qwen3.5:4b","IA__Contexto":"2048"}
[   0.9 s] Chromium 151.0.7922.34
[   0.9 s] ===== 1280 px · ¿Qué es una progresiva? =====
[   1.3 s] OK    1280 progresiva: la IA está encendida encendida
[   3.0 s] OK    1280 progresiva: data-estado mientras llegan las partes Redactando
[   3.0 s] 1280 progresiva: borrador «Una progresiva es el número»
[   3.0 s] 1280 progresiva: más de 20 caracteres del modelo a los 1.7 s
[   3.0 s] captura capturas/n12.26-m1-redactando-progresiva-1280.png
[  16.4 s] 1280 progresiva: terminó a los 15.1 s · data-estado Respuesta
[  16.4 s] 1280 progresiva: fija     «Progresiva: el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo.»
[  16.4 s] 1280 progresiva: mostrada «Una progresiva es el número que indica el kilómetro exacto de la ruta donde comienza o termina un tramo vial, o la ubicación específica de un bacheo. Este dato permite a los técnicos identificar con precisión la posición del defecto en la carretera para su reparación.»
[  16.4 s] 1280 progresiva: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  16.4 s] OK    1280 progresiva: lo mostrado es la redacción con su rótulo, o la fija con el suyo 
[  16.4 s] OK    1280 progresiva: no queda borrador 
[  16.5 s] captura capturas/n12.26-m1-resultado-progresiva-1280.png
[  16.5 s] ===== 1280 px · ¿Qué es un bacheo? =====
[  16.7 s] OK    1280 bacheo: la IA está encendida encendida
[  18.7 s] OK    1280 bacheo: data-estado mientras llegan las partes Redactando
[  18.7 s] 1280 bacheo: borrador «El bacheo se refiere al»
[  18.7 s] 1280 bacheo: más de 20 caracteres del modelo a los 2.0 s
[  18.7 s] captura capturas/n12.26-m2-redactando-bacheo-1280.png
[  31.3 s] 1280 bacheo: terminó a los 14.6 s · data-estado Respuesta
[  31.3 s] 1280 bacheo: fija     «Bacheo: un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área. No es la obra de repararlo.»
[  31.3 s] 1280 bacheo: mostrada «El bacheo se refiere al estado de deterioro o daño existente en el pavimento que requiere reparación. Es importante distinguir este concepto del trabajo de reparación, ya que el bacheo describe la condición actual del camino y no la acción de arreglarlo.»
[  31.3 s] 1280 bacheo: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  31.3 s] OK    1280 bacheo: lo mostrado es la redacción con su rótulo, o la fija con el suyo 
[  31.3 s] OK    1280 bacheo: no queda borrador 
[  31.3 s] captura capturas/n12.26-m2-resultado-bacheo-1280.png
[  31.3 s] ===== 390 px · ¿Qué es una progresiva? =====
[  31.5 s] OK    390 progresiva: la IA está encendida encendida
[  33.3 s] OK    390 progresiva: data-estado mientras llegan las partes Redactando
[  33.3 s] 390 progresiva: borrador «Una progresiva es el kil»
[  33.3 s] 390 progresiva: más de 20 caracteres del modelo a los 1.8 s
[  33.3 s] captura capturas/n12.26-m3-redactando-progresiva-390.png
[  40.8 s] 390 progresiva: terminó a los 9.2 s · data-estado Respuesta
[  40.8 s] 390 progresiva: fija     «Progresiva: el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo.»
[  40.8 s] 390 progresiva: mostrada «Una progresiva es el kilómetro exacto de la ruta donde comienza o finaliza un tramo vial o se ubica un bacheo.»
[  40.8 s] 390 progresiva: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  40.8 s] OK    390 progresiva: lo mostrado es la redacción con su rótulo, o la fija con el suyo 
[  40.8 s] OK    390 progresiva: no queda borrador 
[  40.8 s] captura capturas/n12.26-m3-resultado-progresiva-390.png
[  40.8 s] ===== 390 px · ¿Qué es un bacheo? =====
[  41.0 s] OK    390 bacheo: la IA está encendida encendida
[  43.1 s] OK    390 bacheo: data-estado mientras llegan las partes Redactando
[  43.1 s] 390 bacheo: borrador «El bacheo es el nombre»
[  43.1 s] 390 bacheo: más de 20 caracteres del modelo a los 2.1 s
[  43.1 s] captura capturas/n12.26-m4-redactando-bacheo-390.png
[  56.2 s] 390 bacheo: terminó a los 15.2 s · data-estado Respuesta
[  56.2 s] 390 bacheo: fija     «Bacheo: un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área. No es la obra de repararlo.»
[  56.2 s] 390 bacheo: mostrada «El bacheo es el nombre técnico para los daños registrados en el pavimento que se encuentran dentro de un tramo específico de un kilómetro y una determinada área. Este término describe únicamente el estado deteriorado del camino y no hace referencia a la ejecución de las obras necesarias para repararlo.»
[  56.2 s] 390 bacheo: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  56.2 s] OK    390 bacheo: lo mostrado es la redacción con su rótulo, o la fija con el suyo 
[  56.2 s] OK    390 bacheo: no queda borrador 
[  56.2 s] captura capturas/n12.26-m4-resultado-bacheo-390.png
[  56.3 s] comprobaciones con FALLA: 0
[código de salida: 0]
fin: 2026-12-09T19:43:54Z
```

### F. La primera vuelta en el navegador (las líneas de cada respuesta)

```text
inicio: 2026-12-09T19:41:20Z
[  40.1 s] 1280 progresiva: terminó a los 37.8 s · data-estado Respuesta
[  40.1 s] 1280 progresiva: mostrada «Una progresiva es el número que indica el kilómetro exacto de la ruta donde comienza o termina un tramo vial, o donde se ubica un bache.»
[  40.1 s] 1280 progresiva: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  49.7 s] 1280 bacheo: terminó a los 9.3 s · data-estado Respuesta
[  49.7 s] 1280 bacheo: mostrada «El bacheo se refiere al daño existente en el pavimento que debe ser reparado mediante una obra específica.»
[  49.7 s] 1280 bacheo: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  58.6 s] 390 progresiva: terminó a los 8.5 s · data-estado Respuesta
[  58.6 s] 390 progresiva: mostrada «Una progresiva es el kilómetro exacto de la ruta que marca el inicio o final de un tramo vial o la ubicación de un bacheo.»
[  58.6 s] 390 progresiva: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  65.0 s] 390 bacheo: terminó a los 6.2 s · data-estado Respuesta
[  65.0 s] 390 bacheo: mostrada «El bacheo se refiere al daño existente en el pavimento que debe ser reparado mediante una obra específica.»
[  65.0 s] 390 bacheo: origen «Redactado con IA: verificá» · aviso «(sin aviso)»
[  65.1 s] comprobaciones con FALLA: 0
[código de salida: 0]
fin: 2026-12-09T19:42:27Z
```

## El foco cuando el control se va

Corrió el 2026-12-10, con `ConsolaConversacional.razor` como está ahora (`DetenerAsync`, `ElegirSugerenciaAsync`, y `EnfocarEntradaAsync` que decide por el estado). Mismas imágenes y digests que arriba.

- **El SDK**, de 04:09:45 a 04:11:36 UTC: `corrida/sdk.sh` tal como está en el repo, con la orden de «Cómo se abren los contenedores», más un paso al final: la variante R, con `EnfocarEntradaAsync` preguntando sólo por la referencia, publicada aparte en `<trabajo>/pub-ref/panel`. Compila con 0 avisos y 0 errores; el paso 8 (estado final) da 18 de 18; las fallas provocadas 1 y 2 dan 1 de 18 cada una, como en A; el paso 10, la copia igual al original. En el paso 3 falló una prueba que en A había pasado, `La_redaccion_que_inventa_un_numero_no_queda_y_vuelve_la_respuesta_fija`: su aserción `Does.Not.Contain("340")` encontró «340» en la hora de la tarjeta (`datetime="2026-12-10T04:10:46.9340972+00:00"`), no en el texto. Depende de la hora en que corre.
- **El navegador**, de 04:13:02 a 04:13:49 UTC: `capturas/navegador-foco.sh` y `capturas/navegador-foco.mjs`, copiados a `<trabajo>` como en B; después, `capturas/navegador-foco-ref.mjs` con la variante R. Panel A: redacción guionada y rol de carga; panel B: IA apagada y rol de carga; panel R: la variante, IA apagada.

La variante R, en el SDK:

```text
$ diff /tmp/consola.bak src/EJ-N12.26.Consola/ConsolaConversacional.razor
146c146
<         if (Conversacion.Estado != EstadoDeLaConsola.NoDisponible && compositor is not null) await compositor.EnfocarAsync();
---
>         if (compositor is not null) await compositor.EnfocarAsync();
[rc=1]
```

`capturas/navegador-foco.txt` (sin las líneas `npm notice`):

```text
inicio: 2026-12-10T04:13:02Z
$ node --version
v24.18.1
$ npm install --no-audit --no-fund playwright-core@1.62.1
$ node navegador-foco.mjs
[   0.0 s] panel A (redacción guionada (sin red), rol carga) en http://127.0.0.1:5081
[   0.0 s] panel B (IA apagada, rol carga) en http://127.0.0.1:5082
[   9.1 s] Chromium 151.0.7922.34
[   9.1 s] ===== 1280 × 800 =====
[  25.2 s] OK    1280 la tarjeta elegida ya no está en la página 
[  25.2 s] OK    1280 una sugerencia (tarjeta): el foco pasa al campo textarea#consola-campo
[  25.4 s] OK    1280 «Detener» ya no está en la página 
[  25.4 s] OK    1280 «Detener»: el foco pasa al campo textarea#consola-campo
[  25.7 s] OK    1280 una sugerencia (píldora): el foco pasa al campo textarea#consola-campo
[  28.7 s] OK    1280 no disponible: el campo ya no está en la página 
[  28.7 s] OK    1280 no disponible: el foco va al título de la consola h2#consola-titulo
[  28.7 s] 1280 no disponible, con Tab desde el título: button[data-accion=nueva]
[  28.8 s] ===== 768 × 1024 =====
[  30.7 s] OK    768 la tarjeta elegida ya no está en la página 
[  30.7 s] OK    768 una sugerencia (tarjeta): el foco pasa al campo textarea#consola-campo
[  30.9 s] OK    768 «Detener» ya no está en la página 
[  30.9 s] OK    768 «Detener»: el foco pasa al campo textarea#consola-campo
[  31.2 s] OK    768 una sugerencia (píldora): el foco pasa al campo textarea#consola-campo
[  33.6 s] OK    768 no disponible: el campo ya no está en la página 
[  33.6 s] OK    768 no disponible: el foco va al título de la consola h2#consola-titulo
[  33.6 s] 768 no disponible, con Tab desde el título: button[data-accion=nueva]
[  33.6 s] ===== 390 × 844 =====
[  34.3 s] OK    390 la tarjeta elegida ya no está en la página 
[  34.3 s] OK    390 una sugerencia (tarjeta): el foco pasa al campo textarea#consola-campo
[  34.5 s] OK    390 «Detener» ya no está en la página 
[  34.5 s] OK    390 «Detener»: el foco pasa al campo textarea#consola-campo
[  34.8 s] OK    390 una sugerencia (píldora): el foco pasa al campo textarea#consola-campo
[  36.2 s] OK    390 no disponible: el campo ya no está en la página 
[  36.2 s] OK    390 no disponible: el foco va al título de la consola h2#consola-titulo
[  36.2 s] 390 no disponible, con Tab desde el título: button[data-accion=nueva]
[  39.9 s] OK    panel A: sin errores en el registro del servidor 
[  39.9 s] OK    panel B: sin errores en el registro del servidor 
[  39.9 s] fallas: 0
[código de salida: 0]
fin: 2026-12-10T04:13:49Z
```

`capturas/navegador-foco-ref.txt`, la variante R:

```text
R 1280: campo en la página: 0; foco después de «no disponible»: body
R 768: campo en la página: 0; foco después de «no disponible»: body
R 390: campo en la página: 0; foco después de «no disponible»: body
panel R, errores en el registro: 15       Unhandled exception rendering component: Unable to focus an invalid element. |       Microsoft.JSInterop.JSException: Unable to focus an invalid element. | fail: Microsoft.AspNetCore.Components.Server.Circuits.CircuitHost[111]
[ref rc=0]
```

Con la variante, el campo ya no está en la página y la referencia sigue sin anularse: `EnfocarEntradaAsync` llama a `EnfocarAsync` sobre un elemento que salió, el navegador responde «Unable to focus an invalid element», y el foco queda en `body`.
