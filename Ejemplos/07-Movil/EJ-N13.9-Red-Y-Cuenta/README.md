# EJ-N13.9 · Red y cuenta: sin red, con red y sin servidor

**Qué muestra.** La app de EJ-N13.7 sin red (guarda igual, en la base del teléfono), con red pero sin servidor (reintenta), y de vuelta en línea sin tocar nada; y qué dice el cascarón de la cuenta cuando la app se compila sin emisor OIDC. Es un ejemplo E\*: se adapta de la parte de red del ejercicio 10 de `Developer-Guide.md` del framework.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, lo que se capturó y lo que no (el ingreso con cuenta, SIN CAPTURA), la salida completa y las versiones.
- `capturas/1-sin-red.png`: modo avión, banda «Sin conexión».
- `capturas/2-sin-red-nota-guardada.png`: una nota guardada sin red.
- `capturas/3-red-sin-servidor.png`: hay red y el servidor no responde.
- `capturas/4-vuelve-en-linea.png`: vuelve el servidor y la app pasa sola a «En línea».
- `capturas/5-cuenta.png`: el Diagnóstico: «sesion.ingresar … bloqueada — Esta app no usa cuenta».

No hay `src/` ni `tests/`: la app es la de EJ-N13.7.

**Cómo se corre.** `SALIDA.md` §3, después de los pasos de EJ-N13.7.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.2`: `Developer-Guide.md` (ejercicio 10, «Red y cuenta»).
