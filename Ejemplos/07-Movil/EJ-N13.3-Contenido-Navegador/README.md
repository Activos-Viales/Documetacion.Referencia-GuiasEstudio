# EJ-N13.3 · El contenido en un navegador

**Qué es.** Las pantallas de negocio de UICascaron (el *contenido*: Razor compilado a Blazor WebAssembly) corren en un Chromium sin ventana, sin cascarón ni teléfono. En lugar del transporte de `HybridWebView` se sirve un **puente simulado**, y un recorrido automático visita las pantallas, comprueba lo que muestran y deja una captura de cada una. Es el ejercicio 8 de la guía del framework («El contenido en un navegador», `Developer-Guide.md`).

**De dónde sale.** No se copia código: se corre el del repositorio público https://github.com/UICascaron-Framework/UICascaron, en la carpeta `Demo/`:
- `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh`: publica las dos variantes del contenido (v1 = 1.0.0 y v2 = 1.1.0) y lanza el recorrido;
- `Demo/src/UICascaron.Content/Testing/puente-simulado.js`: el puente que reemplaza a `_framework/hybridwebview.js`;
- `Demo/src/UICascaron.Content/Testing/recorrido.mjs`: las comprobaciones y las capturas.

Revisiones corridas:
- etiqueta `v0.5.3` (`48fd43ba26c1d4ef404ef5002dc58fe6cb629b07`), la versión que instala el lector: **219 comprobaciones, 0 fallas** (`SALIDA.md` §14). El puente que activa el contenido es el 2.3.0 y el incompatible, el 3.0.0. Las capturas de `capturas/` (412 × 915) son de esta corrida, con el estilo por defecto: la barra blanca con el estado y el menú ⋮, la navegación abajo y, en la cabecera, el punto de la red y la cifra de «Por enviar», sin la versión. La 41 muestra el menú ⋮ abierto, con «Diagnóstico» y «Versiones». Las diez de ingreso (21, 23, 25, 26, 26a a 26d, 29 y 30) son de la 0.5.0: no tienen cabecera, y con la 0.5.2 y la 0.5.3 sólo cambian el pie y el tono de un botón, así que no se reemplazaron (§13 y §14). La 0.5.0, la 0.5.1 y la 0.5.2 corrieron con 168, 171 y 179 comprobaciones (§11 a §13); con la 0.5.2, la cabecera recortaba el menú ⋮ por debajo de 600 px, y la 0.5.3 lo arregla;
- etiqueta `v0.2.0` (`252f9ca3261a46ad3fcbc454b73d428010c777c5`), la que instalaba el lector en la edición anterior: **108 comprobaciones, 0 fallas** (`SALIDA.md` §10). El puente que activaba el contenido era el 2.0.0, y el guion publica una tercera variante, `sl` (1.2.0, que no avisa «Listo»);
- etiqueta `v0.1.3` (`c7b7ff4414637c0647894aaa90eb65ac5c35d3d0`): **97 comprobaciones, 0 fallas**. Hasta la edición anterior, las capturas de `capturas/` eran de esta corrida;
- `e63fe48b4c1180ab682072d0063acd50c38a1a72`: 84 comprobaciones OK y 3 fallas (ver `SALIDA.md` §4). Su captura de Inicio está en `capturas/e63fe48/`.

**Qué necesita.** Docker. Nada más: el SDK de .NET corre en la imagen de compilación del framework y el navegador, en la imagen oficial de Playwright.

**Cómo se corre** (la revisión que quieras probar):

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git checkout -q v0.5.3
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

La guía del framework escribe la misma orden desde `Demo/` (`src/UICascaron.Content/Testing/probar-en-navegador.sh`); el guion arma sus rutas solo, así que da igual desde dónde se lance. Si la máquina tiene `dotnet`, en `v0.1.3` el guion compila con ese SDK y no con la imagen. Sin `dotnet`, la primera vez construye la imagen de compilación desde `Demo/contenedor/Dockerfile` (tarda varios minutos) y crea el volumen de Docker `fc-nuget`; el recorrido crea además el volumen `fc-npm`. Las capturas quedan en `Demo/salida/contenido-navegador/capturas/`. El guion sale con código 1 si alguna comprobación falla.

**Qué NO prueba** (lo dice el propio guion): el cascarón real, el WebView de Android ni el transporte de `HybridWebView`. Eso es la integración en el teléfono.

**Una captura más.** `camara-no-disponible.mjs`, de esta carpeta, abre el contenido v1 con el mismo puente simulado, llega al último paso del formulario y captura el bloque de la foto, que dice «La foto llega en una versión próxima de la app.» y guarda el motivo en «Detalle técnico», porque el catálogo del puente simulado no trae `camera.capture` (hasta la 0.2.0 decía «No disponible» con el motivo a la vista). Se corre después de `probar-en-navegador.sh`, con la orden de `SALIDA.md` §8 y `camara-no-disponible.mjs` como quedó en §11. Con `?camara=1`, el simulador sí trae la cámara: las capturas 15 y 16 muestran la foto y la cámara negada (§11).

**Salida:** `SALIDA.md`.
