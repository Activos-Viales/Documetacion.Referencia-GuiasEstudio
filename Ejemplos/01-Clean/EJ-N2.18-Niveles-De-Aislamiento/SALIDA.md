# EJ-N2.18 · Salida

Dos sesiones, A y B, contra el mismo PostgreSQL, en cinco casos: la lectura repetida con `ReadCommitted` y con `RepeatableRead`, y el cupo de bacheo con `ReadCommitted`, `RepeatableRead` y `Serializable`. Cada transacción se abre con `BeginTransactionAsync(IsolationLevel)`.

## Qué se corrió

- **Fecha:** 2026-12-10, de 05:48:57 a 05:51:17 (hora de Argentina; 08:48:57 a 08:51:17 UTC). La compilación terminó y el programa empezó a las 08:50:27 UTC.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; `SELECT version()` da PostgreSQL 18.7. El ejemplo no usa PostGIS, sólo PostgreSQL. Los digests se leyeron con `docker image inspect`.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, con `Npgsql` 10.0.3 transitivo (medido con `dotnet list package --include-transitive`). No se sumó ningún paquete a la raíz.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-18-pg -e POSTGRES_PASSWORD=guias -e POSTGRES_DB=aislamiento \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7
docker exec ej-n2-18-pg pg_isready -h 127.0.0.1 -U postgres -d aislamiento   # hasta que diga «accepting connections»

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-18-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Aislamiento=Host=localhost;Port=5432;Database=aislamiento;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-18-pg
```

- **En la corrida registrada** los contenedores llevaron otros nombres, más límites de CPU y memoria (la base, 1 CPU y 1 GB; el SDK, 1 CPU y 3 GB), y el SDK corrió las órdenes con `bash -c` en vez de abrir una consola. La red y las órdenes son las mismas. El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK sale a internet sólo para el restore de NuGet. **Volúmenes:** ninguno. **Puertos:** ninguno publicado.
- **Las órdenes**, adentro del SDK, desde la carpeta del ejemplo (en la corrida, con `set -x`: las líneas que empiezan con `+` son el eco de bash):

```bash
dotnet --version
dotnet build EJ-N2.18-Niveles-De-Aislamiento.slnx
dotnet list src/EJ-N2.18.Aislamiento/EJ-N2.18.Aislamiento.csproj package --include-transitive | grep -E "Npgsql|EntityFrameworkCore"
dotnet run --no-build --project src/EJ-N2.18.Aislamiento              # los cinco casos
dotnet run --no-build --project src/EJ-N2.18.Aislamiento -- cupo-ser  # el caso del 40001, otra vez, sobre la misma base
```

- **Códigos de salida:** `dotnet build` termina con 0 (0 avisos, 0 errores) y las dos `dotnet run`, con 0. El programa atrapa el fallo de serialización y lo muestra.
- **La falla provocada** es parte del programa: en `cupo-ser`, el orden de los pasos (A lee, B lee, A escribe, B escribe, A confirma, B confirma) arma una dependencia entre las dos transacciones que `Serializable` no deja confirmar. No se cambia ningún archivo. La segunda `dotnet run` repite el caso y da lo mismo.

## Resultado

| Caso | Nivel que pidió EF y que confirmó la base | Qué pasó |
| --- | --- | --- |
| `lectura-rc` | `ReadCommitted` / `read committed` | A leyó «Regular» y, en la misma transacción, «Malo»: **lectura no repetible** |
| `lectura-rr` | `RepeatableRead` / `repeatable read` | A leyó «Regular» las dos veces; después de confirmar, una lectura nueva vio «Malo» |
| `cupo-rc` | `ReadCommitted` / `read committed` | A y B confirmaron: 3 bacheos, 12 m² (**se pasó del cupo de 10**) |
| `cupo-rr` | `RepeatableRead` / `repeatable read` | lo mismo: 12 m² |
| `cupo-ser` | `Serializable` / `serializable` | A confirmó; **B falló al confirmar con SQLSTATE 40001**. En el reintento leyó 8 m² y no registró: 2 bacheos, 8 m² |

**Lo que se lee en la salida:**
- **Dónde falla B:** con `Serializable`, el `INSERT` de B (su `SaveChangesAsync`) pasó, y la base lo rechazó en el `COMMIT`: «could not serialize access due to read/write dependencies among transactions», con el detalle «Canceled on identification as a pivot, during commit attempt» y la sugerencia «The transaction might succeed if retried». La excepción llega como `PostgresException` desde `CommitAsync`, no envuelta en `DbUpdateException`.
- **El reintento** es parte del programa, no de EF: B empieza de nuevo, con otro contexto y otra transacción. Lo mide esta corrida, con Npgsql 10.0.3 y PostgreSQL 18.7.
- **El nivel por defecto** de la base es `read committed`. EF abre en `ReadCommitted` sus propias transacciones (la de `EnsureCreatedAsync` y la del `SaveChangesAsync` de la siembra, que tiene dos `INSERT`). El `SaveChangesAsync` de B en los casos de lectura es una sola orden, y EF no abrió transacción para él: no aparece ningún «Began transaction» de B.
- **«An issue was encountered verifying workloads»** es un aviso del SDK sobre las *workloads*, que este ejemplo no usa; no cambia la compilación.

## Salida completa

```text
+ dotnet --version
10.0.403
+ dotnet build EJ-N2.18-Niveles-De-Aislamiento.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento/src/EJ-N2.18.Aislamiento/EJ-N2.18.Aislamiento.csproj (in 16.62 sec).
  EJ-N2.18.Aislamiento -> /repo/Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento/src/EJ-N2.18.Aislamiento/bin/Debug/net10.0/Aislamiento.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:20.68
