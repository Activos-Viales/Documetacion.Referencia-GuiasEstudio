# EJ-N3.3 · Salida

## Qué se corrió

- **Qué:** la API del tramo con un controlador (`TramosController`), contra PostgreSQL: el alta (`POST /api/tramos`) y la consulta por Id (`GET /api/tramos/{id}`), con cada código de respuesta provocado a propósito, y dos fallas provocadas: la ruta inexistente (500) y `Program.cs` sin `app.MapControllers()` (404).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` → 10.0.403; imagen Ubuntu, `curl` 8.5.0 incluido).
- **Base:** `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (el mismo de los eslabones 3 y 4), con `--tmpfs`: sin volumen y sin puerto publicado.
- **Turnos:** 921 (compilación previa, sin base), 922 (PostGIS) y 923 (SDK, la corrida que se registra aquí). Perfil `prioritario`, 2 CPU, 4 GB.
- **Fecha:** 2026-12-09, de 04:27:34 a 04:29:10 UTC (turno 923); la compilación previa, 04:24:57 (turno 921).
- **Base de datos:** `ej_n3_3`, creada vacía, con la migración `20261209040558_Inicial` de EJ-N2.7 aplicada con `dotnet ef database update`, y la siembra del modo `recorrido` del programa de EJ-N2.7 (zonas 1 y 2; rutas RN9999, RN9998 y RH0001; tramos RN99990020 y RN99990030).
- La misma corrida construyó y probó EJ-N3.16 (pasos 17 a 29): su salida está en `../EJ-N3.16-DTO-Y-Mapeo/SALIDA.md`.

## Resultado, paso por paso

| Paso | Pedido | Respuesta | Quién lo decide |
| --- | --- | --- | --- |
| 1 | build de la solución | 0 avisos, 0 errores | — |
| 4 | `POST` con un tramo válido (RN99990040) | **201**, `Location: …/api/tramos/<id>`, sin cuerpo | `CreatedAtAction` |
| 5 | `GET` de esa ubicación | **200** con la entidad: 7 campos; `codigo` como objeto `{valor, ruta}`, `superficie` como número (`1`), y `longitudKm` y `estaIncompleto`, que nadie decidió publicar | `Ok(tramo)` |
| 6 | el mismo código otra vez | **422**, `detail`: «Ya existe un tramo con el código RN99990040.» | `AltaDeTramoHandler` (EJ-N1.13) |
| 7 | código `RX12` | **422** (formato); el registro no muestra SQL: el rechazo es antes de la consulta | `CodigoDeTramo.Crear` (EJ-N1.12) |
| 8 | destino 45 < origen 50 | **422**, después del `SELECT EXISTS` | `Tramo.Crear` (EJ-N1.12) |
| 9 | falta `progresivaDestinoKm` | **400**, `errors.ProgresivaDestinoKm` | `[ApiController]` + `[Required]` |
| 10 | `superficie: "Asfalto"` | **400**, `errors.Superficie` | `[AllowedValues]` |
| 11 | JSON cortado | **400**, `errors.$` y `errors.request` | el lector de JSON |
| 12 | **falla provocada:** ruta RN1234, que no existe | **500**, ProblemDetails genérico, sin detalle; en el registro, `23503` sobre `FK_Tramos_Rutas_RutaCodigo` | nadie: la base es la última defensa |
| 13 | Id inexistente | **404** en ProblemDetails | `NotFound()` + `[ApiController]` |
| 14 | `DELETE` | **405**, `Allow: GET` | el enrutamiento |
| 16 | **falla provocada:** `Program.cs` sin `app.MapControllers()` | compila sin avisos; `POST` y `GET` dan **404** | — |
| 30 | `Tramo` con un campo nuevo (`CostoInternoPorKm`, en una copia) | el `GET` del paso 5 lo publica: `"costoInternoPorKm":1250000` | nadie |

## Lo que sirve a quien escribe

