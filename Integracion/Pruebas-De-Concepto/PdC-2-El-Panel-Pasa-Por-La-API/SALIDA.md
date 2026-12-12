# PdC-2 · El panel pasa por la API — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 15:52 a 15:55 (hora de Argentina; el contenedor muestra 18:53 UTC), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). `dotnet ef` 10.0.12, el del `.config` de la raíz.
- **Código:** tres ejemplos de la guía 1, tomados por su ruta y sin copiarlos al repositorio: el esqueleto (EJ-N1.11), el ABM sobre la API (EJ-N4.20) y la vista por nivel (EJ-N4.12), cuya API es la de EJ-N3.11 (paso 3.1). `probar.sh` los copia a `/tmp` dentro del contenedor y compila ahí; el repositorio entra de sólo lectura.
- **El sistema:** `compose.yaml` tal cual. La base y el SDK comparten la red: dentro del SDK, la base, la API y el panel están en `127.0.0.1`, así que el panel llama a la API por loopback. Nada se publica en el equipo.
- **Lo único que se sumó a Compose:** un segundo archivo `-f`, fuera del repositorio, con límites de CPU y memoria. No cambia ningún servicio.
- **Las claves:** la de la base, generada al azar en un archivo fuera del clon; las de las cuentas, inventadas por `probar.sh` dentro del contenedor. Ninguna aparece en esta salida: en las órdenes van como `$CLAVE_CUENTAS`, y no se muestran cookies ni tokens.
- **Desde cero:** la base se levantó con el volumen vacío y `down -v` la borró al terminar (0 contenedores y 0 volúmenes `guias-pdc2`).
- **El registro de la API:** cada API corre con `Logging__LogLevel__Microsoft.AspNetCore.Hosting.Diagnostics=Information`, que escribe una línea por pedido terminado, con el método, la dirección y el código. `pedidos` muestra esas líneas sin la duración.
- **Las fallas provocadas** cambian la copia de `/tmp` con `sed`; el `diff` muestra el cambio, y al final `cp` deja la copia como estaba. El repositorio no se toca.

## 2. Resultado, paso por paso

24 comprobaciones, 24 bien. `probar.sh` salió con 0.

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | El panel del esqueleto referencia sólo Contracts | `dotnet list reference`: `EJ-N1.11.Tramos.Contracts`; en su `bin/`, `Tramos.Contracts.dll` y `Tramos.Panel.dll`, nada más |
| 1 | ¿Llama a la API? | ningún `HttpClient` ni dirección de API en su código; sin ninguna API corriendo, `GET /` → 200 |
| 2 | El panel del ABM: qué lleva consigo | `Componentes.dll`, `Tramos.Contracts.dll` y `Tramos.Panel.dll`; ni Application, ni Infrastructure, ni Npgsql; arranca sin cadena de conexión |
| 2.1 | Con la API, el detalle de RN99990020 | el panel muestra `Tramo RN99990020`; la API registra `GET …/api/tramos/8f1c… - 200` |
| 2.2 | La API detenida, el mismo pedido | `No se pudo leer el tramo: el servidor no respondió.`; el código no aparece |
| 2.3 | La API de nuevo | el panel vuelve a mostrar RN99990020; la API registra 2 lecturas en total |
| 3.1 | La API de EJ-N4.12 es la de EJ-N3.11 | Domain, Application, Infrastructure, Contracts y WebAPI, con el prefijo cambiado: 0 líneas distintas |
| 3.2 | Compilar, migrar los dos contextos y sembrar | 0 avisos, 0 errores; `Done.` y `Done.`; 8 filas |
| 3.3 | «consulta» (nivel 1) ingresa por el panel | el panel responde 302 a `/tramos`; la API registra `POST …/api/cuentas/ingreso - 204` |
| 3.4 | El panel intacto: `/tramos/nuevo` | 302 a `/sin-permiso`, y **0 altas llegan a la API**: el panel decidió solo |
| 3.5 | La misma alta, directo a la API, con la misma cookie | 403 |
| 3.6 | Falla provocada en el panel: la página del alta sin su política | el formulario abre (200); al enviarlo, la API registra `POST …/api/tramos - 403` y el panel muestra «sin permiso»; RN99990050 no está en la base |
| 3.7 | Falla provocada en la API: el alta sin su política; el panel, el mismo binario (`c4e2a3485e0b9942`) | la API registra `POST …/api/tramos - 201`; el panel muestra `Tramo RN99990050 guardado.`; RN99990050 está en la base |
| 3.8 | La API detenida | el alta del panel: `La API no respondió. Lo que escribiste no se guardó.`; el ingreso por el panel: 500 |

