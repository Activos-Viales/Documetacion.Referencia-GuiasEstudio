# EJ-N13.3 · El contenido en un navegador — salida

## Índice

1. Qué se corrió
2. Resultado
3. Las órdenes
4. La revisión `e63fe48`: tres fallas del recorrido
5. Diferencias entre la corrida y las órdenes del lector
6. Hallazgos (para UICascaron)
7. Salida completa
8. La foto «No disponible», de cerca
9. Dos búsquedas con `git grep`
10. La versión 0.2.0: el puente 2.0.0 y el incompatible 3.0.0
11. Corrida con UICascaron 0.5.0
12. Corrida con UICascaron 0.5.1
13. Corrida con UICascaron 0.5.2
14. Corrida con UICascaron 0.5.3

## 1. Qué se corrió

El ejercicio 8 de la guía del framework, «El contenido en un navegador» (`Developer-Guide.md`), con el guion `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh` del repositorio público https://github.com/UICascaron-Framework/UICascaron, en dos revisiones:

- **`v0.1.3`** (commit `c7b7ff4414637c0647894aaa90eb65ac5c35d3d0`), la etiqueta de la plantilla que usa la guía. Las capturas de `capturas/` son de esta corrida.
- **`e63fe48`** (commit `e63fe48b4c1180ab682072d0063acd50c38a1a72`), la revisión que cita la guía para el código del contenido.

Cada revisión se exportó con `git archive <revisión>` a una carpeta aparte, sin tocar ningún clon.

- **Compilación:** imagen `fc-demo-build:f327f6144f9b`, la que el framework construye desde `Demo/contenedor/Dockerfile` (la huella `f327f6144f9b` es la misma en las dos revisiones). `dotnet --version` → `10.0.400`. `global.json` de `Demo/`: SDK 10.0.400 con `latestPatch`. El `global.json` y el `Directory.Packages.props` de la raíz de este repositorio no aplican: el código es el del framework.
- **Navegador:** imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, digest `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e` (el que fija el guion en `v0.1.3`); Node `v24.18.1`; `playwright-core` 1.62.1; Chromium headless.
- **Contenido:** v1 = 1.0.0 (la de `versionado/contenido.json`) y v2 = 1.1.0 (`-p:ContenidoVersion=1.1.0`), publicadas en Release.
- **Fecha:** 2026-12-09.

## 2. Resultado

| Revisión | Compilación | Recorrido |
| --- | --- | --- |
| `v0.1.3` | 0 advertencias, 0 errores (v1 y v2) | **97 comprobaciones OK, 0 fallas** |
| `e63fe48` | 0 advertencias, 0 errores (v1 y v2) | 84 OK, **3 fallas** (§4) |

La guía del framework dice, en las dos revisiones: «76 de 76 comprobaciones en E03 (40 de 40 en E02, antes del incremento). No se corrió en esta guía.» Las cuentas medidas son otras: 87 comprobaciones en `e63fe48` y 97 en `v0.1.3` (las diez de más son de la pantalla «Actas»).

Las capturas de `v0.1.3`, cada una con su `.txt` de tres líneas (qué muestra, cómo se obtuvo y qué se comprobó):

| Captura | Qué muestra |
| --- | --- |
| `01-inicio-v1.png` | Inicio con el contenido 1.0.0: versiones de contenido (1.0.0), definición (v1), puente (1.4.0) y capacidades |
| `02-notas.png` | «Guardar una nota»: un documento en la colección `notas` del puente |
| `03-encuesta-errores.png` | Formulario: el paso 1 vacío muestra los errores de la definición |
| `04-encuesta-registrada.png` | La encuesta registrada y encolada; «Por enviar: 1» |
| `05-encuesta-p13-en-curso.png` | La encuesta empezada con la definición v1 se retoma en el paso 2 |
| `06-encuesta-v2-paso3.png` | La definición v2: etiqueta corregida y pregunta nueva, sin contenido nuevo |
| `07-capacidades-faltantes.png` | Sin `network.status` ni `device.info`: el contenido no las llama y explica por qué |
| `08-puente-incompatible.png` | El cascarón informa puente 2.0.0: el contenido no muestra pantallas y no avisa «Listo» |
| `09-sin-puente.png` | El contenido abierto en un navegador común, sin `window.HybridWebView` |
| `10-inicio-v2.png` | Inicio con el contenido 1.1.0: la tarjeta «Novedades de esta versión» |
| `11-actas-sin-red.png`, `12-actas-encolada.png` | Actas sin red: «sólo consulta», el alta según el plan encolada con la versión del plan |
| `11-red-sin-conexion.png`, `12-red-sin-servidor.png`, `13-red-reconexion.png` | El aviso de red: sin conexión, sin servidor y de vuelta en línea |
| `21-…` a `25-…` | La sesión: sin cuenta, activa, bloqueada, vencida y cerrada conservando lo pendiente |
| `26a-…` a `28-…` | El login tradicional: vacío, clave oculta y visible, errores, ingreso y bloqueo |
| `14-formulario-camara-no-disponible.png` | El último paso del formulario: «Foto (opcional)», «No disponible» y el motivo. No es del recorrido: sale de `camara-no-disponible.mjs` (§8) |

Todas dicen en su `.txt`: «puente SIMULADO (Testing/puente-simulado.js) … NO es el cascarón ni el teléfono».

## 3. Las órdenes

Las del lector, como en `README.md`:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git checkout -q v0.1.3            # o e63fe48
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

El guion hace dos pasos.

**Paso 1, publicar v1 y v2** (en el contenedor de compilación, con `Demo/` montada en `/work`):

```bash
P=src/UICascaron.Content
dotnet build   $P -c Release --no-incremental
dotnet publish $P -c Release --no-build -o /trabajo/v1
dotnet build   $P -c Release --no-incremental -p:ContenidoVersion=1.1.0
dotnet publish $P -c Release --no-build -p:ContenidoVersion=1.1.0 -o /trabajo/v2
```

**Paso 2, el recorrido** (en el contenedor de Playwright):

```bash
docker run --rm --ipc=host -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -e PLAYWRIGHT_BROWSERS_PATH=/ms-playwright \
  -e PLAYWRIGHT_CORE=/npm/node_modules/playwright-core \
  -e V1=/trabajo/v1/wwwroot -e V2=/trabajo/v2/wwwroot \
  -e SIM=/pruebas/puente-simulado.js -e DEFINICIONES=/definiciones -e SALIDA=/capturas \
  -v fc-npm:/npm \
  -v "$PWD/Demo/src/UICascaron.Content/Testing":/pruebas:ro \
  -v "$PWD/Demo/definiciones":/definiciones:ro \
  -v "$PWD/Demo/salida/contenido-navegador":/trabajo:ro \
  -v "$PWD/Demo/salida/contenido-navegador/capturas":/capturas \
  mcr.microsoft.com/playwright:v1.62.1-noble@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e \
  bash -c '[ -d /npm/node_modules/playwright-core ] || npm install --silent --ignore-scripts --prefix /npm playwright-core@1.62.1; node /pruebas/recorrido.mjs'
```

El recorrido levanta dentro del contenedor un servidor estático en `127.0.0.1` por variante, responde `_framework/hybridwebview.js` con el puente simulado y no publica ningún puerto.

## 4. La revisión `e63fe48`: tres fallas del recorrido

```text
FALLA v1: Inicio muestra puente 1.2.0
FALLA sobre JSON-RPC 2.0 con v=1.2.0 e id
FALLA Login tradicional: sin desbloqueo activado no hay «Bloquear»
```

- **Las dos primeras** son del recorrido, no del contenido: en `e63fe48`, `recorrido.mjs` (L115 y L123) espera el puente 1.2.0, y el contrato ya está en 1.3.0 (`Demo/src/UICascaron.Core/Contracts/Puente/ContratoDelPuente.cs:L18`). La captura `capturas/e63fe48/01-inicio-v1.png` muestra «Puente del cascarón 1.3.0». En `v0.1.3` el recorrido espera 1.4.0 y pasa.
- **La tercera:** en `e63fe48`, después del ingreso con usuario y clave, el botón «Bloquear» aparece antes de activar el desbloqueo (`recorrido.mjs:L536`). En `v0.1.3` pasa.
- Las 84 comprobaciones restantes pasan, y el guion termina con código 1.

## 5. Diferencias entre la corrida y las órdenes del lector

- **Dos contenedores sueltos en lugar del guion.** El guion lanza él mismo sus `docker run`; la corrida lanzó por separado el paso 1 (en `fc-demo-build:f327f6144f9b`, con los mismos comandos de §3, pero sin filtrar la salida con `grep` ni `tail`) y el paso 2 (con los mismos argumentos de §3).
- **Sin los volúmenes `fc-nuget` y `fc-npm`:** la caché NuGet y `playwright-core` fueron a carpetas propias de la corrida, montadas en `/nuget` y `/npm`.
- **`e63fe48`:** su guion instala `playwright-core` sin `--ignore-scripts` y nombra la imagen de Playwright sólo por etiqueta; la corrida usó la misma imagen local (el mismo digest) y la misma orden de instalación que su guion.

## 6. Hallazgos (para UICascaron)

1. **La cuenta del ejercicio 8 está vieja.** `Developer-Guide.md` dice «76 de 76 comprobaciones en E03» en `e63fe48` y en `v0.1.3`; el recorrido de `v0.1.3` hace 97, todas OK.
2. **En `e63fe48` el recorrido no pasa** (§4): espera el puente 1.2.0 con el contrato en 1.3.0, y una comprobación del login tradicional falla. Está corregido en `v0.1.3`.

## 7. Salida completa

### `v0.1.3` · paso 1

```text
10.0.400
== build v1
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 69 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 14,17 s).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 14,98 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:36.67
== publish v1
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /trabajo/v1/
== build v2
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:05.34
== publish v2
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /trabajo/v2/
```

### `v0.1.3` · paso 2