- **El controlador no tiene reglas:** los tres 422 salen de EJ-N1.12 y EJ-N1.13 sin cambios; el controlador sólo traduce `DomainException` a ProblemDetails. Los 400 los da el contrato (`AltaDeTramoRequest`) antes de entrar a la acción.
- **«¿Qué devuelve el alta si el tramo ya existe?»** (guía de T-N3.1.3): aquí, **422**. Un 409 pediría que el caso de uso distinga la colisión de las demás reglas (hoy lanza la misma `DomainException`), y eso es un cambio de EJ-N1.13 que este eslabón no hizo.
- **`detail` lleva el `Message` de la excepción:** es texto para una persona, no un código para que el cliente decida; el `title` es fijo.
- **El 500 del paso 12 es una regla que falta:** el caso de uso no pregunta si la ruta existe, y la clave foránea la rechaza al confirmar. En `Production` la respuesta no muestra nada interno; el registro sí (y Npgsql oculta el `DETAIL` salvo que la cadena de conexión diga `Include Error Detail`).
- **Quién confirma:** el controlador llama a `IUnidadDeTrabajo.ConfirmarAsync` después del caso de uso (decisión de este eslabón; ver README).
- **El paso 5 y el 30** son el contraste de T-N3.1.5: con la entidad como respuesta, todo campo nuevo sale sin que nadie lo decida. EJ-N3.16 lo corrige.
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen) y `Overriding HTTP_PORTS '8080'` (la variable de la imagen; `--urls` manda).
- Las órdenes que imprime el guion pierden las comillas (`-H Content-Type: application/json -d {…}`); las órdenes exactas, con comillas, están en el guion de abajo.

## Cómo se reproduce

Cada contenedor con su turno (`correr-con-turno.sh workspace-dev-9d prioritario 2 4 …`). Argumentos de `docker run` que lanzó cada turno (el turno suma `--rm`, `--cpus 2`, `--memory 4g` y sus etiquetas):

```bash
# Turno 921: compilación previa, sin base
docker run --user $(id -u):$(id -g) -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <salida>:/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/compilar.sh
# Turno 922: PostGIS, con su nombre y sin puertos; se apaga cuando aparece /senal/fin
docker run --pull always --name guias-pg-1202-e5 -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql:rw,size=1g -v <senal>:/senal:ro --entrypoint bash postgis/postgis:18-3.7 \
  -c 'docker-entrypoint.sh postgres & p=$!; for i in $(seq 1 1000); do [ -f /senal/fin ] && break; sleep 2; done; echo "senal de fin: apagando"; kill -INT $p; wait $p'
# Turno 923: el SDK, en la red de la base
docker run --network container:guias-pg-1202-e5 --user $(id -u):$(id -g) -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <senal>:/senal -v <salida>:/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/principal.sh
```

El guion de la corrida (turno 923), tal cual. Los pasos 17 a 29 son de EJ-N3.16:

