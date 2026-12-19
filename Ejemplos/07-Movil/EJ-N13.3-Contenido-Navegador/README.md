# EJ-N13.3 · El contenido en un navegador

**Qué es.** Las pantallas de negocio de UICascaron (el *contenido*: Razor compilado a Blazor WebAssembly) corren en un Chromium sin ventana, sin cascarón ni teléfono. En lugar del transporte de `HybridWebView` se sirve un **puente simulado**, y un recorrido automático visita las pantallas, comprueba lo que muestran y deja una captura de cada una. Es el ejercicio 8 de la guía del framework («El contenido en un navegador», `Developer-Guide.md`).

**De dónde sale.** No se copia código: se corre el del repositorio público https://github.com/UICascaron-Framework/UICascaron, en la carpeta `Demo/`:
- `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh`: publica las dos variantes del contenido (v1 = 1.0.0 y v2 = 1.1.0) y lanza el recorrido;
- `Demo/src/UICascaron.Content/Testing/puente-simulado.js`: el puente que reemplaza a `_framework/hybridwebview.js`;
- `Demo/src/UICascaron.Content/Testing/recorrido.mjs`: las comprobaciones y las capturas.

Revisiones corridas:
- etiqueta `v0.2.0` (`252f9ca3261a46ad3fcbc454b73d428010c777c5`), la versión que instala el lector: **108 comprobaciones, 0 fallas** (`SALIDA.md` §10). El puente que activa el contenido es el 2.0.0 y el incompatible, el 3.0.0, y el guion publica una tercera variante, `sl` (1.2.0, que no avisa «Listo»). Sus capturas no reemplazaron las de `capturas/`, y cómo se ven las pantallas con la 0.2.0 queda SIN VERIFICAR;
- etiqueta `v0.1.3` (`c7b7ff4414637c0647894aaa90eb65ac5c35d3d0`): **97 comprobaciones, 0 fallas**. Las capturas de `capturas/` son de esta corrida;
- `e63fe48b4c1180ab682072d0063acd50c38a1a72`: 84 comprobaciones OK y 3 fallas (ver `SALIDA.md` §4). Su captura de Inicio está en `capturas/e63fe48/`.

**Qué necesita.** Docker. Nada más: el SDK de .NET corre en la imagen de compilación del framework y el navegador, en la imagen oficial de Playwright.

**Cómo se corre** (la revisión que quieras probar):

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git checkout -q v0.2.0
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

La guía del framework escribe la misma orden desde `Demo/` (`src/UICascaron.Content/Testing/probar-en-navegador.sh`); el guion arma sus rutas solo, así que da igual desde dónde se lance. Si la máquina tiene `dotnet`, en `v0.1.3` el guion compila con ese SDK y no con la imagen. Sin `dotnet`, la primera vez construye la imagen de compilación desde `Demo/contenedor/Dockerfile` (tarda varios minutos) y crea el volumen de Docker `fc-nuget`; el recorrido crea además el volumen `fc-npm`. Las capturas quedan en `Demo/salida/contenido-navegador/capturas/`. El guion sale con código 1 si alguna comprobación falla.

**Qué NO prueba** (lo dice el propio guion): el cascarón real, el WebView de Android ni el transporte de `HybridWebView`. Eso es la integración en el teléfono.

**Una captura más.** `camara-no-disponible.mjs`, de esta carpeta, abre el contenido v1 con el mismo puente simulado, llega al último paso del formulario y captura el bloque de la foto, que dice «No disponible» con su motivo porque el catálogo no trae `camera.capture`. Se corre después de `probar-en-navegador.sh`, con la orden de `SALIDA.md` §8.

**Salida:** `SALIDA.md`.