```text
v24.18.1
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 1.4.0
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=1.4.0 e id
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura 01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura 02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura 03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el estado a «Sin red»
OK    Formulario: sin errores de consola ni CSP
captura 04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura 05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura 06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura 07-capacidades-faltantes.png
OK    Puente 2.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura 08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura 09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura 10-inicio-v2.png
OK    Actas sin red ni plan: cartel «sólo consulta» con motivos (Sin conexión: sólo consulta Sin conexión · Faltan los datos de «plan»: bajalos con conexión)
OK    Actas: «Dar de alta» (SoloEnLinea) deshabilitado con «Sin conexión»
OK    Actas: «según el plan» bloqueado porque falta el plan
OK    Actas: el doble cerrojo rechaza acciones.ejecutar con AccionBloqueada ({"jsonrpc":"2.0","v":"1.4.0","id":"10","error":{"code":-32005,"message":"Sin conexión"}})
captura 11-actas-sin-red.png
OK    Actas: sin errores de consola ni CSP ()
OK    Actas: sin red, el alta según el plan se encola con la versión del plan
OK    Actas: la fila encolada lleva {plan: 1} ({"claveIdempotencia":"17bf302c-b7b2-44e4-ad0b-eada3208785d","accion":"actas.altaConPlan","versionesDeReferencia":{"plan":1}})
OK    Actas: «Terminé» bloqueado por el envío pendiente
OK    Actas: con el plan vigente no aparece el cartel (una acción de escritura sigue permitida)
captura 12-actas-encolada.png
OK    Actas: con el plan vencido, «según el plan» bloqueado con «vencieron»
OK    Red: en línea el aviso dice «En línea»
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura 11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
captura 12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0») y el aviso dice «En línea»
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura 13-red-reconexion.png
OK    Red: en línea medida el aviso dice «datos móviles»
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura 21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Sesión: activa con desbloqueo disponible ofrece «usar la seguridad del teléfono»
captura 22-sesion-activa-ofrece-desbloqueo.png
OK    Sesión: activado el desbloqueo, la oferta desaparece
OK    Sesión: bloqueada no muestra la página
captura 23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura 24-sesion-vencida.png
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura 25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Login tradicional: formulario visible y la página sin montar
OK    Login tradicional: tarjeta con emblema
captura 26a-login-vacio.png
OK    Login tradicional: sin red «Ingresar» está deshabilitado
OK    Login tradicional: la clave va oculta
OK    Login tradicional: «Mostrar» deja ver la clave
OK    Login tradicional: el ojito alterna aria-pressed, ícono y aviso
captura 26b-login-ojito.png
OK    Login tradicional: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura 26c-login-campos-vacios.png
OK    Login tradicional: el error tiene role=alert, conserva el usuario y enfoca la clave
captura 26d-login-error.png
OK    Login tradicional: clave incorrecta se explica y el campo de la clave queda vacío
captura 26-login-tradicional.png
OK    Login tradicional: sin desbloqueo activado no hay «Bloquear»
captura 27-login-tradicional-activa.png
OK    Login tradicional: «Bloquear» llama auth.lock y la puerta pasa a bloqueada
captura 28-login-tradicional-bloqueada.png
OK    Login tradicional: la clave no vuelve en la sesión informada
OK    Login tradicional: sin errores de consola ()

97 comprobaciones OK, 0 fallas
```

### `e63fe48` · paso 1

```text
10.0.400
== build v1
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 68 ms).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 9,06 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:21.54
== publish v1
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /trabajo/v1/
== build v2
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:04.34
== publish v2
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /trabajo/v2/
```

### `e63fe48` · paso 2

```text
v24.18.1
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
FALLA v1: Inicio muestra puente 1.2.0
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
FALLA sobre JSON-RPC 2.0 con v=1.2.0 e id
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura 01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura 02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura 03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el estado a «Sin red»
OK    Formulario: sin errores de consola ni CSP
captura 04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura 05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura 06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura 07-capacidades-faltantes.png
OK    Puente 2.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura 08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura 09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura 10-inicio-v2.png
OK    Red: en línea el aviso dice «En línea»
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura 11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
captura 12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0») y el aviso dice «En línea»
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura 13-red-reconexion.png
OK    Red: en línea medida el aviso dice «datos móviles»
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura 21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Sesión: activa con desbloqueo disponible ofrece «usar la seguridad del teléfono»
captura 22-sesion-activa-ofrece-desbloqueo.png
OK    Sesión: activado el desbloqueo, la oferta desaparece
OK    Sesión: bloqueada no muestra la página
captura 23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura 24-sesion-vencida.png
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura 25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Login tradicional: formulario visible y la página sin montar
OK    Login tradicional: tarjeta con emblema
captura 26a-login-vacio.png
OK    Login tradicional: sin red «Ingresar» está deshabilitado
OK    Login tradicional: la clave va oculta
OK    Login tradicional: «Mostrar» deja ver la clave
OK    Login tradicional: el ojito alterna aria-pressed, ícono y aviso
captura 26b-login-ojito.png
OK    Login tradicional: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura 26c-login-campos-vacios.png
OK    Login tradicional: el error tiene role=alert, conserva el usuario y enfoca la clave
captura 26d-login-error.png
OK    Login tradicional: clave incorrecta se explica y el campo de la clave queda vacío
captura 26-login-tradicional.png
FALLA Login tradicional: sin desbloqueo activado no hay «Bloquear»
captura 27-login-tradicional-activa.png
OK    Login tradicional: «Bloquear» llama auth.lock y la puerta pasa a bloqueada
captura 28-login-tradicional-bloqueada.png
OK    Login tradicional: la clave no vuelve en la sesión informada
OK    Login tradicional: sin errores de consola ()

84 comprobaciones OK, 3 fallas
  FALLA v1: Inicio muestra puente 1.2.0
  FALLA sobre JSON-RPC 2.0 con v=1.2.0 e id
  FALLA Login tradicional: sin desbloqueo activado no hay «Bloquear»
```

## 8. La foto «No disponible», de cerca

El recorrido comprueba que el último paso del formulario tiene el bloque de la foto («OK    Formulario: capacidad opcional camera.capture explicada en el último paso», §7), pero no lo captura ni lee su texto. Esta corrida lo hace con `camara-no-disponible.mjs`, de esta carpeta: abre el contenido v1 con el mismo puente simulado (su catálogo por defecto es `device.info`, `network.status` y `auth.session`, sin `camera.capture`), completa el paso 1 como `recorrido.mjs`, llega al paso 2 e imprime el texto del bloque `capacidad-camara`. Deja `capturas/14-formulario-camara-no-disponible.png` con su `.txt`.

La orden, como la corre el lector, desde la carpeta del repositorio clonado y después de `probar-en-navegador.sh` en `v0.1.3` (que deja publicado el contenido v1 en `Demo/salida/contenido-navegador/v1` y crea el volumen `fc-npm`):

```bash
docker run --rm --ipc=host -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -e PLAYWRIGHT_BROWSERS_PATH=/ms-playwright \
  -e PLAYWRIGHT_CORE=/npm/node_modules/playwright-core \
  -e V1=/trabajo/v1/wwwroot -e SIM=/pruebas/puente-simulado.js -e DEFINICIONES=/definiciones -e SALIDA=/capturas \
  -v fc-npm:/npm \
  -v "$PWD/Demo/src/UICascaron.Content/Testing":/pruebas:ro \
  -v "$PWD/Demo/definiciones":/definiciones:ro \
  -v "$PWD/Demo/salida/contenido-navegador":/trabajo:ro \
  -v "$PWD/Demo/salida/contenido-navegador/capturas":/capturas \
  -v "<carpeta-de-este-ejemplo>/camara-no-disponible.mjs":/guia/camara-no-disponible.mjs:ro \
  mcr.microsoft.com/playwright:v1.62.1-noble@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e \
  node /guia/camara-no-disponible.mjs
```

En la corrida, el contenido v1 fue el que publicó el paso 1 de `v0.1.3` de este mismo ejemplo (§7) y `playwright-core` 1.62.1 estaba en una carpeta propia montada en `/npm`, como en §5. La misma imagen, por su digest; 2 CPU y 4 GB de memoria; 2026-12-09. Salida completa, código 0:

```text
catálogo del puente simulado (config.catalogo): device.info,network.status,auth.session
texto de [data-testid=capacidad-camara]:
Foto (opcional)
No disponible: Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore.
captura /capturas/14-formulario-camara-no-disponible.png
```

El texto es el motivo que arma `BridgeSession` cuando una capacidad está declarada como opcional y el catálogo no la trae. Lo que se ve es el contenido con el puente simulado, no el teléfono.

## 9. Dos búsquedas con `git grep`

Si el código de la demo usa `BlazorWebView` (el control de Blazor Hybrid) y si alguna pantalla del contenido declara un modo de render. Sólo `git`, sin contenedor: git 2.47.3, sobre el repositorio clonado, en las dos revisiones de §1; 2026-12-09. En `git grep`, salir con código 1 quiere decir que no encontró nada.

```bash
git grep -n 'BlazorWebView' e63fe48 -- Demo/src
git grep -n 'rendermode' e63fe48 -- Demo/src/UICascaron.Content
```

Salida completa (la línea `rc` es el código de salida de cada orden):

```text
$ git grep -n 'BlazorWebView' e63fe48 -- Demo/src
rc 1
$ git grep -n 'rendermode' e63fe48 -- Demo/src/UICascaron.Content
rc 1
$ git grep -n 'BlazorWebView' v0.1.3 -- Demo/src
rc 1
$ git grep -n 'rendermode' v0.1.3 -- Demo/src/UICascaron.Content
rc 1
$ git grep -n -i 'rendermode' e63fe48 -- Demo/src/UICascaron.Content
rc 1
```

Ninguna de las cinco imprime una línea: la demo no usa `BlazorWebView` y ninguna pantalla del contenido declara un modo de render, tampoco sin distinguir mayúsculas (`-i`, que cubre también `RenderMode`).

## 10. La versión 0.2.0: el puente 2.0.0 y el incompatible 3.0.0

La etiqueta `v0.2.0` (commit `252f9ca3261a46ad3fcbc454b73d428010c777c5`) cambia el puente: la declaración del contenido pasa a `"compatibleConPuente": ">=2.0.0 <3.0.0"` (leído en `v1/declaracion-del-contenido.json` de la publicación) y el recorrido prueba como incompatible el 3.0.0, ya no el 2.0.0. Se exportó con `git archive v0.2.0` a una carpeta aparte; 2026-12-18.

- **Compilación:** `fc-demo-build:f327f6144f9b` (la huella de `Demo/contenedor/Dockerfile` en `v0.2.0` sigue siendo `f327f6144f9b`), SDK 10.0.400. El contenido se compila desde `Demo/src` (sólo `ProjectReference` a `UICascaron.Core` y `UICascaron.Content.Kit`): no usa paquetes de UICascaron.
- **Navegador:** la misma imagen de Playwright de §1 (el guion de `v0.2.0` fija el mismo digest).
- **Contenido:** el guion publica ahora tres variantes: v1 = 1.0.0, v2 = 1.1.0 y `sl` = 1.2.0 con `-p:ContenidoSinListo=true` (no avisa «Listo»).

**Resultado: 108 comprobaciones OK, 0 fallas** (97 en `v0.1.3`). Las líneas del puente:

```text
OK    v1: Inicio muestra puente 2.0.0
OK    sobre JSON-RPC 2.0 con v=2.0.0 e id
OK    Puente 3.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
```

El puente 2.0.0 activa el contenido («avisó Listo(version) tras el primer render (1.0.0)») y el 3.0.0 queda incompatible, como dice el aviso de la versión. El recorrido no tiene un rojo provocado: su código de salida es 1 sólo si falla alguna comprobación (§4).

### Las órdenes

Las del lector, como en `README.md`, con la etiqueta nueva:

```bash
git checkout -q v0.2.0
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

### Diferencias entre la corrida y las órdenes del lector

- **Dos contenedores sueltos en lugar del guion,** como en §5: el paso 1 con `scripts/contenedor.sh` y el mismo texto de publicación del guion, con volúmenes propios en lugar de `fc-nuget` y `fc-home` (`<volumen>-nuget`, `<volumen>-home`); el paso 2 con los mismos argumentos del guion, `playwright-core` en una carpeta propia en lugar del volumen `fc-npm`, y el contenedor con el nombre `<contenedor>` en lugar de `fc-content-navegador-$$`. Marcadores: `<volumen>` y `<contenedor>` reemplazan los nombres propios de la corrida.
- **Las capturas cambiaron de nombre:** ahora llevan el prefijo `contenido-navegador-` (`contenido-navegador-08-puente-incompatible.png`), 28 en total. Las de `capturas/` siguen siendo las de `v0.1.3` (§2): en esta corrida no se reemplazaron.
- **La cuenta de la guía sigue vieja:** `Developer-Guide.md:L406` dice «76 de 76 comprobaciones en E03» y `Demo/README.md:L163`, «40 comprobaciones»; el recorrido hace 108.

### Salida completa

Paso 1 (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v2/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/sl/
```

