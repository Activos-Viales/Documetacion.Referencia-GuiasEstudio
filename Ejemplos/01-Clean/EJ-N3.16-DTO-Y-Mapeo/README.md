# EJ-N3.16 · DTO y su mapeo: lo que la API publica del tramo

**Qué demuestra.** Que la API publica un contrato propio y no la entidad: entra un `AltaDeTramoRequest`, sale un `TramoResponse`, y en el medio nadie de afuera ve `Tramo`. Las dos formas recomendadas de mapear, en el mismo ejemplo: a mano (`TramoDto.From` en Application y `AResponse` en el controlador) y proyectando en la consulta (`ConsultaDeTramos`). Una prueba es la compuerta del contrato: compara el nombre y el tipo JSON de cada campo publicado, y se pone en rojo si llega un campo que nadie decidió o si un campo cambia de forma.

**Temas.** T-N3.1.5 (DTO y su mapeo), del capítulo de U-N3.1. Es la continuación de EJ-N3.3, que devuelve la entidad a propósito.

**Es EJ-N3.3 más el contrato de salida.** Esta carpeta es la solución completa en este paso: una copia de EJ-N3.3 a la que se suma:

| Se suma | Dónde |
| --- | --- |
| el modelo de lectura `TramoDto` (con `From`, el mapeo a mano), la consulta por Id (`ObtenerTramoPorIdHandler`) y el puerto `IConsultaDeTramos` | `src/EJ-N3.16.Tramos.Application/Lectura/` |
| la consulta proyectada de los tramos de una ruta (`ConsultaDeTramos`) y su registro en `AddInfrastructure` | `src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/` y `DependencyInjection.cs` |
| el contrato de salida, `TramoResponse` | `src/EJ-N3.16.Tramos.Contracts/` |
| el controlador con las dos traducciones y `GET /api/tramos?ruta=` | `src/EJ-N3.16.Tramos.WebAPI/Controllers/` |
| la compuerta del contrato, con base | `tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs` |
| el SQL de las dos lecturas, con base | `tests/EJ-N3.16.Tramos.Infrastructure.Tests/ConBase/ConsultaDeTramosTests.cs` |
| la consulta por Id, sin base | `tests/EJ-N3.16.Tramos.Application.Tests/ObtenerTramoPorIdHandlerTests.cs` |

Lo demás no cambia: el alta, las migraciones y el esquema son los de EJ-N3.3.

**El contrato.** `TramoResponse` tiene los cinco campos que pide la historia HC-3 del caso: el identificador, el código, la superficie como palabra del catálogo y las dos progresivas. En el JSON: `id`, `codigo` y `superficie` son texto; `progresivaOrigenKm` y `progresivaDestinoKm`, número. La longitud, el estado de incompleto y la ruta del tramo no salen, aunque la entidad o la tabla los tengan.

**Endpoints.** `POST /api/tramos` (el alta, como en EJ-N3.3); `GET /api/tramos/{id}` (200 con `TramoResponse`, o 404); `GET /api/tramos?ruta=RN9999` (200 con la lista, ordenada por progresiva de origen; `[]` si la ruta no tiene tramos; 400 sin `ruta`). La ruta se busca sin espacios y en mayúsculas, como la guarda el alta (diccionario de datos v1): `?ruta=rn9999` da los mismos tramos. La normalización está en la consulta, `ConsultaDeTramos`.

**Datos.** Los del conjunto de ejemplo del caso de estudio, que cada prueba con base siembra en su base, y el tramo `RN99990040` que da de alta. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.3.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj \
  --filter "FullyQualifiedName~ContratoDelTramo" --logger "console;verbosity=detailed"   # la compuerta
dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx                                                     # todo, con base
```

Cómo levantar la base y el SDK en contenedores está en `SALIDA.md` de EJ-N3.3.

**Resultado esperado.** La compuerta en verde con el contrato; en rojo con el modelo de lectura sin traducir (la superficie sale como número), con la entidad y con un campo nuevo en la entidad. Las pruebas del alta dan los mismos códigos que en EJ-N3.3, con los 422 del diccionario (progresiva fuera de rango, decimales de más, código vacío o ausente). Todo, con la salida, en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **El modelo de lectura vive en Application y el contrato en Contracts.** La consulta por Id carga la entidad con el repositorio y la copia a mano (`TramoDto.From`); la lista proyecta en la consulta. El controlador traduce `TramoDto` a `TramoResponse`: la superficie pasa de enum a palabra.
2. **La compuerta compara nombre y tipo JSON.** No ve un campo con el mismo nombre, el mismo tipo y otro significado: eso lo cubre el contrato publicado (U-N3.2).
3. **Sin generador.** La variante con un generador de mapeos es opcional y no se construyó.