```bash
#!/bin/bash
# Fase 1202, eslabón 5 — EJ-N3.3 y EJ-N3.16 contra PostgreSQL (PostGIS 18-3.7, en la red del contenedor guias-pg-1202-e5).
set -u
trap 'touch /senal/fin' EXIT
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
# Un pedido HTTP: la orden, y la respuesta con sus encabezados (sin Date, que cambia en cada corrida).
pedir(){ echo "\$ curl -sS -i $*"; curl -sS -i "$@" > /tmp/ultima 2>&1; local rc=$?; tr -d '\r' < /tmp/ultima | grep -v -i '^date:'; echo; echo "[rc=$rc]"; }
ubicacion(){ tr -d '\r' < /tmp/ultima | grep -i '^location:' | cut -d' ' -f2; }
esperar_api(){ for i in $(seq 1 60); do curl -s -o /dev/null "http://127.0.0.1:$1/" && { echo "API escuchando en el puerto $1"; return 0; }; sleep 1; done; echo "la API no arrancó"; }
# El registro de la API, sin los marcos de la pila (líneas «at …»).
registro(){ echo "\$ cat $1 (sin las líneas «at …» de la pila)"; grep -v -E '^\s+at ' "$1"; }
J='Content-Type: application/json'
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
paso "Espera de PostgreSQL en localhost:5432"
for i in $(seq 1 60); do (echo > /dev/tcp/127.0.0.1/5432) 2>/dev/null && { echo "listo a los $((i*2)) s"; break; }; sleep 2; done

N27=EJ-N2.7-Esquema-Desde-Diccionario
N33=EJ-N3.3-Endpoints-Tramo
N316=EJ-N3.16-DTO-Y-Mapeo
A33=$N33/src/EJ-N3.3.Tramos.WebAPI
A316=$N316/src/EJ-N3.16.Tramos.WebAPI

paso "1. Build: EJ-N2.7 (su programa prepara la base), EJ-N3.3 y EJ-N3.16"
run dotnet build $N27/$N27.slnx -nologo -v q
run dotnet build $N33/$N33.slnx -nologo
run dotnet build $N316/$N316.slnx -nologo
run dotnet list $A33/EJ-N3.3.Tramos.WebAPI.csproj reference
run dotnet list $A316/EJ-N3.16.Tramos.WebAPI.csproj reference

preparar(){ # $1 = base
  export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=$1;Username=postgres;Password=guias"
  ( cd $N27
    run dotnet tool restore
    run dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- crear-base-vacia
    echo "\$ dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build > /salida/update-$1.txt"
    dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build > /salida/update-$1.txt 2>&1; echo "[rc=$?]"
    tail -n 1 /salida/update-$1.txt
    echo "\$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido > /salida/recorrido-$1.txt"
    dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido > /salida/recorrido-$1.txt 2>&1; echo "[rc=$?]"
    grep -E '^== 1\.|^== 2\.|SaveChangesAsync: [0-9]+ filas$|Tramos en la base' /salida/recorrido-$1.txt )
}

paso "2. La base de EJ-N3.3 (ej_n3_3): vacía, la migración Inicial de EJ-N2.7 y la siembra del recorrido de EJ-N2.7 (zonas 1 y 2; rutas RN9999, RN9998 y RH0001; tramos RN99990020 y RN99990030)"
preparar ej_n3_3

paso "3. La API de EJ-N3.3, en http://127.0.0.1:5080 (entorno Production, el de omisión)"
echo "\$ ( cd $A33/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 ) > /salida/api-n3.3.log &"
( cd $A33/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 ) > /salida/api-n3.3.log 2>&1 &
API=$!
esperar_api 5080
U=http://127.0.0.1:5080/api/tramos

paso "4. Alta válida: 201 Created y la ubicación del tramo nuevo"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
LOC=$(ubicacion)
paso "5. La consulta de esa ubicación: 200 con la entidad tal cual"
pedir "$LOC"
paso "6. El mismo código otra vez: la regla del alta (EJ-N1.13) lo rechaza"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":40,"progresivaDestinoKm":45}'
paso "7. Un código con otro formato: lo rechaza CodigoDeTramo.Crear (EJ-N1.12)"
pedir -X POST $U -H "$J" -d '{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}'
paso "8. Progresiva de destino menor que la de origen: lo rechaza Tramo.Crear (EJ-N1.12)"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":50,"progresivaDestinoKm":45}'
paso "9. Falta un dato: [ApiController] responde 400 sin llegar a la acción"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":45}'
paso "10. Una superficie que no está en el contrato: 400"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990050","superficie":"Asfalto","progresivaOrigenKm":45,"progresivaDestinoKm":50}'
paso "11. Un cuerpo que no es JSON válido: 400"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990050",'
paso "12. Falla provocada: la ruta RN1234 no existe. Nadie lo controla antes de guardar: la base rechaza la clave foránea y la API responde 500"
pedir -X POST $U -H "$J" -d '{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":3}'
paso "13. Un Id que no existe: 404"
pedir $U/00000000-0000-0000-0000-000000000001
paso "14. Un verbo que el controlador no tiene: 405"
pedir -X DELETE "$LOC"
paso "15. El registro de la API durante los pasos 4 a 14"
kill $API; wait $API 2>/dev/null
registro /salida/api-n3.3.log

paso "16. Falla provocada (T-N3.1.2): Program.cs sin app.MapControllers()"
cp $A33/Program.cs /tmp/Program.cs.bak
sed -i '/^app.MapControllers();/d' $A33/Program.cs
echo "\$ diff -u Program.cs (original) Program.cs (sin MapControllers)"; diff -u /tmp/Program.cs.bak $A33/Program.cs | sed -e '1,2s/\t.*//'
run dotnet build $A33/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q
( cd $A33/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5081 ) > /salida/api-n3.3-sin-map.log 2>&1 &
API=$!
esperar_api 5081
pedir -X POST http://127.0.0.1:5081/api/tramos -H "$J" -d '{"codigo":"RN99990060","superficie":"Pavimentada","progresivaOrigenKm":60,"progresivaDestinoKm":61}'
pedir "${LOC/5080/5081}"
kill $API; wait $API 2>/dev/null
cp /tmp/Program.cs.bak $A33/Program.cs && echo "Program.cs restaurado"
run dotnet build $A33/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q

paso "17. La base de EJ-N3.16 (ej_n3_16), preparada igual"
preparar ej_n3_16

paso "18. La API de EJ-N3.16, en http://127.0.0.1:5082"
echo "\$ ( cd $A316/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5082 ) > /salida/api-n3.16.log &"
( cd $A316/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5082 ) > /salida/api-n3.16.log 2>&1 &
API=$!
esperar_api 5082
U=http://127.0.0.1:5082/api/tramos
paso "19. El alta, igual que en EJ-N3.3"
pedir -X POST $U -H "$J" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
LOC16=$(ubicacion)
paso "20. La consulta por Id: 200 con TramoResponse (mapeo a mano: TramoDto.From en Application, AResponse en el controlador)"
pedir "$LOC16"
paso "21. Los tramos de la ruta RN9999: proyección en la consulta"
pedir "$U?ruta=RN9999"
paso "22. Una ruta sin tramos: lista vacía"
pedir "$U?ruta=RH0001"
paso "23. Sin la ruta: 400"
pedir "$U"
paso "24. Un Id que no existe: 404"
pedir $U/00000000-0000-0000-0000-000000000001
paso "25. El registro de la API: el SQL de la consulta por Id (la entidad entera) y el de la lista (sólo las columnas del modelo de lectura)"
kill $API; wait $API 2>/dev/null
registro /salida/api-n3.16.log

paso "26. La compuerta del contrato: las pruebas de EJ-N3.16 (base ej_n3_16_pruebas, que la prueba borra, migra y siembra)"
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n3_16_pruebas;Username=postgres;Password=guias"
SILENCIO='Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command=Warning'
echo "\$ env $SILENCIO dotnet test $N316/$N316.slnx --no-build --logger \"console;verbosity=detailed\""
env "$SILENCIO" dotnet test $N316/$N316.slnx --no-build --logger "console;verbosity=detailed" 2>&1; echo "[rc=$?]"

C316=$N316/src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
TRAMO=EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs
paso "27. Falla provocada (T-N3.1.5): la consulta por Id devuelve la entidad, como en EJ-N3.3"
cp $C316 /tmp/Controlador.bak
sed -i -e 's|var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);|var tramo = await HttpContext.RequestServices.GetRequiredService<ITramoRepository>().GetByIdAsync(id, ct);|' \
       -e 's|return tramo is null ? NotFound() : Ok(AResponse(tramo));|return tramo is null ? NotFound() : Ok(tramo);|' $C316
echo "\$ diff -u TramosController.cs (con DTO) TramosController.cs (con la entidad)"; diff -u /tmp/Controlador.bak $C316 | sed -e '1,2s/\t.*//'
run dotnet build $N316/$N316.slnx -nologo -v q
env "$SILENCIO" dotnet test $N316/$N316.slnx --no-build --logger "console;verbosity=detailed" 2>&1; echo "[rc=$?]"

paso "28. Falla provocada: un campo nuevo en la entidad (un costo interno), con la consulta que devuelve la entidad"
cp $TRAMO /tmp/Tramo.bak
sed -i '/public decimal LongitudKm => /a\    public decimal CostoInternoPorKm => 1_250_000m; // campo nuevo: un costo interno (ILUSTRATIVO)' $TRAMO
echo "\$ diff -u Tramo.cs (EJ-N1.12) Tramo.cs (con el campo nuevo)"; diff -u /tmp/Tramo.bak $TRAMO | sed -e '1,2s/\t.*//'
run dotnet build $N316/$N316.slnx -nologo -v q
env "$SILENCIO" dotnet test $N316/$N316.slnx --no-build --logger "console;verbosity=detailed" 2>&1; echo "[rc=$?]"

paso "29. El mismo campo nuevo, con el controlador de EJ-N3.16 (DTO) restaurado"
cp /tmp/Controlador.bak $C316 && echo "TramosController.cs restaurado; Tramo.cs sigue con el campo nuevo"
run dotnet build $N316/$N316.slnx -nologo -v q
env "$SILENCIO" dotnet test $N316/$N316.slnx --no-build --logger "console;verbosity=detailed" 2>&1; echo "[rc=$?]"

paso "30. El mismo campo nuevo en la API de EJ-N3.3 (que devuelve la entidad), contra su base: la consulta del paso 5"
run dotnet build $A33/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n3_3;Username=postgres;Password=guias"
( cd $A33/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5083 ) > /salida/api-n3.3-campo-nuevo.log 2>&1 &
API=$!
esperar_api 5083
pedir "${LOC/5080/5083}"
kill $API; wait $API 2>/dev/null
cp /tmp/Tramo.bak $TRAMO && echo "Tramo.cs restaurado"
date -Iseconds
```