Paso 2 (código de salida 0):

```text
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 2.0.0
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=2.0.0 e id
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura /capturas/contenido-navegador-01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura /capturas/contenido-navegador-02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura /capturas/contenido-navegador-03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el estado a «Sin red»
OK    Formulario: sin errores de consola ni CSP
captura /capturas/contenido-navegador-04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura /capturas/contenido-navegador-05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura /capturas/contenido-navegador-06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura /capturas/contenido-navegador-07-capacidades-faltantes.png
OK    Puente 3.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura /capturas/contenido-navegador-08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura /capturas/contenido-navegador-09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10-inicio-v2.png
OK    sin-listo: Inicio muestra contenido 1.2.0 (se dibuja)
OK    sin-listo: marcó primer-render (P1: la métrica TPR sigue para esta versión)
OK    sin-listo: NO avisa Listo (R-0012; recibido: null)
OK    sin-listo: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10b-inicio-sin-listo.png
OK    Actas sin red ni plan: cartel «sólo consulta» con motivos (Sólo consulta: estas acciones necesitan el servidor Sin conexión · Faltan los datos de «plan»: bajalos con conexión)
OK    Actas: «Dar de alta» (SoloEnLinea) deshabilitado con «Sin conexión»
OK    Actas: «según el plan» bloqueado porque falta el plan
OK    Actas: el doble cerrojo rechaza acciones.ejecutar con AccionBloqueada ({"jsonrpc":"2.0","v":"2.0.0","id":"10","error":{"code":-32005,"message":"Sin conexión"}})
captura /capturas/contenido-navegador-11-actas-sin-red.png
OK    Actas: sin errores de consola ni CSP ()
OK    Actas: sin red, el alta según el plan se encola con la versión del plan
OK    Actas: la fila encolada lleva {plan: 1} ({"claveIdempotencia":"75e32b7f-3aa2-4a09-b6f9-0e248deaa5eb","accion":"actas.altaConPlan","versionesDeReferencia":{"plan":1}})
OK    Actas: «Terminé» bloqueado por el envío pendiente
OK    Actas: con el plan vigente no aparece el cartel (una acción de escritura sigue permitida)
captura /capturas/contenido-navegador-12-actas-encolada.png
OK    Actas: con el plan vencido, «según el plan» bloqueado con «vencieron»
OK    Red: en línea el aviso dice «En línea»
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura /capturas/contenido-navegador-11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
captura /capturas/contenido-navegador-12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0») y el aviso dice «En línea»
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura /capturas/contenido-navegador-13-red-reconexion.png
OK    Red: en línea medida el aviso dice «datos móviles»
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Oidc: sin cuenta, «Ingresá con tu cuenta» con el botón del navegador y sin formulario de usuario y clave
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura /capturas/contenido-navegador-21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Sesión: activa con desbloqueo disponible ofrece «usar la seguridad del teléfono»
captura /capturas/contenido-navegador-22-sesion-activa-ofrece-desbloqueo.png
OK    Sesión: activado el desbloqueo, la oferta desaparece
OK    Sesión: bloqueada no muestra la página
captura /capturas/contenido-navegador-23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura /capturas/contenido-navegador-24-sesion-vencida.png
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura /capturas/contenido-navegador-25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Ingreso Api: el simulador informa modo api con ingreso por formulario (api/formulario)
OK    Ingreso Api: sin cuenta, la puerta «Ingresá con tu cuenta» muestra el formulario
OK    Ingreso Api: formulario visible y la página sin montar
OK    Ingreso Api: tarjeta con emblema
captura /capturas/contenido-navegador-26a-login-vacio.png
OK    Ingreso Api: sin red «Ingresar» está deshabilitado
OK    Ingreso Api: la clave va oculta
OK    Ingreso Api: «Mostrar» deja ver la clave
OK    Ingreso Api: el ojito alterna aria-pressed, ícono y aviso
captura /capturas/contenido-navegador-26b-login-ojito.png
OK    Ingreso Api: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura /capturas/contenido-navegador-26c-login-campos-vacios.png
OK    Ingreso Api: el error tiene role=alert, conserva el usuario y enfoca la clave
captura /capturas/contenido-navegador-26d-login-error.png
OK    Ingreso Api: clave incorrecta se explica y el campo de la clave queda vacío
captura /capturas/contenido-navegador-26-login-tradicional.png
OK    Ingreso Api: no hay «Bloquear» ni oferta de la seguridad del teléfono
OK    Ingreso Api: la banda dice por qué no se ofrece el desbloqueo
captura /capturas/contenido-navegador-27-login-tradicional-activa.png
OK    Ingreso Api: la clave no vuelve en la sesión informada
OK    Ingreso Api: la encuesta registrada queda en el outbox (1)
OK    Ingreso Api: al cerrar sesión vuelve el formulario y avisa «Quedó 1 pendiente guardado»
OK    Ingreso Api: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Ingreso Api: ningún sobre ni la sesión informada llevan tokens (P3)
captura /capturas/contenido-navegador-29-api-cerrada-conserva.png
OK    Ingreso Api: sin errores de consola ()

108 comprobaciones OK, 0 fallas
```

## 11. Corrida con UICascaron 0.5.0

La etiqueta `v0.5.0` (commit `e91bd9657e346dd5fb10ee2043fc7662c9a4e345`), exportada con `git archive v0.5.0` a una carpeta aparte; 2026-12-19. El puente pasa a 2.2.0, el contenido estrena la barra blanca con el estado en chips, el menú ⋮ y la navegación abajo, y el simulador suma la cámara (`?camara=1`, `?camaraFalla=`).

- **Compilación:** `fc-demo-build:f327f6144f9b` (la huella de `Demo/contenedor/Dockerfile` en `v0.5.0` sigue siendo `f327f6144f9b`), 2 CPU y 4 GB. El guion publica las mismas tres variantes que en la 0.2.0 (v1, v2 y `sl`).
- **Navegador:** la misma imagen de Playwright de §1, por su digest; `playwright-core` 1.62.1.

**Resultado: 168 comprobaciones OK, 0 fallas** (108 en `v0.2.0`, 97 en `v0.1.3`). Código de salida 0.

### Las órdenes

Las del lector, como en `README.md`, con la etiqueta nueva:

```bash
git checkout -q v0.5.0
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

Y la captura del bloque de la foto sin cámara, con la orden de §8 y `camara-no-disponible.mjs` corregido (abajo).

### Las capturas de `capturas/`

Desde esta corrida, las de `capturas/` son de `v0.5.0`: todas de 412 × 915.

- **Con el mismo nombre** (la misma pantalla, con el estilo nuevo): `01` a `09`, `10-inicio-v2`, `11-actas-sin-red`, `11-red-sin-conexion`, `12-actas-encolada`, `12-red-sin-servidor`, `13-red-reconexion`, `21`, `23` a `25`, `26`, `26a` a `26d`, `27`, y `14-formulario-camara-no-disponible` (de `camara-no-disponible.mjs`).
- **Nuevas:** `10b-inicio-sin-listo`, `22-sesion-activa-desbloqueo-del-sistema`, `29-api-cerrada-conserva`, `30-sin-cuenta-bloqueada`, `40-estado-detalle-abierto`, `41-menu-abierto`, `42-estado-rechazadas`; y las dos de la cámara, que en el recorrido se llaman `13-camara-foto` y `14-camara-negada` y acá van como `15-camara-foto` y `16-camara-negada`, para no chocar con `13-red-reconexion` y `14-formulario-camara-no-disponible`.
- **Siguen las de `v0.1.3` que el recorrido ya no hace:** `22-sesion-activa-ofrece-desbloqueo` y `28-login-tradicional-bloqueada` (la 0.5.0 no ofrece el desbloqueo). `e63fe48/` no cambia.
- **No se copió** `43-teclado-abierto`: el recorrido la saca con una vista de 412 × 520 (el teclado simulado) y no es del tamaño de la serie.

### La cámara simulada (`?camara=1`)

El recorrido hace el flujo de la foto con el puente simulado: «Agregar foto» llama a `camera.capture {maxLado 1600, calidad 80}` y muestra la miniatura (`15-camara-foto`); «Quitar» llama a `camera.discard` con el id; salir sin registrar descarta la foto; cancelar no deja miniatura ni aviso; el permiso negado muestra el mensaje del cascarón en el campo (`16-camara-negada`) y el formulario se registra igual, sin `fotos`. Lo registrado lleva `envio.fotos` con el id. Las líneas «Cámara…» de la salida lo dicen una por una. Cancelar y quitar dejan el campo como al principio, sin miniatura: no tienen captura propia.

El envío de la foto al receptor (`PUT /respuestas/{clave}/fotos/{id}`) no sale del navegador: lo hace el cascarón (`Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs`, L22 y L76), y el puente simulado guarda las fotos en la memoria de la página (`puente-simulado.js:L439`). Se prueba en el teléfono.

### `camara-no-disponible.mjs` con la 0.5.0

Sin corregir, la orden de §8 sale con código 1:

```text
catálogo del puente simulado (config.catalogo): device.info,network.status,auth.session
texto de [data-testid=capacidad-camara]:
Foto (opcional)
La foto llega en una versión próxima de la app.
Detalle técnico
captura /capturas/14-formulario-camara-no-disponible.png
FALLA: el bloque no dice «No disponible»
```

El bloque ya no dice «No disponible»: el motivo quedó plegado en «Detalle técnico». La comprobación (L64) ahora mira el texto visible y, con el detalle abierto, que el motivo nombre «camera.capture»; L61, el texto del `.txt`, dice lo mismo. Corregido, código 0:

```text
catálogo del puente simulado (config.catalogo): device.info,network.status,auth.session
texto de [data-testid=capacidad-camara]:
Foto (opcional)
La foto llega en una versión próxima de la app.
Detalle técnico
captura /capturas/14-formulario-camara-no-disponible.png
«Detalle técnico», abierto: Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore.
```

### Diferencias entre la corrida y las órdenes del lector

- **Dos contenedores sueltos en lugar del guion,** como en §5 y §10: el paso 1 con `scripts/contenedor.sh`, el texto de publicación del guion y volúmenes propios en lugar de `fc-nuget` y `fc-home` (`<volumen>-nuget`, `<volumen>-home`); el paso 2 con los argumentos del guion, `playwright-core` en una carpeta propia (`<tmp>/npm`) en lugar del volumen `fc-npm` y el nombre `<contenedor>` en lugar de `fc-content-navegador-$$`. Marcadores: `<volumen>`, `<contenedor>` y `<tmp>` reemplazan los nombres y la carpeta de la corrida.
- **Las capturas** salen con el prefijo `contenido-navegador-`, 35 en total; se copiaron a `capturas/` sin el prefijo, con los cambios de nombre de arriba.
- **La cuenta de la guía sigue vieja:** el recorrido hace 168 comprobaciones.

### Salida completa

Paso 1 (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v2/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/sl/
```

Paso 2 (código de salida 0):

