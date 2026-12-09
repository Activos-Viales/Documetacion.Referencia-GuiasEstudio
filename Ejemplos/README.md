# Ejemplos de las guías de estudio

El catálogo de los ejemplos puntuales: cada uno demuestra un tema de una guía y remite a él por su id. Un ejemplo no explica teoría.

## Índice

- [Cómo se abre](#cómo-se-abre)
- [Cómo se corre](#cómo-se-corre)
- [Carpetas](#carpetas)
- [Catálogo](#catálogo)

## Cómo se abre

- **En Visual Studio (Windows):** abrí `Ejemplos/Ejemplos.sln`. Las carpetas de la solución son las mismas que las del disco: una por guía y, dentro, un ejemplo por carpeta.
- **En la terminal (Windows, Linux o macOS):** desde la raíz del repo, `dotnet sln Ejemplos/Ejemplos.sln list`.
- **El SDK** lo fija `global.json`, en la raíz del repo; las versiones de los paquetes, `Directory.Packages.props`. Comprobá tu SDK con `dotnet --version` desde la raíz.

## Cómo se corre

- **Todo .NET de un tirón:** `dotnet build Ejemplos/Ejemplos.sln` y `dotnet test Ejemplos/Ejemplos.sln`.
- **Las pruebas que piden base, navegador o modelo** llevan categoría, para correr las demás sin ellas.
- **Lo que no es .NET** (Python, Node, QGIS) entra como archivo de la solución y se corre desde la terminal, con las instrucciones del `README.md` de su ejemplo.
- **Cada ejemplo** trae `README.md` (qué demuestra, precondiciones, cómo se corre y resultado esperado), `src/`, `tests/` y `SALIDA.md` (la salida capturada y el SDK con que se obtuvo).

## Carpetas

| Carpeta | Guía |
| --- | --- |
| `01-Clean/` | 1 · Arquitectura .NET Clean |
| `02-Pruebas/` | 2 · Pruebas: unitarias, de integración y E2E |
| `03-Tradicional/` | 3 · Desarrollo tradicional |
| `04-Agentes/` | 4 · Agentes, orquestación, skills y memoria (`00-Comun/`: datos inventados, tareas y verificación) |
| `05-SDD/` | 5 · Desarrollo con SDD |
| `06-Capa-IA/` | 6 · Capa de IA y aplicaciones conversacionales |
| `07-Movil/` | 7 · Aplicaciones móviles con UICascaron |
| `Complementos/` | Complementos: entorno, contenedores, Git y CI; mapas y GIS |

## Catálogo

| Id | Qué demuestra | Tema que lo usa | Estado | Carpeta |
| --- | --- | --- | --- | --- |
| EJ-N1.11 | El esqueleto de Tramos: un proyecto por capa, el panel (otra aplicación, que sólo referencia `Contracts`), las pruebas por capa y la regla de dependencia (fallas CS0234 y MSB4006; la referencia sin ciclo que sólo ve la prueba) | T-N1.2.1, T-N1.6.1 | construido, con `SALIDA.md` | `01-Clean/EJ-N1.11-Esqueleto/` |
| EJ-N1.12 | EJ-N1.11 más la entidad `Tramo`, el objeto de valor `CodigoDeTramo` y sus reglas, con la precisión 9,3 de las progresivas del diccionario, probadas sin base | T-N1.4.1 a T-N1.4.4 | construido, con `SALIDA.md` | `01-Clean/EJ-N1.12-Entidad-Tramo/` |
| EJ-N1.13 | EJ-N1.12 más el alta del tramo: caso de uso con puertos, confirmación única y reglas probadas sin base (rojo y verde) | T-N1.5.1 a T-N1.5.3 | construido, con `SALIDA.md` | `01-Clean/EJ-N1.13-Alta-De-Tramo/` |
| EJ-N2.7 | EJ-N1.13 más `Zona` y `Ruta` en Domain, y el modelo de las tres entidades configurado con EF Core en Infrastructure, sin base: los adaptadores de los puertos, la lectura sin seguimiento (el código) y la falla del mapeo escrito en la entidad (CS0234). La segunda parte suma el proveedor de PostgreSQL, la restricción de catálogo de la superficie, la primera migración con su instantánea, la actualización local sobre base vacía y la salida de la lectura sin seguimiento, con tres fallas (sin migrar, 42P01; el cambio sobre lo leído sin seguimiento no se guarda; una superficie fuera del catálogo, 23514). Las pruebas con base llevan la categoría `Base` | T-N2.1.1 a T-N2.1.5; T-N2.2.1; T-N2.3.1 (segunda parte) | construido en sus dos partes, con `SALIDA.md` | `01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/` |
| EJ-N2.14 | EJ-N2.7 (primera parte) más el bacheo en Domain y su relación con el tramo en Infrastructure: alta, edición y baja con el estado de cada entidad y el SQL de cada `SaveChangesAsync`, `Include` y proyección, y cuatro fallas (el `Add` olvidado, 23001 al borrar un tramo con bacheos, la navegación sin `Include` y el contexto en un Singleton). Las pruebas con base llevan la categoría `Base` | T-N2.7.1 a T-N2.7.3 y T-N2.7.5 | construido, con `SALIDA.md` | `01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` |
| EJ-N2.15 | El anexo de mapeos compilado: las 13 filas, cada una con su migración, contra PostgreSQL con PostGIS, y la falla de TPT y TPC con un objeto de valor. No es un paso de la cadena del tramo | las filas del anexo; T-N2.7.4 (la falla) | construido, con `SALIDA.md` | `01-Clean/EJ-N2.15-Anexo-Mapeos/` |
| EJ-N2.11 | EJ-N2.7 más fecha, autor y baja lógica del tramo, con una prueba por vía contra PostgreSQL: la fecha la pone la base; el autor de la aplicación sale de `IAutorActual` (interceptor) y una cuenta que no es la de la aplicación (QGIS) firma con su nombre; el alta no se reescribe; la baja con `HasQueryFilter` y `IgnoreQueryFilters`; roles sin `DELETE`. Fallas: 42501, 23502, 23505 (código de un dado de baja), la tabla sin el disparador y el código mal formado que entró por QGIS. La prueba de autor con identidad se suma con EJ-N3.15 | T-N2.5.1, T-N2.5.2 | construido, con `SALIDA.md` | `01-Clean/EJ-N2.11-Fecha-Autor-Baja/` |
| EJ-N3.3 | EJ-N2.14 más la segunda parte de EJ-N2.7 (proveedor y migración `Inicial`), una segunda migración para el bacheo y la API del tramo con un controlador: el contrato de entrada, el alta y la consulta por Id, con cada código de respuesta (201, 200, 400, 404, 405 y 422, también la ruta que no existe, el código que falta y las progresivas fuera de la precisión 9,3) y dos fallas (sin `MapControllers`, todo 404; sin la pregunta por la ruta, la base rechaza el `INSERT` con 23503 y la API responde 500). La consulta devuelve la entidad a propósito. Las pruebas con base llevan la categoría `Base` | T-N3.1.2, T-N3.1.3 | construido, con `SALIDA.md` | `01-Clean/EJ-N3.3-Endpoints-Tramo/` |
| EJ-N3.16 | EJ-N3.3 más el contrato de salida: `TramoResponse`, el modelo de lectura con su mapeo a mano, la consulta proyectada de los tramos de una ruta (con la ruta en mayúsculas, como la guarda el alta) y la compuerta del contrato, que compara nombre y tipo JSON de cada campo (en rojo con el modelo de lectura sin traducir, con la entidad y con un campo nuevo; en verde con el contrato) | T-N3.1.5 | construido, con `SALIDA.md` | `01-Clean/EJ-N3.16-DTO-Y-Mapeo/` |
| EJ-N3.5 | La prueba de que el contrato existe: la de documentación del laboratorio público hdcm-dev/Lab-E2E.WebBlazor, corrida en `1f02f40`, y su falla sin `MapOpenApi` (404). Existente: aquí sólo va la salida | T-N3.2.1 | corrido, con `SALIDA.md` | `01-Clean/EJ-N3.5-Prueba-De-Documentacion/` |
| EJ-N3.6 | EJ-N3.16 más el contrato: el documento OpenAPI generado (3.1.1) con Scalar, el esquema Bearer y el 401 de cada operación; el contrato del tramo y del bacheo escrito primero y comparado con el generado (nombres y tipos JSON); los 401 sin token y la autenticación con un token de prueba; tres fallas (sin el documento, un campo renombrado, sin la política) | T-N3.2.1 a T-N3.2.4 | construido, con `SALIDA.md` | `01-Clean/EJ-N3.6-Contrato-OpenAPI/` |
