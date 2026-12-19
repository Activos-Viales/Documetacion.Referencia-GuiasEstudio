# EJ-N13.10 · La compuerta en verde y tres rojos provocados

**Qué muestra.** La compuerta de la demo de UICascaron (`Demo/scripts/ci-local.sh`) es lo mismo que corre un PR antes de poder fusionarse: compila sin el contenedor nativo con los avisos como errores, corre tres suites de pruebas, publica el contenido y compila el APK. Primero se la ve en verde. Después se la rompe tres veces a propósito, con los tres parches de `Demo/etapas/`, y cada rojo aparece en un paso distinto:
- `M-validador-largo-minimo.patch` cambia `>=` por `>` en el validador de definiciones: el build pasa y `Core.Tests` queda en rojo, 3 fallas de 194;
- `aviso-promovido-a-error.patch` agrega una variable que nunca se usa: con `CI=true` el aviso CS0219 es un error y el paso 1 no compila;
- `error-de-compilacion-en-el-cascaron.patch` asigna un texto a un `int` en `App.cs` del contenedor nativo: los pasos 1 a 5 quedan en verde y sólo el paso 6, el APK, falla con CS0029. Con `--hasta 4` ese rojo no se ve.

Deshacer cada parche con `patch -R` deja el código otra vez igual al verde.

Es un ejemplo E\*: son los ejercicios 2 a 4 de `Developer-Guide.md` del framework, corridos sobre la demo del commit `e63fe48`, exportada fuera de git. No se copia código del framework.

Con la 0.5.2 (etiqueta `v0.5.2`, commit `0d3c710`), `SALIDA.md` §14 muestra la compuerta en verde (`Core.Tests` 350 de 350, `Update.Tests` 117 de 117, `Gate.Tests` 134 de 134), con el paso de los tokens, que prueba el reemplazo del estilo (el alternativo cambia `--primario`; el sin contraste falla con `UIC0002`), y el rojo provocado del contrato, con el puente 2.3.0 (133 de 134); §12 y §13 son las corridas con la 0.5.0 y la 0.5.1. La versión que instala el lector es la 0.5.3, que no toca el contrato, el contenedor nativo ni las herramientas; con ella la compuerta no se corrió, y eso queda SIN VERIFICAR. Con la 0.2.0 (etiqueta `v0.2.0`, commit `252f9ca`), la versión que instalaba el lector en la edición anterior, `SALIDA.md` §10 muestra la compuerta en verde (`Core.Tests` 267 de 267, `Update.Tests` 112 de 112, `Gate.Tests` 100 de 100) y el rojo provocado del contrato, que ahora nombra el puente 2.0.0, los dos desde la máquina. Con la 0.1.5 (`492255b`), §9 muestra la compuerta en verde sin `NU1903` y sin apagar la auditoría de paquetes, el rojo provocado del contrato y `ci-local.sh` desde la máquina. Con `e63fe48`, desde el 2026-12-10 el paso 1 daba rojo por `NU1903`, un aviso de seguridad de dos dependencias (§7 y §8).

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, el resultado de cada corrida, la salida completa, las versiones y las diferencias entre la corrida y las órdenes del lector.

No hay `src/` ni `tests/`: el código es el de la demo del repositorio, en `e63fe48`.

**Cómo se corre.** Con la 0.5.2, `SALIDA.md` §14.3, con el clon en `v0.5.2` y `FC_BASE_REF=v0.5.2`; con la 0.2.0, §11.3, con `FC_BASE_REF=v0.2.0`. El paso 0 toma la base de `origin/main`, que avanza con cada versión, y por eso las órdenes de §10.3, sin esa variable, ya no dan verde (§11.1); con la 0.1.5, §9.3; las órdenes de §3 son las de la corrida sobre `e63fe48`. Hace falta Docker y `git`; .NET no hace falta, porque la compuerta corre dentro de la imagen de compilación de la demo. La primera vez, `scripts/contenedor.sh` construye esa imagen (varios minutos).

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, commit `e63fe48` (`e63fe48b4c1180ab682072d0063acd50c38a1a72`): `Developer-Guide.md` (ejercicios 2 a 4, L286-L340, y §7, L487-L501), `Demo/etapas/README.md` y sus tres parches, `Demo/scripts/ci-local.sh`, `Demo/scripts/contenedor.sh` y `Demo/scripts/imagen.sh`. Para §9, la etiqueta `v0.1.5` (`492255b`).