```text
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 2.2.0 (el que informa el simulador)
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=2.x e id (v=2.2.0)
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura /capturas/contenido-navegador-01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura /capturas/contenido-navegador-02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura /capturas/contenido-navegador-03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Sin camera.capture: el campo «Foto» anuncia la versión próxima y no ofrece «Agregar foto»
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el chip de red a «Sin conexión»
OK    Formulario: sin errores de consola ni CSP
captura /capturas/contenido-navegador-04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura /capturas/contenido-navegador-05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura /capturas/contenido-navegador-06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura /capturas/contenido-navegador-07-capacidades-faltantes.png
OK    Puente 3.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura /capturas/contenido-navegador-08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura /capturas/contenido-navegador-09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: la barra superior cambia de color (fc-cabecera--novedades, fondo rgb(87, 83, 78))
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10-inicio-v2.png
OK    sin-listo: Inicio muestra contenido 1.2.0 (se dibuja)
OK    sin-listo: marcó primer-render (P1: la métrica TPR sigue para esta versión)
OK    sin-listo: NO avisa Listo (R-0012; recibido: null)
OK    sin-listo: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10b-inicio-sin-listo.png
OK    Actas sin red ni plan: cartel «sólo consulta» con motivos (Sólo consulta: estas acciones necesitan el servidor Sin conexión · Faltan los datos de «plan»: bajalos con conexión)
OK    Actas: «Dar de alta» (SoloEnLinea) deshabilitado con «Sin conexión»
OK    Actas: «según el plan» bloqueado porque falta el plan
OK    Actas: el doble cerrojo rechaza acciones.ejecutar con AccionBloqueada ({"jsonrpc":"2.0","v":"2.2.0","id":"10","error":{"code":-32005,"message":"Sin conexión"}})
captura /capturas/contenido-navegador-11-actas-sin-red.png
OK    Actas: sin errores de consola ni CSP ()
OK    Actas: sin red, el alta según el plan se encola con la versión del plan
OK    Actas: la fila encolada lleva {plan: 1} ({"claveIdempotencia":"ef51a8aa-d76d-4db4-a942-25d8404eb42f","accion":"actas.altaConPlan","versionesDeReferencia":{"plan":1}})
OK    Actas: «Terminé» bloqueado por el envío pendiente
OK    Actas: con el plan vigente no aparece el cartel (una acción de escritura sigue permitida)
captura /capturas/contenido-navegador-12-actas-encolada.png
OK    Actas: con el plan vencido, «según el plan» bloqueado con «vencieron»
OK    Estado: sin pendientes ni rechazadas el detalle de envíos arranca cerrado
OK    Estado: «Por enviar» va en el chip neutro (el rojo queda para lo rechazado)
OK    Estado: tocando el chip se abre el detalle: «Todo enviado» (0 y 0) y sin «Enviar ahora»
captura /capturas/contenido-navegador-40-estado-detalle-abierto.png
OK    Estado: tocando otra vez el chip se cierra el detalle
captura /capturas/contenido-navegador-41-menu-abierto.png
OK    Menú ⋮: «Versiones» lleva a Inicio y el menú se cierra
OK    Estado y menú: sin errores de consola ni CSP ()
OK    Estado: «Rechazadas: 2» a la vista en la barra
OK    Estado: con rechazadas el detalle arranca abierto y no dice «Todo enviado»
captura /capturas/contenido-navegador-42-estado-rechazadas.png
OK    Teclado: con el teclado cerrado se ven las pestañas
OK    Teclado: foco en un campo y vista de 520 de 915 px (57 %): data-teclado=abierto y sin pestañas
captura /capturas/contenido-navegador-43-teclado-abierto.png
OK    Teclado: al volver al alto completo se quita data-teclado y vuelven las pestañas
OK    Teclado: sin foco en un campo, una vista más baja no se toma por el teclado
OK    Red: en línea el chip dice «En línea»
OK    Red: en línea no hay aviso suelto (el estado se dice una vez) y la región role=status está, vacía
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el cuerpo del aviso no repite el título «Sin conexión»
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura /capturas/contenido-navegador-11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
OK    Red: sin servidor la tarjeta de la encuesta nombra el estado real (no dice «Sin conexión»)
captura /capturas/contenido-navegador-12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0»), el chip dice «En línea» y el aviso se va
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura /capturas/contenido-navegador-13-red-reconexion.png
OK    Red: en línea medida el chip dice «datos móviles» y no hay aviso suelto
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Dispositivo sin la pieza A: «noDisponible» y auth.enableUnlock directo contesta -32002 (-32002)
OK    Oidc: sin cuenta, «Ingresá con tu cuenta» con el botón del navegador y sin formulario de usuario y clave
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura /capturas/contenido-navegador-21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Oidc con el desbloqueo del sistema: activa queda «activado» sin oferta ni aviso (activado)
OK    Oidc con el desbloqueo del sistema: «Bloquear» al lado de «Cerrar sesión»
captura /capturas/contenido-navegador-22-sesion-activa-desbloqueo-del-sistema.png
OK    Sesión: bloqueada no muestra la página
OK    Sesión: la puerta «Desbloquear» con cuenta saluda al usuario
OK    Oidc bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
captura /capturas/contenido-navegador-23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: bloqueada por el cascarón, «Desbloquear» vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura /capturas/contenido-navegador-24-sesion-vencida.png
OK    Sesión: fuera de Inicio la barra de sesión no se dibuja (una sola barra arriba)
OK    Sesión: el menú ⋮ lleva a Inicio, a la barra de sesión, y se cierra
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura /capturas/contenido-navegador-25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Ingreso Api: el simulador informa modo api con ingreso por formulario (api/formulario)
OK    Ingreso Api: sin cuenta, la puerta «Ingresá con tu cuenta» muestra el formulario
OK    Ingreso Api: formulario visible y la página sin montar
OK    Ingreso Api: tarjeta con emblema
captura /capturas/contenido-navegador-26a-login-vacio.png
OK    Ingreso Api: sin red «Ingresar» está deshabilitado
OK    Ingreso Api: la clave va oculta
OK    Ingreso Api: «Mostrar» deja ver la clave
OK    Ingreso Api: el ojito alterna aria-pressed, ícono y aviso
captura /capturas/contenido-navegador-26b-login-ojito.png
OK    Ingreso Api: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura /capturas/contenido-navegador-26c-login-campos-vacios.png
OK    Ingreso Api: el error tiene role=alert, conserva el usuario y enfoca la clave
captura /capturas/contenido-navegador-26d-login-error.png
OK    Ingreso Api: clave incorrecta se explica y el campo de la clave queda vacío
captura /capturas/contenido-navegador-26-login-tradicional.png
OK    Ingreso Api con el desbloqueo del sistema: activa queda «activado», con «Bloquear» y sin oferta ni aviso (activado)
captura /capturas/contenido-navegador-27-login-tradicional-activa.png
OK    Ingreso Api: «Bloquear» tapa la página con la puerta «Desbloquear» y el usuario
OK    Ingreso Api: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Ingreso Api: la clave no vuelve en la sesión informada
OK    Ingreso Api: la encuesta registrada queda en el outbox (1)
OK    Ingreso Api: al cerrar sesión vuelve el formulario y avisa «Quedó 1 pendiente guardado»
OK    Ingreso Api: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Ingreso Api: ningún sobre ni la sesión informada llevan tokens (P3)
captura /capturas/contenido-navegador-29-api-cerrada-conserva.png
OK    Ingreso Api: sin errores de consola ()
OK    Sin cuenta: el simulador arranca en dispositivo bloqueada con el desbloqueo activado (dispositivo/bloqueada/activado)
OK    Sin cuenta: bloqueada muestra la puerta «Desbloquear» sin usuario y no monta la página
OK    Sin cuenta bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
OK    Sin cuenta bloqueada: device.info pasa (no muestra datos)
captura /capturas/contenido-navegador-30-sin-cuenta-bloqueada.png
OK    Sin cuenta: «Desbloquear» llama auth.unlock y muestra la página, sin barra de sesión
OK    Sin cuenta desbloqueada: documents.list directo vuelve a contestar
OK    Sin cuenta: la encuesta registrada sin red queda en el outbox (1)
OK    Sin cuenta: auth.lock bloquea también sin cuenta (bloqueada)
OK    Sin cuenta: con la app bloqueada, lo pendiente salió al volver la red y la puerta sigue
OK    Sin cuenta: sin errores de consola ()
OK    Sin la pieza A: activa con «noDisponible» y sin motivo (noDisponible, sin motivo)
OK    Sin la pieza A: ni oferta de la seguridad del teléfono, ni «Bloquear», ni aviso
OK    Sin la pieza A: auth.enableUnlock directo contesta -32002 (-32002 Esta app no usa la seguridad del teléfono para abrirse.)
OK    Sin la pieza A: sin errores de consola ()
OK    Cámara: con camera.capture, el campo ofrece «Agregar foto»
OK    Cámara: arranca sin miniaturas ni aviso
OK    Cámara: «Agregar foto» con toque de 48 px como mínimo (48)
OK    Cámara: camera.capture con maxLado 1600 y calidad 80 ({"maxLado":1600,"calidad":80})
OK    Cámara: la miniatura es el data URL JPEG que devolvió el puente
OK    Cámara: la miniatura se dibuja (la CSP deja pasar img-src data:)
OK    Cámara: «Quitar» llama a camera.discard con el id de la foto (foto-sim-1 / foto-sim-1)
OK    Cámara: agregada de nuevo, 1 miniatura (foto-sim-2)
captura /capturas/contenido-navegador-13-camara-foto.png
OK    Cámara: el sobre de formulario.enviar lleva «envio.fotos» con 1 id y nada al lado de «envio» (["foto-sim-2"])
OK    Cámara: la foto registrada no se descarta (sacadas 0, enviadas foto-sim-2)
OK    Cámara: sin errores de consola ni CSP ()
OK    Cámara: salir sin registrar descarta la foto (foto-sim-1)
OK    Cámara cancelada: no aparece miniatura ni aviso
OK    Cámara cancelada: sin errores de consola ()
OK    Cámara negada: la banda del campo dice el mensaje del cascarón («Sin permiso para usar la cámara, no se puede sacar la foto. Podés volver a intentarlo.»)
OK    Cámara negada: sin miniatura y sin la banda de error de la página
captura /capturas/contenido-navegador-14-camara-negada.png
OK    Cámara negada: se registra igual, sin «fotos» en el sobre
OK    Cámara negada: sin errores de consola ()
OK    Cámara negarSiempre: la banda del campo dice el mensaje del cascarón («La app no tiene permiso para usar la cámara. Para sacar la foto, activalo en Ajustes > Apps > esta app > Permisos > Cámara.»)
OK    Cámara negarSiempre: sin errores de consola ()
OK    Cámara sincamara: la banda del campo dice el mensaje del cascarón («Este teléfono no tiene una cámara que la app pueda usar.»)
OK    Cámara sincamara: sin errores de consola ()
168 comprobaciones OK, 0 fallas
```

## 12. Corrida con UICascaron 0.5.1

La etiqueta `v0.5.1` (commit `60bacf44e437253baa7705ae74e23c4b35939f6d`), exportada con `git archive v0.5.1` a una carpeta aparte; 2026-12-19. Para el contenido cambian dos cosas: el simulador informa el puente 2.3.0 y el menú ⋮ trae «Diagnóstico» como primera opción, que llama a `diagnostics.open`. La opción aparece sólo si el saludo informa el puente 2.3.0 o uno posterior (`BridgeSession.cs:L157-158`, `PuedeAbrirDiagnostico`; `MainLayout.razor:L61`). El simulador informa 2.3.0 por defecto (`puente-simulado.js:L72`) y con `?puente=2.2.0` contesta «Método inexistente» (L190), como un cascarón anterior.

