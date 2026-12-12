# EJ-N1.13 · El alta de un tramo y sus reglas, probadas sin base

**Qué demuestra.** El caso de uso `AltaDeTramo` (un command y su handler) en `Application`. Guarda por el puerto `ITramoRepository`, pregunta por el puerto `IConsultaDeRutas` si la ruta existe y confirma con `IUnidadDeTrabajo`, sin saber qué base hay detrás. Sus reglas («la ruta existe» y «dos tramos no comparten código») se prueban con dobles en memoria: sin base, sin pantalla y sin Infrastructure. La prueba del código repetido se ve en rojo con el handler sin la regla, y después en verde.

**Temas.** T-N1.5.1 a T-N1.5.3 (capítulo de U-N1.5); su salida se compara con la de EJ-N1.17, que necesita base (T-N5.1.4, guía 2).

**Es EJ-N1.12 más el alta.** Esta carpeta es la solución completa en este paso: una copia de EJ-N1.12 a la que se suma, sólo en `Application` y sus pruebas:

| Se suma | Dónde |
| --- | --- |
| `AltaDeTramoCommand` y `AltaDeTramoHandler` | `src/EJ-N1.13.Tramos.Application/AltaDeTramo/` |
| los puertos `IConsultaDeRutas` e `IUnidadDeTrabajo` | `src/EJ-N1.13.Tramos.Application/` |
| `FakeTramoRepository`, `FakeConsultaDeRutas`, `FakeUnidadDeTrabajo` y siete pruebas del alta | `tests/EJ-N1.13.Tramos.Application.Tests/` |

Lo demás no cambia.

**Quién confirma.** El repositorio prepara el alta y no la confirma; el handler confirma una sola vez, al final, cuando todas las reglas pasaron. Si una regla rechaza el alta, no se guarda ni se confirma nada.

**Datos.** Los de la historia del alta del caso de estudio: las rutas `RN9999`, `RN9998` y `RH0001` existen; el alta de `RN99990040`, pavimentado, del km 20 al 31,5, se acepta; otra vez el mismo código, o un código de la ruta `RN1234`, que no existe, se rechaza. También se rechazan, sin guardar ni confirmar, el alta sin código y las progresivas que el diccionario no admite (`1000000`, fuera de rango; `12.3456`, con un decimal de más): esas dos reglas son de `Tramo.Crear`. ILUSTRATIVOS.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.13-Alta-De-Tramo.slnx
```

**Resultado esperado.** Todas las pruebas en verde: 8 en `Application` (las siete del alta y la de la capa) y las de las otras capas. Cómo se vio el rojo (qué se quitó del handler y qué dijo la prueba) está en `SALIDA.md`.

**Los ejercicios de C# de la guía 1** (T-N1.0.2) se escriben sobre una copia de este ejemplo. Su corrida, con la falla provocada, el `enum` mal escrito y el método al que enlaza `Contains`, está en `SALIDA-Ejercicios-CSharp.md`.
