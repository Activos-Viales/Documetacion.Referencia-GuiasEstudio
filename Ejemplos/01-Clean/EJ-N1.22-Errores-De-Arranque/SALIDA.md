# EJ-N1.22 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:17:57 a 08:18:15 (hora de Argentina; 11:17:57 a 11:18:15 UTC, como la muestra el contenedor). Es la segunda corrida completa del ejemplo, con el mismo código que la primera (09:25:47 a 09:26:19 UTC del mismo día): los tres casos dieron lo mismo.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json` (runtime de ASP.NET Core 10.0.14, medido en la corrida de EJ-N1.21 con la misma imagen).
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Las fallas provocadas** cambian una línea de `Program.cs` con `sed` (la falla 3, dos líneas: las intercambia); el `diff` contra la copia original muestra cómo quedó, y al final de cada falla `cp` repone el original (`cmp` lo confirma, rc 0). Cada falla se compila y se corre dos veces: con `ASPNETCORE_ENVIRONMENT=Development` y con `ASPNETCORE_ENVIRONMENT=Production`. En la falla 3, el `sed` cambia el comienzo de las dos líneas y deja los comentarios en su lugar: por eso, en el `diff`, el comentario «Falla 3: estas dos líneas,» queda junto a `UseAuthorization()`.
- **Los volcados de memoria** (`core.*`) que dejan las fallas que terminan con rc 134 se borraron después de la corrida.

## Resultado, paso por paso

| Paso | Qué | Development | Production |
| --- | --- | --- | --- |
| 1 | `dotnet build` | 0 avisos, 0 errores | — |
| 2 | Arranque correcto | `ana` 201 (registrado por ana), `beto` 201 (registrado por beto), sin usuario 401, consulta 200 | no se corrió |
| 3 | **Falla 1:** sin `AddSingleton<TramosEnMemoria>()`; compila (rc 0) | **no arranca:** `builder.Build()` (`Program.cs`, línea 20) lanza `AggregateException`, «Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'» (y lo mismo para `ConsultaDeTramos`); `dotnet run` sale con rc 134 | **arranca**; cada pedido que necesita el servicio responde 500 y el registro dice la misma frase; el pedido sin usuario sigue en 401 |
| 4 | **Falla 2:** `AltaDeTramo` como Singleton; compila (rc 0) | **no arranca:** «Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'.»; rc 134 | **arranca y miente:** el alta de `beto` responde 201 con `"registradoPor":"ana"` |
| 5 | **Falla 3:** `UseAuthorization()` antes de `UseAuthentication()`; compila (rc 0) | arranca; `ana` y `beto` reciben 401 aunque mandan su usuario; la consulta sin autorización, 200 `[]` | lo mismo |
| 6 | Estado final | `Program.cs` igual al original (`cmp`, rc 0); compila | — |

## Lo que sirve a quien escribe

- **`WebApplication.CreateBuilder` valida el contenedor en Development, al construir:** las fallas 1 y 2 detienen la app en `builder.Build()`, antes de atender el primer pedido. En Production la misma app arranca sin quejarse. Esto es lo que T-N1.10.7 tenía como SIN VERIFICAR para `WebApplication.CreateBuilder`: queda medido con el SDK 10.0.403.
- **Ninguna de las tres es un error de compilación:** las cinco compilaciones (la del arranque correcto, una por cada falla y la final, con `Program.cs` repuesto) dan 0 avisos y 0 errores.
- **Falla 1 en Production:** el error aparece recién en el primer pedido que necesita `AltaDeTramo` o `ConsultaDeTramos` (500), y la frase del registro es la misma que la de Development.
- **Falla 2 en Production:** el contenedor crea `AltaDeTramo` una sola vez, en el pedido de `ana`, con el `UsuarioActual` de ese pedido, y lo reusa para `beto`. No hay excepción ni aviso: el dato queda mal guardado (`"registradoPor":"ana"` en el tramo de `beto`). La causa, la dependencia cautiva, es de T-N1.3.3.
- **Falla 3:** el pipeline corre en el orden en que se escribió. La autorización mira al usuario antes de que la autenticación lo arme, lo encuentra anónimo y responde 401 (el registro dice «AuthenticationScheme: Encabezado was challenged.» tres veces). Development no la detecta: no es un error del contenedor sino del orden del middleware.
- **Falla 3, lo que cierra y lo que deja abierto.** La falla cierra de más: el alta, que pide autorización (`RequireAuthorization()`), rechaza a todos, aun a quien se identificó. Pero no abre nada: `GET /tramos`, que no pide autorización, sigue respondiendo 200 a cualquiera, con la falla y sin ella. Que un endpoint sin marcar quede público es otro problema, el de la política de respaldo (EJ-N3.11). Con la identidad de verdad y los niveles como políticas, la misma falla borra la diferencia entre 401 y 403: lo mide EJ-N3.11, paso 8.
- **Los avisos de `DataProtection`** («Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container», «No XML encryptor configured») salen porque la autenticación usa la protección de datos y el contenedor no guarda claves; no cambian el resultado. **El aviso de `HTTP_PORTS`** sale porque la imagen fija el puerto 8080 y `--urls` lo reemplaza.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Las líneas entre paréntesis las escribe el guion que esperó a que la app respondiera o terminara. La primera y la última línea son la hora de inicio y de fin.

