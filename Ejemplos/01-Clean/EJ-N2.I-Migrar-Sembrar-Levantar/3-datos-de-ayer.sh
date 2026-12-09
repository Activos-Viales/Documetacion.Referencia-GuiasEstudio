#!/bin/bash
# 3-datos-de-ayer.sh: en la computadora nueva, la base restaurada del volcado de la de ayer (tramos_de_ayer).
# La cadena de conexión apunta a esa base.
. /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/comun.sh
clonar
orden 'dotnet tool restore > /dev/null; dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q > /dev/null; echo listo'
paso "3.1 El historial de migraciones viajó con el volcado"
orden 'printenv ConnectionStrings__Tramos | sed "s/Password=[^;]*/Password=…/"'
orden "dotnet ef migrations list $P"
orden "dotnet ef database update $P"
paso "3.2 La API, sobre la base restaurada"
levantar_api
pedido "curl '$API/api/tramos?ruta=RN9999'"
parar_api
