# EJ-N1.13 · El alta de un tramo y su regla, probada sin base

**Qué demuestra.** El caso de uso `AltaDeTramo` (un command y su handler) en `Application`, que guarda por el puerto `ITramoRepository` sin saber qué base hay detrás. Su regla, «dos tramos no comparten código», se prueba con un repositorio falso en memoria: sin base, sin pantalla y sin Infrastructure. La prueba se vio primero en rojo (el handler sin la regla) y después en verde.

**Temas.** T-N1.5.1 a T-N1.5.3 (capítulo de U-N1.5); su salida se compara con la de EJ-N1.17, que necesita base (T-N5.1.4, guía 2).

**Lo que hay.** `src/EJ-N1.13.Tramos.Application/AltaDeTramo/`: `AltaDeTramoCommand` y `AltaDeTramoHandler`. `tests/EJ-N1.13.Tramos.Application.Tests/`: `FakeTramoRepository` y cuatro pruebas con NUnit.

**Parte de EJ-N1.12.** `Application` referencia el proyecto `Domain` de `../EJ-N1.12-Entidad-Tramo/` (`Tramo`, `CodigoDeTramo`, `ITramoRepository`): no lo copia. La solución de esta carpeta lo incluye en la carpeta de solución `EJ-N1.12`.

**Datos.** Sintéticos (ruta RN9999, ILUSTRATIVO).

**Precondiciones.** El SDK de `global.json` (10.0.403), la carpeta de EJ-N1.12 al lado, y red para el primer restore. Paquetes: los de la raíz, más los dos de ejecución de pruebas de `tests/Directory.Packages.props` (como en EJ-N1.12).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.13-Alta-De-Tramo.slnx
```

**Resultado esperado.** 4 pruebas en verde. Cómo se vio el rojo (qué se quitó del handler y qué dijo la prueba) está en `SALIDA.md`.