2026-12-09T11:17:57+00:00

### 0. Herramientas
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque/EJ-N1.22.Arranque.csproj (in 65 ms).
  EJ-N1.22.Arranque -> /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque/bin/Debug/net10.0/ErroresDeArranque.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.19
[rc=0]

### 2. El arranque correcto, en Development
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5,"registradoPor":"ana"} [201]
beto   POST /tramos -> {"codigo":"RN99990050","superficie":"Ripio","desde":31.5,"hasta":40,"registradoPor":"beto"} [201]
-      POST /tramos ->  [401]
-      GET /tramos -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5,"registradoPor":"ana"},{"codigo":"RN99990050","superficie":"Ripio","desde":31.5,"hasta":40,"registradoPor":"beto"}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {5cfc521b-ea2f-4a26-824f-184e5cb57be0} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

### Falla 1: servicio sin registrar (se comenta el registro de TramosEnMemoria)
$ sed -i s|^builder.Services.AddSingleton<TramosEnMemoria>();|// builder.Services.AddSingleton<TramosEnMemoria>();| src/EJ-N1.22.Arranque/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
10c10
< builder.Services.AddSingleton<TramosEnMemoria>();          // Falla 1: sin esta línea
---
> // builder.Services.AddSingleton<TramosEnMemoria>();          // Falla 1: sin esta línea
[rc=1]
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.50
[rc=0]

#### Falla 1 en Development
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app terminó sola, sin responder: dotnet run salió con [rc=134])
--- registro de la app (/tmp/app.log) ---
Unhandled exception. System.AggregateException: Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: AltaDeTramo Lifetime: Scoped ImplementationType: AltaDeTramo': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.) (Error while validating the service descriptor 'ServiceType: ConsultaDeTramos Lifetime: Scoped ImplementationType: ConsultaDeTramos': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.)
 ---> System.InvalidOperationException: Error while validating the service descriptor 'ServiceType: AltaDeTramo Lifetime: Scoped ImplementationType: AltaDeTramo': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.
 ---> System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceDescriptor serviceDescriptor, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   --- End of inner exception stack trace ---
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
   --- End of inner exception stack trace ---
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
   at Microsoft.Extensions.DependencyInjection.ServiceCollectionContainerBuilderExtensions.BuildServiceProvider(IServiceCollection services, ServiceProviderOptions options)
   at Microsoft.Extensions.Hosting.HostApplicationBuilder.Build()
   at Microsoft.AspNetCore.Builder.WebApplicationBuilder.Build()
   at Program.<Main>$(String[] args) in /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque/Program.cs:line 20
 ---> (Inner Exception #1) System.InvalidOperationException: Error while validating the service descriptor 'ServiceType: ConsultaDeTramos Lifetime: Scoped ImplementationType: ConsultaDeTramos': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.
 ---> System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceDescriptor serviceDescriptor, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   --- End of inner exception stack trace ---
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)<---

--- fin del registro ---

#### Falla 1 en Production
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Production dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos ->  [500]
beto   POST /tramos ->  [500]
-      POST /tramos ->  [401]
-      GET /tramos ->  [500]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNQLSOCHITFO", Request id "0HNQLSOCHITFO:00000001": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
         at System.Collections.Concurrent.ConcurrentDictionary`2.GetOrAdd(TKey key, Func`2 valueFactory)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
         at lambda_method4(Closure, Object, HttpContext)
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNQLSOCHITFP", Request id "0HNQLSOCHITFP:00000001": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
         at System.Collections.Concurrent.ConcurrentDictionary`2.GetOrAdd(TKey key, Func`2 valueFactory)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
         at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService(IServiceProvider provider, Type serviceType)
         at lambda_method3(Closure, Object, HttpContext, Object)
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNQLSOCHITFQ", Request id "0HNQLSOCHITFQ:00000001": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
         at System.Collections.Concurrent.ConcurrentDictionary`2.GetOrAdd(TKey key, Func`2 valueFactory)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
         at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService(IServiceProvider provider, Type serviceType)
         at lambda_method3(Closure, Object, HttpContext, Object)
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNQLSOCHITFS", Request id "0HNQLSOCHITFS:00000001": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
         at System.Collections.Concurrent.ConcurrentDictionary`2.GetOrAdd(TKey key, Func`2 valueFactory)
         at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
         at lambda_method4(Closure, Object, HttpContext)
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

