# EJ-N13.6 · Firmar, verificar y romper la firma

**Qué muestra.** En una app hecha con la plantilla de UICascaron (`dotnet new uicascaron-app -n guia-movil`, etiqueta `v0.1.3`), quien publica genera su par de claves ECDSA P-256, empaqueta el contenido v1 y firma el índice del canal con la clave privada. La verificación, hecha como la haría el teléfono con la clave pública, da OK. Después se rompe a propósito dos veces, y las dos veces la verificación lo rechaza:
- el índice alterado sin volver a firmarlo (un año más de vigencia): «RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json»;
- un byte cambiado en el paquete, con el índice intacto: «RECHAZADO — HashDistinto».

Volver a firmar, o reponer el paquete original, lo deja otra vez en OK.

Es un ejemplo E\*: se adapta del ejercicio 6 de `Developer-Guide.md` del framework («Publicar, firmar y romper la firma»), que corre sobre la demo del repositorio, a una app propia, y no copia su código. El rojo del paquete alterado no está en el ejercicio del framework: se suma para ver el papel del hash.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, la salida completa, las versiones y las diferencias entre la corrida y las órdenes del lector.

No hay `src/` ni `tests/`: la app la genera la plantilla. El único código a mano es el guion de Python de tres líneas del paso 5, que rompe un byte del paquete; está completo en `SALIDA.md` §3.

**Cómo se corre.** `SALIDA.md` §3. Hace falta .NET 10 en tu máquina para `dotnet new`, Docker para la compilación y un token de GitHub con `read:packages` para bajar los paquetes de UICascaron, aunque sean públicos. Las claves que genera son de demostración: no sirven para publicar nada real.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.3` (commit `c7b7ff4`): `Developer-Guide.md` (ejercicio 6, igual que en el commit `e63fe48`), el README y `scripts/guion.sh` de la app que genera la plantilla, y `Demo/tools/UICascaron.Tools/Verificador.cs` y `ClavesDeDemostracion.cs`.
