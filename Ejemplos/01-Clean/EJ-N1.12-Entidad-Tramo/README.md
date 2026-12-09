# EJ-N1.12 · La entidad `Tramo` y lo que es verdad de un tramo

**Qué demuestra.** Una entidad con sus reglas adentro: `Tramo` sólo se crea con `Tramo.Crear`, que rechaza lo que no puede existir (progresivas al revés o negativas, superficie sin elegir), y nadie de afuera puede cambiar sus datos. El código del tramo es un objeto de valor, `CodigoDeTramo`, que valida su formato y se compara por su texto. El código puede faltar: un tramo cargado desde QGIS sin código existe igual y queda incompleto (`EstaIncompleto`).

**Temas.** T-N1.4.1 a T-N1.4.4 (capítulo de U-N1.4).

**Lo que hay.** `src/EJ-N1.12.Tramos.Domain/`: `Tramo`, `CodigoDeTramo`, `Superficie`, `DomainException` y el puerto `ITramoRepository`, que usa el caso de uso de EJ-N1.13. `tests/EJ-N1.12.Tramos.Domain.Tests/`: once pruebas con NUnit, sin base.

**Datos.** Sintéticos. El formato del código (RN, RH o RI, cuatro dígitos de ruta y cuatro de orden) y los valores de la superficie son ILUSTRATIVOS hasta el diccionario v1 del caso.

**Precondiciones.** El SDK de `global.json` (10.0.403) y red para el primer restore.

**Paquetes.** Los de `Directory.Packages.props` de la raíz. `tests/Directory.Packages.props` lo importa y suma los dos que `dotnet test` necesita para NUnit (`Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0, las del laboratorio de referencia).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.12-Entidad-Tramo.slnx
```

**Resultado esperado.** `Passed!  - Failed: 0, Passed: 11`. La falla provocada (cambiar el tramo desde afuera o crearlo con `new`) no compila: su salida está en `SALIDA.md`.
