# EJ-N1.12 · La entidad `Tramo` y lo que es verdad de un tramo

**Qué demuestra.** Una entidad con sus reglas adentro: `Tramo` sólo se crea con `Tramo.Crear`, que rechaza lo que no puede existir (progresivas al revés o negativas, progresivas que no entran en la precisión 9,3 del diccionario, superficie sin elegir), y nadie de afuera puede cambiar sus datos. El código del tramo es un objeto de valor, `CodigoDeTramo`, que valida su formato y se compara por su texto. El código puede faltar: un tramo cargado desde QGIS sin código existe igual y queda incompleto (`EstaIncompleto`).

**Temas.** T-N1.4.1 a T-N1.4.4 (capítulo de U-N1.4).

**Es EJ-N1.11 más la entidad.** Esta carpeta es la solución completa en este paso: una copia del esqueleto (los cinco proyectos de las capas, el panel y las pruebas por capa) a la que se suma, sólo en `Domain`:

| Se suma | Dónde |
| --- | --- |
| `Tramo`, `CodigoDeTramo`, `Superficie`, `DomainException` | `src/EJ-N1.12.Tramos.Domain/` |
| el puerto `ITramoRepository`, que usa el alta (EJ-N1.13) | `src/EJ-N1.12.Tramos.Domain/` |
| `TramoTests` y `CodigoDeTramoTests` (veinte pruebas, sin base) | `tests/EJ-N1.12.Tramos.Domain.Tests/` |

Lo demás no cambia. La prueba de la capa sigue en verde: el dominio nuevo sólo usa la biblioteca base de .NET.

**Datos.** Los del conjunto de ejemplo del caso de estudio (el tramo `RN99990020`, del km 0 al 12,5). Los formatos son los del diccionario v1 del caso: el código, diez caracteres (RN, RH o RI, cuatro dígitos de ruta y cuatro de orden); la superficie, `Pavimentada` (1) o `NoPavimentada` (2); las progresivas, en km, con precisión 9,3: hasta 999999.999, con tres decimales (un metro). `1000000` y `12.3456` se rechazan; `12.5000` es `12.5` y se acepta. Los valores son ILUSTRATIVOS: el organismo no dio todavía los suyos.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.12-Entidad-Tramo.slnx
```

**Resultado esperado.** Todas las pruebas en verde: 21 en `Domain` (las veinte del tramo y la de la capa) y las de las otras capas. La falla provocada (cambiar el tramo desde afuera o crearlo con `new`) no compila: su salida está en `SALIDA.md`.
