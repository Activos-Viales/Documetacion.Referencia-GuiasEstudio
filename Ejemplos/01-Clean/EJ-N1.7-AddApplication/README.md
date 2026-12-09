# EJ-N1.7 · `AddApplication`: cada capa registra lo suyo (existente)

**Qué es.** Un archivo que ya existe en el repositorio público `hdcm-dev/Lab-E2E.WebBlazor`: `src/MovilidadUrbana.Web/Application/DependencyInjection.cs`, revisión `59399ba6678c56c3219988a5f9666fc4e0047160`. Registra los dos servicios de la capa de aplicación (`LocalidadService` y `EncuestaService`) con `AddScoped`, y `Program.cs` lo llama en una línea, junto a `AddInfrastructure`. No se copia: esta carpeta sólo dice cómo correrlo y guarda su salida.

**Tema.** T-N1.10.4 (registrar por capa), en el capítulo 7.

**Precondiciones.** El SDK 10.0.403, o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, `curl` y red para el restore.

**Cómo se corre** (en un clon del repo, en esa revisión, desde `src/MovilidadUrbana.Web/`):

```bash
dotnet build MovilidadUrbana.Web.csproj
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000
# en otra terminal:
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:5000/localidades
```

**Resultado esperado.** La página `/localidades`, que pide `LocalidadService` con `[Inject]`, responde. Qué pasa si `Program.cs` no llama a `AddApplication` está en `SALIDA.md`.
