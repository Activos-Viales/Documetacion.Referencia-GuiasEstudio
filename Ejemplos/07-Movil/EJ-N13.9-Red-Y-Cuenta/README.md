# EJ-N13.9 · Red y cuenta: sin red, con red y sin servidor

**Qué muestra.** La app de EJ-N13.7 sin red (guarda igual, en la base del teléfono), con red pero sin servidor (reintenta), y de vuelta en línea sin tocar nada; y qué dice el cascarón de la cuenta cuando la app se compila sin emisor OIDC. Con la 0.5.3 (etiqueta `v0.5.3`, commit `48fd43b`), la versión que instala el lector, se corrió en un teléfono real con Android 13 (`SALIDA.md` §9): sin servidor y la vuelta, la cuenta `Api`, el permiso de la cámara y el desbloqueo con la seguridad del teléfono, que desde la 0.3.0 se ofrece sólo si la app se compila con `FC_DESBLOQUEO=Sistema` (§9.7). Con la 0.2.0 (etiqueta `v0.2.0`, commit `252f9ca`), la que instalaba el lector en la edición anterior, se sumó el ingreso con cuenta sin Keycloak: con `FC_INGRESO=Api`, el receptor de la app hace de API del producto, y el ingreso se prueba con `curl` (`SALIDA.md` §8). Es un ejemplo E\*: se adapta de la parte de red del ejercicio 10 de `Developer-Guide.md` del framework.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, lo que se capturó y lo que no, la salida completa y las versiones; en §8, el ingreso con cuenta de la 0.2.0, con `curl`: `cuenta-nueva`, el ingreso con la clave (200 y el token), y los dos cortes, la clave equivocada y el pedido sin sesión (401); en §9, la corrida con la 0.5.3 en el teléfono, y en §9.7, el desbloqueo con `Sistema`.
- `capturas/0.5.3-telefono-1-sin-servidor-nota-guardada.png`: con la 0.5.3, la banda «Sin acceso al servidor» y una nota guardada igual.
- `capturas/0.5.3-telefono-3-ingreso.png`: el ingreso `Api`, «Ingresá con tu cuenta»; el botón «Ingresar» queda debajo del pie fijo y hay que desplazar para tocarlo (`SALIDA.md` §9.5).
- `capturas/0.5.3-telefono-5-diagnostico-red.png`: el Diagnóstico, con las acciones y las llamadas al receptor (el ingreso con 200).
- `capturas/0.5.3-telefono-7-camara-permiso-del-sistema.png` a `capturas/0.5.3-telefono-10-camara-cancelada.png`: el diálogo de permiso del sistema, la foto negada, la explicación con «Ahora no» y «Continuar», y el formulario después de cancelar, con «Agregar foto». De la 6 a la 10, la cabecera oscura y la tarjeta «Novedades» son la variante con novedades del contenido de EJ-N13.3: se enciende desde el contenido 1.1.0, y se publicó como 1.3.0 (`SALIDA.md` §9.4).
- La serie completa, de la 1 a la 10, está descrita en `SALIDA.md` §9. El desbloqueo con `Sistema` no tiene captura: la app lleva `FLAG_SECURE`, y la captura sale vacía.
- `capturas/1-sin-red.png`: modo avión, banda «Sin conexión».
- `capturas/2-sin-red-nota-guardada.png`: una nota guardada sin red.
- `capturas/3-red-sin-servidor.png`: hay red y el servidor no responde.
- `capturas/4-vuelve-en-linea.png`: vuelve el servidor y la app pasa sola a «En línea».
- `capturas/5-cuenta.png`: el Diagnóstico: «sesion.ingresar … bloqueada — Esta app no usa cuenta».

No hay `src/` ni `tests/`: la app es la de EJ-N13.7.

**Cómo se corre.** `SALIDA.md` §3, después de los pasos de EJ-N13.7, con la plantilla 0.1.2; el ingreso con cuenta, `SALIDA.md` §8.1, desde la raíz de una app recién creada con la plantilla 0.2.0, sin teléfono. Con la 0.5.3, `SALIDA.md` §9.3, después de EJ-N13.7 §9.3, con `adb reverse` y `FC_URL_CANAL=https://localhost:18750`; el desbloqueo, §9.7. En el teléfono se verificaron el diálogo del sistema, el desbloqueo con el PIN del teléfono y que, después de un cierre, lo vuelve a pedir. Quedan SIN VERIFICAR: cancelar el diálogo del desbloqueo (en Android 13 con PIN no trae «Cancelar», y cerrarlo con Atrás no se probó), la foto y su envío, el error -32003 (sólo en el código) y «sin red» en el teléfono: las capturas sin red (1 y 2) son del emulador, con la 0.1.2, como las demás sin prefijo. `FC_INGRESO=Oidc` compila y queda como teoría, sin verificar.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.2`: `Developer-Guide.md` (ejercicio 10, «Red y cuenta»); etiqueta `v0.2.0` (`252f9ca`): `Developer-Guide.md` (ejercicio 10, L430-L446), `07-Red-Y-Autenticacion.md` y `Decisiones/ADR-0002-Autenticacion-Por-Piezas.md`; etiqueta `v0.5.3` (`48fd43b`): `Demo/README.md` y `02-Cascaron-Puente-Y-Capacidades.md` §2.9 (la cámara).
