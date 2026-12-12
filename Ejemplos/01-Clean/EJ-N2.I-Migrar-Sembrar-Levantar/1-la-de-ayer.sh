#!/bin/bash
# 1-la-de-ayer.sh: la computadora donde ya se trabajó. Migra, siembra y carga un tramo por la API:
# ese tramo es un dato del trabajo, no del repositorio.
. /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/comun.sh
clonar
paso "1.1 Herramientas y compilación"
orden 'dotnet --version'
orden 'dotnet tool restore'
orden 'dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q'
paso "1.2 Migrar y sembrar"
orden "dotnet ef database update $P"
paso "1.3 Un tramo cargado por la API"
levantar_api
pedido "curl -X POST $API/api/tramos -H 'Content-Type: application/json' -d '{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":25}' -D - -o /dev/null"
pedido "curl '$API/api/tramos?ruta=RN9999'"
parar_api
