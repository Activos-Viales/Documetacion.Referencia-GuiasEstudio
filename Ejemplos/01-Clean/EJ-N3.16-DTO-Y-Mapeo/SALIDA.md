# EJ-N3.16 · Salida

## Qué se corrió

- **Qué:** la API del tramo con su contrato de salida (`TramoResponse`): el alta, la consulta por Id con el mapeo a mano y la lista de una ruta con proyección, contra PostgreSQL; la prueba del contrato en verde; y la falla provocada que pide el tema: la misma prueba en rojo cuando la consulta devuelve la entidad, en rojo otra vez con un campo nuevo en la entidad, y en verde con el DTO aunque el campo nuevo siga ahí.
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` → 10.0.403).
- **Base:** `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, con `--tmpfs`: sin volumen y sin puerto publicado.
- **Turnos:** 921 (compilación previa), 922 (PostGIS) y 923 (SDK). Perfil `prioritario`, 2 CPU, 4 GB.
- **Fecha:** 2026-12-09, de 04:27:34 a 04:29:10 UTC (turno 923).
- **Bases:** `ej_n3_16` para la API (vacía, la migración `20261209040558_Inicial` de EJ-N2.7 con `dotnet ef database update` y la siembra del `recorrido` de EJ-N2.7); `ej_n3_16_pruebas` para las pruebas, que la borran, la migran y siembran la zona 9 y la ruta RI0009 en cada corrida.
- Es la misma corrida que la de `../EJ-N3.3-Endpoints-Tramo/SALIDA.md` (pasos 1 a 16 y 30); aquí van el build (paso 1) y los pasos 17 a 29.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | build de la solución (con las pruebas) | 0 avisos, 0 errores |
| 19 | `POST` RN99990040 | **201**, `Location`, sin cuerpo (como EJ-N3.3) |
| 20 | `GET` de esa ubicación | **200** con 5 campos: `id`, `codigo` (texto), `superficie` (`"Pavimentada"`), `progresivaOrigenKm`, `progresivaDestinoKm` |
| 21 | `GET /api/tramos?ruta=RN9999` | **200**, los 3 tramos de la ruta, ordenados por progresiva de origen |
| 22 | `?ruta=RH0001` | **200**, `[]` |
| 23 | sin `ruta` | **400**, `errors.ruta` |
| 24 | Id inexistente | **404** |
| 25 | el SQL en el registro | la consulta por Id lee **las 6 columnas** de la tabla, `RutaCodigo` incluida (se arma la entidad y después `TramoDto.From`); la lista lee **sólo 5**, sin `RutaCodigo` (la proyección) |
| 26 | `dotnet test` | **2 de 2 en verde** |
| 27 | **falla provocada:** la consulta por Id devuelve la entidad | **1 de 2 en rojo**: `Extra (2): < "estaIncompleto", "longitudKm" >` |
| 28 | **falla provocada:** además, un campo nuevo en `Tramo` (`CostoInternoPorKm`, en una copia) | **1 de 2 en rojo**: `Extra (3): < "costoInternoPorKm", "estaIncompleto", "longitudKm" >` |
| 29 | el controlador con DTO otra vez, con el campo nuevo todavía en `Tramo` | **2 de 2 en verde**: el campo nuevo no llega |

## Lo que sirve a quien escribe

- **Dónde vive cada modelo, medido:** `AltaDeTramoRequest` (Contracts, de EJ-N3.3) → `AltaDeTramoCommand` (Application, EJ-N1.13) → `Tramo` (Domain, EJ-N1.12) → `TramoDto` (Application, este ejemplo) → `TramoResponse` (Contracts, este ejemplo). El controlador hace las dos traducciones de los bordes (`ACommand` y `AResponse`), y Application la del medio (`TramoDto.From`).
- **Las dos formas recomendadas, en el mismo ejemplo:** a mano (`TramoDto.From` y `AResponse`) y proyectando (`ConsultaDeTramos`). La proyección no carga la entidad: el SQL del paso 25 no pide `RutaCodigo`.
- **El código en la proyección:** `t.Codigo.Valor` es una propiedad de un objeto de valor con conversión; el SQL del paso 25 pide sólo la columna `Codigo`, y la respuesta del paso 21 trae el texto, sin error. Que `.Valor` se arme en memoria se deduce de ese SQL, que no lo nombra (SIN VERIFICAR en la documentación). Medido con EF Core 10.0.12 y Npgsql 10.0.3.
- **El paso 27 es EJ-N3.3:** su consulta devuelve la entidad. La prueba lo detecta por los **nombres** que sobran.
- **Lo que la prueba no ve:** compara nombres, no formas. Con la entidad, `codigo` pasa a ser un objeto y `superficie` un número, y esos dos cambios no los marca: la prueba falla por `longitudKm` y `estaIncompleto`. Una respuesta con los mismos nombres y otro tipo pasaría. Para la forma hace falta comparar el documento entero, o el contrato OpenAPI (U-N3.2, EJ-N3.6).
- **«¿Qué llega al cliente si agrego una columna a la tabla?»** (guía de T-N3.1.5): con la entidad, llega (pasos 28 de aquí y 30 de EJ-N3.3); con el DTO, no (paso 29). El campo nuevo de la prueba es una propiedad calculada, sin columna: así EF Core no la mapea y no hace falta otra migración.
- **El generador (variante opcional) no se construyó.** `Riok.Mapperly` 4.3.1 está en el `Directory.Packages.props` de la raíz y queda sin usar.
- Las pruebas levantan la API dentro del proceso con `WebApplicationFactory` (`Microsoft.AspNetCore.Mvc.Testing` 10.0.11, el de la raíz): es la herramienta de U-N5.3 (guía 2). En las pruebas el SQL se silencia con `Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command=Warning`.