+ echo 'rc build=0'
rc build=0
+ dotnet list src/EJ-N2.18.Aislamiento/EJ-N2.18.Aislamiento.csproj package --include-transitive
+ grep -E 'Npgsql|EntityFrameworkCore'
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  
+ date -u +%FT%TZ
2026-12-10T08:50:27Z
+ dotnet run --no-build --project src/EJ-N2.18.Aislamiento
Npgsql 10.0.3.0, EF Core 10.0.12.0
Base: PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
Nivel por defecto de la base: read committed
    [esquema · EF] Began transaction with isolation level 'ReadCommitted'.
    [esquema · EF] Committed transaction.
Esquema creado: Tramos y Bacheos.

== lectura-rc · Lectura con READ COMMITTED ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'ReadCommitted'.
  A abre su transacción; la base dice: transaction_isolation = read committed
  A lee el estado: Regular
  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden
  A vuelve a leer, en la misma transacción: Malo
  => lectura no repetible: la misma consulta, en la misma transacción, dio otro resultado
    [A · EF] Committed transaction.
  A confirma; una lectura nueva, fuera de la transacción, ve: Malo

== lectura-rr · Lectura con REPEATABLE READ ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'RepeatableRead'.
  A abre su transacción; la base dice: transaction_isolation = repeatable read
  A lee el estado: Regular
  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden
  A vuelve a leer, en la misma transacción: Regular
  => A leyó lo mismo las dos veces: no ve lo que B confirmó después de que A empezó
    [A · EF] Committed transaction.
  A confirma; una lectura nueva, fuera de la transacción, ve: Malo

== cupo-rc · Cupo con READ COMMITTED ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'ReadCommitted'.
    [B · EF] Began transaction with isolation level 'ReadCommitted'.
  A y B abren sus transacciones; la base dice: A = read committed, B = read committed
  A lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  B lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  A registra 4 m² (SaveChangesAsync)
  B registra 4 m² (SaveChangesAsync)
    [A · EF] Committed transaction.
  A confirma
    [B · EF] Committed transaction.
  B confirma
  Quedó en la base: 3 bacheos, 12.00 m² (cupo 10 m²) => SE PASÓ DEL CUPO

== cupo-rr · Cupo con REPEATABLE READ ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'RepeatableRead'.
    [B · EF] Began transaction with isolation level 'RepeatableRead'.
  A y B abren sus transacciones; la base dice: A = repeatable read, B = repeatable read
  A lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  B lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  A registra 4 m² (SaveChangesAsync)
  B registra 4 m² (SaveChangesAsync)
    [A · EF] Committed transaction.
  A confirma
    [B · EF] Committed transaction.
  B confirma
  Quedó en la base: 3 bacheos, 12.00 m² (cupo 10 m²) => SE PASÓ DEL CUPO

== cupo-ser · Cupo con SERIALIZABLE ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'Serializable'.
    [B · EF] Began transaction with isolation level 'Serializable'.
  A y B abren sus transacciones; la base dice: A = serializable, B = serializable
  A lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  B lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  A registra 4 m² (SaveChangesAsync)
  B registra 4 m² (SaveChangesAsync)
    [A · EF] Committed transaction.
  A confirma
  B confirma: FALLA (PostgresException)
    SQLSTATE 40001: could not serialize access due to read/write dependencies among transactions
    Detalle: Reason code: Canceled on identification as a pivot, during commit attempt.
    Sugerencia: The transaction might succeed if retried.
  B atrapa el SQLSTATE 40001 y vuelve a empezar: contexto nuevo, transacción nueva, lectura nueva
    [B, 2.º intento · EF] Began transaction with isolation level 'Serializable'.
  B (2.º intento) lee: 8.00 m² registrados; 8.00 + 4 = 12.00
  B (2.º intento) no registra: se pasaría del cupo de 10 m²
    [B, 2.º intento · EF] Rolled back transaction.
  Quedó en la base: 2 bacheos, 8.00 m² (cupo 10 m²) => dentro del cupo
+ echo 'rc run=0'
+ dotnet run --no-build --project src/EJ-N2.18.Aislamiento -- cupo-ser
rc run=0
Npgsql 10.0.3.0, EF Core 10.0.12.0
Base: PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
Nivel por defecto de la base: read committed
Esquema creado: Tramos y Bacheos.

== cupo-ser · Cupo con SERIALIZABLE ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'Serializable'.
    [B · EF] Began transaction with isolation level 'Serializable'.
  A y B abren sus transacciones; la base dice: A = serializable, B = serializable
  A lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  B lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  A registra 4 m² (SaveChangesAsync)
  B registra 4 m² (SaveChangesAsync)
    [A · EF] Committed transaction.
  A confirma
  B confirma: FALLA (PostgresException)
    SQLSTATE 40001: could not serialize access due to read/write dependencies among transactions
    Detalle: Reason code: Canceled on identification as a pivot, during commit attempt.
    Sugerencia: The transaction might succeed if retried.
  B atrapa el SQLSTATE 40001 y vuelve a empezar: contexto nuevo, transacción nueva, lectura nueva
    [B, 2.º intento · EF] Began transaction with isolation level 'Serializable'.
  B (2.º intento) lee: 8.00 m² registrados; 8.00 + 4 = 12.00
  B (2.º intento) no registra: se pasaría del cupo de 10 m²
    [B, 2.º intento · EF] Rolled back transaction.
  Quedó en la base: 2 bacheos, 8.00 m² (cupo 10 m²) => dentro del cupo
rc run cupo-ser=0
+ echo 'rc run cupo-ser=0'
```
