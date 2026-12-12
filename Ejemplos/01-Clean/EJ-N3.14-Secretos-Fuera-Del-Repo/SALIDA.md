# EJ-N3.14 · Salida

Los secretos fuera del repositorio, sobre la carpeta completa: EJ-N3.9 (el ingreso al panel) más el `UserSecretsId` de la API, la cadena de conexión como clase de opciones validada al arrancar y dos pruebas nuevas (sin la cadena, la API no arranca; ningún `appsettings*.json` de `src/` tiene un secreto).

## Qué se corrió

- **Fecha:** 2026-12-09, en dos corridas. La corrida 1, de 07:58:26 a 08:09:43 (hora de Argentina; 10:58:26 a 11:09:43 UTC, como la muestra el contenedor), con los pasos 1 a 7.5; su paso 5 se volvió a correr a las 08:11:54 (11:11:54 UTC) en otro contenedor del SDK, sin base, sobre la misma carpeta ya compilada. La corrida 2, de 10:20:14 a 10:21:56 (13:20:14 a 13:21:56 UTC), en contenedores nuevos y con claves nuevas: compiló, repitió el 7.1, corrió los pasos 3 y 5 con los valores ya guardados en Secret Manager (7.1b) y volvió a tomar 7.2 a 7.5 con las órdenes escritas con sus comillas. De la corrida 1 quedan aquí los pasos 1 a 7.1; de la 2, del 7.1b al 7.5.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, la misma de EJ-N3.9. Los digest, leídos con `docker image inspect` el 2026-12-09: `postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` y `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`.
- **Paquetes:** ninguno nuevo. Secret Manager, las opciones y `ValidateDataAnnotations` vienen con el framework de ASP.NET Core (la compilación no pidió ningún paquete).
- **Los secretos de la corrida** se inventaron antes de empezar y se guardaron fuera del repositorio, en un archivo que leyeron los dos contenedores (`--env-file`): `CLAVE_BASE`, la contraseña de la base, y `CLAVE_ADMIN`, la del primer administrador. La base recibió la suya como `POSTGRES_PASSWORD`. **Lo tapado:** las dos claves, donde aparezcan, y el valor de cada cookie de sesión. Antes de escribir esta salida se buscó cada clave en todas las capturas: no está en ninguna.
- **Contenedores:** la base y el SDK en la misma red, el SDK abierto en esta carpeta:

```bash
CLAVE_BASE=$(openssl rand -base64 18)     # fuera del repositorio
docker run -d --rm --name ej-n3-14-pg -e POSTGRES_PASSWORD="$CLAVE_BASE" \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-14-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e CLAVE_BASE="$CLAVE_BASE" -e CLAVE_ADMIN='…' \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n3-14-pg   # al terminar
```

