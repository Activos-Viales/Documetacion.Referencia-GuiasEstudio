# EJ-N3.3 · La API del tramo con un controlador

**Qué demuestra.** Cómo otro programa usa el caso de uso del alta sin pasar por la pantalla: un controlador (`TramosController`, que deriva de `ControllerBase`) recibe el pedido HTTP, lo traduce al Command, llama al caso de uso y traduce el resultado a un código. No tiene ninguna regla y no confirma nada: los rechazos salen del dominio y del caso de uso sin cambios y se devuelven como 422 en ProblemDetails; los pedidos mal formados los rechaza el contrato de entrada con 400, antes de entrar a la acción. Dos fallas provocadas: un `Program.cs` sin `app.MapControllers()` (todo da 404) y el caso de uso sin la pregunta por la ruta (la base rechaza el `INSERT` y la API responde 500).

**Temas.** T-N3.1.2 (endpoint con controladores) y T-N3.1.3 (validación, códigos y ProblemDetails), del capítulo de U-N3.1. La consulta por Id devuelve **la entidad tal cual**, a propósito: es el punto de partida de T-N3.1.5, que lo corrige en EJ-N3.16.

**Es EJ-N2.14 más la API.** Esta carpeta es la solución completa en este paso: una copia de EJ-N2.14 (zona, ruta, tramo, el alta, el bacheo y el panel) que trae también lo que EJ-N2.7 sumó en su segunda parte, y a la que se suma la API:

| Se suma | Dónde |
| --- | --- |
| de EJ-N2.7, segunda parte: el proveedor de PostgreSQL y `AddInfrastructure`, la restricción de catálogo de la superficie, `Ruta.CambiarNombre`, la migración `Inicial` (sin cambios) y sus pruebas | `src/EJ-N3.3.Tramos.Infrastructure/`, `src/EJ-N3.3.Tramos.Domain/Ruta.cs`, `tests/EJ-N3.3.Tramos.Infrastructure.Tests/ConBase/` y `Migracion/` |
| la segunda migración, `Bacheos`: la tabla del bacheo, sobre `Inicial` | `src/EJ-N3.3.Tramos.Infrastructure/Persistence/Migrations/` |
| el contrato de entrada, `AltaDeTramoRequest` | `src/EJ-N3.3.Tramos.Contracts/` |
| el controlador, `TramosController` (`POST /api/tramos` y `GET /api/tramos/{id}`) | `src/EJ-N3.3.Tramos.WebAPI/Controllers/` |
| `Program.cs`: `AddControllers`, `AddProblemDetails`, el caso de uso, `UseExceptionHandler`, `UseStatusCodePages` y `MapControllers` | `src/EJ-N3.3.Tramos.WebAPI/` |
| las pruebas de la API, con base: un pedido por código de respuesta | `tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/` |

**Por qué junta dos carpetas.** EJ-N2.14 copió EJ-N2.7 antes de su segunda parte, así que no tiene el proveedor ni la migración `Inicial`: este paso une EJ-N2.14 con esa segunda parte y suma la migración `Bacheos` para la tabla que EJ-N2.14 agregó.

Lo demás no cambia. El caso de uso del alta es el de EJ-N1.13: pregunta si la ruta existe y si el código ya está, y confirma una sola vez con `IUnidadDeTrabajo`.

**Códigos (medidos en `SALIDA.md`).** 201 con `Location` (alta); 200 (consulta); 400 (falta la superficie o una progresiva, superficie fuera del catálogo, JSON roto); 422 (código repetido, ruta que no existe, código vacío o ausente, código mal formado, progresivas al revés, progresiva fuera de rango o con más de tres decimales); 404 (Id inexistente); 405 (verbo que no existe). El código no lleva `[Required]` en el contrato: el diccionario de datos pone esa regla en el caso de uso, que responde 422.

**Datos.** Los del conjunto de ejemplo del caso de estudio (zonas 1 y 2; rutas `RN9999`, `RN9998` y `RH0001`; tramos `RN99990020` y `RN99990030`), que cada prueba de la API siembra en su base, y el tramo `RN99990040` que da de alta. ILUSTRATIVOS.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes y `dotnet-ef`: los de la raíz del repo. Para las pruebas con base y la API, un PostgreSQL (la corrida registrada usó `postgis/postgis:18-3.7`). Las pruebas leen su conexión de `ConnectionStrings__TramosPruebas`, y la API, de `ConnectionStrings__Tramos`: son dos variables distintas.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.3-Endpoints-Tramo.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj \
  --filter "Category=Base" --logger "console;verbosity=detailed"   # la API, con cada pedido y su respuesta

# la API a mano, contra la base de la aplicación
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
dotnet tool restore
dotnet ef database update --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI
dotnet run --project src/EJ-N3.3.Tramos.WebAPI -- --urls http://127.0.0.1:5080
```

Cómo levantar la base y el SDK en contenedores está en `SALIDA.md`. La base que deja `database update` no tiene zonas ni rutas, y el alta exige que la ruta exista. La API a mano con `dotnet run` no se corrió (la corrida registrada la levanta desde su carpeta de salida, paso 8).

**Resultado esperado.** Los códigos de arriba, uno por prueba, con el pedido y la respuesta completos. Todo, con la salida, en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **Quién confirma: el caso de uso.** El controlador no conoce `IUnidadDeTrabajo`; el handler confirma una vez, después de todas las reglas, como en el laboratorio.
2. **La ruta que no existe es una regla del alta y responde 422, igual que el código repetido.** La clave foránea de la base queda como segunda defensa (falla provocada del paso 8). Dos altas simultáneas del mismo código pueden pasar las dos la pregunta del caso de uso, y la base rechaza una por el índice único (23505): es un límite de este ejemplo, sin medir.
3. **422 para todas las reglas.** El caso de uso lanza la misma `DomainException` para todas; un 409 para la colisión pediría distinguirla.
4. **Sin modificación.** El tramo no tiene todavía una operación de cambio; un `PUT` necesita primero esa operación en el dominio.
5. **La consulta usa el repositorio y devuelve la entidad**, a propósito (ver «Temas»). Los ejemplos que consuman la API parten de EJ-N3.16.
6. **Una segunda migración en lugar de rehacer `Inicial`.** La de EJ-N2.7 se copia sin tocarla, y `Bacheos` suma la tabla del bacheo.
7. **Las pruebas de la API usan otra base que las de Infrastructure** (`tramos_pruebas_api`), con la misma variable: así `dotnet test` puede correr los dos proyectos a la vez.
