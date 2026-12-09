# EJ-N13.7 · V1 a V2: el contenido nuevo llega por el canal

**Qué muestra.** Una app hecha con la plantilla de UICascaron (`dotnet new uicascaron-app`, etiqueta `v0.1.2`) arranca con su contenido v1, recibe por el canal una versión 2 firmada, la baja sin aplicarla y la activa en el siguiente arranque en frío, sin pasar por la tienda. Es un ejemplo E\*: se adapta del ejercicio 9 de `Developer-Guide.md` del framework y no copia su código.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, el cambio de la versión 2, la salida completa y las versiones (SDK, plantilla, imagen del emulador).
- `capturas/1-v1.png`: el primer arranque, contenido 1.0.0.
- `capturas/2-llega-v2-sigue-v1.png`: la v2 ya bajó y la pantalla sigue en 1.0.0.
- `capturas/3-v2-en-staging.png`: el Diagnóstico del cascarón, con «En staging: 1.1.0+local».
- `capturas/4-v2.png`: el arranque siguiente, contenido 1.1.0 con la novedad.

No hay `src/` ni `tests/`: la app la genera la plantilla, y el único código a mano es la línea de la versión 2, que está completa en `SALIDA.md` §3.

**Cómo se corre.** `SALIDA.md` §3. Hace falta Docker, `adb`, un emulador Android x86_64 que llegue a tu máquina por nombre y un token de GitHub con `read:packages` para bajar los paquetes.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.2`: `Developer-Guide.md` (ejercicio 9), el README de la app que genera la plantilla y `Demo/scripts/paquetes.sh`.
