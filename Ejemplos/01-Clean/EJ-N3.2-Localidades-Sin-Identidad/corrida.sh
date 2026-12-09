#!/bin/bash
# EJ-N3.2: la API de localidades, con controladores y sin identidad. Corre dentro del SDK.
paso() { echo; echo "## $1"; }
orden() { echo "\$ $*"; eval "$@"; echo "[rc $?]"; }
paso "0. El SDK"
orden dotnet --version
paso "1. Copia de trabajo (el código se monta en sólo lectura) y compilación"
orden 'cp -r /src /tmp/w && cd /tmp/w && ls'
orden 'dotnet build --nologo 2>&1 | tail -n 6'
paso "2. La API arriba, en Development, en el puerto 5250"
echo '$ ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5250 dotnet run --no-build --no-launch-profile > /tmp/api.log 2>&1 &'
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5250 dotnet run --no-build --no-launch-profile > /tmp/api.log 2>&1 &
API=$!
for i in $(seq 1 60); do curl -s -o /dev/null http://localhost:5250/api/v1/localidades && break; sleep 1; done
echo "(la API respondió tras ~${i} s)"
U=http://localhost:5250/api/v1/localidades
paso "3. Un GET sin ninguna credencial y sin sesión: 200, y la API asigna una sesión en X-Sesion-Id"
orden "curl -s -i $U | tee /tmp/r1.txt"
SES=$(grep -i '^X-Sesion-Id:' /tmp/r1.txt | tr -d '\r' | awk '{print $2}')
echo "(sesión asignada: $SES)"
H="-H 'X-Sesion-Id: $SES'"
paso "4. Alta válida: 201 Created, con Location y el DTO"
orden "curl -s -i -X POST $U $H -H 'Content-Type: application/json' -d '{\"nombre\":\"Villa Ejemplo\",\"provincia\":\"Córdoba\",\"codigoPostal\":\"5000\",\"habitantes\":1200}'"
paso "5. Falla provocada: alta con datos inválidos. 400 con ValidationProblemDetails, un error por campo"
orden "curl -s -i -X POST $U $H -H 'Content-Type: application/json' -d '{\"nombre\":\"V\",\"provincia\":\"Atlántida\",\"codigoPostal\":\"50\",\"habitantes\":0}'"
paso "6. Falla provocada: la misma localidad otra vez (única por provincia). 400"
orden "curl -s -i -X POST $U $H -H 'Content-Type: application/json' -d '{\"nombre\":\"Villa Ejemplo\",\"provincia\":\"Córdoba\",\"codigoPostal\":\"5000\",\"habitantes\":1200}'"
paso "7. Falla provocada: cuerpo que no es JSON. 400 del enlace de modelo, antes del controlador"
orden "curl -s -i -X POST $U $H -H 'Content-Type: application/json' -d 'esto no es json'"
paso "8. Un id que no existe: 404 con ProblemDetails"
orden "curl -s -i $U/9999 $H"
paso "9. La lista de la sesión, con la nueva al final"
orden "curl -s $U $H"
echo
ID=$(curl -s $U -H "X-Sesion-Id: $SES" | grep -o '"id":[0-9]*,"nombre":"Villa Ejemplo"' | grep -o '[0-9]*' | head -1)
echo "(id de Villa Ejemplo: $ID)"
paso "9 bis. Otra sesión pide el mismo id: 404 (la sesión separa datos, pero no es identidad: cualquiera la manda)"
orden "curl -s -i $U/$ID -H 'X-Sesion-Id: otra-sesion-de-prueba'"
paso "10. Modificación: 200 con el DTO nuevo"
orden "curl -s -i -X PUT $U/$ID $H -H 'Content-Type: application/json' -d '{\"nombre\":\"Villa Ejemplo\",\"provincia\":\"Córdoba\",\"codigoPostal\":\"5000\",\"habitantes\":1350}'"
paso "11. Baja: 204, y la segunda vez 404"
orden "curl -s -i -X DELETE $U/$ID $H"
orden "curl -s -i -X DELETE $U/$ID $H"
paso "12. Lo que no está: autenticación ni autorización en Program.cs"
orden "grep -n -i 'Authentication\|Authorization\|Authorize' Program.cs Controllers/*.cs || echo '(ninguna coincidencia)'"
paso "13. El registro de la API"
kill $API; wait $API 2>/dev/null
orden "cat /tmp/api.log"