## Cómo se reproduce

Los tres contenedores y sus argumentos están en `../EJ-N3.3-Endpoints-Tramo/SALIDA.md` («Cómo se reproduce»): es la misma corrida. El guion del turno 923, tal cual (los pasos 2 a 16 y 30 son de EJ-N3.3):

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

## Salida completa

### Corrida del turno 923: arranque y paso 1 (build)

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

````

### Corrida del turno 923, pasos 17 a 29

````text
### 17. La base de EJ-N3.16 (ej_n3_16), preparada igual
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

Restore was successful.
[rc=0]
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- crear-base-vacia

== Crear la base del ejemplo, vacía
SQL> CREATE DATABASE "ej_n3_16"
   Base «ej_n3_16» creada. No tiene ninguna tabla: el esquema lo trae la migración.
[rc=0]
$ dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build > /salida/update-ej_n3_16.txt
[rc=0]
Done.
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido > /salida/recorrido-ej_n3_16.txt
[rc=0]
== 1. Siembra mínima: dos zonas y tres rutas (el tramo necesita que su ruta exista: clave foránea)
   SaveChangesAsync: 5 filas
== 2. Alta de un tramo con el caso de uso de EJ-N1.13 (sin cambios) y el repositorio de Infrastructure
   Tramos en la base: 2

### 18. La API de EJ-N3.16, en http://127.0.0.1:5082
$ ( cd EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0 && exec dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5082 ) > /salida/api-n3.16.log &
API escuchando en el puerto 5082

### 19. El alta, igual que en EJ-N3.3
$ curl -sS -i -X POST http://127.0.0.1:5082/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Server: Kestrel
Location: http://127.0.0.1:5082/api/tramos/7101d74d-a484-4bee-b8f7-3ab3e906c5ab


[rc=0]

### 20. La consulta por Id: 200 con TramoResponse (mapeo a mano: TramoDto.From en Application, AResponse en el controlador)
$ curl -sS -i http://127.0.0.1:5082/api/tramos/7101d74d-a484-4bee-b8f7-3ab3e906c5ab
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"id":"7101d74d-a484-4bee-b8f7-3ab3e906c5ab","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}

[rc=0]

### 21. Los tramos de la ruta RN9999: proyección en la consulta
$ curl -sS -i http://127.0.0.1:5082/api/tramos?ruta=RN9999
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