- **Secret Manager dentro del contenedor:** con `HOME=/tmp`, los valores quedan en `/tmp/.microsoft/usersecrets/<UserSecretsId>/secrets.json`, fuera de la carpeta del ejemplo (paso 7.1).
- **«Otra computadora»** (paso 7.5) es el mismo contenedor con otra carpeta de usuario (`HOME=/tmp/otra-computadora`), donde Secret Manager no tiene nada: lo que vería quien clona el repositorio.
- **De punta a punta** (pasos 7.3 a 7.5): la API sola, en `localhost:5071`, con `ASPNETCORE_URLS`, `--no-launch-profile` y el directorio de claves `/tmp/claves`, y `curl` como cliente. Cada vez que arrancó, se paró con una señal al terminar los pedidos («Application is shutting down...»).
- **Las fallas provocadas:** la del paso 6 agrega una cadena de conexión a `appsettings.Development.json` de la API (el `diff` la muestra; `cp` lo deshace); las de los pasos 7.4 y 7.5 arrancan la API sin que la cadena llegue.
- **Las líneas `$`:** en la corrida 1 muestran cada orden sin las comillas; en la corrida 2 (pasos 7.1b a 7.5), con sus comillas, como se escriben. De los `curl` de la corrida 2 se quitó la barra de progreso que `curl -i` escribe en la salida de errores. La compilación y las pruebas de los pasos 2 a 4 muestran sus últimas líneas (las de cada proyecto y el resumen).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet user-secrets init` en la API | 0 | escribe `<UserSecretsId>67b3051b-a8ed-4c55-952e-2cc0f03bbc24</UserSecretsId>` en el `.csproj` (y le agrega la marca BOM al principio) |
| 2 | compilación de la solución (11 proyectos) | 0 | 0 avisos, 0 errores |
| 3 | pruebas sin base | 0 | 124 en verde: 10 de Application, 45 de Domain, 17 de Infrastructure, 47 del panel y 5 de la API (las 3 de EJ-N3.9 y las 2 nuevas); las de base, ignoradas |
| 4 | pruebas con base | 0 | 173 en verde: 10, 45, 34, 47 y 37 |
| 5 | lo que imprimen las dos pruebas nuevas | 0 | sin la cadena, `OptionsValidationException` para `OpcionesDeLaBase` con el mensaje que dice dónde va; los 4 `appsettings*.json` de `src/` revisados, sin hallazgos |
| 6 | **falla provocada:** una cadena de conexión en `appsettings.Development.json` | **1** | 1 de 1 en rojo: «Secreto en la configuración versionada: src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json: ConnectionStrings:Tramos» |
| 7.1 | los tres valores en Secret Manager | 0 | `secrets.json` en `~/.microsoft/usersecrets/<id>/`, con permisos sólo del usuario (`-rw-------`); ningún `secrets.json` en la carpeta del ejemplo; `grep` de cada clave en la carpeta: rc 1, ningún archivo |
| 7.1b | los pasos 3 y 5 otra vez, después de 7.1, con el mismo `HOME` | **1** | 3 de 5 pruebas sin base de la API en rojo (Domain, Application, Infrastructure y el panel, en verde): `Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va` no encuentra la validación de las opciones («The ConnectionString property has not been initialized»), y dos de las que usan `ApiSinBase` fallan con «Name or service not known» (`tcp://sin-base:5432`). Las tres, desde `PrimerAdministrador.CrearSiFaltaAsync` (`Program.cs`, línea 112) |
| 7.2 | las migraciones de los dos contextos | 0 y 0 | `dotnet ef` toma la cadena de Secret Manager, sin variable de entorno |
| 7.3 | la API en `Development` | 0 | arranca; «Se creó la primera cuenta, «admin».»; sin cookie 401; el ingreso, 204 con `Set-Cookie`; con la cookie, 200 `{"usuario":"admin"}` |
| 7.4 | **falla provocada:** la misma máquina, en `Production` | **134** | no arranca: «Hosting failed to start», `OptionsValidationException` con el mensaje; Secret Manager no se lee fuera de desarrollo |
| 7.5 | **falla provocada:** otra computadora, sin Secret Manager, en `Development` | **134** | no arranca, con el mismo mensaje |
| 7.5 | la misma, con `ConnectionStrings__Tramos` como variable de entorno, en `Production` | 0 | arranca; 401, 204 y 200 como en 7.3 (la base es la misma: `admin` ya existía desde 7.3, y aquí no se pasó su clave inicial) |

## Lo que sirve a quien escribe

