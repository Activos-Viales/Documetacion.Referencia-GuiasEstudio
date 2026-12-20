# EJ-N13.13 · Ubicación y foto

Ejemplo de T-N13.4.4 («Cámara, audio y GPS»). Estado: **parcial**. La foto corre; la ubicación queda **A CONSTRUIR**.

## Qué demuestra

- La foto del hallazgo usa la capacidad **opcional** `camera.capture` (1.0.0): la declaración del contenido la pone en `optional`, no en `requires`, y sin ella el formulario sigue, sin el botón «Agregar foto».
- Con la capacidad, «Agregar foto» llama a `camera.capture {maxLado 1600, calidad 80}` y lo registrado lleva `envio.fotos` con el id de la foto.
- Las cinco respuestas de la cámara (`?camaraFalla=`): cancelar, permiso negado esta vez, negado para siempre, teléfono sin cámara y app bloqueada. En cada una el campo muestra el texto del cascarón (o nada, si la persona canceló) y el formulario se registra igual, sin foto.
- La ubicación **no es una capacidad** del puente de UICascaron v0.5.3: ni la declaración del contenido ni el catálogo la traen, y el contenido no llama a `navigator.geolocation`. El hallazgo sale sin ubicación. No se simula.

Lo que UICascaron 0.6.0 suma a la cámara (vista previa y varias fotos) no se corrió con esta guía. El audio, el video, la vibración y la ubicación quedan A CONSTRUIR.

## Precondiciones

- Docker, y un clon de UICascaron (https://github.com/UICascaron-Framework/UICascaron) en la etiqueta `v0.5.3`.
- El contenido de la demo publicado (paso 1 de `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh`).
- La imagen `mcr.microsoft.com/playwright:v1.62.1-noble`.
- Todo corre en el navegador, con el puente **simulado** (`Testing/puente-simulado.js`): no es el teléfono. El permiso real de la cámara se prueba en el teléfono.

## Órdenes del lector

Desde la carpeta `Demo` del clon, con `EJ` apuntando a esta carpeta:

```bash
git checkout -q v0.5.3
scripts/contenedor.sh bash -c 'dotnet publish src/UICascaron.Content -c Release -o salida/ej-n13-13/v1'
docker run --rm --ipc=host -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -e PLAYWRIGHT_BROWSERS_PATH=/ms-playwright -e PLAYWRIGHT_CORE=/tmp/npm/node_modules/playwright-core \
  -e V1=/demo/salida/ej-n13-13/v1/wwwroot -e SIM=/demo/src/UICascaron.Content/Testing/puente-simulado.js \
  -e DEFINICIONES=/demo/definiciones -e DECLARACION=/demo/src/UICascaron.Content/declaracion-del-contenido.json \
  -e SALIDA=/salida -v "$PWD":/demo:ro -v "$EJ":/ejemplo:ro -v "$PWD/salida/ej-n13-13":/salida \
  mcr.microsoft.com/playwright:v1.62.1-noble \
  bash -c 'npm install --silent --ignore-scripts --prefix /tmp/npm playwright-core@1.62.1 && node /ejemplo/ubicacion-y-foto.mjs'
```

## Resultado esperado

Código de salida 0 y, al final, `13 comprobaciones OK, 0 fallas`. Dos capturas de 412 × 915: `01-foto-agregada.png` (la miniatura y «Quitar») y `02-camara-bloqueada.png` (el aviso del cascarón en el campo). La salida de la corrida está en `SALIDA.md`.