#### Se repone Program.cs
$ cp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs && cmp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
[rc=0]

### Falla 2: Scoped dentro de Singleton (AltaDeTramo pasa a Singleton y pide UsuarioActual, que es Scoped)
$ sed -i s|^builder.Services.AddScoped<AltaDeTramo>();|builder.Services.AddSingleton<AltaDeTramo>();| src/EJ-N1.22.Arranque/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
13c13
< builder.Services.AddScoped<AltaDeTramo>();                 // Falla 2: AddSingleton en vez de AddScoped
---
> builder.Services.AddSingleton<AltaDeTramo>();                 // Falla 2: AddSingleton en vez de AddScoped
[rc=1]
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.24
[rc=0]

#### Falla 2 en Development
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app terminó sola, sin responder: dotnet run salió con [rc=134])
--- registro de la app (/tmp/app.log) ---
Unhandled exception. System.AggregateException: Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: AltaDeTramo Lifetime: Singleton ImplementationType: AltaDeTramo': Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'.)
 ---> System.InvalidOperationException: Error while validating the service descriptor 'ServiceType: AltaDeTramo Lifetime: Singleton ImplementationType: AltaDeTramo': Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'.
 ---> System.InvalidOperationException: Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'.
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitConstructor(ConstructorCallSite constructorCallSite, CallSiteValidatorState state)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   --- End of inner exception stack trace ---
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
   --- End of inner exception stack trace ---
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
   at Microsoft.Extensions.DependencyInjection.ServiceCollectionContainerBuilderExtensions.BuildServiceProvider(IServiceCollection services, ServiceProviderOptions options)
   at Microsoft.Extensions.Hosting.HostApplicationBuilder.Build()
   at Microsoft.AspNetCore.Builder.WebApplicationBuilder.Build()
   at Program.<Main>$(String[] args) in /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque/Program.cs:line 20
--- fin del registro ---

#### Falla 2 en Production
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Production dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5,"registradoPor":"ana"} [201]
beto   POST /tramos -> {"codigo":"RN99990050","superficie":"Ripio","desde":31.5,"hasta":40,"registradoPor":"ana"} [201]
-      POST /tramos ->  [401]
-      GET /tramos -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5,"registradoPor":"ana"},{"codigo":"RN99990050","superficie":"Ripio","desde":31.5,"hasta":40,"registradoPor":"ana"}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

#### Se repone Program.cs
$ cp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs && cmp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
[rc=0]

### Falla 3: autorización antes de autenticación (se invierte el orden de las dos líneas)
$ sed -i s|^app.UseAuthentication(); |app.UseAUTORIZACION(); |; s|^app.UseAuthorization(); |app.UseAuthentication();|; s|^app.UseAUTORIZACION(); |app.UseAuthorization(); | src/EJ-N1.22.Arranque/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
23,24c23,24
< app.UseAuthentication();                                   // Falla 3: estas dos líneas,
< app.UseAuthorization();                                    //          en el orden inverso
---
> app.UseAuthorization();                                   // Falla 3: estas dos líneas,
> app.UseAuthentication();                                   //          en el orden inverso
[rc=1]
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.27
[rc=0]

#### Falla 3 en Development
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos ->  [401]
beto   POST /tramos ->  [401]
-      POST /tramos ->  [401]
-      GET /tramos -> [] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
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
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

#### Falla 3 en Production
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Production dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos ->  [401]
beto   POST /tramos ->  [401]
-      POST /tramos ->  [401]
-      GET /tramos -> [] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/src/EJ-N1.22.Arranque
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: EncabezadoDeUsuario[12]
      AuthenticationScheme: Encabezado was challenged.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

#### Se repone Program.cs
$ cp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs && cmp /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
[rc=0]

### Estado final: Program.cs como el original, compila
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.64
[rc=0]

2026-12-09T11:18:15+00:00
```