- **El mismo código, tres orígenes.** La API lee `ConnectionStrings:Tramos` sin saber de dónde viene: de Secret Manager en desarrollo (7.3), de una variable de entorno con `__` en lugar de `:` fuera de él (7.5). Program.cs no cambió entre una corrida y otra.
- **Secret Manager es sólo de desarrollo, medido:** la misma máquina, con los valores guardados, no arranca en `Production` (7.4). Coincide con Microsoft Learn: `WebApplication.CreateBuilder` llama a `AddUserSecrets` cuando el entorno es `Development`.
- **Secret Manager no cifra:** el archivo es JSON plano, protegido sólo por los permisos de la carpeta del usuario (7.1, `-rw-------`).
- **`dotnet ef` también lee Secret Manager** (7.2): en esta corrida no hizo falta la variable de entorno para migrar.
- **Validar al arrancar** cambia dónde se ve la falta: en EJ-N3.9, sin cadena, el error salía la primera vez que algo pedía el contexto de la base (lo dice el comentario de `AddInfrastructure`; no se midió en esta corrida); ahora la API no arranca y el mensaje dice qué hacer (7.4, 7.5). El proceso termina con rc 134 (la excepción no capturada aborta el proceso).
- **La prueba de la configuración versionada** es la definición de terminado «clon limpio sin secretos» hecha prueba: mira los `appsettings*.json` de `src/` (claves con `ConnectionStrings`, `Clave`, `Password` o `Secret`, y valores con `Password=`). No mira el código C# ni otros archivos: una constante en el código, como la de EJ-N3.8, no la detecta.
- **Las pruebas sin base dependen de lo que haya en Secret Manager** (7.1b). `WebApplicationFactory` arranca la API en `Development`, que lee Secret Manager; las fábricas de las pruebas tapan `ConnectionStrings:Tramos`, pero no `AdministradorInicial`. Con esa clave guardada, `PrimerAdministrador` consulta la base antes de que se validen las opciones, y la consulta falla con la cadena vacía o con `Host=sin-base`. En una máquina que no hizo el 7.1, las mismas pruebas pasan (pasos 3 y 5).
- **Lo que esta corrida no mide:** el paso a contenedores con `compose.yaml` y los secretos de Docker (guía del entorno), y Azure Key Vault u otro almacén de producción.
- El ruido que no es del ejemplo: «An issue was encountered verifying workloads», del SDK en el contenedor, y la advertencia de Data Protection sobre `/tmp/claves`, que no persiste fuera del contenedor.

## Salida completa

### 1 y 2. `user-secrets init` y compilación

```text
== 0. SDK (10:58:26 UTC)
10.0.403
== 1. dotnet user-secrets init (10:58:26 UTC)
$ dotnet user-secrets init --project src/EJ-N3.14.Tramos.WebAPI
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Set UserSecretsId to '67b3051b-a8ed-4c55-952e-2cc0f03bbc24' for MSBuild project '/repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI/EJ-N3.14.Tramos.WebAPI.csproj'.
rc=0
$ diff (el .csproj antes y después)
1c1
< <Project Sdk="Microsoft.NET.Sdk.Web">
---
> ﻿<Project Sdk="Microsoft.NET.Sdk.Web">
30a31
>     <UserSecretsId>67b3051b-a8ed-4c55-952e-2cc0f03bbc24</UserSecretsId>
== 2. Compilación (10:58:26 UTC)
$ dotnet build EJ-N3.14-Secretos-Fuera-Del-Repo.slnx
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Contracts/EJ-N3.14.Tramos.Contracts.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Application/EJ-N3.14.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/EJ-N3.14.Tramos.WebAPI.Tests.csproj (in 8.94 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Infrastructure.Tests/EJ-N3.14.Tramos.Infrastructure.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Domain.Tests/EJ-N3.14.Tramos.Domain.Tests.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Application.Tests/EJ-N3.14.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Panel.Tests/EJ-N3.14.Tramos.Panel.Tests.csproj (in 6.61 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI/EJ-N3.14.Tramos.WebAPI.csproj (in 4.81 sec).
  EJ-N3.14.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.14.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.14.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.14.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.14.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.14.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N3.14.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.14.Tramos.Panel.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
  EJ-N3.14.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.14.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.14.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:24.89
rc=0
```

### 3. Pruebas sin base

```text
== 3. Pruebas sin base (10:58:51 UTC)
$ dotnet test EJ-N3.14-Secretos-Fuera-Del-Repo.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 42 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 94 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 895 ms - Tramos.WebAPI.Tests.dll (net10.0)
rc=0
```

