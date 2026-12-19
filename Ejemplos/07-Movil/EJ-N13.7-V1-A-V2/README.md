# EJ-N13.7 · V1 a V2: el contenido nuevo llega por el canal

**Qué muestra.** Una app hecha con la plantilla de UICascaron (`dotnet new uicascaron-app`, etiqueta `v0.1.2`) arranca con su contenido v1, recibe por el canal una versión 2 firmada, la baja sin aplicarla y la activa en el siguiente arranque en frío, sin pasar por la tienda. Con la plantilla `v0.1.3` se corrió además la vuelta atrás: una versión 1.2.0 que se dibuja y no avisa «Listo» queda como fallida y el teléfono vuelve a 1.1.0. Con la plantilla `v0.1.5` se corrió todo de nuevo, con la app como la trae la plantilla. Con la `v0.2.0`, la versión que instala el lector, no se corrió: lo que muestra este ejemplo queda SIN VERIFICAR con ella. Es un ejemplo E\*: se adapta del ejercicio 9 de `Developer-Guide.md` del framework y no copia su código.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, el cambio de la versión 2, la salida completa y las versiones (SDK, plantilla, imagen del emulador). §1 a §6, con la `v0.1.2`; §7, con la `v0.1.3`, de v1 a v2 y la vuelta atrás, con su rodeo; §8, con la `v0.1.5`, lo mismo sin el rodeo.
- `capturas/1-v1.png`: el primer arranque, contenido 1.0.0.
- `capturas/2-llega-v2-sigue-v1.png`: la v2 ya bajó y la pantalla sigue en 1.0.0.
- `capturas/3-v2-en-staging.png`: el Diagnóstico del cascarón, con «En staging: 1.1.0+local».
- `capturas/4-v2.png`: el arranque siguiente, contenido 1.1.0 con la novedad.
- `capturas/0.1.3-1-v1.png`: con la `v0.1.3`, el primer arranque.
- `capturas/0.1.3-2-v2-current-previous.png`: el Diagnóstico después de v2, con «current / previous: 1.1.0+local / 1.0.0+local».
- `capturas/0.1.3-3-sin-listo-activa.png`: la 1.2.0 activa y dibujada, sin «Listo».
- `capturas/0.1.3-4-vuelve-a-1.1.0.png`: el arranque de la vuelta atrás, otra vez en 1.1.0.
- `capturas/0.1.3-5-fallida-current-previous.png`: el Diagnóstico después, con 1.2.0 entre las fallidas.
- `capturas/0.1.5-1-v1.png`, `capturas/0.1.5-2-v2-current-previous.png`, `capturas/0.1.5-3-sin-listo-activa.png`, `capturas/0.1.5-4-vuelve-a-1.1.0.png` y `capturas/0.1.5-5-fallida-current-previous.png`: los mismos cinco momentos con la `v0.1.5`, sin el rodeo; la barra tiene el color de los tokens de estilo (`tokens.css`).

No hay `src/` ni `tests/`: la app la genera la plantilla, y el código a mano es la línea de la versión 2, completa en `SALIDA.md` §3, y, con la `v0.1.3`, el rodeo de `MainLayout.razor`, en §7.3: falla conocida de la 0.1.3, que arregló la 0.1.4. §8 corre con la `v0.1.5` sin el rodeo: la app no se toca.

**Cómo se corre.** `SALIDA.md` §8.3, con la `v0.1.5`; §3 queda como se corrió con la `v0.1.2`, y §7.3 con la `v0.1.3`. Hace falta Docker, `adb`, un emulador Android x86_64 que llegue a tu máquina por nombre y un token de GitHub con `read:packages` para bajar los paquetes.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiquetas `v0.1.2`, `v0.1.3` y `v0.1.5`: `Developer-Guide.md` (ejercicio 9), el README de la app que genera la plantilla y `Demo/scripts/paquetes.sh`; en `v0.1.3` y `v0.1.5`, también `Demo/src/UICascaron.Content.Kit/Bridge/BridgeSession.cs`.