- **Compilación:** `fc-demo-build:f327f6144f9b` (la huella de `Demo/contenedor/Dockerfile` en `v0.5.1` sigue siendo `f327f6144f9b`), 2 CPU y 4 GB. El contenido no usa paquetes: se compila con `ProjectReference`.
- **Navegador:** la misma imagen de Playwright de §1, por su digest; `playwright-core` 1.62.1.

**Resultado: 171 comprobaciones OK, 0 fallas** (168 en `v0.5.0`). Código de salida 0.

### Las órdenes

Las del lector, como en `README.md`, con la etiqueta nueva:

```bash
git checkout -q v0.5.1
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

Y la orden de §8 con `camara-no-disponible.mjs` como quedó en §11.

### Las capturas de `capturas/`

Se compararon las 35 capturas de esta corrida con las de `v0.5.0`, por hash y a la vista. Todas siguen siendo de 412 × 915.

- **Reemplazadas, con el mismo nombre (10):**
  - `41-menu-abierto`: el menú trae «Diagnóstico» arriba de «Versiones»;
  - `01-inicio-v1`, `02-notas`, `07-capacidades-faltantes`, `10-inicio-v2`, `10b-inicio-sin-listo`, `22-sesion-activa-desbloqueo-del-sistema`, `27-login-tradicional-activa` y `42-estado-rechazadas`: «Puente del cascarón» dice 2.3.0;
  - `08-puente-incompatible`: «El contenido espera el puente 2.3.0 y este es 3.0.0».
  
  Junto con cada PNG va su `.txt`.
- **Sin reemplazar (3), aunque el hash cambia:**
  - `12-actas-encolada` y `13-red-reconexion`: cambia sólo la hora que muestra la pantalla;
  - `04-encuesta-registrada`: la captura se sacó cuando el envío ya había terminado («Enviado a las …»), y no en «se está enviando» como en `v0.5.0`. Depende del momento en que se saca, no de la versión.
- **Iguales (21),** byte a byte, entre ellas `15-camara-foto` y `16-camara-negada`.
- **No hay pantallas nuevas:** el caso del puente 2.2.0 se comprueba, pero no se captura. `43-teclado-abierto` sigue afuera (412 × 520).

### `camara-no-disponible.mjs` con la 0.5.1

Sin cambios en el `.mjs`. Código 0, y la captura `14` sale igual byte a byte:

```text
catálogo del puente simulado (config.catalogo): device.info,network.status,auth.session
texto de [data-testid=capacidad-camara]:
Foto (opcional)
La foto llega en una versión próxima de la app.
Detalle técnico
captura /capturas/14-formulario-camara-no-disponible.png
«Detalle técnico», abierto: Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore.
```

### Diferencias con la corrida de la 0.5.0

- **Tres comprobaciones nuevas, todas del menú ⋮:** «Diagnóstico» es la primera opción; llama una vez a `diagnostics.open`, cierra el menú y no navega; con el puente 2.2.0 no aparece y no hay errores. Las demás comprobaciones son las mismas, con 2.3.0 en lugar de 2.2.0. Cambia también la clave de idempotencia, que es aleatoria.
- **Contenedores sueltos, como en §11:** se corrieron con los mismos marcadores. `<volumen>-nuget` y `<volumen>-home` reemplazan `fc-nuget` y `fc-home`, `<tmp>/npm` reemplaza `fc-npm`, y `<contenedor>` reemplaza `fc-content-navegador-$$`.

### Salida completa

Paso 1 (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v2/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/sl/
```

Paso 2 (código de salida 0):

```text
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 2.3.0 (el que informa el simulador)
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=2.x e id (v=2.3.0)
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura /capturas/contenido-navegador-01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura /capturas/contenido-navegador-02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura /capturas/contenido-navegador-03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Sin camera.capture: el campo «Foto» anuncia la versión próxima y no ofrece «Agregar foto»
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el chip de red a «Sin conexión»
OK    Formulario: sin errores de consola ni CSP
captura /capturas/contenido-navegador-04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura /capturas/contenido-navegador-05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura /capturas/contenido-navegador-06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura /capturas/contenido-navegador-07-capacidades-faltantes.png
OK    Puente 3.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura /capturas/contenido-navegador-08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura /capturas/contenido-navegador-09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: la barra superior cambia de color (fc-cabecera--novedades, fondo rgb(87, 83, 78))
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10-inicio-v2.png
OK    sin-listo: Inicio muestra contenido 1.2.0 (se dibuja)
OK    sin-listo: marcó primer-render (P1: la métrica TPR sigue para esta versión)
OK    sin-listo: NO avisa Listo (R-0012; recibido: null)
OK    sin-listo: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10b-inicio-sin-listo.png
OK    Actas sin red ni plan: cartel «sólo consulta» con motivos (Sólo consulta: estas acciones necesitan el servidor Sin conexión · Faltan los datos de «plan»: bajalos con conexión)
OK    Actas: «Dar de alta» (SoloEnLinea) deshabilitado con «Sin conexión»
OK    Actas: «según el plan» bloqueado porque falta el plan
OK    Actas: el doble cerrojo rechaza acciones.ejecutar con AccionBloqueada ({"jsonrpc":"2.0","v":"2.3.0","id":"10","error":{"code":-32005,"message":"Sin conexión"}})
captura /capturas/contenido-navegador-11-actas-sin-red.png
OK    Actas: sin errores de consola ni CSP ()
OK    Actas: sin red, el alta según el plan se encola con la versión del plan
OK    Actas: la fila encolada lleva {plan: 1} ({"claveIdempotencia":"a42785a8-7926-4eb8-bf10-08d16651829c","accion":"actas.altaConPlan","versionesDeReferencia":{"plan":1}})
OK    Actas: «Terminé» bloqueado por el envío pendiente
OK    Actas: con el plan vigente no aparece el cartel (una acción de escritura sigue permitida)
captura /capturas/contenido-navegador-12-actas-encolada.png
OK    Actas: con el plan vencido, «según el plan» bloqueado con «vencieron»
OK    Estado: sin pendientes ni rechazadas el detalle de envíos arranca cerrado
OK    Estado: «Por enviar» va en el chip neutro (el rojo queda para lo rechazado)
OK    Estado: tocando el chip se abre el detalle: «Todo enviado» (0 y 0) y sin «Enviar ahora»
captura /capturas/contenido-navegador-40-estado-detalle-abierto.png
OK    Estado: tocando otra vez el chip se cierra el detalle
OK    Menú ⋮: «Diagnóstico» es la primera opción, antes de «Versiones»
OK    Menú ⋮: «Diagnóstico» llama una vez a diagnostics.open, cierra el menú y no navega
captura /capturas/contenido-navegador-41-menu-abierto.png
OK    Menú ⋮: «Versiones» lleva a Inicio y el menú se cierra
OK    Estado y menú: sin errores de consola ni CSP ()
OK    Menú ⋮ con puente 2.2.0: sin «Diagnóstico» y sin errores ()
OK    Estado: «Rechazadas: 2» a la vista en la barra
OK    Estado: con rechazadas el detalle arranca abierto y no dice «Todo enviado»
captura /capturas/contenido-navegador-42-estado-rechazadas.png
OK    Teclado: con el teclado cerrado se ven las pestañas
OK    Teclado: foco en un campo y vista de 520 de 915 px (57 %): data-teclado=abierto y sin pestañas
captura /capturas/contenido-navegador-43-teclado-abierto.png
OK    Teclado: al volver al alto completo se quita data-teclado y vuelven las pestañas
OK    Teclado: sin foco en un campo, una vista más baja no se toma por el teclado
OK    Red: en línea el chip dice «En línea»
OK    Red: en línea no hay aviso suelto (el estado se dice una vez) y la región role=status está, vacía
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el cuerpo del aviso no repite el título «Sin conexión»
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura /capturas/contenido-navegador-11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
OK    Red: sin servidor la tarjeta de la encuesta nombra el estado real (no dice «Sin conexión»)
captura /capturas/contenido-navegador-12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0»), el chip dice «En línea» y el aviso se va
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura /capturas/contenido-navegador-13-red-reconexion.png
OK    Red: en línea medida el chip dice «datos móviles» y no hay aviso suelto
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Dispositivo sin la pieza A: «noDisponible» y auth.enableUnlock directo contesta -32002 (-32002)
OK    Oidc: sin cuenta, «Ingresá con tu cuenta» con el botón del navegador y sin formulario de usuario y clave
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura /capturas/contenido-navegador-21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Oidc con el desbloqueo del sistema: activa queda «activado» sin oferta ni aviso (activado)
OK    Oidc con el desbloqueo del sistema: «Bloquear» al lado de «Cerrar sesión»
captura /capturas/contenido-navegador-22-sesion-activa-desbloqueo-del-sistema.png
OK    Sesión: bloqueada no muestra la página
OK    Sesión: la puerta «Desbloquear» con cuenta saluda al usuario
OK    Oidc bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
captura /capturas/contenido-navegador-23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: bloqueada por el cascarón, «Desbloquear» vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura /capturas/contenido-navegador-24-sesion-vencida.png
OK    Sesión: fuera de Inicio la barra de sesión no se dibuja (una sola barra arriba)
OK    Sesión: el menú ⋮ lleva a Inicio, a la barra de sesión, y se cierra
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura /capturas/contenido-navegador-25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Ingreso Api: el simulador informa modo api con ingreso por formulario (api/formulario)
OK    Ingreso Api: sin cuenta, la puerta «Ingresá con tu cuenta» muestra el formulario
OK    Ingreso Api: formulario visible y la página sin montar
OK    Ingreso Api: tarjeta con emblema
captura /capturas/contenido-navegador-26a-login-vacio.png
OK    Ingreso Api: sin red «Ingresar» está deshabilitado
OK    Ingreso Api: la clave va oculta
OK    Ingreso Api: «Mostrar» deja ver la clave
OK    Ingreso Api: el ojito alterna aria-pressed, ícono y aviso
captura /capturas/contenido-navegador-26b-login-ojito.png
OK    Ingreso Api: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura /capturas/contenido-navegador-26c-login-campos-vacios.png
OK    Ingreso Api: el error tiene role=alert, conserva el usuario y enfoca la clave
captura /capturas/contenido-navegador-26d-login-error.png
OK    Ingreso Api: clave incorrecta se explica y el campo de la clave queda vacío
captura /capturas/contenido-navegador-26-login-tradicional.png
OK    Ingreso Api con el desbloqueo del sistema: activa queda «activado», con «Bloquear» y sin oferta ni aviso (activado)
captura /capturas/contenido-navegador-27-login-tradicional-activa.png
OK    Ingreso Api: «Bloquear» tapa la página con la puerta «Desbloquear» y el usuario
OK    Ingreso Api: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Ingreso Api: la clave no vuelve en la sesión informada
OK    Ingreso Api: la encuesta registrada queda en el outbox (1)
OK    Ingreso Api: al cerrar sesión vuelve el formulario y avisa «Quedó 1 pendiente guardado»
OK    Ingreso Api: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Ingreso Api: ningún sobre ni la sesión informada llevan tokens (P3)
captura /capturas/contenido-navegador-29-api-cerrada-conserva.png
OK    Ingreso Api: sin errores de consola ()
OK    Sin cuenta: el simulador arranca en dispositivo bloqueada con el desbloqueo activado (dispositivo/bloqueada/activado)
OK    Sin cuenta: bloqueada muestra la puerta «Desbloquear» sin usuario y no monta la página
OK    Sin cuenta bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
OK    Sin cuenta bloqueada: device.info pasa (no muestra datos)
captura /capturas/contenido-navegador-30-sin-cuenta-bloqueada.png
OK    Sin cuenta: «Desbloquear» llama auth.unlock y muestra la página, sin barra de sesión
OK    Sin cuenta desbloqueada: documents.list directo vuelve a contestar
OK    Sin cuenta: la encuesta registrada sin red queda en el outbox (1)
OK    Sin cuenta: auth.lock bloquea también sin cuenta (bloqueada)
OK    Sin cuenta: con la app bloqueada, lo pendiente salió al volver la red y la puerta sigue
OK    Sin cuenta: sin errores de consola ()
OK    Sin la pieza A: activa con «noDisponible» y sin motivo (noDisponible, sin motivo)
OK    Sin la pieza A: ni oferta de la seguridad del teléfono, ni «Bloquear», ni aviso
OK    Sin la pieza A: auth.enableUnlock directo contesta -32002 (-32002 Esta app no usa la seguridad del teléfono para abrirse.)
OK    Sin la pieza A: sin errores de consola ()
OK    Cámara: con camera.capture, el campo ofrece «Agregar foto»
OK    Cámara: arranca sin miniaturas ni aviso
OK    Cámara: «Agregar foto» con toque de 48 px como mínimo (48)
OK    Cámara: camera.capture con maxLado 1600 y calidad 80 ({"maxLado":1600,"calidad":80})
OK    Cámara: la miniatura es el data URL JPEG que devolvió el puente
OK    Cámara: la miniatura se dibuja (la CSP deja pasar img-src data:)
OK    Cámara: «Quitar» llama a camera.discard con el id de la foto (foto-sim-1 / foto-sim-1)
OK    Cámara: agregada de nuevo, 1 miniatura (foto-sim-2)
captura /capturas/contenido-navegador-13-camara-foto.png
OK    Cámara: el sobre de formulario.enviar lleva «envio.fotos» con 1 id y nada al lado de «envio» (["foto-sim-2"])
OK    Cámara: la foto registrada no se descarta (sacadas 0, enviadas foto-sim-2)
OK    Cámara: sin errores de consola ni CSP ()
OK    Cámara: salir sin registrar descarta la foto (foto-sim-1)
OK    Cámara cancelada: no aparece miniatura ni aviso
OK    Cámara cancelada: sin errores de consola ()
OK    Cámara negada: la banda del campo dice el mensaje del cascarón («Sin permiso para usar la cámara, no se puede sacar la foto. Podés volver a intentarlo.»)
OK    Cámara negada: sin miniatura y sin la banda de error de la página
captura /capturas/contenido-navegador-14-camara-negada.png
OK    Cámara negada: se registra igual, sin «fotos» en el sobre
OK    Cámara negada: sin errores de consola ()
OK    Cámara negarSiempre: la banda del campo dice el mensaje del cascarón («La app no tiene permiso para usar la cámara. Para sacar la foto, activalo en Ajustes > Apps > esta app > Permisos > Cámara.»)
OK    Cámara negarSiempre: sin errores de consola ()
OK    Cámara sincamara: la banda del campo dice el mensaje del cascarón («Este teléfono no tiene una cámara que la app pueda usar.»)
OK    Cámara sincamara: sin errores de consola ()

171 comprobaciones OK, 0 fallas
```