### 4. Pruebas con base

```text
== 4. Pruebas con base (10:59:00 UTC)
$ export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=$CLAVE_BASE"
$ dotnet test EJ-N3.14-Secretos-Fuera-Del-Repo.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 29 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 80 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 5 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    37, Skipped:     0, Total:    37, Duration: 9 s - Tramos.WebAPI.Tests.dll (net10.0)
rc=0
```

### 5. Lo que imprimen las pruebas de los secretos

```text
== 5. Lo que imprimen las pruebas de los secretos (11:11:54 UTC)
$ dotnet test tests/EJ-N3.14.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~Tramos.WebAPI.Tests.Secretos" --logger "console;verbosity=detailed"
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
         at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
         at System.Lazy`1.ViaFactory(LazyThreadSafetyMode mode)
         at System.Lazy`1.ExecutionAndPublication(LazyHelper executionAndPublication, Boolean useDefaultConstructor)
         at System.Lazy`1.CreateValue()
         at Microsoft.Extensions.Options.OptionsCache`1.GetOrAdd[TArg](String name, Func`3 createOptions, TArg factoryArgument)
         at Microsoft.Extensions.DependencyInjection.OptionsBuilderExtensions.<>c__DisplayClass0_1`1.<ValidateOnStart>b__1()
         at Microsoft.Extensions.Options.StartupValidator.Validate()
      --- End of stack trace from previous location ---
         at Microsoft.Extensions.Options.StartupValidator.Validate()
         at Microsoft.Extensions.Hosting.Internal.Host.StartAsync(CancellationToken cancellationToken)
OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
Archivos revisados: 4
  src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
  src/EJ-N3.14.Tramos.Panel/appsettings.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.json
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va [185 ms]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 fail: Microsoft.Extensions.Hosting.Internal.Host[11]
       Hosting failed to start
       Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
          at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
          at System.Lazy`1.ViaFactory(LazyThreadSafetyMode mode)
          at System.Lazy`1.ExecutionAndPublication(LazyHelper executionAndPublication, Boolean useDefaultConstructor)
          at System.Lazy`1.CreateValue()
          at Microsoft.Extensions.Options.OptionsCache`1.GetOrAdd[TArg](String name, Func`3 createOptions, TArg factoryArgument)
          at Microsoft.Extensions.DependencyInjection.OptionsBuilderExtensions.<>c__DisplayClass0_1`1.<ValidateOnStart>b__1()
          at Microsoft.Extensions.Options.StartupValidator.Validate()
       --- End of stack trace from previous location ---
          at Microsoft.Extensions.Options.StartupValidator.Validate()
          at Microsoft.Extensions.Hosting.Internal.Host.StartAsync(CancellationToken cancellationToken)
 OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
  Passed Ningun_appsettings_de_src_tiene_secretos [8 ms]
  Standard Output Messages:
 Archivos revisados: 4
   src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
   src/EJ-N3.14.Tramos.Panel/appsettings.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.json
Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.7702 Seconds
rc=0
```

### 6. Falla provocada: una cadena de conexión en `appsettings.Development.json`

