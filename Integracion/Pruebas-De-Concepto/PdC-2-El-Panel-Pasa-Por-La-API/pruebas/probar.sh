#!/bin/bash
# probar.sh · PdC-2, el panel pasa por la API. Corre dentro del contenedor del SDK (compose.yaml de esta carpeta), con
# la base en localhost:5432 y el repositorio en /repo, de sólo lectura. Copia a /tmp lo que usa, sin bin/ ni obj/, y
# compila ahí: el repositorio no se toca. Las fallas provocadas cambian la copia, nunca el repositorio.
#
# Tres partes, cada una sobre el código de un ejemplo, por su ruta:
#   1. el esqueleto (EJ-N1.11): el panel no referencia las capas y no llama a la API;
#   2. el ABM (EJ-N4.20): el panel lee por la API; con la API detenida, no puede leer;
#   3. el «sin permiso» (EJ-N4.12, con la API de EJ-N3.11): la misma operación por el panel y por la API, con una cuenta
#      de nivel 1; y la prueba que separa a un panel que pasa por la API de uno que decide solo.
# Cada «$ …» es la orden tal como la correría el lector; [rc=…] es su código de salida. «COMPRUEBA» compara lo obtenido
# con lo esperado; al final, el recuento. Sale con 1 si alguna comprobación falla.
set -uo pipefail

PDC=Integracion/Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API
I1=Ejemplos/01-Clean/EJ-N1.11-Esqueleto
E311=Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel
E412=Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso
E420=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
T=/tmp/repo
BIEN=0 MAL=0

# Las claves se inventan aquí, en cada corrida; no se escriben en ningún archivo ni se muestran.
: "${POSTGRES_PASSWORD:?falta POSTGRES_PASSWORD}"
CLAVE_ADMIN="Ad-$(head -c 9 /dev/urandom | od -An -tx1 | tr -d ' \n')-9x"
CLAVE_CUENTAS="Cu-$(head -c 9 /dev/urandom | od -An -tx1 | tr -d ' \n')-7y"
base(){ echo "Host=localhost;Port=5432;Database=$1;Username=postgres;Password=$POSTGRES_PASSWORD"; }

paso(){ echo; echo "### $*"; }
c(){ echo "\$ $1"; eval "$1"; echo "[rc=$?]"; }               # muestra la orden y la corre
cv(){ # <variable> <orden>: como c, y además guarda la salida en la variable (para compararla sin repetir el pedido)
  local _o _r; echo "\$ $2"; _o=$(eval "$2"); _r=$?; [ -n "$_o" ] && printf '%s\n' "$_o"; echo "[rc=$_r]"
  printf -v "$1" '%s' "$_o"; }
nota(){ echo "($*)"; }
comprueba(){ # <qué> <obtenido> <esperado>
  if [ "$2" = "$3" ]; then BIEN=$((BIEN+1)); echo "COMPRUEBA ✓ $1: «$2»"
  else MAL=$((MAL+1)); echo "COMPRUEBA ✗ $1: obtuve «$2», esperaba «$3»"; fi; }
esperar(){ # <url>: hasta que contesta algo (60 s como máximo)
  for _ in $(seq 120); do [ "$(curl -s -o /dev/null -w '%{http_code}' "$1")" != 000 ] && return 0; sleep 0.5; done
  echo "(no contestó: $1)"; return 1; }
parar(){ kill "$1" 2>/dev/null; wait "$1" 2>/dev/null; return 0; }
token(){ # <cookies> <url>: el token antifalsificación del formulario de la página
  curl -s -b "$1" -c "$1" "$2" | grep -oE '<input[^>]*__RequestVerificationToken[^>]*>' | head -1 \
    | sed -E 's/.*value="([^"]*)".*/\1/'; }
pedidos(){ # <registro> <método> <ruta>: los pedidos que la API terminó, con su código (sin la duración)
  sleep 0.5   # el registro de la consola se escribe en segundo plano
  grep -oE "Request finished HTTP/1.1 $2 http://127.0.0.1:[0-9]+$3 - [0-9]{3}" "$1" | sed -E 's/^Request finished HTTP\/1.1 //'; }
