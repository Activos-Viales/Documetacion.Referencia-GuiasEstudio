# EJ-N4.22 · Salida

Las dos implementaciones de `IConsultaDeTramos` (la del servidor con EF Core y una fábrica de contextos; la del cliente con `HttpClient` contra la API) y la prueba de por qué la fábrica, corridas contra PostgreSQL en contenedor.

## Qué se corrió

- **Fecha:** 2026-12-21, de 18:48:19 a 18:48:39 (hora de Argentina).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, el mismo que registró EJ-N2.19) y `postgres:17.6-bookworm`, que responde `PostgreSQL 17.6 (Debian 17.6-2.pgdg12+1)` (digest `sha256:f3bd19c606e442c3d7bdfa8002e03fe260a1023351e0ea4598032022b68dd6e3`). Los digests, leídos con `docker image inspect --format "{{index .RepoDigests 0}}"` al terminar.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo, sin sumar ninguno: `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 en el servidor; `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0 en las pruebas. `Contracts` y `Cliente` no tienen paquetes.
- **Contenedores:** una red propia (`ej-n4-22-red`), la base (`ej-n4-22-pg`) y el SDK (`ej-n4-22-sdk`), cada uno con `--cpus 2 --memory 3g`. El SDK corre con el usuario de quien lo lanza y monta el repo en `/repo`. La clave de la base es aleatoria, vive sólo en una variable del shell y no se imprime; aquí, `<clave>`. Al terminar se borraron los dos contenedores y la red.

## Las órdenes

```bash
docker network create ej-n4-22-red
docker run -d --name ej-n4-22-pg --network ej-n4-22-red --cpus 2 --memory 3g \
  -e POSTGRES_PASSWORD="<clave>" -e POSTGRES_DB=tramos postgres:17.6-bookworm
# esperar a que la base «tramos» acepte una consulta (no alcanza con pg_isready: ver «Primer intento»)
for i in $(seq 1 60); do docker exec ej-n4-22-pg psql -U postgres -d tramos -tAc "select 1" >/dev/null 2>&1 && break; sleep 1; done
docker exec ej-n4-22-pg psql -U postgres -d tramos -tAc 'select version()'
export ConnectionStrings__Tramos="Host=ej-n4-22-pg;Database=tramos;Username=postgres;Password=<clave>"
docker run --name ej-n4-22-sdk --network ej-n4-22-red --cpus 2 --memory 3g \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_CLI_HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -e NUGET_PACKAGES=/nuget -e ConnectionStrings__Tramos -v "<repo>":/repo -v "<cache-nuget>":/nuget \
  -w /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c 'dotnet --version && dotnet build EJ-N4.22-Server-Frente-A-WebAssembly.slnx -c Release 2>&1 | tail -n 12 && dotnet test EJ-N4.22-Server-Frente-A-WebAssembly.slnx -c Release --no-build --logger "console;verbosity=detailed" 2>&1'
docker rm ej-n4-22-sdk; docker stop ej-n4-22-pg && docker rm ej-n4-22-pg; docker network rm ej-n4-22-red
```

## La corrida, tal como salió