```text
== 6. Falla provocada: una cadena de conexión en appsettings.Development.json (10:59:19 UTC)
$ diff -u (el original) src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
--- /tmp/dev.json	2026-12-09 10:59:19.994815006 +0000
+++ src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json	2026-12-09 10:59:19.994815006 +0000
@@ -1,8 +1,11 @@
-{
-  "Logging": {
-    "LogLevel": {
-      "Default": "Information",
-      "Microsoft.AspNetCore": "Warning"
-    }
-  }
-}
+{
+  "ConnectionStrings": {
+    "Tramos": "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
+  },
+  "Logging": {
+    "LogLevel": {
+      "Default": "Information",
+      "Microsoft.AspNetCore": "Warning"
+    }
+  }
+}
$ dotnet test tests/EJ-N3.14.Tramos.WebAPI.Tests --filter "FullyQualifiedName~ConfiguracionVersionada" --logger "console;verbosity=detailed"
/repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Archivos revisados: 4
  src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
  src/EJ-N3.14.Tramos.Panel/appsettings.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.json
Secreto en la configuración versionada: src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json: ConnectionStrings:Tramos
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Ningun_appsettings_de_src_tiene_secretos [28 ms]
  Error Message:
     Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json: ConnectionStrings:Tramos" >
  Stack Trace:
     at Tramos.WebAPI.Tests.Secretos.ConfiguracionVersionadaTests.Ningun_appsettings_de_src_tiene_secretos() in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ConfiguracionVersionadaTests.cs:line 39
1)    at Tramos.WebAPI.Tests.Secretos.ConfiguracionVersionadaTests.Ningun_appsettings_de_src_tiene_secretos() in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ConfiguracionVersionadaTests.cs:line 39
  Standard Output Messages:
 Archivos revisados: 4
   src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
   src/EJ-N3.14.Tramos.Panel/appsettings.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.json
 Secreto en la configuración versionada: src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json: ConnectionStrings:Tramos
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.6508 Seconds
rc=1
$ cp (el original) src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json   # se deshace
```

### 7.1 Los secretos en Secret Manager

En `ls -l`, el dueño y el grupo del archivo se reemplazaron por «usuario grupo».

```text
== 7.1 Los secretos en Secret Manager (10:59:23 UTC)
$ dotnet user-secrets set "ConnectionStrings:Tramos" "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved ConnectionStrings:Tramos to the secret store.
rc=0
$ dotnet user-secrets set "AdministradorInicial:Usuario" admin --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved AdministradorInicial:Usuario to the secret store.
rc=0
$ dotnet user-secrets set "AdministradorInicial:Clave" "$CLAVE_ADMIN" --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved AdministradorInicial:Clave to the secret store.
rc=0
$ dotnet user-secrets list --project src/EJ-N3.14.Tramos.WebAPI
ConnectionStrings:Tramos = Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=‹clave de la base, tapada›
AdministradorInicial:Usuario = admin
AdministradorInicial:Clave = ‹clave del administrador, tapada›
rc=0
$ ls -l ~/.microsoft/usersecrets/67b3051b-a8ed-4c55-952e-2cc0f03bbc24/
total 4
-rw------- 1 usuario grupo 238 Dec  9 10:59 secrets.json
$ find . -name secrets.json
rc=0 (ninguno en la carpeta del ejemplo)
$ grep -rlF "$CLAVE_BASE" . ; grep -rlF "$CLAVE_ADMIN" .
rc=1 y 1 (1 = ningún archivo de la carpeta tiene la clave)
```

### 7.1b Los pasos 3 y 5 después de 7.1, con el mismo `HOME` (corrida 2)

En la corrida 2 se repitió el 7.1 con las mismas órdenes y la misma salida (las claves, tapadas), y enseguida, con los valores ya guardados en Secret Manager, los pasos 3 y 5. De las pruebas que fallan se quitaron las líneas `at` de las trazas; lo demás va tal cual. Una tercera orden, sólo las pruebas sin base de la API con `verbosity=normal`, dio las mismas 3 en rojo y no se copia.

