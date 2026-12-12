# EJ-N3.5 · La prueba de que el contrato existe (ejemplo existente)

**Qué demuestra.** Que una prueba automática puede vigilar que la API siga publicando su documento OpenAPI: si alguien borra la línea que lo publica, la prueba se pone en rojo. Es la pregunta de T-N3.2.1: «¿qué prueba falla si el documento deja de publicarse?».

**Temas.** T-N3.2.1 (OpenAPI nativo de .NET 10), del capítulo de U-N3.2.

**No es código de este repositorio.** La prueba vive en el laboratorio público [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), y aquí no se copia: esta carpeta sólo trae su salida capturada.

| Qué | Dónde (en el laboratorio) |
| --- | --- |
| La prueba | `tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs` |
| La API que prueba | `src/MovilidadUrbana.ApiWeb/Program.cs`: `AddOpenApi` y, en desarrollo, `MapOpenApi` y `MapScalarApiReference` |
| La fábrica de la prueba | `tests/MovilidadUrbana.ApiWeb.Tests/ApiWebApplicationFactory.cs`: la API dentro del proceso, en `Development`, con una base SQLite propia de la corrida |
| Revisión | `main` en `1f02f402054f8b256489e875e10879852dcfc16d` (2026-11-22); el último cambio de la prueba es `946d023` (2026-09-18) |

**Las dos pruebas.**
- `ElContratoOpenApiDeclaraLasRutas`: pide `/openapi/v1.json` y busca cuatro de sus rutas.
- `ScalarSeSirveYApuntaAlContrato`: pide `/scalar/v1` y comprueba que es HTML, con el título de la API y la dirección del documento.

**Precondiciones.** Docker, o el SDK de .NET 10 (el laboratorio no fija el SDK con `global.json`; la salida se obtuvo con `mcr.microsoft.com/dotnet/sdk:10.0.403`). Las versiones de los paquetes son las del laboratorio (`Microsoft.AspNetCore.OpenApi` 10.0.11, `Scalar.AspNetCore` 2.17.3), no las de este repositorio.

**Cómo se corre** (en una carpeta vacía):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
dotnet test tests/MovilidadUrbana.ApiWeb.Tests/MovilidadUrbana.ApiWeb.Tests.csproj --filter "FullyQualifiedName~DocumentationTests"
```

**Resultado esperado.** Las dos en verde. Sin `app.MapOpenApi();` en `Program.cs`, la del documento se pone en rojo. Todo, con la salida, en `SALIDA.md`.

**El mismo control, en el caso de estudio:** EJ-N3.6 lo extiende. Además de que el documento exista, compara lo que dice con el contrato escrito primero.
