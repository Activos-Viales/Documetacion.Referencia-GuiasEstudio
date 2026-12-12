# EJ-N3.6 · El contrato OpenAPI del tramo y del bacheo

**Qué demuestra.** Que quien llama a la API puede saber qué operaciones hay, qué mandar, qué le responden y que cada una pide un token, sin leer el código. Lo dice el documento OpenAPI que la API genera y publica. Ese documento se compara con el contrato escrito antes del código. La comparación muestra lo que el código todavía no cumple y lo que el documento generado dice distinto. Una prueba comprueba, además, que lo que el documento declara de la seguridad es lo que la API exige.

**Temas.** T-N3.2.1 (OpenAPI nativo de .NET 10), T-N3.2.2 (seguridad declarada), T-N3.2.3 (el contrato en el desarrollo tradicional y con SDD) y T-N3.2.4 (esquema Bearer y prueba con token), del capítulo de U-N3.2.

**Es EJ-N3.16 más el contrato.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.16 a la que se suma:

| Se suma | Dónde |
| --- | --- |
| el contrato escrito primero, como en el desarrollo con SDD: tramo (HC-2, HC-3) y bacheo (HC-5), con la seguridad de la matriz nivel × operación | `contrato/tramos-v1.openapi.json` |
| `AddOpenApi` y `MapOpenApi`, el documento en `/openapi/v1.json`, y Scalar en `/scalar/v1`, sólo en desarrollo y públicos a propósito (`AllowAnonymous`) | `src/EJ-N3.6.Tramos.WebAPI/Program.cs` |
| el esquema Bearer en el documento (transformer de documento) y, en cada operación que pide credencial, el requisito y el 401 (transformer de operación) | `src/EJ-N3.6.Tramos.WebAPI/OpenApi/` |
| la autenticación con un token Bearer (JwtBearer) y la política por omisión: toda operación pide credencial salvo lo marcado `AllowAnonymous` | `src/EJ-N3.6.Tramos.WebAPI/Program.cs` |
| los números del JSON, sólo como números (`JsonNumberHandling.Strict`), para que el código diga lo que dice el contrato | `src/EJ-N3.6.Tramos.WebAPI/Program.cs` |
| los códigos de cada acción en el documento (`ProducesResponseType`) | `src/EJ-N3.6.Tramos.WebAPI/Controllers/TramosController.cs` |
| las pruebas del contrato, sin base: el documento, la comparación con el contrato escrito, los 401 y Scalar | `tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/` |
| la misma consulta y el alta sin token y con token, con base | `tests/EJ-N3.6.Tramos.WebAPI.Tests/Api/ConYSinTokenTests.cs` |
| el token que firma la prueba, con una clave de prueba | `tests/EJ-N3.6.Tramos.WebAPI.Tests/TokenDePrueba.cs` |

Lo demás no cambia: el dominio, el alta, la lectura, las migraciones y el panel son los de EJ-N3.16. Las pruebas con base de EJ-N3.16 son las mismas, y ahora mandan un token.

**Paquetes** (versiones en el `Directory.Packages.props` de la raíz): `Microsoft.AspNetCore.OpenApi` 10.0.16, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Scalar.AspNetCore` 3.4.4.

**El token.** En el sistema lo emite la identidad, que es otro tema (U-N3.3). Aquí lo firma la prueba con una clave de prueba inventada (ILUSTRATIVA). La API recibe la clave, el emisor y la audiencia por configuración, en la sección `Autenticacion` (`ClaveDeFirma`, `Emisor`, `Audiencia`), nunca desde el repositorio. Sin clave, ningún token es válido: toda operación protegida responde 401, y el documento y Scalar se siguen sirviendo.

**Endpoints.** Los de EJ-N3.16 (`POST /api/tramos`, `GET /api/tramos/{id}`, `GET /api/tramos?ruta=`), ahora con token; `GET /openapi/v1.json` y `GET /scalar/v1`, sin token y sólo en desarrollo.

**Datos.** Los del conjunto de ejemplo del caso de estudio. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.3.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.6-Contrato-OpenAPI.slnx --filter "Category!=Base"   # sin base: el contrato, los 401 y Scalar

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.6-Contrato-OpenAPI.slnx                             # todo, con base
```

Para ver Scalar en el navegador: `dotnet run --project src/EJ-N3.6.Tramos.WebAPI` y abrir `http://localhost:5071/scalar/v1`. Para probar una operación desde ahí hace falta un token firmado con la clave que reciba la API (`Autenticacion__ClaveDeFirma`).

Cómo levantar la base y el SDK en contenedores está en `SALIDA.md` de EJ-N3.3.

**Resultado esperado.** Todo en verde: 79 pruebas sin base y 119 con base. El documento lista las tres operaciones del tramo con sus códigos y el esquema Bearer. La comparación con el contrato escrito sólo marca lo sabido: el bacheo y el 403, que no tienen código todavía, y los tres datos obligatorios del alta, que el generado declara «admite null». Cada operación responde 401 sin token, y Scalar se sirve sin token. En rojo: sin `MapOpenApi`, con un campo de `TramoResponse` renombrado y sin la política por omisión. Todo, con la salida, en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **El contrato escrito primero manda.** Donde el código decía otra cosa y el contrato tenía razón, se cambió el código: los números. Lo que el código todavía no tiene (el bacheo y el 403 de los niveles) queda en una lista de la prueba. Lo que el generador describe distinto también queda en una lista: los tres datos obligatorios del alta salen como «null|…» porque el pedido usa tipos que admiten null.
2. **La comparación mira lo que quien llama necesita saber.** Cada operación, su seguridad, sus parámetros, el cuerpo que pide, cada código con su cuerpo, cada campo de los modelos del caso con su tipo JSON y el esquema de seguridad. No compara descripciones ni ejemplos. Los cuerpos de error (`ProblemDetails`) se comparan por nombre.
3. **El 401 en el documento sale de la misma regla que la API.** El transformer marca toda operación que no lleve `AllowAnonymous`, igual que la política por omisión. El 403 de los niveles llega con U-N3.4.
4. **El documento y Scalar, sólo en desarrollo,** como en la plantilla. Las pruebas corren en desarrollo.