cuantos(){ pedidos "$@" | wc -l; }
dlls(){ ls "$1" | grep -E '^(Tramos\..*|Componentes|Npgsql.*|Microsoft\.EntityFrameworkCore.*)\.dll$' | tr '\n' ' '; echo; }

paso "0. El entorno y la copia de trabajo"
c 'dotnet --version'
c 'date -u +%Y-%m-%dT%H:%M:%SZ'
mkdir -p "$T" /tmp/claves
c 'cd /repo && cp global.json Directory.Packages.props "$T"/ && cp -r .config "$T"/'
c 'tar -cf - --exclude=bin --exclude=obj "$I1/src" "$E311/src" "$E412/src" "$E412/sembrar.sql" "$E420/src" "$E420/sembrar.sql" "$PDC/pruebas/Sembrar" | tar -C "$T" -xf -'
cd "$T" || exit 1
c 'dotnet tool restore >/dev/null && dotnet ef --version | tail -1'
c 'dotnet build "$PDC/pruebas/Sembrar" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
SEMBRAR="dotnet $T/$PDC/pruebas/Sembrar/bin/Debug/net10.0/Sembrar.dll"

# ---------------------------------------------------------------------------------------------------------------------
paso "1. El esqueleto (EJ-N1.11): qué referencia el panel y si llama a la API"
P11=$I1/src/EJ-N1.11.Tramos.Panel
c 'dotnet build "$P11" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'dotnet list "$P11" reference | tail -n +3'
nota "lo que el panel lleva consigo al compilar: sólo su ensamblado y el de Contracts"
c 'dlls "$P11/bin/Debug/net10.0"'
comprueba "ensamblados del caso en el panel del esqueleto" "$(dlls "$P11/bin/Debug/net10.0" | xargs)" "Tramos.Contracts.dll Tramos.Panel.dll"
c 'grep -rlE "HttpClient|AddHttpClient|Api:" "$P11" --include=*.cs --include=*.razor --include=*.json | wc -l'
nota "el panel solo, sin ninguna API corriendo"
c '(cd "$P11" && ASPNETCORE_ENVIRONMENT=Development exec dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5181 >/tmp/panel-11.log 2>&1) & PANEL=$!; esperar http://127.0.0.1:5181/'
c 'curl -s -o /dev/null -w "API 8080: %{http_code}\n" http://127.0.0.1:8080/capas'
R=$(curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:5181/)
c 'curl -s -o /dev/null -w "panel /: %{http_code}\n" http://127.0.0.1:5181/'
comprueba "el panel del esqueleto responde sin API" "$R" "200"
nota "en el esqueleto el panel no llama a la API: no hay nada que pase por loopback. Esa mitad se prueba en la parte 2"
parar "$PANEL"

