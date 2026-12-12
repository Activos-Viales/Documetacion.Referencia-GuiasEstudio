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