## 13. Corrida con UICascaron 0.5.2

La etiqueta `v0.5.2` (commit `0d3c710b9682f527995313d1dc6f646604c68d49`), exportada con `git archive v0.5.2` a una carpeta aparte; 2026-12-19. Para el contenido cambian la cabecera, las casillas y el recorrido. En un teléfono (menos de 600 px) la cabecera es un renglón de 60 px: emblema, nombre y versión cortados con «…», los chips del estado y el menú ⋮. La navegación de abajo mide 72 px. Las casillas del paso 2 miden 48 × 48 y la página corta las palabras largas en lugar de ensancharse (`wwwroot/css/app.css`). El recorrido suma ocho comprobaciones de teléfono, a 360 × 800, al 100 % y con la letra al 200 %. El puente sigue en 2.3.0.

- **Compilación:** `fc-demo-build:f327f6144f9b` (la huella de `Demo/contenedor/Dockerfile` en `v0.5.2` sigue siendo `f327f6144f9b`), 2 CPU y 4 GB. El contenido no usa paquetes: se compila con `ProjectReference`.
- **Navegador:** la misma imagen de Playwright de §1, por su digest; `playwright-core` 1.62.1.

**Resultado: 179 comprobaciones OK, 0 fallas** (171 en `v0.5.1`). Código de salida 0.

### Las órdenes

Las del lector, como en `README.md`, con la etiqueta nueva:

```bash
git checkout -q v0.5.2
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

Y la orden de §8 con `camara-no-disponible.mjs` como quedó en §11.

### Las capturas de `capturas/`

Se compararon las 34 capturas que tienen par en `capturas/` con las de `v0.5.1`, por hash, píxel a píxel y a la vista. Todas tienen otro hash. Todas siguen siendo de 412 × 915.

- **Reemplazadas, con el mismo nombre (25),** junto con su `.txt`: la cabecera de un renglón, los chips y la navegación cambian la pantalla.
  - `01` a `09`, `10-inicio-v2`, `10b-inicio-sin-listo`, `11-actas-sin-red`, `11-red-sin-conexion`, `12-actas-encolada`, `12-red-sin-servidor`, `13-red-reconexion`, `15-camara-foto`, `16-camara-negada`, `22-sesion-activa-desbloqueo-del-sistema`, `24-sesion-vencida`, `27-login-tradicional-activa`, `40-estado-detalle-abierto`, `41-menu-abierto` y `42-estado-rechazadas`;
  - `14-formulario-camara-no-disponible`, de `camara-no-disponible.mjs`.
  - En `04`, `12` y `13` cambian también la hora y el momento, pero se reemplazaron por la cabecera.
- **Sin reemplazar (10), aunque el hash cambia:** `21`, `25`, `26`, `26a` a `26d`, `29` y `30`. Son las pantallas de ingreso, sin la cabecera de la app. Lo único que cambia es el pie «contenido 1.0.0», corrido 1 px como mucho, entre 342 y 1394 píxeles. A la vista son iguales. En `23-sesion-bloqueada`, además, el botón «Desbloquear» sale en otro tono, que depende del puntero al sacar la captura.
- **Pantallas nuevas del recorrido, que no se copiaron:** `44-telefono-paso2-letra-200` y `45-telefono-inicio-letra-200` son de 360 × 800, como `43-teclado-abierto` (412 × 520). No son del tamaño de la serie.
- **`41-menu-abierto` no muestra el menú.** El menú está abierto, pero la cabecera de 60 px tiene `overflow: hidden` y lo recorta. La opción «Diagnóstico» cae en y = 62–110, por debajo de la cabecera, y en ese punto la página está encima. Pasa a 412 y a 360 px de ancho. El recorrido igual comprueba las opciones: mira el marcado.

### `camara-no-disponible.mjs` con la 0.5.2

Sin cambios en el `.mjs`. Código 0, con el mismo texto que en §12. La captura `14` cambia sólo por la cabecera:

```text
catálogo del puente simulado (config.catalogo): device.info,network.status,auth.session
texto de [data-testid=capacidad-camara]:
Foto (opcional)
La foto llega en una versión próxima de la app.
Detalle técnico
captura /capturas/14-formulario-camara-no-disponible.png
«Detalle técnico», abierto: Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore.
```

### Diferencias con la corrida de la 0.5.1

- **Ocho comprobaciones nuevas, todas de «Teléfono»:** a 360 × 800, al 100 % y al 200 %, lo fijo ocupa el 16,5 % del alto en el paso 2 y en Inicio, las tres casillas miden 48 × 48 y `main.fc-principal` no desborda a lo ancho en Inicio. Las demás comprobaciones son las mismas. Cambian también las claves de idempotencia, que son aleatorias.
- **Contenedores sueltos, como en §11 y §12:** se corrieron con los mismos marcadores. `<volumen>-nuget` y `<volumen>-home` reemplazan `fc-nuget` y `fc-home`, `<tmp>/npm` reemplaza `fc-npm` y `<contenedor>` reemplaza `fc-content-navegador-$$`. `<volumen>`, `<contenedor>` y `<tmp>` reemplazan los nombres y la carpeta de la corrida.
- **Las capturas** salen con el prefijo `contenido-navegador-`, 37 en total. Se copiaron a `capturas/` sin el prefijo y con los nombres de §11 (`13-camara-foto` → `15`, `14-camara-negada` → `16`).

### Salida completa

Paso 1 (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v2/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/sl/
```

Paso 2 (código de salida 0):