El guion de la compilación previa (turno 921):

```bash
#!/bin/bash
# Fase 1202, eslabón 5 — corrida A: compilar EJ-N3.3 y EJ-N3.16 (sin base).
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
run curl --version
paso "EJ-N3.3"
run dotnet build EJ-N3.3-Endpoints-Tramo/EJ-N3.3-Endpoints-Tramo.slnx -nologo
paso "EJ-N3.16"
run dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo
date -Iseconds
```

## Salida completa

### Corrida del turno 923, pasos 1 a 16

````text
2026-12-09T04:27:34+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]

### Espera de PostgreSQL en localhost:5432
listo a los 2 s

### 1. Build: EJ-N2.7 (su programa prepara la base), EJ-N3.3 y EJ-N3.16
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo -v q
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:20.84
[rc=0]
$ dotnet build EJ-N3.3-Endpoints-Tramo/EJ-N3.3-Endpoints-Tramo.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj (in 426 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/EJ-N3.3.Tramos.Infrastructure.Confirmacion.csproj (in 396 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj (in 1 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/EJ-N3.3.Tramos.Application.Confirmacion.csproj (in 0.8 ms).
  4 of 8 projects are up-to-date for restore.
  EJ-N3.3.Tramos.Application.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/bin/Debug/net10.0/Tramos.Application.Confirmacion.dll
  EJ-N3.3.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Infrastructure.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/bin/Debug/net10.0/Tramos.Infrastructure.Confirmacion.dll
  EJ-N3.3.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.05
[rc=0]
$ dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure.Lectura/EJ-N3.16.Tramos.Infrastructure.Lectura.csproj (in 486 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj (in 14 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts.Respuestas/EJ-N3.16.Tramos.Contracts.Respuestas.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application.Lectura/EJ-N3.16.Tramos.Application.Lectura.csproj (in 1 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj (in 3.88 sec).
  7 of 12 projects are up-to-date for restore.
  EJ-N3.3.Tramos.Application.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/bin/Debug/net10.0/Tramos.Application.Confirmacion.dll
  EJ-N3.3.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Contracts.Respuestas -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts.Respuestas/bin/Debug/net10.0/Tramos.Contracts.Respuestas.dll
  EJ-N3.16.Tramos.Application.Lectura -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application.Lectura/bin/Debug/net10.0/Tramos.Application.Lectura.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.Infrastructure.Lectura -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure.Lectura/bin/Debug/net10.0/Tramos.Infrastructure.Lectura.dll
  EJ-N3.3.Tramos.Infrastructure.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/bin/Debug/net10.0/Tramos.Infrastructure.Confirmacion.dll
  EJ-N3.16.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.79
[rc=0]
$ dotnet list EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj reference
Project reference(s)
--------------------
../EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj
../EJ-N3.3.Tramos.Infrastructure.Confirmacion/EJ-N3.3.Tramos.Infrastructure.Confirmacion.csproj
../../../EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj
../../../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
[rc=0]
$ dotnet list EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj reference
Project reference(s)
--------------------
../EJ-N3.16.Tramos.Contracts.Respuestas/EJ-N3.16.Tramos.Contracts.Respuestas.csproj
../EJ-N3.16.Tramos.Infrastructure.Lectura/EJ-N3.16.Tramos.Infrastructure.Lectura.csproj
../../../EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj
../../../EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/EJ-N3.3.Tramos.Infrastructure.Confirmacion.csproj
../../../EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj
../../../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
[rc=0]

### 2. La base de EJ-N3.3 (ej_n3_3): vacía, la migración Inicial de EJ-N2.7 y la siembra del recorrido de EJ-N2.7 (zonas 1 y 2; rutas RN9999, RN9998 y RH0001; tramos RN99990020 y RN99990030)
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- crear-base-vacia

== Crear la base del ejemplo, vacía
SQL> CREATE DATABASE "ej_n3_3"
   Base «ej_n3_3» creada. No tiene ninguna tabla: el esquema lo trae la migración.
[rc=0]
$ dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build > /salida/update-ej_n3_3.txt
[rc=0]
Done.
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido > /salida/recorrido-ej_n3_3.txt
[rc=0]
== 1. Siembra mínima: dos zonas y tres rutas (el tramo necesita que su ruta exista: clave foránea)
   SaveChangesAsync: 5 filas
== 2. Alta de un tramo con el caso de uso de EJ-N1.13 (sin cambios) y el repositorio de Infrastructure
   Tramos en la base: 2

### 3. La API de EJ-N3.3, en http://127.0.0.1:5080 (entorno Production, el de omisión)
$ ( cd EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 ) > /salida/api-n3.3.log &
API escuchando en el puerto 5080

### 4. Alta válida: 201 Created y la ubicación del tramo nuevo
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Server: Kestrel
Location: http://127.0.0.1:5080/api/tramos/b0bb602b-beed-4854-94df-f9fc5b8c97a4


[rc=0]

### 5. La consulta de esa ubicación: 200 con la entidad tal cual
$ curl -sS -i http://127.0.0.1:5080/api/tramos/b0bb602b-beed-4854-94df-f9fc5b8c97a4
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"id":"b0bb602b-beed-4854-94df-f9fc5b8c97a4","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}

[rc=0]

### 6. El mismo código otra vez: la regla del alta (EJ-N1.13) lo rechaza
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":40,"progresivaDestinoKm":45}
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del dominio.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-0e438cd0dcd233e93525dcdb6e5889f0-b420ba1b8e068c24-00"}

[rc=0]

### 7. Un código con otro formato: lo rechaza CodigoDeTramo.Crear (EJ-N1.12)
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del dominio.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-c5ffd3117b7d16eadb0bed03f46f43f6-1604a9e1fd9c8b3d-00"}

[rc=0]

### 8. Progresiva de destino menor que la de origen: lo rechaza Tramo.Crear (EJ-N1.12)
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":50,"progresivaDestinoKm":45}
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del dominio.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-4f0c8db6a018dc06ed58209909a857cf-c59d8ce871506c27-00"}

[rc=0]

### 9. Falta un dato: [ApiController] responde 400 sin llegar a la acción
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":45}
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-64cef3cab0b414f9aa905737f6a8dc8e-98a6b4a979f81c9f-00"}

[rc=0]

### 10. Una superficie que no está en el contrato: 400
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Asfalto","progresivaOrigenKm":45,"progresivaDestinoKm":50}
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-e91d3d3f2984355edc67458748eb9b88-d3ae8736e72d9278-00"}

[rc=0]

### 11. Un cuerpo que no es JSON válido: 400
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050",
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["Expected start of a property name or value, but instead reached end of data. Path: $ | LineNumber: 0 | BytePositionInLine: 22."],"request":["The request field is required."]},"traceId":"00-d64c8bc8259dd5632f504cd69a672fa7-f5bea4af0c83788a-00"}

[rc=0]

### 12. Falla provocada: la ruta RN1234 no existe. Nadie lo controla antes de guardar: la base rechaza la clave foránea y la API responde 500
$ curl -sS -i -X POST http://127.0.0.1:5080/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":3}
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-adc55d2e9cdf696f5355b057f231fdf4-a6d27d2ce984cbc6-00"}

[rc=0]

### 13. Un Id que no existe: 404
$ curl -sS -i http://127.0.0.1:5080/api/tramos/00000000-0000-0000-0000-000000000001
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-d8966efad193b8b98ffa85190835606b-712c4fe7e4d9977f-00"}

[rc=0]

### 14. Un verbo que el controlador no tiene: 405
$ curl -sS -i -X DELETE http://127.0.0.1:5080/api/tramos/b0bb602b-beed-4854-94df-f9fc5b8c97a4
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
Server: Kestrel
Allow: GET
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-a234bae7701d2c7bf43d213209de69b0-c92960173b365537-00"}

[rc=0]

### 15. El registro de la API durante los pasos 4 a 14
$ cat /salida/api-n3.3.log (sin las líneas «at …» de la pila)
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (29ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (5ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
      Failed executing DbCommand (3ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
fail: Microsoft.EntityFrameworkCore.Update[10000]
      An exception occurred in the database while saving changes for context type 'Tramos.Infrastructure.Persistence.TramosDbContext'.
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

### 16. Falla provocada (T-N3.1.2): Program.cs sin app.MapControllers()
$ diff -u Program.cs (original) Program.cs (sin MapControllers)
--- /tmp/Program.cs.bak
+++ EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/Program.cs
@@ -23,6 +23,5 @@
 
 app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
 app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails
-app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos
 
 app.Run();
$ dotnet build EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.84
[rc=0]
API escuchando en el puerto 5081
$ curl -sS -i -X POST http://127.0.0.1:5081/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990060","superficie":"Pavimentada","progresivaOrigenKm":60,"progresivaDestinoKm":61}
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-17d535a66931c3a58051a3f22ee545a4-60d2a4c8491d360a-00"}

[rc=0]
$ curl -sS -i http://127.0.0.1:5081/api/tramos/b0bb602b-beed-4854-94df-f9fc5b8c97a4
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7a7a7fd571bde7f9fcb37b94a03d2beb-7532b68b2641f84f-00"}

[rc=0]
Program.cs restaurado
$ dotnet build EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.01
[rc=0]

````

### Corrida del turno 923, paso 30 (el campo nuevo en la API de EJ-N3.3) y el cierre

````text
### 30. El mismo campo nuevo en la API de EJ-N3.3 (que devuelve la entidad), contra su base: la consulta del paso 5
$ dotnet build EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.73
[rc=0]
API escuchando en el puerto 5083
$ curl -sS -i http://127.0.0.1:5083/api/tramos/b0bb602b-beed-4854-94df-f9fc5b8c97a4
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"id":"b0bb602b-beed-4854-94df-f9fc5b8c97a4","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"costoInternoPorKm":1250000,"estaIncompleto":false}

[rc=0]
Tramo.cs restaurado
2026-12-09T04:29:10+00:00
turno 923 cerrado (terminado)
````

### Compilación previa (turno 921)

````text
2026-12-09T04:24:57+00:00
copiado
$ dotnet --version
10.0.403
[rc=0]
$ curl --version
curl 8.5.0 (x86_64-pc-linux-gnu) libcurl/8.5.0 OpenSSL/3.0.13 zlib/1.3 brotli/1.1.0 zstd/1.5.5 libidn2/2.3.7 libpsl/0.21.2 (+libidn2/2.3.7) libssh/0.10.6/openssl/zlib nghttp2/1.59.0 librtmp/2.3 OpenLDAP/2.6.10
Release-Date: 2023-12-06, security patched: 8.5.0-2ubuntu10.16
Protocols: dict file ftp ftps gopher gophers http https imap imaps ldap ldaps mqtt pop3 pop3s rtmp rtsp scp sftp smb smbs smtp smtps telnet tftp
Features: alt-svc AsynchDNS brotli GSS-API HSTS HTTP2 HTTPS-proxy IDN IPv6 Kerberos Largefile libz NTLM PSL SPNEGO SSL threadsafe TLS-SRP UnixSockets zstd
[rc=0]

### EJ-N3.3
$ dotnet build EJ-N3.3-Endpoints-Tramo/EJ-N3.3-Endpoints-Tramo.slnx -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj (in 94 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 4 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 3.07 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj (in 2.93 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj (in 10 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/EJ-N3.3.Tramos.Application.Confirmacion.csproj (in 0.6 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/EJ-N3.3.Tramos.Infrastructure.Confirmacion.csproj (in 15 ms).
  EJ-N3.3.Tramos.Application.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/bin/Debug/net10.0/Tramos.Application.Confirmacion.dll
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Infrastructure.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/bin/Debug/net10.0/Tramos.Infrastructure.Confirmacion.dll
  EJ-N3.3.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:11.45
[rc=0]

### EJ-N3.16
$ dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application.Lectura/EJ-N3.16.Tramos.Application.Lectura.csproj (in 179 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts.Respuestas/EJ-N3.16.Tramos.Contracts.Respuestas.csproj (in 117 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj (in 295 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure.Lectura/EJ-N3.16.Tramos.Infrastructure.Lectura.csproj (in 20 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj (in 5.57 sec).
  7 of 12 projects are up-to-date for restore.
  EJ-N3.3.Tramos.Application.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application.Confirmacion/bin/Debug/net10.0/Tramos.Application.Confirmacion.dll
  EJ-N3.3.Tramos.Contracts -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Contracts.Respuestas -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts.Respuestas/bin/Debug/net10.0/Tramos.Contracts.Respuestas.dll
  EJ-N3.16.Tramos.Application.Lectura -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application.Lectura/bin/Debug/net10.0/Tramos.Application.Lectura.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Infrastructure.Confirmacion -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/bin/Debug/net10.0/Tramos.Infrastructure.Confirmacion.dll
  EJ-N3.16.Tramos.Infrastructure.Lectura -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure.Lectura/bin/Debug/net10.0/Tramos.Infrastructure.Lectura.dll
  EJ-N3.16.Tramos.WebAPI -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.14
[rc=0]
2026-12-09T04:25:20+00:00
turno 921 cerrado (terminado)
````
