# EJ-N13.9 · Red y cuenta: sin red, con red y sin servidor

**Qué muestra.** La app de EJ-N13.7 sin red (guarda igual, en la base del teléfono), con red pero sin servidor (reintenta), y de vuelta en línea sin tocar nada; y qué dice el cascarón de la cuenta cuando la app se compila sin emisor OIDC. Con la 0.2.0 (etiqueta `v0.2.0`, commit `252f9ca`), la versión que instala el lector, suma el ingreso con cuenta sin Keycloak: con `FC_INGRESO=Api`, el receptor de la app hace de API del producto, y el ingreso se prueba con `curl` (`SALIDA.md` §8). Es un ejemplo E\*: se adapta de la parte de red del ejercicio 10 de `Developer-Guide.md` del framework.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, lo que se capturó y lo que no, la salida completa y las versiones; en §8, el ingreso con cuenta de la 0.2.0, con `curl`: `cuenta-nueva`, el ingreso con la clave (200 y el token), y los dos cortes, la clave equivocada y el pedido sin sesión (401).
- `capturas/1-sin-red.png`: modo avión, banda «Sin conexión».
- `capturas/2-sin-red-nota-guardada.png`: una nota guardada sin red.
- `capturas/3-red-sin-servidor.png`: hay red y el servidor no responde.
- `capturas/4-vuelve-en-linea.png`: vuelve el servidor y la app pasa sola a «En línea».
- `capturas/5-cuenta.png`: el Diagnóstico: «sesion.ingresar … bloqueada — Esta app no usa cuenta».

No hay `src/` ni `tests/`: la app es la de EJ-N13.7.

**Cómo se corre.** `SALIDA.md` §3, después de los pasos de EJ-N13.7, con la plantilla 0.1.2; el ingreso con cuenta, `SALIDA.md` §8.1, desde la raíz de una app recién creada con la plantilla 0.2.0, sin teléfono. Las capturas son de la 0.1.2; el ingreso en el teléfono con la 0.2.0 (formulario, sesión iniciada y desbloqueo) no tiene captura y queda SIN VERIFICAR. `FC_INGRESO=Oidc` compila y queda como teoría, sin verificar.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.2`: `Developer-Guide.md` (ejercicio 10, «Red y cuenta»); etiqueta `v0.2.0` (`252f9ca`): `Developer-Guide.md` (ejercicio 10, L430-L446), `07-Red-Y-Autenticacion.md` y `Decisiones/ADR-0002-Autenticacion-Por-Piezas.md`.