```text
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 2.3.0 (el que informa el simulador)
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=2.x e id (v=2.3.0)
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura /capturas/contenido-navegador-01-inicio-v1.png
OK    Notas: arranca sin notas
OK    Notas: 1 documento en la colección «notas» del puente (1)
OK    Notas: sin errores de consola ni CSP
captura /capturas/contenido-navegador-02-notas.png
OK    Formulario: el paso 1 vacío muestra los errores de la definición
captura /capturas/contenido-navegador-03-encuesta-errores.png
OK    Formulario: capacidad opcional camera.capture explicada en el último paso
OK    Sin camera.capture: el campo «Foto» anuncia la versión próxima y no ofrece «Agregar foto»
OK    Formulario: encolada con {encuestaId, versionDefinicion} = {poc-formulario, 1}
OK    Formulario: lleva versionContenido 1.0.0
OK    Formulario: valores con su tipo (etiquetas ["a","c"], medida 12.5)
OK    Formulario: el evento outbox.changed actualiza «Por enviar: 1»
OK    Formulario: el evento network.changed cambia el chip de red a «Sin conexión»
OK    Formulario: sin errores de consola ni CSP
captura /capturas/contenido-navegador-04-encuesta-registrada.png
OK    P13: la encuesta en curso sigue con la definición v1
OK    P13: se retoma en el paso 2 desde el borrador
captura /capturas/contenido-navegador-05-encuesta-p13-en-curso.png
OK    P13: la respuesta empezada con v1 se envía con versionDefinicion=1
OK    P13: el próximo formulario empieza con la definición v2
OK    Definición v2: etiqueta corregida de medida
OK    Definición v2: aparece la pregunta nueva «comentario» sin contenido nuevo
captura /capturas/contenido-navegador-06-encuesta-v2-paso3.png
OK    Sin network.status: el indicador de red se oculta
OK    Sin device.info: no se llama ni se muestra el dispositivo
OK    Sin network.status: se explica por qué
OK    Capacidades faltantes: el contenido no las llama
captura /capturas/contenido-navegador-07-capacidades-faltantes.png
OK    Puente 3.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
captura /capturas/contenido-navegador-08-puente-incompatible.png
OK    Sin puente: el contenido lo dice
captura /capturas/contenido-navegador-09-sin-puente.png
OK    v2: Inicio muestra contenido 1.1.0
OK    v2: tarjeta de novedades con la cuenta de notas
OK    v2: la barra superior cambia de color (fc-cabecera--novedades, fondo rgb(87, 83, 78))
OK    v2: avisó Listo(1.1.0)
OK    v2: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10-inicio-v2.png
OK    sin-listo: Inicio muestra contenido 1.2.0 (se dibuja)
OK    sin-listo: marcó primer-render (P1: la métrica TPR sigue para esta versión)
OK    sin-listo: NO avisa Listo (R-0012; recibido: null)
OK    sin-listo: sin errores de consola ni CSP
captura /capturas/contenido-navegador-10b-inicio-sin-listo.png
OK    Actas sin red ni plan: cartel «sólo consulta» con motivos (Sólo consulta: estas acciones necesitan el servidor Sin conexión · Faltan los datos de «plan»: bajalos con conexión)
OK    Actas: «Dar de alta» (SoloEnLinea) deshabilitado con «Sin conexión»
OK    Actas: «según el plan» bloqueado porque falta el plan
OK    Actas: el doble cerrojo rechaza acciones.ejecutar con AccionBloqueada ({"jsonrpc":"2.0","v":"2.3.0","id":"10","error":{"code":-32005,"message":"Sin conexión"}})
captura /capturas/contenido-navegador-11-actas-sin-red.png
OK    Actas: sin errores de consola ni CSP ()
OK    Actas: sin red, el alta según el plan se encola con la versión del plan
OK    Actas: la fila encolada lleva {plan: 1} ({"claveIdempotencia":"183e4c02-10ab-4f82-b739-3bf883e1f00a","accion":"actas.altaConPlan","versionesDeReferencia":{"plan":1}})
OK    Actas: «Terminé» bloqueado por el envío pendiente
OK    Actas: con el plan vigente no aparece el cartel (una acción de escritura sigue permitida)
captura /capturas/contenido-navegador-12-actas-encolada.png
OK    Actas: con el plan vencido, «según el plan» bloqueado con «vencieron»
OK    Estado: sin pendientes ni rechazadas el detalle de envíos arranca cerrado
OK    Estado: «Por enviar» va en el chip neutro (el rojo queda para lo rechazado)
OK    Estado: tocando el chip se abre el detalle: «Todo enviado» (0 y 0) y sin «Enviar ahora»
captura /capturas/contenido-navegador-40-estado-detalle-abierto.png
OK    Estado: tocando otra vez el chip se cierra el detalle
OK    Menú ⋮: «Diagnóstico» es la primera opción, antes de «Versiones»
OK    Menú ⋮: «Diagnóstico» llama una vez a diagnostics.open, cierra el menú y no navega
captura /capturas/contenido-navegador-41-menu-abierto.png
OK    Menú ⋮: «Versiones» lleva a Inicio y el menú se cierra
OK    Estado y menú: sin errores de consola ni CSP ()
OK    Menú ⋮ con puente 2.2.0: sin «Diagnóstico» y sin errores ()
OK    Estado: «Rechazadas: 2» a la vista en la barra
OK    Estado: con rechazadas el detalle arranca abierto y no dice «Todo enviado»
captura /capturas/contenido-navegador-42-estado-rechazadas.png
OK    Teclado: con el teclado cerrado se ven las pestañas
OK    Teclado: foco en un campo y vista de 520 de 915 px (57 %): data-teclado=abierto y sin pestañas
captura /capturas/contenido-navegador-43-teclado-abierto.png
OK    Teclado: al volver al alto completo se quita data-teclado y vuelven las pestañas
OK    Teclado: sin foco en un campo, una vista más baja no se toma por el teclado
OK    Teléfono 100 %: en el paso 2, lo fijo ocupa menos del 20 % del alto (16.5 %: header.fc-cabecera 60, nav.fc-nav 72)
OK    Teléfono 100 %: las casillas del paso 2 tienen un área tocable de 48×48 o más (pregunta-etiquetas-a 48×48, pregunta-etiquetas-b 48×48, pregunta-etiquetas-c 48×48)
OK    Teléfono 100 %: en Inicio, lo fijo ocupa menos del 20 % del alto (16.5 %: header.fc-cabecera 60, nav.fc-nav 72)
OK    Teléfono 100 %: en Inicio, main.fc-principal no desborda a lo ancho (scrollWidth 360, clientWidth 360)
OK    Teléfono 200 %: en el paso 2, lo fijo ocupa menos del 20 % del alto (16.5 %: header.fc-cabecera 60, nav.fc-nav 72)
OK    Teléfono 200 %: las casillas del paso 2 tienen un área tocable de 48×48 o más (pregunta-etiquetas-a 48×48, pregunta-etiquetas-b 48×48, pregunta-etiquetas-c 48×48)
captura /capturas/contenido-navegador-44-telefono-paso2-letra-200.png
OK    Teléfono 200 %: en Inicio, lo fijo ocupa menos del 20 % del alto (16.5 %: header.fc-cabecera 60, nav.fc-nav 72)
OK    Teléfono 200 %: en Inicio, main.fc-principal no desborda a lo ancho (scrollWidth 360, clientWidth 360)
captura /capturas/contenido-navegador-45-telefono-inicio-letra-200.png
OK    Red: en línea el chip dice «En línea»
OK    Red: en línea no hay aviso suelto (el estado se dice una vez) y la región role=status está, vacía
OK    Red: el contenido pide actions.policy al arrancar
OK    Red: sin red el aviso dice «Sin conexión»
OK    Red: el aviso lleva el motivo del cascarón
OK    Red: el cuerpo del aviso no repite el título «Sin conexión»
OK    Red: el aviso sigue visible al cambiar de página (permanente)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: «Enviar ahora» dice por qué está deshabilitado
captura /capturas/contenido-navegador-11-red-sin-conexion.png
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
OK    Red: sin servidor el aviso dice «Sin acceso al servidor»
OK    Red: sin servidor «Enviar ahora» dice «El servidor no responde»
OK    Red: sin servidor la tarjeta de la encuesta nombra el estado real (no dice «Sin conexión»)
captura /capturas/contenido-navegador-12-red-sin-servidor.png
OK    Red: al volver en línea el outbox se vacía solo («Por enviar: 0»), el chip dice «En línea» y el aviso se va
OK    Red: sin pendientes no se ofrece «Enviar ahora»
captura /capturas/contenido-navegador-13-red-reconexion.png
OK    Red: en línea medida el chip dice «datos móviles» y no hay aviso suelto
OK    Red: sin errores de consola ()
OK    Red: en línea la encuesta no dice «quedó pendiente»
OK    Red: en línea «Enviar ahora» habilitado y sin motivo
OK    Red: «Enviar ahora» llamó outbox.sendNow (1) y lo pendiente salió («Por enviar: 0»)
OK    Sesión: en modo dispositivo no hay puerta ni usuario (como A3)
OK    Dispositivo sin la pieza A: «noDisponible» y auth.enableUnlock directo contesta -32002 (-32002)
OK    Oidc: sin cuenta, «Ingresá con tu cuenta» con el botón del navegador y sin formulario de usuario y clave
OK    Sesión: sin cuenta y sin red «Ingresar» está deshabilitado
OK    Sesión: «Ingresar» dice por qué (Sin conexión)
OK    Sesión: sin cuenta la página no se muestra
captura /capturas/contenido-navegador-21-sesion-sin-cuenta-sin-red.png
OK    Sesión: después de ingresar se ve el usuario
OK    Oidc con el desbloqueo del sistema: activa queda «activado» sin oferta ni aviso (activado)
OK    Oidc con el desbloqueo del sistema: «Bloquear» al lado de «Cerrar sesión»
captura /capturas/contenido-navegador-22-sesion-activa-desbloqueo-del-sistema.png
OK    Sesión: bloqueada no muestra la página
OK    Sesión: la puerta «Desbloquear» con cuenta saluda al usuario
OK    Oidc bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
captura /capturas/contenido-navegador-23-sesion-bloqueada.png
OK    Sesión: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Sesión: bloqueada por el cascarón, «Desbloquear» vuelve a la página
OK    Sesión: sin bloqueo de pantalla no se ofrece el desbloqueo y se dice por qué (D-03)
OK    Sesión: vencida, la encuesta se registra y queda pendiente hasta reingresar
OK    Sesión: vencida muestra «Ingresar de nuevo» sin tapar la página
captura /capturas/contenido-navegador-24-sesion-vencida.png
OK    Sesión: fuera de Inicio la barra de sesión no se dibuja (una sola barra arriba)
OK    Sesión: el menú ⋮ lleva a Inicio, a la barra de sesión, y se cierra
OK    Sesión: la confirmación de cierre dice que lo pendiente se conserva
OK    Sesión: al cerrar, «Quedó 1 pendiente guardado»
OK    Sesión: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Sesión: ningún sobre ni la sesión informada llevan tokens (P3)
OK    Sesión: sin errores de consola ()
captura /capturas/contenido-navegador-25-sesion-cerrada-conserva.png
OK    Sesión: ingreso cancelado (-32006) se explica y sigue sin cuenta
OK    Ingreso Api: el simulador informa modo api con ingreso por formulario (api/formulario)
OK    Ingreso Api: sin cuenta, la puerta «Ingresá con tu cuenta» muestra el formulario
OK    Ingreso Api: formulario visible y la página sin montar
OK    Ingreso Api: tarjeta con emblema
captura /capturas/contenido-navegador-26a-login-vacio.png
OK    Ingreso Api: sin red «Ingresar» está deshabilitado
OK    Ingreso Api: la clave va oculta
OK    Ingreso Api: «Mostrar» deja ver la clave
OK    Ingreso Api: el ojito alterna aria-pressed, ícono y aviso
captura /capturas/contenido-navegador-26b-login-ojito.png
OK    Ingreso Api: vacío muestra el error junto al campo, enfoca el usuario y no llama a la sesión
captura /capturas/contenido-navegador-26c-login-campos-vacios.png
OK    Ingreso Api: el error tiene role=alert, conserva el usuario y enfoca la clave
captura /capturas/contenido-navegador-26d-login-error.png
OK    Ingreso Api: clave incorrecta se explica y el campo de la clave queda vacío
captura /capturas/contenido-navegador-26-login-tradicional.png
OK    Ingreso Api con el desbloqueo del sistema: activa queda «activado», con «Bloquear» y sin oferta ni aviso (activado)
captura /capturas/contenido-navegador-27-login-tradicional-activa.png
OK    Ingreso Api: «Bloquear» tapa la página con la puerta «Desbloquear» y el usuario
OK    Ingreso Api: «Desbloquear» llama auth.unlock y vuelve a la página
OK    Ingreso Api: la clave no vuelve en la sesión informada
OK    Ingreso Api: la encuesta registrada queda en el outbox (1)
OK    Ingreso Api: al cerrar sesión vuelve el formulario y avisa «Quedó 1 pendiente guardado»
OK    Ingreso Api: cerrar sesión no borra la fila pendiente (outbox 1)
OK    Ingreso Api: ningún sobre ni la sesión informada llevan tokens (P3)
captura /capturas/contenido-navegador-29-api-cerrada-conserva.png
OK    Ingreso Api: sin errores de consola ()
OK    Sin cuenta: el simulador arranca en dispositivo bloqueada con el desbloqueo activado (dispositivo/bloqueada/activado)
OK    Sin cuenta: bloqueada muestra la puerta «Desbloquear» sin usuario y no monta la página
OK    Sin cuenta bloqueada: documents.list directo contesta -32005 (-32005 La app está bloqueada: desbloqueala con la seguridad del teléfono.)
OK    Sin cuenta bloqueada: device.info pasa (no muestra datos)
captura /capturas/contenido-navegador-30-sin-cuenta-bloqueada.png
OK    Sin cuenta: «Desbloquear» llama auth.unlock y muestra la página, sin barra de sesión
OK    Sin cuenta desbloqueada: documents.list directo vuelve a contestar
OK    Sin cuenta: la encuesta registrada sin red queda en el outbox (1)
OK    Sin cuenta: auth.lock bloquea también sin cuenta (bloqueada)
OK    Sin cuenta: con la app bloqueada, lo pendiente salió al volver la red y la puerta sigue
OK    Sin cuenta: sin errores de consola ()
OK    Sin la pieza A: activa con «noDisponible» y sin motivo (noDisponible, sin motivo)
OK    Sin la pieza A: ni oferta de la seguridad del teléfono, ni «Bloquear», ni aviso
OK    Sin la pieza A: auth.enableUnlock directo contesta -32002 (-32002 Esta app no usa la seguridad del teléfono para abrirse.)
OK    Sin la pieza A: sin errores de consola ()
OK    Cámara: con camera.capture, el campo ofrece «Agregar foto»
OK    Cámara: arranca sin miniaturas ni aviso
OK    Cámara: «Agregar foto» con toque de 48 px como mínimo (48)
OK    Cámara: camera.capture con maxLado 1600 y calidad 80 ({"maxLado":1600,"calidad":80})
OK    Cámara: la miniatura es el data URL JPEG que devolvió el puente
OK    Cámara: la miniatura se dibuja (la CSP deja pasar img-src data:)
OK    Cámara: «Quitar» llama a camera.discard con el id de la foto (foto-sim-1 / foto-sim-1)
OK    Cámara: agregada de nuevo, 1 miniatura (foto-sim-2)
captura /capturas/contenido-navegador-13-camara-foto.png
OK    Cámara: el sobre de formulario.enviar lleva «envio.fotos» con 1 id y nada al lado de «envio» (["foto-sim-2"])
OK    Cámara: la foto registrada no se descarta (sacadas 0, enviadas foto-sim-2)
OK    Cámara: sin errores de consola ni CSP ()
OK    Cámara: salir sin registrar descarta la foto (foto-sim-1)
OK    Cámara cancelada: no aparece miniatura ni aviso
OK    Cámara cancelada: sin errores de consola ()
OK    Cámara negada: la banda del campo dice el mensaje del cascarón («Sin permiso para usar la cámara, no se puede sacar la foto. Podés volver a intentarlo.»)
OK    Cámara negada: sin miniatura y sin la banda de error de la página
captura /capturas/contenido-navegador-14-camara-negada.png
OK    Cámara negada: se registra igual, sin «fotos» en el sobre
OK    Cámara negada: sin errores de consola ()
OK    Cámara negarSiempre: la banda del campo dice el mensaje del cascarón («La app no tiene permiso para usar la cámara. Para sacar la foto, activalo en Ajustes > Apps > esta app > Permisos > Cámara.»)
OK    Cámara negarSiempre: sin errores de consola ()
OK    Cámara sincamara: la banda del campo dice el mensaje del cascarón («Este teléfono no tiene una cámara que la app pueda usar.»)
OK    Cámara sincamara: sin errores de consola ()

179 comprobaciones OK, 0 fallas
```

