# EJ-N13.13 · Ubicación y foto — salida

## Índice

1. [Corrida con UICascaron 0.5.3](#1-corrida-con-uicascaron-053)
   - [Las órdenes](#las-órdenes)
   - [Las capturas](#las-capturas)
   - [Diferencias entre la corrida y las órdenes del lector](#diferencias-entre-la-corrida-y-las-órdenes-del-lector)
   - [Salida completa](#salida-completa)

## 1. Corrida con UICascaron 0.5.3

La etiqueta `v0.5.3` (commit `48fd43ba26c1d4ef404ef5002dc58fe6cb629b07`), en un clon aparte; 2026-12-20. Contenido v1 de la demo, puente simulado 2.3.0 (`Testing/puente-simulado.js`), Chromium headless de `playwright-core` 1.62.1. Es el navegador, no el teléfono.

**Resultado: 13 comprobaciones OK, 0 fallas.** Código de salida 0 en los dos pasos.

### Las órdenes

Las del README: publicar el contenido v1 con `scripts/contenedor.sh` y correr `ubicacion-y-foto.mjs` en la imagen de Playwright.

### Las capturas

Las dos de 412 × 915, sólo la ventana, abiertas una por una:

- `01-foto-agregada.png`: el último paso del formulario con `?camara=1`; el campo «Foto (opcional)» con la miniatura simulada (el «1» que dibuja el simulador), «Quitar» y «Agregar foto».
- `02-camara-bloqueada.png`: el mismo campo con `?camaraFalla=bloqueada`; el aviso «La app está bloqueada» y el texto del cascarón, sin miniatura.

### Diferencias entre la corrida y las órdenes del lector

- La publicación corrió con volúmenes propios (`<volumen>-nuget` y `<volumen>-home` en lugar de `fc-nuget` y `fc-home`), un nombre de contenedor propio y límites de 2 CPU y 4 GB; compiló con `dotnet build -c Release --no-incremental` y publicó con `--no-build` en `/trabajo/v1` (montado de `<tmp>/trabajo`), como el paso 1 de `probar-en-navegador.sh`, y no en `salida/ej-n13-13/v1`.
- Playwright corrió con la imagen fijada por digest (`@sha256:dcc5531e…`, la de `probar-en-navegador.sh`), `playwright-core` en `<tmp>/npm` montado en `/npm`, las capturas en `<tmp>/capturas` (copiadas después a `capturas/`) y el servidor en el puerto 18780 (el valor por defecto del script).
- Nada de esto cambia lo que se comprueba.

### Salida completa

Paso 1, la publicación (código de salida 0):

```text
    0 Advertencia(s)
    0 Errores
  UICascaron.Content -> /trabajo/v1/
```

Paso 2, `ubicacion-y-foto.mjs` (código de salida 0):

```text
requires: auth.session | optional: device.info, network.status, camera.capture
OK    Declaración: camera.capture está en «optional», no en «requires»
OK    Declaración: ninguna capacidad de ubicación
catálogo sin ?camara=1: device.info,network.status,auth.session
OK    Sin camera.capture en el catálogo: no hay «Agregar foto» y el formulario sigue
OK    Catálogo del simulador: ninguna capacidad de ubicación
OK    camera.capture con {"maxLado":1600,"calidad":80}
captura 01-foto-agregada.png
OK    Registrado con envio.fotos = ["foto-sim-1"]
OK    Ubicación: el contenido no llamó a navigator.geolocation (0 llamadas); el registro sale sin ella
OK    Sin errores de consola ()
OK    camaraFalla=cancelar: campo «(sin aviso)»; registrado sí, envio.fotos null
OK    camaraFalla=negar: campo «Sin permiso para usar la cámara, no se puede sacar la foto. Podés volver a intentarlo.»; registrado sí, envio.fotos null
OK    camaraFalla=negarSiempre: campo «La app no tiene permiso para usar la cámara. Para sacar la foto, activalo en Ajustes > Apps > esta app > Permisos > Cámara.»; registrado sí, envio.fotos null
OK    camaraFalla=sincamara: campo «Este teléfono no tiene una cámara que la app pueda usar.»; registrado sí, envio.fotos null
captura 02-camara-bloqueada.png
OK    camaraFalla=bloqueada: campo «La app está bloqueada: desbloqueala con la seguridad del teléfono.»; registrado sí, envio.fotos null

13 comprobaciones OK, 0 fallas
```