**Qué separa a un panel que pasa por la API de uno que decide solo.** En 3.4 el panel muestra «sin permiso» sin que ningún pedido llegue a la API: eso lo pasaría también un panel que llama a Application en su mismo proceso. La prueba son 3.6 a 3.8: con un panel que ya no decide, el «sin permiso» aparece sólo cuando la API respondió 403 a ese pedido; con el mismo binario del panel, el resultado cambia a «guardado» cuando cambia sólo la API; y sin la API, el panel no lee, no escribe y no deja ingresar. Un panel que llamara a Application en su proceso daría el mismo resultado en 3.6 y 3.7, y seguiría escribiendo en 3.8.

## 3. Lo que esta corrida no prueba

- **El esqueleto no tiene nada que pase por loopback.** Su panel no llama a la API (paso 1): la mitad «con la API detenida, el panel falla al leer» no tiene qué medir ahí, y se prueba sobre el ABM (EJ-N4.20, paso 2), el código con que sigue ID-1.
- **El ABM no tiene ingreso.** La lectura por la API (paso 2) se prueba sin sesión; el «sin permiso» (paso 3) se prueba sobre EJ-N4.12, que sí la tiene.
- **Un navegador.** `curl` hace de navegador: pide las páginas que el servidor dibuja y envía los formularios con su token. El modo interactivo del panel no se ejerció.
- **El ingreso con la API detenida** responde 500: el endpoint de ingreso del panel no atrapa el error de conexión (el registro del panel muestra la `HttpRequestException`). Se registra como está; no se cambió.
- **El encabezado del detalle sin la API** dice `Tramo desconocido` encima del aviso `No se pudo leer el tramo`. Se registra como está.

## 4. Salida completa

Tal como la escribió `probar.sh`, más las líneas de Compose al crear el contenedor. La línea `An issue was encountered verifying workloads` es un aviso del SDK sin efecto en la corrida.