## 14. Corrida con UICascaron 0.5.3

La etiqueta `v0.5.3` (commit `48fd43ba26c1d4ef404ef5002dc58fe6cb629b07`), en un clon aparte con `git checkout -q v0.5.3`; 2026-12-19. Arregla el menú ⋮ de §13, que la cabecera recortaba por debajo de 600 px. Por debajo de 600 px, además, la versión sale de la cabecera, el chip de red muestra sólo el punto, «Por enviar» y «Rechazadas» muestran sólo la cifra (el texto queda en `title`) y los chips de Inicio pasan a otro renglón si no entran. Lo demás de §13 no se repitió: sólo el recorrido, las capturas con la cabecera o el menú y `camara-no-disponible.mjs`. La compilación (`fc-demo-build:f327f6144f9b`), la imagen de Playwright y el puente (2.3.0) son los de §13.

**Resultado: 219 comprobaciones OK, 0 fallas** (179 en `v0.5.2`). Código de salida 0.

### Las órdenes

Las de §13 con la etiqueta nueva, y la orden de §8 con `camara-no-disponible.mjs`:

```bash
git checkout -q v0.5.3
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

Se corrieron con contenedores sueltos, como en §11 a §13: `<volumen>-nuget` y `<volumen>-home` reemplazan `fc-nuget` y `fc-home`, `<tmp>/npm` reemplaza `fc-npm` y `<contenedor>` reemplaza `fc-content-navegador-$$`.

### Las capturas de `capturas/`

Se compararon por hash, píxel a píxel y a la vista con las de `capturas/`. Todas tienen otro hash y todas siguen siendo de 412 × 915.

- **Reemplazadas, con el mismo nombre y su `.txt` (25):** las 25 de §13 que muestran la cabecera. En todas cambia la cabecera (y = 12 a 50): sin la versión, el punto de la red y la cifra de «Por enviar».
  - `41-menu-abierto` muestra ahora el menú abierto, con «Diagnóstico» y «Versiones» debajo de la cabecera.
  - En `42-estado-rechazadas`, «Rechazadas» ya no se corta: queda la cifra 2.
  - `14-formulario-camara-no-disponible` sale de `camara-no-disponible.mjs`, con el mismo texto que en §13.
- **Sin reemplazar (10):** `21`, `23`, `25`, `26`, `26a` a `26d`, `29` y `30`, las pantallas de ingreso sin la cabecera, que quedan de la 0.5.0. Cambian el pie corrido y el tono del botón, como en §13; a la vista son iguales.
- **Quitadas:** `22-sesion-activa-ofrece-desbloqueo` y `28-login-tradicional-bloqueada`, las dos de `v0.1.3` que nombra §11: el recorrido ya no las hace desde la 0.5.0, que no ofrece el desbloqueo.
- **No se copiaron:** `43` (412 × 520), `44`, `45` y la nueva `46-telefono-menu-letra-200` (360 × 800).

### Diferencias con la corrida de la 0.5.2

Las 179 comprobaciones de §13 dan lo mismo, salvo las claves de idempotencia, que son aleatorias. Se suman 40, todas de «Teléfono», a 360 × 800 y a 412 × 915, con la letra al 100 % y al 200 %. Miden la cabecera (60 px de alto, el título y el estado sin recortes, la versión oculta), los chips de Inicio, que no se enciman, y el menú ⋮: las dos opciones quedan dentro de la pantalla y se pueden tocar.

### Salida completa

Paso 1 (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v2/
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/sl/
```

Paso 2 (código de salida 0). Sólo las líneas nuevas; las otras 179 son las de §13:

```text
OK    Teléfono 360×800 100 %: la cabecera sigue midiendo 60 px de alto (60 px)
OK    Teléfono 360×800 100 %: el título de la cabecera entra sin recortarse ni «…» (scrollWidth 163, clientWidth 163)
OK    Teléfono 360×800 100 %: la versión de la cabecera, si se muestra, no se recorta (no se muestra)
OK    Teléfono 360×800 100 %: el estado de la cabecera no se recorta (línea: scrollWidth 73, clientWidth 73; botón: scrollWidth 73, clientWidth 73)
OK    Teléfono 360×800 100 %: los 3 chips de Inicio no se enciman entre sí
OK    Teléfono 360×800 100 %: el menú ⋮ abierto muestra «Diagnóstico» (puente simulado 2.3.0) y «Versiones» (opciones: menu-diagnostico, menu-versiones)
OK    Teléfono 360×800 100 %: la opción menu-diagnostico del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 360×800 100 %: la opción menu-diagnostico del menú ⋮ queda dentro de la pantalla (caja 132,62 223×48 en 360×800)
OK    Teléfono 360×800 100 %: la opción menu-versiones del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 360×800 100 %: la opción menu-versiones del menú ⋮ queda dentro de la pantalla (caja 132,110 223×48 en 360×800)
OK    Teléfono 360×800 200 %: la cabecera sigue midiendo 60 px de alto (60 px)
OK    Teléfono 360×800 200 %: el título de la cabecera entra sin recortarse ni «…» (scrollWidth 162, clientWidth 162)
OK    Teléfono 360×800 200 %: la versión de la cabecera, si se muestra, no se recorta (no se muestra)
OK    Teléfono 360×800 200 %: el estado de la cabecera no se recorta (línea: scrollWidth 74, clientWidth 74; botón: scrollWidth 74, clientWidth 74)
OK    Teléfono 360×800 200 %: los 3 chips de Inicio no se enciman entre sí
OK    Teléfono 360×800 200 %: el menú ⋮ abierto muestra «Diagnóstico» (puente simulado 2.3.0) y «Versiones» (opciones: menu-diagnostico, menu-versiones)
OK    Teléfono 360×800 200 %: la opción menu-diagnostico del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 360×800 200 %: la opción menu-diagnostico del menú ⋮ queda dentro de la pantalla (caja 45,71 310×76 en 360×800)
OK    Teléfono 360×800 200 %: la opción menu-versiones del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 360×800 200 %: la opción menu-versiones del menú ⋮ queda dentro de la pantalla (caja 45,146 310×76 en 360×800)
OK    Teléfono 412×915 100 %: la cabecera sigue midiendo 60 px de alto (60 px)
OK    Teléfono 412×915 100 %: el título de la cabecera entra sin recortarse ni «…» (scrollWidth 215, clientWidth 215)
OK    Teléfono 412×915 100 %: la versión de la cabecera, si se muestra, no se recorta (no se muestra)
OK    Teléfono 412×915 100 %: el estado de la cabecera no se recorta (línea: scrollWidth 73, clientWidth 73; botón: scrollWidth 73, clientWidth 73)
OK    Teléfono 412×915 100 %: los 3 chips de Inicio no se enciman entre sí
OK    Teléfono 412×915 100 %: el menú ⋮ abierto muestra «Diagnóstico» (puente simulado 2.3.0) y «Versiones» (opciones: menu-diagnostico, menu-versiones)
OK    Teléfono 412×915 100 %: la opción menu-diagnostico del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 412×915 100 %: la opción menu-diagnostico del menú ⋮ queda dentro de la pantalla (caja 184,62 223×48 en 412×915)
OK    Teléfono 412×915 100 %: la opción menu-versiones del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 412×915 100 %: la opción menu-versiones del menú ⋮ queda dentro de la pantalla (caja 184,110 223×48 en 412×915)
OK    Teléfono 412×915 200 %: la cabecera sigue midiendo 60 px de alto (60 px)
OK    Teléfono 412×915 200 %: el título de la cabecera entra sin recortarse ni «…» (scrollWidth 214, clientWidth 214)
OK    Teléfono 412×915 200 %: la versión de la cabecera, si se muestra, no se recorta (no se muestra)
OK    Teléfono 412×915 200 %: el estado de la cabecera no se recorta (línea: scrollWidth 74, clientWidth 74; botón: scrollWidth 74, clientWidth 74)
OK    Teléfono 412×915 200 %: los 3 chips de Inicio no se enciman entre sí
OK    Teléfono 412×915 200 %: el menú ⋮ abierto muestra «Diagnóstico» (puente simulado 2.3.0) y «Versiones» (opciones: menu-diagnostico, menu-versiones)
OK    Teléfono 412×915 200 %: la opción menu-diagnostico del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 412×915 200 %: la opción menu-diagnostico del menú ⋮ queda dentro de la pantalla (caja 45,71 362×76 en 412×915)
OK    Teléfono 412×915 200 %: la opción menu-versiones del menú ⋮ se puede tocar (en el centro de su caja está la opción)
OK    Teléfono 412×915 200 %: la opción menu-versiones del menú ⋮ queda dentro de la pantalla (caja 45,146 362×76 en 412×915)

219 comprobaciones OK, 0 fallas
```