```text
== 7.1b Los pasos 3 y 5 otra vez, después de 7.1, con el mismo HOME (/tmp) (13:20:46 UTC)
$ dotnet test EJ-N3.14-Secretos-Fuera-Del-Repo.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 73 ms - Tramos.Domain.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 99 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    47, Skipped:     0, Total:    47, Duration: 1 s - Tramos.Panel.Tests.dll (net10.0)
  Failed El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso [1 s]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Name or service not known
  ----> System.Net.Sockets.SocketException : Name or service not known
  Stack Trace:
--NpgsqlException
--SocketException

  Standard Output Messages:
 fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
       An error occurred using the connection to database '' on server 'tcp://sin-base:5432'.
 fail: Microsoft.EntityFrameworkCore.Query[10100]
       An exception occurred while iterating over the results of a query for context type 'Tramos.Infrastructure.Persistence.Cuentas.CuentasDbContext'.
       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
        ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
        ---> System.Net.Sockets.SocketException (00000005, 0xFFFDFFFF): Name or service not known
       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
        ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
        ---> System.Net.Sockets.SocketException (00000005, 0xFFFDFFFF): Name or service not known


  Failed Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va [118 ms]
  Error Message:
     se esperaba la validación de las opciones al arrancar
Assert.That(validacion, Is.Not.Null)
  Expected: not null
  But was:  null

  Stack Trace:

1)    at Tramos.WebAPI.Tests.Secretos.ArranqueSinSecretoTests.Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va() in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ArranqueSinSecretoTests.cs:line 25


  Standard Output Messages:
 fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
       An error occurred using the connection to database '' on server ''.
 fail: Microsoft.EntityFrameworkCore.Query[10100]
       An exception occurred while iterating over the results of a query for context type 'Tramos.Infrastructure.Persistence.Cuentas.CuentasDbContext'.
       System.InvalidOperationException: The ConnectionString property has not been initialized.
       System.InvalidOperationException: The ConnectionString property has not been initialized.
 : 


  Failed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [68 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Name or service not known
  ----> System.Net.Sockets.SocketException : Name or service not known
  Stack Trace:
--NpgsqlException
--SocketException

  Standard Output Messages:
 fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
       An error occurred using the connection to database '' on server 'tcp://sin-base:5432'.
 fail: Microsoft.EntityFrameworkCore.Query[10100]
       An exception occurred while iterating over the results of a query for context type 'Tramos.Infrastructure.Persistence.Cuentas.CuentasDbContext'.
       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
        ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
        ---> System.Net.Sockets.SocketException (00000005, 0xFFFDFFFF): Name or service not known
       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
        ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
        ---> System.Net.Sockets.SocketException (00000005, 0xFFFDFFFF): Name or service not known



Failed!  - Failed:     3, Passed:     2, Skipped:     0, Total:     5, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
rc=1
$ dotnet test tests/EJ-N3.14.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~Tramos.WebAPI.Tests.Secretos" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database '' on server ''.
fail: Microsoft.EntityFrameworkCore.Query[10100]
      An exception occurred while iterating over the results of a query for context type 'Tramos.Infrastructure.Persistence.Cuentas.CuentasDbContext'.
      System.InvalidOperationException: The ConnectionString property has not been initialized.
      System.InvalidOperationException: The ConnectionString property has not been initialized.
: 

Archivos revisados: 4
  src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
  src/EJ-N3.14.Tramos.Panel/appsettings.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.json

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va [865 ms]
  Error Message:
     se esperaba la validación de las opciones al arrancar
Assert.That(validacion, Is.Not.Null)
  Expected: not null
  But was:  null

  Stack Trace:

1)    at Tramos.WebAPI.Tests.Secretos.ArranqueSinSecretoTests.Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va() in /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ArranqueSinSecretoTests.cs:line 25


  Standard Output Messages:
 fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
       An error occurred using the connection to database '' on server ''.
 fail: Microsoft.EntityFrameworkCore.Query[10100]
       An exception occurred while iterating over the results of a query for context type 'Tramos.Infrastructure.Persistence.Cuentas.CuentasDbContext'.
       System.InvalidOperationException: The ConnectionString property has not been initialized.
       System.InvalidOperationException: The ConnectionString property has not been initialized.
 : 


  Passed Ningun_appsettings_de_src_tiene_secretos [3 ms]
  Standard Output Messages:
 Archivos revisados: 4
   src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
   src/EJ-N3.14.Tramos.Panel/appsettings.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
   src/EJ-N3.14.Tramos.WebAPI/appsettings.json



Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 1.3961 Seconds
rc=1
```

### 7.2 Las migraciones, con la cadena de Secret Manager (corrida 2)