```text
 Container guias-pdc2-db-1 Running 
 Container guias-pdc2-db-1 Waiting 
 Container guias-pdc2-db-1 Healthy 
 Container guias-pdc2-pruebas-run-2d8872be6abb Creating 
 Container guias-pdc2-pruebas-run-2d8872be6abb Created 

### 0. El entorno y la copia de trabajo
$ dotnet --version
10.0.403
[rc=0]
$ date -u +%Y-%m-%dT%H:%M:%SZ
2026-12-09T18:53:04Z
[rc=0]
$ cd /repo && cp global.json Directory.Packages.props "$T"/ && cp -r .config "$T"/
[rc=0]
$ tar -cf - --exclude=bin --exclude=obj "$I1/src" "$E311/src" "$E412/src" "$E412/sembrar.sql" "$E420/src" "$E420/sembrar.sql" "$PDC/pruebas/Sembrar" | tar -C "$T" -xf -
[rc=0]
$ dotnet tool restore >/dev/null && dotnet ef --version | tail -1
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
10.0.12
[rc=0]
$ dotnet build "$PDC/pruebas/Sembrar" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]

### 1. El esqueleto (EJ-N1.11): qué referencia el panel y si llama a la API
$ dotnet build "$P11" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet list "$P11" reference | tail -n +3
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]
(lo que el panel lleva consigo al compilar: sólo su ensamblado y el de Contracts)
$ dlls "$P11/bin/Debug/net10.0"
Tramos.Contracts.dll Tramos.Panel.dll 
[rc=0]
COMPRUEBA ✓ ensamblados del caso en el panel del esqueleto: «Tramos.Contracts.dll Tramos.Panel.dll»
$ grep -rlE "HttpClient|AddHttpClient|Api:" "$P11" --include=*.cs --include=*.razor --include=*.json | wc -l
0
[rc=1]
(el panel solo, sin ninguna API corriendo)
$ (cd "$P11" && ASPNETCORE_ENVIRONMENT=Development exec dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5181 >/tmp/panel-11.log 2>&1) & PANEL=$!; esperar http://127.0.0.1:5181/
[rc=0]
$ curl -s -o /dev/null -w "API 8080: %{http_code}\n" http://127.0.0.1:8080/capas
API 8080: 000
[rc=7]
$ curl -s -o /dev/null -w "panel /: %{http_code}\n" http://127.0.0.1:5181/
panel /: 200
[rc=0]
COMPRUEBA ✓ el panel del esqueleto responde sin API: «200»
(en el esqueleto el panel no llama a la API: no hay nada que pase por loopback. Esa mitad se prueba en la parte 2)

### 2. El ABM (EJ-N4.20): el panel lee por la API, y sin la API no lee
$ dotnet build "$A20" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet build "$P20" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet list "$P20" reference | tail -n +3
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
[rc=0]
$ dlls "$P20/bin/Debug/net10.0"
Componentes.dll Tramos.Contracts.dll Tramos.Panel.dll 
[rc=0]
COMPRUEBA ✓ ensamblados del caso en el panel del ABM: «Componentes.dll Tramos.Contracts.dll Tramos.Panel.dll»
$ dotnet ef database update --project "$E420/src/EJ-N4.20.Tramos.Infrastructure" --startup-project "$A20" --no-build 2>&1 | tail -1
Done.
[rc=0]
$ $SEMBRAR "$E420/sembrar.sql"
sembrar.sql: 29 filas insertadas
[rc=0]
$ arrancar_api20
[rc=0]
(el panel, sin cadena de conexión: sólo la dirección de la API)
$ (cd "$P20" && Api__BaseUrl=http://127.0.0.1:5080/ exec dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5081 >/tmp/panel-abm.log 2>&1) & PANEL=$!; esperar http://127.0.0.1:5081/
[rc=0]

### 2.1 Con la API: el detalle del tramo
$ curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"
<h1>Tramo <em>RN99990020</em></h1>
[rc=0]
COMPRUEBA ✓ el panel muestra el tramo que leyó la API: «<h1>Tramo <em>RN99990020</em></h1>»
$ pedidos "$API_LOG" GET "/api/tramos/$ID"
GET http://127.0.0.1:5080/api/tramos/8f1c2a3e-0000-4000-8000-000000000020 - 200
[rc=0]
COMPRUEBA ✓ lo que la API respondió al panel: «GET http://127.0.0.1:5080/api/tramos/8f1c2a3e-0000-4000-8000-000000000020 - 200»

### 2.2 La API detenida: el mismo pedido al panel
$ parar "$API"; curl -s -o /dev/null -w "API 5080: %{http_code}\n" http://127.0.0.1:5080/capas
API 5080: 000
[rc=7]
$ curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"
<h1>Tramo <em>desconocido</em></h1>
No se pudo leer el tramo: el servidor no respondió.
[rc=0]
COMPRUEBA ✓ sin la API, el panel no puede leer: «1»
COMPRUEBA ✓ sin la API, el código del tramo no aparece: «0»

### 2.3 La API de nuevo: vuelve a leer
$ arrancar_api20
[rc=0]
$ curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"
<h1>Tramo <em>RN99990020</em></h1>
[rc=0]
COMPRUEBA ✓ con la API de vuelta, el panel lee otra vez: «<h1>Tramo <em>RN99990020</em></h1>»
COMPRUEBA ✓ lecturas del tramo que llegaron a la API en total: «2»

### 3. El «sin permiso» (EJ-N4.12): la misma operación por el panel y por la API, con una cuenta de nivel 1

### 3.1 La API de EJ-N4.12 es la de EJ-N3.11: las capas, salvo el panel, comparadas con el prefijo cambiado
$ for capa in Domain Application Infrastructure Contracts WebAPI; do diff -r /tmp/cmp/EJ-N4.12.Tramos.$capa "$E412/src/EJ-N4.12.Tramos.$capa" || echo "difiere: $capa"; done | wc -l
0
[rc=0]
COMPRUEBA ✓ líneas distintas entre la API de EJ-N3.11 y la de EJ-N4.12: «0»

### 3.2 Compilar, migrar y sembrar
$ dotnet build "$A12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet build "$P12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ dotnet list "$P12" reference | tail -n +3
../EJ-N4.12.Tramos.Contracts/EJ-N4.12.Tramos.Contracts.csproj
[rc=0]
$ dlls "$P12/bin/Debug/net10.0"
Tramos.Contracts.dll Tramos.Panel.dll 
[rc=0]
COMPRUEBA ✓ ensamblados del caso en el panel de EJ-N4.12: «Tramos.Contracts.dll Tramos.Panel.dll»
$ dotnet ef database update --context TramosDbContext --project "$E412/src/EJ-N4.12.Tramos.Infrastructure" --startup-project "$A12" --no-build 2>&1 | tail -1
Done.
[rc=0]
$ dotnet ef database update --context CuentasDbContext --project "$E412/src/EJ-N4.12.Tramos.Infrastructure" --startup-project "$A12" --no-build 2>&1 | tail -1
Done.
[rc=0]
$ $SEMBRAR "$E412/sembrar.sql"
sembrar.sql: 8 filas insertadas
[rc=0]
$ arrancar_api12
[rc=0]
$ arrancar_panel12
[rc=0]

### 3.3 «consulta» (nivel 1) ingresa por el panel: el panel le pasa la clave a la API
$ TK=$(token consulta.txt http://127.0.0.1:5256/ingreso); curl -s -i -b consulta.txt -c consulta.txt --data-urlencode "__RequestVerificationToken=$TK" -d usuario=consulta --data-urlencode "clave=$CLAVE_CUENTAS" -d returnUrl=/tramos http://127.0.0.1:5256/cuenta/ingreso | grep -E "^(HTTP|Location)" | tr -d "\r"
HTTP/1.1 302 Found
Location: /tramos
[rc=0]
$ pedidos "$API_LOG" POST /api/cuentas/ingreso
POST http://127.0.0.1:5071/api/cuentas/ingreso - 204
[rc=0]
COMPRUEBA ✓ lo que la API respondió al ingreso: «POST http://127.0.0.1:5071/api/cuentas/ingreso - 204»

### 3.4 El panel intacto: el «sin permiso» de la página lo decide el panel, sin preguntarle a la API
$ curl -s -i -b consulta.txt http://127.0.0.1:5256/tramos/nuevo | grep -E "^(HTTP|Location)" | tr -d "\r"
HTTP/1.1 302 Found
Location: http://127.0.0.1:5256/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
[rc=0]
$ cuantos "$API_LOG" POST /api/tramos
0
[rc=1]
COMPRUEBA ✓ altas que llegaron a la API cuando el panel decidió solo: «0»
(esto lo pasaría también un panel que llama a Application en el mismo proceso: refleja la regla, no prueba quién la aplica)

### 3.5 La misma operación, directo a la API, con la misma cookie
$ curl -s -o /dev/null -w "%{http_code}" -b consulta.txt -X POST -H "Content-Type: application/json" -d "{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}" http://127.0.0.1:5071/api/tramos
403
[rc=0]
COMPRUEBA ✓ la API, directo, a la misma cuenta: «403»

### 3.6 Falla provocada en el panel: la página del alta sin su política. El panel ya no decide; la API sí
$ cp "$P12/Components/Pages/AltaDeTramo.razor" /tmp/A.orig && sed -i "/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d" "$P12/Components/Pages/AltaDeTramo.razor" && diff /tmp/A.orig "$P12/Components/Pages/AltaDeTramo.razor"
2d1
< @attribute [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet build "$P12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16
c4e2a3485e0b9942
[rc=0]
$ arrancar_panel12
[rc=0]
$ curl -s -o /dev/null -w "%{http_code}\n" -b consulta.txt http://127.0.0.1:5256/tramos/nuevo
200
[rc=0]
$ alta RN99990050
id="sin-permiso" role="alert">
[rc=0]
COMPRUEBA ✓ lo que dibuja el panel: «id="sin-permiso" role="alert">»
$ pedidos "$API_LOG" POST /api/tramos | tail -1
POST http://127.0.0.1:5071/api/tramos - 403
[rc=0]
COMPRUEBA ✓ lo que la API le respondió al panel: «POST http://127.0.0.1:5071/api/tramos - 403»
COMPRUEBA ✓ altas del panel que llegaron a la API: «1»
$ en_la_api
"codigo":"RN99990020" "codigo":"RN99990030"
[rc=0]
COMPRUEBA ✓ RN99990050 no está en la base: «0»

### 3.7 Falla provocada en la API: el alta sin su política. El panel es el mismo binario; sólo cambia la API
$ cp "$A12/Controllers/TramosController.cs" /tmp/C.orig && sed -i "/\[Authorize(Policy = Politicas.AltaYModificacion)\]/d" "$A12/Controllers/TramosController.cs" && diff /tmp/C.orig "$A12/Controllers/TramosController.cs"
39d38
<     [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
$ dotnet build "$A12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"
    0 Warning(s)
    0 Error(s)
[rc=0]
$ arrancar_api12
[rc=0]
$ sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16
c4e2a3485e0b9942
[rc=0]
COMPRUEBA ✓ el panel no cambió: «c4e2a3485e0b9942»
$ alta RN99990050
id="acuse" role="status">Tramo RN99990050 guardado.
[rc=0]
COMPRUEBA ✓ lo que dibuja el panel: «id="acuse" role="status">Tramo RN99990050 guardado.»
$ pedidos "$API_LOG" POST /api/tramos | tail -1
POST http://127.0.0.1:5071/api/tramos - 201
[rc=0]
COMPRUEBA ✓ lo que la API le respondió al panel: «POST http://127.0.0.1:5071/api/tramos - 201»
COMPRUEBA ✓ altas del panel que llegaron a la API: «1»
$ en_la_api
"codigo":"RN99990020" "codigo":"RN99990030" "codigo":"RN99990050"
[rc=0]
COMPRUEBA ✓ RN99990050 está en la base: «1»

### 3.8 La API detenida: el panel no puede ingresar ni dar de alta
$ parar "$API"; curl -s -o /dev/null -w "API 5071: %{http_code}\n" http://127.0.0.1:5071/capas
API 5071: 000
[rc=7]
$ alta RN99990060
id="rechazo" role="alert">La API no respondió. Lo que escribiste no se guardó.
[rc=0]
COMPRUEBA ✓ sin la API, el alta del panel no se guarda: «id="rechazo" role="alert">La API no respondió. Lo que escribiste no se guardó.»
$ TK=$(token carga.txt http://127.0.0.1:5256/ingreso); curl -s -o /dev/null -w "ingreso por el panel: %{http_code}\n" -b carga.txt -c carga.txt --data-urlencode "__RequestVerificationToken=$TK" -d usuario=carga --data-urlencode "clave=$CLAVE_CUENTAS" -d returnUrl=/tramos http://127.0.0.1:5256/cuenta/ingreso
ingreso por el panel: 500
[rc=0]
$ grep -c "HttpRequestException" /tmp/panel-permisos.log
5
[rc=0]
$ cp /tmp/A.orig "$P12/Components/Pages/AltaDeTramo.razor" && cp /tmp/C.orig "$A12/Controllers/TramosController.cs" && echo "copia restaurada"
copia restaurada
[rc=0]

### 4. Recuento
comprobaciones: 24 bien, 0 mal
```

## 5. Cómo se reproduce

Desde esta carpeta, con un archivo de variables **fuera del repositorio** (por ejemplo `../../../../pdc2.env`) que traiga `POSTGRES_PASSWORD=<una clave>` y `UID_GID=<tu uid>:<tu gid>` (lo que da `echo "$(id -u):$(id -g)"`):

```bash
docker compose --env-file ../../../../pdc2.env up -d --wait db
docker compose --env-file ../../../../pdc2.env run --rm pruebas
docker compose --env-file ../../../../pdc2.env down -v
```

La primera corrida baja los paquetes de NuGet y `dotnet ef`; tarda unos minutos.