[{"id":"607bbc1a-8103-4226-a196-3db91da9db72","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"4bad778f-d7c9-4d77-b866-c1581d836789","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"7101d74d-a484-4bee-b8f7-3ab3e906c5ab","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]

[rc=0]

### 22. Una ruta sin tramos: lista vacía
$ curl -sS -i http://127.0.0.1:5082/api/tramos?ruta=RH0001
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

[]

[rc=0]

### 23. Sin la ruta: 400
$ curl -sS -i http://127.0.0.1:5082/api/tramos
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-a3e40d11e49c5d05025c418d88cc9fc4-a4025be93526f8b5-00"}

[rc=0]

### 24. Un Id que no existe: 404
$ curl -sS -i http://127.0.0.1:5082/api/tramos/00000000-0000-0000-0000-000000000001
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-bd1d7c051d2f01e52a10e061dd2e1776-b5c4335a7b31029c-00"}

[rc=0]

### 25. El registro de la API: el SQL de la consulta por Id (la entidad entera) y el de la lista (sólo las columnas del modelo de lectura)
$ cat /salida/api-n3.16.log (sin las líneas «at …» de la pila)
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5082'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5082
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (26ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (8ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@ruta='?'], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      WHERE t."RutaCodigo" = @ruta
      ORDER BY t."ProgresivaOrigenKm"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@ruta='?'], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      WHERE t."RutaCodigo" = @ruta
      ORDER BY t."ProgresivaOrigenKm"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

### 26. La compuerta del contrato: las pruebas de EJ-N3.16 (base ej_n3_16_pruebas, que la prueba borra, migra y siembra)
$ env Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command=Warning dotnet test EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx --no-build --logger "console;verbosity=detailed"
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
GET http://localhost/api/tramos/4bfc6c5b-7996-45b3-9686-69f5777d27cd → {"id":"4bfc6c5b-7996-45b3-9686-69f5777d27cd","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200}

GET /api/tramos?ruta=RI0009 → [{"id":"4bfc6c5b-7996-45b3-9686-69f5777d27cd","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"40f9a2cb-83f9-4b83-b5f6-398cad005e9d","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]

NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consulta_por_id_publica_solo_los_campos_decididos [502 ms]
  Standard Output Messages:
 GET http://localhost/api/tramos/4bfc6c5b-7996-45b3-9686-69f5777d27cd → {"id":"4bfc6c5b-7996-45b3-9686-69f5777d27cd","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200}


  Passed La_lista_de_la_ruta_publica_solo_los_campos_decididos [48 ms]
  Standard Output Messages:
 GET /api/tramos?ruta=RI0009 → [{"id":"4bfc6c5b-7996-45b3-9686-69f5777d27cd","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"40f9a2cb-83f9-4b83-b5f6-398cad005e9d","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 2.6974 Seconds
[rc=0]

### 27. Falla provocada (T-N3.1.5): la consulta por Id devuelve la entidad, como en EJ-N3.3
$ diff -u TramosController.cs (con DTO) TramosController.cs (con la entidad)
--- /tmp/Controlador.bak
+++ EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
@@ -57,8 +57,8 @@
     [HttpGet("{id:guid}")]
     public async Task<ActionResult<TramoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
     {
-        var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
-        return tramo is null ? NotFound() : Ok(AResponse(tramo));
+        var tramo = await HttpContext.RequestServices.GetRequiredService<ITramoRepository>().GetByIdAsync(id, ct);
+        return tramo is null ? NotFound() : Ok(tramo);
     }
 
     /// <summary>GET /api/tramos?ruta=RN9999: los tramos de una ruta, proyectados en la consulta.</summary>
$ dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.69
[rc=0]
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
GET http://localhost/api/tramos/6f887352-683c-414b-ac6d-7ecdbfc580ee → {"id":"6f887352-683c-414b-ac6d-7ecdbfc580ee","codigo":{"valor":"RI00090010","ruta":"RI0009"},"superficie":1,"progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200,"longitudKm":4.200,"estaIncompleto":false}

GET /api/tramos?ruta=RI0009 → [{"id":"6f887352-683c-414b-ac6d-7ecdbfc580ee","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"fdc496b0-e6ea-4dcf-86f5-b5be663ebff3","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]

NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_consulta_por_id_publica_solo_los_campos_decididos [528 ms]
  Error Message:
     La respuesta publica: id, codigo, superficie, progresivaOrigenKm, progresivaDestinoKm, longitudKm, estaIncompleto
Assert.That(Campos(json), Is.EquivalentTo(CamposDecididos))
  Expected: equivalent to < "id", "codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm" >
  But was:  < "id", "codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm", "longitudKm", "estaIncompleto" >
  Extra (2): < "estaIncompleto", "longitudKm" >

  Stack Trace:
     at Tramos.WebAPI.Tests.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos() in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/ContratoDelTramoTests.cs:line 65
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos() in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/ContratoDelTramoTests.cs:line 65


  Standard Output Messages:
 GET http://localhost/api/tramos/6f887352-683c-414b-ac6d-7ecdbfc580ee → {"id":"6f887352-683c-414b-ac6d-7ecdbfc580ee","codigo":{"valor":"RI00090010","ruta":"RI0009"},"superficie":1,"progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200,"longitudKm":4.200,"estaIncompleto":false}


  Passed La_lista_de_la_ruta_publica_solo_los_campos_decididos [49 ms]
  Standard Output Messages:
 GET /api/tramos?ruta=RI0009 → [{"id":"6f887352-683c-414b-ac6d-7ecdbfc580ee","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"fdc496b0-e6ea-4dcf-86f5-b5be663ebff3","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]



Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 2.3150 Seconds
[rc=1]

### 28. Falla provocada: un campo nuevo en la entidad (un costo interno), con la consulta que devuelve la entidad
$ diff -u Tramo.cs (EJ-N1.12) Tramo.cs (con el campo nuevo)
--- /tmp/Tramo.bak
+++ EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs
@@ -24,6 +24,7 @@
     public decimal ProgresivaDestinoKm { get; private set; }
 
     public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
+    public decimal CostoInternoPorKm => 1_250_000m; // campo nuevo: un costo interno (ILUSTRATIVO)
 
     public bool EstaIncompleto => Codigo is null;
 
$ dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.68
[rc=0]
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
GET http://localhost/api/tramos/e7155f8a-8f5f-4b6f-8577-67df4cac4d2e → {"id":"e7155f8a-8f5f-4b6f-8577-67df4cac4d2e","codigo":{"valor":"RI00090010","ruta":"RI0009"},"superficie":1,"progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200,"longitudKm":4.200,"costoInternoPorKm":1250000,"estaIncompleto":false}

GET /api/tramos?ruta=RI0009 → [{"id":"e7155f8a-8f5f-4b6f-8577-67df4cac4d2e","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"e6fc2c89-bc4f-4dfe-befe-6399be6db667","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]

NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_consulta_por_id_publica_solo_los_campos_decididos [548 ms]
  Error Message:
     La respuesta publica: id, codigo, superficie, progresivaOrigenKm, progresivaDestinoKm, longitudKm, costoInternoPorKm, estaIncompleto
Assert.That(Campos(json), Is.EquivalentTo(CamposDecididos))
  Expected: equivalent to < "id", "codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm" >
  But was:  < "id", "codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm", "longitudKm", "costoInternoPorKm", "estaIncompleto" >
  Extra (3): < "costoInternoPorKm", "estaIncompleto", "longitudKm" >

  Stack Trace:
     at Tramos.WebAPI.Tests.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos() in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/ContratoDelTramoTests.cs:line 65
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos() in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/ContratoDelTramoTests.cs:line 65


  Standard Output Messages:
 GET http://localhost/api/tramos/e7155f8a-8f5f-4b6f-8577-67df4cac4d2e → {"id":"e7155f8a-8f5f-4b6f-8577-67df4cac4d2e","codigo":{"valor":"RI00090010","ruta":"RI0009"},"superficie":1,"progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200,"longitudKm":4.200,"costoInternoPorKm":1250000,"estaIncompleto":false}


  Passed La_lista_de_la_ruta_publica_solo_los_campos_decididos [59 ms]
  Standard Output Messages:
 GET /api/tramos?ruta=RI0009 → [{"id":"e7155f8a-8f5f-4b6f-8577-67df4cac4d2e","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"e6fc2c89-bc4f-4dfe-befe-6399be6db667","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]



Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 2.9787 Seconds
[rc=1]

### 29. El mismo campo nuevo, con el controlador de EJ-N3.16 (DTO) restaurado
TramosController.cs restaurado; Tramo.cs sigue con el campo nuevo
$ dotnet build EJ-N3.16-DTO-Y-Mapeo/EJ-N3.16-DTO-Y-Mapeo.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.69
[rc=0]
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
GET http://localhost/api/tramos/0d5e4bcf-4821-4d9c-aef4-98c57214e321 → {"id":"0d5e4bcf-4821-4d9c-aef4-98c57214e321","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200}

GET /api/tramos?ruta=RI0009 → [{"id":"0d5e4bcf-4821-4d9c-aef4-98c57214e321","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"282869d1-f26d-473b-98cd-d3e1a58202d3","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]

NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consulta_por_id_publica_solo_los_campos_decididos [607 ms]
  Standard Output Messages:
 GET http://localhost/api/tramos/0d5e4bcf-4821-4d9c-aef4-98c57214e321 → {"id":"0d5e4bcf-4821-4d9c-aef4-98c57214e321","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200}


  Passed La_lista_de_la_ruta_publica_solo_los_campos_decididos [74 ms]
  Standard Output Messages:
 GET /api/tramos?ruta=RI0009 → [{"id":"0d5e4bcf-4821-4d9c-aef4-98c57214e321","codigo":"RI00090010","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":4.200},{"id":"282869d1-f26d-473b-98cd-d3e1a58202d3","codigo":"RI00090020","superficie":"NoPavimentada","progresivaOrigenKm":4.200,"progresivaDestinoKm":9.000}]



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 2.4621 Seconds
[rc=0]

````

### Cierre de la corrida

````text
2026-12-09T04:29:10+00:00
turno 923 cerrado (terminado)
````