De cada `dotnet ef`, las últimas 12 líneas. «Failed executing DbCommand» es la primera consulta del historial de migraciones de las cuentas, que todavía no existía: EF la crea y sigue.

```text
== 7.2 Las migraciones, con la cadena de Secret Manager (13:20:59 UTC)
(dotnet tool restore: rc=0)
$ dotnet ef database update --context TramosDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI 2>&1 | tail -n 12
          "Estado" integer NOT NULL,
          CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
          CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209054648_Bacheos', '10.0.12');
Done.
rc=0
$ dotnet ef database update --context CuentasDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI 2>&1 | tail -n 12
      ORDER BY "MigrationId";
Failed executing DbCommand (21ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM identidad."__EFMigrationsHistory"
ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209104149_Cuentas'.
Applying migration '20261209104149_Cuentas'.
Done.
rc=0
```

### 7.3 La API en desarrollo, con los secretos de Secret Manager (corrida 2)

La orden de la API termina en `&`: queda corriendo mientras `curl` hace los tres pedidos, y al final se para con una señal (`SIGTERM`).

```text
== 7.3 La API en desarrollo, con los secretos de Secret Manager (13:21:11 UTC)
$ ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile &
$ curl -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:14 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-9c577a89d18452c714e948e7040a945b-ae1ccc5bd2d2b977-00"}
rc=0
$ curl -i -c /tmp/frasco -H "Content-Type: application/json" -d "{\"usuario\":\"admin\",\"clave\":\"$CLAVE_ADMIN\"}" http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 13:21:15 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=‹tapada›; path=/; samesite=lax; httponly

rc=0
$ curl -i -b /tmp/frasco http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:15 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"usuario":"admin"}
rc=0
--- registro de la API
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM identidad."AspNetUsers" AS a)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (9ms) [Parameters=[@normalizedUserName='?'], CommandType='Text', CommandTimeout='30']
      SELECT a."Id", a."AccessFailedCount", a."ConcurrencyStamp", a."Email", a."EmailConfirmed", a."LockoutEnabled", a."LockoutEnd", a."NormalizedEmail", a."NormalizedUserName", a."PasswordHash", a."PhoneNumber", a."PhoneNumberConfirmed", a."SecurityStamp", a."TwoFactorEnabled", a."UserName"
      FROM identidad."AspNetUsers" AS a
      WHERE a."NormalizedUserName" = @normalizedUserName
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (4ms) [Parameters=[@p0='?', @p1='?' (DbType = Int32), @p2='?', @p3='?', @p4='?' (DbType = Boolean), @p5='?' (DbType = Boolean), @p6='?' (DbType = DateTime), @p7='?', @p8='?', @p9='?', @p10='?', @p11='?' (DbType = Boolean), @p12='?', @p13='?' (DbType = Boolean), @p14='?'], CommandType='Text', CommandTimeout='30']
      INSERT INTO identidad."AspNetUsers" ("Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12, @p13, @p14);
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin».
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {28ca069b-8b50-4304-bfb3-2c4f0d11b6d7} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@normalizedUserName='?'], CommandType='Text', CommandTimeout='30']
      SELECT a."Id", a."AccessFailedCount", a."ConcurrencyStamp", a."Email", a."EmailConfirmed", a."LockoutEnabled", a."LockoutEnd", a."NormalizedEmail", a."NormalizedUserName", a."PasswordHash", a."PhoneNumber", a."PhoneNumberConfirmed", a."SecurityStamp", a."TwoFactorEnabled", a."UserName"
      FROM identidad."AspNetUsers" AS a
      WHERE a."NormalizedUserName" = @normalizedUserName
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@user_Id='?'], CommandType='Text', CommandTimeout='30']
      SELECT a."Id", a."ClaimType", a."ClaimValue", a."UserId"
      FROM identidad."AspNetUserClaims" AS a
      WHERE a."UserId" = @user_Id
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

### 7.4 Falla provocada: la misma máquina, fuera de desarrollo (corrida 2)

```text
== 7.4 Falla provocada: la misma máquina, fuera de desarrollo (13:21:17 UTC)
$ ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile > /tmp/api74.log 2>&1
rc=134
--- registro (primeras 20 líneas)
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
         at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
         at System.Lazy`1.ViaFactory(LazyThreadSafetyMode mode)
         at System.Lazy`1.ExecutionAndPublication(LazyHelper executionAndPublication, Boolean useDefaultConstructor)
         at System.Lazy`1.CreateValue()
         at Microsoft.Extensions.Options.OptionsCache`1.GetOrAdd[TArg](String name, Func`3 createOptions, TArg factoryArgument)
         at Microsoft.Extensions.DependencyInjection.OptionsBuilderExtensions.<>c__DisplayClass0_1`1.<ValidateOnStart>b__1()
         at Microsoft.Extensions.Options.StartupValidator.Validate()
      --- End of stack trace from previous location ---
         at Microsoft.Extensions.Options.StartupValidator.Validate()
         at Microsoft.Extensions.Hosting.Internal.Host.StartAsync(CancellationToken cancellationToken)
Unhandled exception. Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
   at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
   at System.Lazy`1.ViaFactory(LazyThreadSafetyMode mode)
   at System.Lazy`1.ExecutionAndPublication(LazyHelper executionAndPublication, Boolean useDefaultConstructor)
   at System.Lazy`1.CreateValue()
```

### 7.5 Falla provocada y arreglo: otra computadora (corrida 2)

```text
== 7.5 Otra computadora: un usuario sin Secret Manager (13:21:19 UTC)
$ HOME=/tmp/otra-computadora ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile > /tmp/api75a.log 2>&1
rc=134
--- registro (primeras 12 líneas)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
         at Microsoft.Extensions.Options.OptionsFactory`1.Create(String name)
         at System.Lazy`1.ViaFactory(LazyThreadSafetyMode mode)
         at System.Lazy`1.ExecutionAndPublication(LazyHelper executionAndPublication, Boolean useDefaultConstructor)
         at System.Lazy`1.CreateValue()
         at Microsoft.Extensions.Options.OptionsCache`1.GetOrAdd[TArg](String name, Func`3 createOptions, TArg factoryArgument)
         at Microsoft.Extensions.DependencyInjection.OptionsBuilderExtensions.<>c__DisplayClass0_1`1.<ValidateOnStart>b__1()
$ HOME=/tmp/otra-computadora ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile &
$ curl -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:53 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-66afb86d3be215f436c09478a17a4fa0-18fca6c782b3d576-00"}
rc=0
$ curl -i -c /tmp/frasco2 -H "Content-Type: application/json" -d "{\"usuario\":\"admin\",\"clave\":\"$CLAVE_ADMIN\"}" http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 13:21:54 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=‹tapada›; path=/; samesite=lax; httponly

rc=0
$ curl -i -b /tmp/frasco2 http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:54 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"usuario":"admin"}
rc=0
--- registro
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (31ms) [Parameters=[@normalizedUserName='?'], CommandType='Text', CommandTimeout='30']
      SELECT a."Id", a."AccessFailedCount", a."ConcurrencyStamp", a."Email", a."EmailConfirmed", a."LockoutEnabled", a."LockoutEnd", a."NormalizedEmail", a."NormalizedUserName", a."PasswordHash", a."PhoneNumber", a."PhoneNumberConfirmed", a."SecurityStamp", a."TwoFactorEnabled", a."UserName"
      FROM identidad."AspNetUsers" AS a
      WHERE a."NormalizedUserName" = @normalizedUserName
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[@user_Id='?'], CommandType='Text', CommandTimeout='30']
      SELECT a."Id", a."ClaimType", a."ClaimValue", a."UserId"
      FROM identidad."AspNetUserClaims" AS a
      WHERE a."UserId" = @user_Id
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```
