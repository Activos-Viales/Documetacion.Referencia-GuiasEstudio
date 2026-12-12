# PdC-4 · La dirección de dependencias: una prueba que se vio fallar

**Estado:** corrida el 2026-12-10 sobre el estado del incremento I2 (EJ-N4.20, el ABM que integra la etiqueta `id1-i2`): la prueba reconoce los proyectos por su tipo en el grafo y no por el prefijo `Tramos.`, permite `Tramos.Contracts` y `Componentes`, y el guion suma un paso rojo con un proyecto sin el prefijo. La salida es `SALIDA.md`; la corrida anterior, sobre el esqueleto (I1), queda en la historia del repositorio.

**Qué demuestra.** Que la regla de dependencia del caso se puede vigilar con pruebas, y que esas pruebas fallan cuando alguien la rompe. Sobre el estado del caso en el incremento I2 (EJ-N4.20), corre las pruebas de cada capa y suma una que faltaba: **el panel sólo puede conocer `Contracts` y la biblioteca de componentes**; todo lo demás lo pide a la API por HTTP. Después agrega, en una copia descartable, cuatro referencias prohibidas que el compilador acepta, y muestra cuál de las pruebas ve cada una.

**Qué la pasaría sin validar.** Una prueba de arquitectura que nunca se vio fallar: puede estar en verde porque la regla se cumple o porque la prueba no mira donde hay que mirar. Esta carpeta lo muestra con un caso concreto: la prueba que lee lo compilado no ve una referencia que todavía nadie usa (paso 3 de `SALIDA.md`). Por eso el panel tiene dos pruebas, y la segunda lee el grafo de dependencias.

**Qué junta.**

| Ejemplo | Qué aporta | Cómo entra |
| --- | --- | --- |
| EJ-N4.20 | El ABM de tramos del incremento I2: un proyecto por capa, el panel con su biblioteca de componentes y las pruebas de Domain, Application, Infrastructure, WebAPI (con la de Contracts, `Contracts_no_depende_de_ninguna_capa`) y el panel | Por su ruta en el repositorio (`Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`), sin copiarlo |
| EJ-N5.14 | La otra forma: las capas como carpetas de un solo proyecto, y una prueba que lee el código fuente | Se cita, no se corre: [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) en `1f02f40`, `tests/MovilidadUrbana.UnitTests/Arquitectura/`; su salida está en `Ejemplos/02-Pruebas/EJ-N5.14-Prueba-De-Arquitectura/` |
| EJ-N1.8 | El contraste que usa la guía 1: el ADR de ese mismo laboratorio que elige carpetas «vigiladas por una prueba» | Se cita, no se corre: el mismo repositorio y la misma revisión, `docs/adr/0003-capas.md` |

**Temas.** T-N1.6.2 (carpetas frente a proyectos: las referencias hacen cumplir la regla al compilar, pero no impiden agregar una prohibida) y T-N5.7.3 (la dirección de dependencias entre capas como forma verificable de la mantenibilidad). La teoría está en esos temas; acá sólo va la prueba.

**Qué hay en esta carpeta.**

| Archivo | Qué es |
| --- | --- |
| `PdC-4-Direccion-De-Dependencias.slnx` | La solución: los proyectos y las pruebas de EJ-N4.20 por su ruta, más la prueba del panel |
| `tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs` | Las dos pruebas del panel: lo compilado (`GetReferencedAssemblies`) y el grafo (el `.deps.json` de las pruebas, recorrido desde el panel) |
| `pruebas/probar.sh` | El guion: verde, cuatro referencias prohibidas en rojo y vuelta al verde, en una copia en `/tmp` del contenedor |
| `SALIDA.md` | La salida completa de la corrida, con el código de salida de cada orden |

**Precondiciones.** Docker y la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, o el SDK de .NET 10 para correr sólo el verde. No hace falta base, navegador ni la API corriendo.

**Cómo se corre.** Desde la raíz del clon:

```bash
docker run --rm -v "$PWD":/repo:ro --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/pruebas/probar.sh
```

El repositorio se monta de sólo lectura: el guion copia lo que usa a `/tmp` del contenedor y rompe la copia.

**Resultado esperado.** El guion sale con 0, y eso quiere decir que cada paso dio lo esperado:

| Paso | Referencia prohibida | Compila | Prueba de lo compilado | Prueba del grafo |
| --- | --- | --- | --- | --- |
| 1 | ninguna | sí | verde | verde |
| 2 | panel → Application, usada | sí | **rojo** | **rojo** |
| 3 | panel → Application, sin usar | sí | verde (no la ve) | **rojo** |
| 4 | Contracts → Application, sin usar | sí | verde (no la ve) | **rojo** |
| 5 | panel → `Utiles`, un proyecto nuevo sin el prefijo, usado | sí | **rojo** | **rojo** |
| 6 | ninguna, de vuelta | sí | verde | verde |

Las pruebas de las capas de EJ-N4.20 quedan en verde en los seis pasos: ninguna de las referencias toca su regla, salvo la de Contracts en el paso 4, que tampoco la ve porque mira lo compilado. Una prueba que mire sólo los proyectos con el prefijo `Tramos.` queda en verde en el paso 5: así se corrió como control (`SALIDA.md`, sección 2).

**Lo que no es.**
- No prueba que el panel lea por la API: prueba qué capas **no** conoce. Lo otro es la prueba de concepto del panel que pasa por la API.
- No ve los atajos sin referencia (cargar una `.dll` por su ruta, copiar código de Application al panel) ni los paquetes: mira los proyectos, se llamen como se llamen. Eso queda para la revisión.
- No es una herramienta de reglas de arquitectura: son dos pruebas de NUnit con lo que trae .NET, para que se lean enteras.