```text
PostgreSQL 17.6 (Debian 17.6-2.pgdg12+1) on x86_64-pc-linux-gnu, compiled by gcc (Debian 12.2.0-14+deb12u1) 12.2.0, 64-bit
== SDK 2026-12-21 18:48:22 -03
10.0.403
  Restored /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/src/EJ-N4.22.Tramos.Servidor/EJ-N4.22.Tramos.Servidor.csproj (in 3.77 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/tests/EJ-N4.22.Tramos.Tests/EJ-N4.22.Tramos.Tests.csproj (in 5.26 sec).
  EJ-N4.22.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/src/EJ-N4.22.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
  EJ-N4.22.Tramos.Servidor -> /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/src/EJ-N4.22.Tramos.Servidor/bin/Release/net10.0/Tramos.Servidor.dll
  EJ-N4.22.Tramos.Cliente -> /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/src/EJ-N4.22.Tramos.Cliente/bin/Release/net10.0/Tramos.Cliente.dll
  EJ-N4.22.Tramos.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/tests/EJ-N4.22.Tramos.Tests/bin/Release/net10.0/Tramos.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.29
Test run for /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/tests/EJ-N4.22.Tramos.Tests/bin/Release/net10.0/Tramos.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/tests/EJ-N4.22.Tramos.Tests/bin/Release/net10.0/Tramos.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/tests/EJ-N4.22.Tramos.Tests/bin/Release/net10.0/Tramos.Tests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
con la fábrica: 3 y 1 filas, sin error

System.InvalidOperationException: A second operation was started on this context instance before a previous operation completed. This is usually caused by different threads concurrently using the same instance of DbContext. For more information on how to avoid threading issues with DbContext, see https://go.microsoft.com/fwlink/?linkid=2097913.

cliente: TramoResumen { Codigo = RN99990010, Ruta = RN9999, KmInicio = 0.000, KmFin = 10.000 }
cliente: TramoResumen { Codigo = RN99990020, Ruta = RN9999, KmInicio = 10.000, KmFin = 20.500 }

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Con_la_fabrica_las_dos_operaciones_pasan [617 ms]
  Standard Output Messages:
 con la fábrica: 3 y 1 filas, sin error


  Passed Dos_operaciones_a_la_vez_sobre_un_mismo_contexto_fallan [525 ms]
  Standard Output Messages:
 System.InvalidOperationException: A second operation was started on this context instance before a previous operation completed. This is usually caused by different threads concurrently using the same instance of DbContext. For more information on how to avoid threading issues with DbContext, see https://go.microsoft.com/fwlink/?linkid=2097913.


  Passed Las_dos_implementaciones_devuelven_lo_mismo [73 ms]
  Standard Output Messages:
 cliente: TramoResumen { Codigo = RN99990010, Ruta = RN9999, KmInicio = 0.000, KmFin = 10.000 }
 cliente: TramoResumen { Codigo = RN99990020, Ruta = RN9999, KmInicio = 10.000, KmFin = 20.500 }



Test Run Successful.
Total tests: 3
     Passed: 3
 Total time: 2.7517 Seconds
sdk: código de salida 0
```

## Qué dice cada prueba

| Prueba | Qué comprueba | Resultado |
| --- | --- | --- |
| `Las_dos_implementaciones_devuelven_lo_mismo` | la lista de `RN9999` por EF Core (servidor) y por la API (cliente) es la misma: dos `TramoResumen` iguales, en el mismo orden | pasa |
| `Dos_operaciones_a_la_vez_sobre_un_mismo_contexto_fallan` | una consulta que tarda medio segundo (`pg_sleep(0.5)`) y otra que arranca mientras tanto, sobre **el mismo** `DbContext`: EF Core corta la segunda con `InvalidOperationException` («A second operation was started on this context instance before a previous operation completed») | pasa, porque la falla ocurre: el mensaje textual está arriba |
| `Con_la_fabrica_las_dos_operaciones_pasan` | las mismas dos operaciones a la vez, cada una con su contexto de `IDbContextFactory`: 3 y 1 filas, sin error | pasa |

## Primer intento: una falla del entorno, no de las pruebas

El primer intento (18:48:04) no llegó a compilar, por dos fallas de la preparación:

- `psql: error: … FATAL:  database "tramos" does not exist`: la espera usaba `pg_isready`, que responde «listo» mientras la imagen de PostgreSQL todavía está inicializando con un servidor temporal, antes de crear la base de `POSTGRES_DB`. Corrección: esperar hasta que `select 1` contra `tramos` responda.
- `The user's home directory could not be determined. Set the 'DOTNET_CLI_HOME' environment variable …`: el SDK corría con un usuario sin carpeta propia y `HOME` apuntaba a una carpeta que no existía. Corrección: `HOME=/tmp` y `DOTNET_CLI_HOME=/tmp`.

Se borraron los contenedores y la red, y el segundo intento, de arriba, corrió desde cero.

## Lo que no se corrió

- La conexión directa a la base desde el navegador: **SIN VERIFICAR** en este ejemplo; queda la cita de Microsoft del `README.md`.
- Una página interactiva en un navegador (Interactive Server, WebAssembly o Auto): el ejemplo no tiene componentes; prueba el acceso a datos.