# ---------------------------------------------------------------------------------------------------------------------
paso "2. El ABM (EJ-N4.20): el panel lee por la API, y sin la API no lee"
A20=$E420/src/EJ-N4.20.Tramos.WebAPI
P20=$E420/src/EJ-N4.20.Tramos.Panel
c 'dotnet build "$A20" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'dotnet build "$P20" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'dotnet list "$P20" reference | tail -n +3'
c 'dlls "$P20/bin/Debug/net10.0"'
comprueba "ensamblados del caso en el panel del ABM" "$(dlls "$P20/bin/Debug/net10.0" | xargs)" "Componentes.dll Tramos.Contracts.dll Tramos.Panel.dll"
export ConnectionStrings__Tramos; ConnectionStrings__Tramos=$(base tramos_abm)
c 'dotnet ef database update --project "$E420/src/EJ-N4.20.Tramos.Infrastructure" --startup-project "$A20" --no-build 2>&1 | tail -1'
c '$SEMBRAR "$E420/sembrar.sql"'
API_LOG=/tmp/api-abm.log
arrancar_api20(){ (cd "$A20" && exec env ConnectionStrings__Tramos="$(base tramos_abm)" \
    "Logging__LogLevel__Microsoft.AspNetCore.Hosting.Diagnostics=Information" \
    dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://127.0.0.1:5080 >>"$API_LOG" 2>&1) & API=$!; esperar http://127.0.0.1:5080/capas; }
unset ConnectionStrings__Tramos
c 'arrancar_api20'
nota "el panel, sin cadena de conexión: sólo la dirección de la API"
c '(cd "$P20" && Api__BaseUrl=http://127.0.0.1:5080/ exec dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5081 >/tmp/panel-abm.log 2>&1) & PANEL=$!; esperar http://127.0.0.1:5081/'
ID=8f1c2a3e-0000-4000-8000-000000000020
paso "2.1 Con la API: el detalle del tramo"
cv RES 'curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"'
comprueba "el panel muestra el tramo que leyó la API" "$RES" "<h1>Tramo <em>RN99990020</em></h1>"
cv RES 'pedidos "$API_LOG" GET "/api/tramos/$ID"'
comprueba "lo que la API respondió al panel" "$RES" "GET http://127.0.0.1:5080/api/tramos/$ID - 200"
paso "2.2 La API detenida: el mismo pedido al panel"
c 'parar "$API"; curl -s -o /dev/null -w "API 5080: %{http_code}\n" http://127.0.0.1:5080/capas'
cv RES 'curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"'
comprueba "sin la API, el panel no puede leer" "$(grep -c "^No se pudo leer el tramo: el servidor no respondió.$" <<<"$RES")" "1"
comprueba "sin la API, el código del tramo no aparece" "$(grep -c RN99990020 <<<"$RES")" "0"
paso "2.3 La API de nuevo: vuelve a leer"
c 'arrancar_api20'
cv RES 'curl -s http://127.0.0.1:5081/tramos/$ID | grep -oE "<h1>Tramo <em>[^<]*</em></h1>|No se pudo leer el tramo[^<]*"'
comprueba "con la API de vuelta, el panel lee otra vez" "$RES" "<h1>Tramo <em>RN99990020</em></h1>"
comprueba "lecturas del tramo que llegaron a la API en total" "$(cuantos "$API_LOG" GET "/api/tramos/$ID")" "2"
parar "$PANEL"; parar "$API"

# ---------------------------------------------------------------------------------------------------------------------
paso "3. El «sin permiso» (EJ-N4.12): la misma operación por el panel y por la API, con una cuenta de nivel 1"
A12=$E412/src/EJ-N4.12.Tramos.WebAPI
P12=$E412/src/EJ-N4.12.Tramos.Panel
paso "3.1 La API de EJ-N4.12 es la de EJ-N3.11: las capas, salvo el panel, comparadas con el prefijo cambiado"
mkdir -p /tmp/cmp
(cd "$E311/src" && find . -type f) | while read -r f; do g=${f//EJ-N3.11/EJ-N4.12}; mkdir -p "/tmp/cmp/$(dirname "$g")"
  sed 's/EJ-N3\.11/EJ-N4.12/g' "$E311/src/$f" >"/tmp/cmp/$g"; done
c 'for capa in Domain Application Infrastructure Contracts WebAPI; do diff -r /tmp/cmp/EJ-N4.12.Tramos.$capa "$E412/src/EJ-N4.12.Tramos.$capa" || echo "difiere: $capa"; done | wc -l'
comprueba "líneas distintas entre la API de EJ-N3.11 y la de EJ-N4.12" "$(for capa in Domain Application Infrastructure Contracts WebAPI; do diff -r /tmp/cmp/EJ-N4.12.Tramos.$capa "$E412/src/EJ-N4.12.Tramos.$capa"; done | wc -l)" "0"

paso "3.2 Compilar, migrar y sembrar"
c 'dotnet build "$A12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'dotnet build "$P12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'dotnet list "$P12" reference | tail -n +3'
c 'dlls "$P12/bin/Debug/net10.0"'
comprueba "ensamblados del caso en el panel de EJ-N4.12" "$(dlls "$P12/bin/Debug/net10.0" | xargs)" "Tramos.Contracts.dll Tramos.Panel.dll"
export ConnectionStrings__Tramos; ConnectionStrings__Tramos=$(base tramos_permisos)
c 'dotnet ef database update --context TramosDbContext --project "$E412/src/EJ-N4.12.Tramos.Infrastructure" --startup-project "$A12" --no-build 2>&1 | tail -1'
c 'dotnet ef database update --context CuentasDbContext --project "$E412/src/EJ-N4.12.Tramos.Infrastructure" --startup-project "$A12" --no-build 2>&1 | tail -1'
c '$SEMBRAR "$E412/sembrar.sql"'
unset ConnectionStrings__Tramos
API_LOG=/tmp/api-permisos.log
arrancar_api12(){ (cd "$A12" && exec env ConnectionStrings__Tramos="$(base tramos_permisos)" \
    ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves \
    AdministradorInicial__Usuario=admin AdministradorInicial__Clave="$CLAVE_ADMIN" CuentasDeEjemplo__Clave="$CLAVE_CUENTAS" \
    "Logging__LogLevel__Microsoft.AspNetCore.Hosting.Diagnostics=Information" \
    dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://127.0.0.1:5071 >>"$API_LOG" 2>&1) & API=$!; esperar http://127.0.0.1:5071/capas; }
arrancar_panel12(){ (cd "$P12" && exec env ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves \
    Api__Direccion=http://127.0.0.1:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5256 >>/tmp/panel-permisos.log 2>&1) & PANEL=$!; esperar http://127.0.0.1:5256/ingreso; }
c 'arrancar_api12'
c 'arrancar_panel12'
alta(){ # <código>: «consulta» envía el formulario del alta del panel; muestra lo que el panel dibuja
  local tk; tk=$(token consulta.txt http://127.0.0.1:5256/tramos/nuevo)
  curl -s -b consulta.txt -c consulta.txt -d _handler=alta-de-tramo --data-urlencode "__RequestVerificationToken=$tk" \
    -d "Pedido.Codigo=$1" -d Pedido.Superficie=Pavimentada -d Pedido.ProgresivaOrigenKm=20 -d Pedido.ProgresivaDestinoKm=31.5 \
    http://127.0.0.1:5256/tramos/nuevo | grep -oE 'id="(acuse|rechazo|sin-permiso)"[^>]*>[^<]*' | sed -E 's/ +/ /g; s/ $//' | acentos; }
acentos(){ sed -e 's/&#xE1;/á/g; s/&#xE9;/é/g; s/&#xED;/í/g; s/&#xF3;/ó/g; s/&#xFA;/ú/g; s/&#xF1;/ñ/g; s/&#xB7;/·/g'; }
en_la_api(){ curl -s -b consulta.txt 'http://127.0.0.1:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"' | tr '\n' ' ' | sed 's/ $//'; }

paso "3.3 «consulta» (nivel 1) ingresa por el panel: el panel le pasa la clave a la API"
c 'TK=$(token consulta.txt http://127.0.0.1:5256/ingreso); curl -s -i -b consulta.txt -c consulta.txt --data-urlencode "__RequestVerificationToken=$TK" -d usuario=consulta --data-urlencode "clave=$CLAVE_CUENTAS" -d returnUrl=/tramos http://127.0.0.1:5256/cuenta/ingreso | grep -E "^(HTTP|Location)" | tr -d "\r"'
cv RES 'pedidos "$API_LOG" POST /api/cuentas/ingreso'
comprueba "lo que la API respondió al ingreso" "$RES" "POST http://127.0.0.1:5071/api/cuentas/ingreso - 204"

paso "3.4 El panel intacto: el «sin permiso» de la página lo decide el panel, sin preguntarle a la API"
c 'curl -s -i -b consulta.txt http://127.0.0.1:5256/tramos/nuevo | grep -E "^(HTTP|Location)" | tr -d "\r"'
cv RES 'cuantos "$API_LOG" POST /api/tramos'
comprueba "altas que llegaron a la API cuando el panel decidió solo" "$RES" "0"
nota "esto lo pasaría también un panel que llama a Application en el mismo proceso: refleja la regla, no prueba quién la aplica"

paso "3.5 La misma operación, directo a la API, con la misma cookie"
cv RES 'curl -s -o /dev/null -w "%{http_code}" -b consulta.txt -X POST -H "Content-Type: application/json" -d "{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}" http://127.0.0.1:5071/api/tramos'
comprueba "la API, directo, a la misma cuenta" "$RES" "403"

paso "3.6 Falla provocada en el panel: la página del alta sin su política. El panel ya no decide; la API sí"
c 'cp "$P12/Components/Pages/AltaDeTramo.razor" /tmp/A.orig && sed -i "/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d" "$P12/Components/Pages/AltaDeTramo.razor" && diff /tmp/A.orig "$P12/Components/Pages/AltaDeTramo.razor"'
parar "$PANEL"
c 'dotnet build "$P12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16'
HUELLA=$(sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16)
c 'arrancar_panel12'
ANTES=$(cuantos "$API_LOG" POST /api/tramos)
c 'curl -s -o /dev/null -w "%{http_code}\n" -b consulta.txt http://127.0.0.1:5256/tramos/nuevo'
cv RES 'alta RN99990050'
comprueba "lo que dibuja el panel" "$RES" 'id="sin-permiso" role="alert">'
cv RES 'pedidos "$API_LOG" POST /api/tramos | tail -1'
comprueba "lo que la API le respondió al panel" "$RES" "POST http://127.0.0.1:5071/api/tramos - 403"
comprueba "altas del panel que llegaron a la API" "$(( $(cuantos "$API_LOG" POST /api/tramos) - ANTES ))" "1"
cv RES 'en_la_api'
comprueba "RN99990050 no está en la base" "$(grep -c RN99990050 <<<"$RES")" "0"

paso "3.7 Falla provocada en la API: el alta sin su política. El panel es el mismo binario; sólo cambia la API"
parar "$API"
c 'cp "$A12/Controllers/TramosController.cs" /tmp/C.orig && sed -i "/\[Authorize(Policy = Politicas.AltaYModificacion)\]/d" "$A12/Controllers/TramosController.cs" && diff /tmp/C.orig "$A12/Controllers/TramosController.cs"'
c 'dotnet build "$A12" -v q -nologo 2>&1 | grep -E "Warning\(s\)|Error\(s\)"'
c 'arrancar_api12'
c 'sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16'
comprueba "el panel no cambió" "$(sha256sum "$P12/bin/Debug/net10.0/Tramos.Panel.dll" | cut -c1-16)" "$HUELLA"
ANTES=$(cuantos "$API_LOG" POST /api/tramos)
cv RES 'alta RN99990050'
comprueba "lo que dibuja el panel" "$RES" 'id="acuse" role="status">Tramo RN99990050 guardado.'
cv RES 'pedidos "$API_LOG" POST /api/tramos | tail -1'
comprueba "lo que la API le respondió al panel" "$RES" "POST http://127.0.0.1:5071/api/tramos - 201"
comprueba "altas del panel que llegaron a la API" "$(( $(cuantos "$API_LOG" POST /api/tramos) - ANTES ))" "1"
cv RES 'en_la_api'
comprueba "RN99990050 está en la base" "$(grep -c RN99990050 <<<"$RES")" "1"

paso "3.8 La API detenida: el panel no puede ingresar ni dar de alta"
c 'parar "$API"; curl -s -o /dev/null -w "API 5071: %{http_code}\n" http://127.0.0.1:5071/capas'
cv RES 'alta RN99990060'
comprueba "sin la API, el alta del panel no se guarda" "$RES" 'id="rechazo" role="alert">La API no respondió. Lo que escribiste no se guardó.'
c 'TK=$(token carga.txt http://127.0.0.1:5256/ingreso); curl -s -o /dev/null -w "ingreso por el panel: %{http_code}\n" -b carga.txt -c carga.txt --data-urlencode "__RequestVerificationToken=$TK" -d usuario=carga --data-urlencode "clave=$CLAVE_CUENTAS" -d returnUrl=/tramos http://127.0.0.1:5256/cuenta/ingreso'
c 'grep -c "HttpRequestException" /tmp/panel-permisos.log'
parar "$PANEL"
c 'cp /tmp/A.orig "$P12/Components/Pages/AltaDeTramo.razor" && cp /tmp/C.orig "$A12/Controllers/TramosController.cs" && echo "copia restaurada"'

paso "4. Recuento"
echo "comprobaciones: $BIEN bien, $MAL mal"
[ "$MAL" = 0 ]
