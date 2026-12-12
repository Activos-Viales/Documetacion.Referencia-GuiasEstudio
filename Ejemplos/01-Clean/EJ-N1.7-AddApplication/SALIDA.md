# EJ-N1.7 · Salida

## Qué se corrió

- **Qué:** `src/MovilidadUrbana.Web/` del repositorio público `hdcm-dev/Lab-E2E.WebBlazor`, en la revisión `59399ba6678c56c3219988a5f9666fc4e0047160` (último commit que toca `Application/DependencyInjection.cs` y `Program.cs`: `946d023`, 2026-09-18). Sin cambios locales en esa carpeta. El ejemplo es `Application/DependencyInjection.cs`; se corre la aplicación entera porque es la que lo usa.
- **Fecha:** 2026-12-09, de 06:24:46 a 06:25:09 (hora de Argentina; 09:24:46 a 09:25:09 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403. El repo no trae `global.json`.
- **Cómo se abre el contenedor** (desde la raíz de un clon del repo, en esa revisión; el clon se monta en sólo lectura y el proyecto se copia a `/tmp`, sin `bin/` ni `obj/`, para compilar y correr):

```bash
docker run --rm -it -v "$PWD":/le:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. La base es SQLite, en un archivo que la app crea al arrancar.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `AddApplication` registra `LocalidadService` y `EncuestaService` con `AddScoped`; `Program.cs` la llama en la línea 25, después de `AddInfrastructure` (línea 24) y antes de `builder.Build()` (línea 37) | 0 | — |
| 2 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 3 | Corre en Development; `/` y `/localidades` | 0 | `/` 200 («Demostración de pruebas E2E»); `/localidades` 200 («Localidades»), con la lista consultada a la base |
| 4 | **Falla provocada:** `Program.cs` sin la línea 25 (`AddApplication`); compila y corre en Development | 0 | compila con 0 avisos; **la app arranca**; `/` 200; `/localidades` **500**: «Cannot provide a value for property 'Servicio' on type 'MovilidadUrbana.Web.Components.Pages.Localidades'. There is no registered service of type 'MovilidadUrbana.Web.Application.Localidades.LocalidadService'.» |

## Lo que sirve a quien escribe

- **Una línea por capa:** `Program.cs` no nombra `LocalidadService` ni `EncuestaService`; los conoce `AddApplication`, en la capa que los define.
- **La validación de Development no ve esta falla:** sin `AddApplication`, la app arranca en Development. La página pide `LocalidadService` con `[Inject]`, y los componentes no se registran en el contenedor, así que la validación al construir no tiene qué revisar; el error sale recién al pedir `/localidades`. Contrastar con EJ-N1.22, falla 1, donde el servicio que falta lo pide otro servicio registrado y la app no arranca.
- **`Using launch settings from …/Properties/launchSettings.json`:** `dotnet run` toma el perfil del proyecto; el puerto lo fija `--urls`.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Las líneas entre paréntesis las escribe el guion que esperó a que la app respondiera. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T09:24:46+00:00

### 0. Herramientas
$ dotnet --version
10.0.403
[rc=0]
$ mkdir -p /tmp/le/src && cp -r /le/src/MovilidadUrbana.Web /tmp/le/src/ && rm -rf /tmp/le/src/MovilidadUrbana.Web/bin /tmp/le/src/MovilidadUrbana.Web/obj
[rc=0]

### 1. Lo que registra AddApplication y dónde se llama
$ cat -n Application/DependencyInjection.cs
     1	using Microsoft.Extensions.DependencyInjection;
     2	using MovilidadUrbana.Web.Application.Encuestas;
     3	using MovilidadUrbana.Web.Application.Localidades;
     4	
     5	namespace MovilidadUrbana.Web.Application;
     6	
     7	/// <summary>Registra los casos de uso. Lo invoca cada punto de composición: la web y la API.</summary>
     8	public static class DependencyInjection
     9	{
    10	    public static IServiceCollection AddApplication(this IServiceCollection services)
    11	    {
    12	        services.AddScoped<LocalidadService>();
    13	        services.AddScoped<EncuestaService>();
    14	        return services;
    15	    }
    16	}
[rc=0]
$ grep -n 'AddInfrastructure\|AddApplication\|builder.Build' Program.cs
24:builder.Services.AddInfrastructure(connectionString);
25:builder.Services.AddApplication();
37:var app = builder.Build();
[rc=0]

### 2. Compila
$ dotnet build MovilidadUrbana.Web.csproj -v q -clp:NoSummary
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.74
[rc=0]

### 3. Corre, en Development: el contenedor entrega LocalidadService a la página /localidades
$ cd . && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ curl -s -o /tmp/pagina.html -w '%{http_code} %{size_download} bytes\n' http://localhost:5000/; grep -o '<h1[^>]*>[^<]*</h1>' /tmp/pagina.html | head -2
200 10842 bytes
<h1 data-testid="titulo">Demostración de pruebas E2E</h1>
[rc=0]
$ curl -s -o /tmp/pagina.html -w '%{http_code} %{size_download} bytes\n' http://localhost:5000/localidades; grep -o '<h1[^>]*>[^<]*</h1>' /tmp/pagina.html | head -2
200 19430 bytes
<h1 data-testid="titulo">Localidades</h1>
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
Using launch settings from /tmp/le/src/MovilidadUrbana.Web/Properties/launchSettings.json...
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode = 'wal';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Encuestas" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Encuestas" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Edad" INTEGER NOT NULL,
          "Localidad" TEXT NOT NULL,
          "Medios" TEXT NOT NULL,
          "Frecuencia" TEXT NOT NULL,
          "Distancia" REAL NOT NULL,
          "Minutos" INTEGER NOT NULL,
          "Motivo" TEXT NOT NULL,
          "RegistradaEn" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Localidades" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Localidades" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Provincia" TEXT NOT NULL,
          "CodigoPostal" TEXT NOT NULL,
          "Habitantes" INTEGER NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Sessions" (
          "Id" TEXT NOT NULL CONSTRAINT "PK_Sessions" PRIMARY KEY,
          "CreatedAt" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Encuestas_SessionId" ON "Encuestas" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Localidades_SessionId" ON "Localidades" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode=WAL;
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {f268c97c-3192-4bc9-9870-ef10a254c201} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/le/src/MovilidadUrbana.Web
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 10), @p3='?' (Size = 10), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 11), @p3='?' (Size = 5), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 32), @p1='?' (DbType = DateTimeOffset)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Sessions" ("Id", "CreatedAt")
      VALUES (@p0, @p1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

### 4. Falla provocada: Program.cs sin la línea de AddApplication
$ sed -i 's|^builder.Services.AddApplication();|// builder.Services.AddApplication();|' Program.cs && grep -n 'AddApplication' Program.cs
25:// builder.Services.AddApplication();
[rc=0]
$ dotnet build MovilidadUrbana.Web.csproj -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.51
[rc=0]
$ cd . && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ curl -s -o /tmp/pagina.html -w '%{http_code} %{size_download} bytes\n' http://localhost:5000/; grep -o '<h1[^>]*>[^<]*</h1>' /tmp/pagina.html | head -2
200 10822 bytes
<h1 data-testid="titulo">Demostración de pruebas E2E</h1>
[rc=0]
$ curl -s -o /tmp/pagina.html -w '%{http_code} %{size_download} bytes\n' http://localhost:5000/localidades; grep -o '<h1[^>]*>[^<]*</h1>' /tmp/pagina.html | head -2
500 3995 bytes
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
Using launch settings from /tmp/le/src/MovilidadUrbana.Web/Properties/launchSettings.json...
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (7ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT COUNT(*) FROM "sqlite_master" WHERE "type" = 'table' AND "rootpage" IS NOT NULL;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode=WAL;
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/le/src/MovilidadUrbana.Web
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Cannot provide a value for property 'Servicio' on type 'MovilidadUrbana.Web.Components.Pages.Localidades'. There is no registered service of type 'MovilidadUrbana.Web.Application.Localidades.LocalidadService'.
         at Microsoft.AspNetCore.Components.ComponentFactory.<>c__DisplayClass11_0.<CreatePropertyInjector>g__Initialize|1(IServiceProvider serviceProvider, IComponent component)
         at Microsoft.AspNetCore.Components.ComponentFactory.InstantiateComponent(IServiceProvider serviceProvider, Type componentType, IComponentRenderMode callerSpecifiedRenderMode, Nullable`1 parentComponentId)
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.InstantiateChildComponentOnFrame(RenderTreeFrame[] frames, Int32 frameIndex, Int32 parentComponentId)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InitializeNewComponentFrame(DiffContext& diffContext, Int32 frameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InitializeNewSubtree(DiffContext& diffContext, Int32 frameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InsertNewFrame(DiffContext& diffContext, Int32 newFrameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.AppendDiffEntriesForRange(DiffContext& diffContext, Int32 oldStartIndex, Int32 oldEndIndexExcl, Int32 newStartIndex, Int32 newEndIndexExcl)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.ComputeDiff(Renderer renderer, RenderBatchBuilder batchBuilder, Int32 componentId, ArrayRange`1 oldTree, ArrayRange`1 newTree)
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.RenderIntoBatch(RenderBatchBuilder batchBuilder, RenderFragment renderFragment, Exception& renderFragmentException)
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.ProcessRenderQueue()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.ProcessRenderQueue()
         at Microsoft.AspNetCore.Components.ComponentBase.StateHasChanged()
         at Microsoft.AspNetCore.Components.ComponentBase.CallOnParametersSetAsync()
         at Microsoft.AspNetCore.Components.ComponentBase.RunInitAndSetParametersAsync()
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.SetDirectParameters(ParameterView parameters)
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.RenderRootComponentAsync(Int32 componentId, ParameterView initialParameters)
         at Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure.StaticHtmlRenderer.BeginRenderingComponent(IComponent component, ParameterView initialParameters)
         at Microsoft.AspNetCore.Components.Endpoints.EndpointHtmlRenderer.RenderEndpointComponent(HttpContext httpContext, Type rootComponentType, ParameterView parameters, Boolean waitForQuiescence)
         at Microsoft.AspNetCore.Components.Endpoints.RazorComponentEndpointInvoker.RenderComponentCore(HttpContext context)
         at Microsoft.AspNetCore.Components.Endpoints.RazorComponentEndpointInvoker.RenderComponentCore(HttpContext context)
         at Microsoft.AspNetCore.Components.Rendering.RendererSynchronizationContext.<>c.<<InvokeAsync>b__10_0>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Builder.ServerRazorComponentsEndpointConventionBuilderExtensions.<>c__DisplayClass1_1.<<AddInteractiveServerRenderMode>b__1>d.MoveNext()
      --- End of stack trace from previous location ---
         at MovilidadUrbana.Web.Sessions.SessionMiddleware.InvokeAsync(HttpContext context, SessionContext session) in /tmp/le/src/MovilidadUrbana.Web/Sessions/SessionMiddleware.cs:line 42
         at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddlewareImpl.Invoke(HttpContext context)
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

2026-12-09T09:25:09+00:00
```
