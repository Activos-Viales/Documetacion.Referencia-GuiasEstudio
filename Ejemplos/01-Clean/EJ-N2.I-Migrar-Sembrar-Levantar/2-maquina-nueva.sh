#!/bin/bash
# 2-maquina-nueva.sh: la otra computadora, con una base vacía en un volumen nuevo. Primero la falla provocada
# (la API sin migrar); después migrar, sembrar y levantar.
. /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/comun.sh
clonar
paso "2.1 Lo que trae la computadora: el SDK, sin la herramienta ni los paquetes"
orden 'dotnet --version'
orden 'curl --version | head -n 1'
orden 'dotnet ef --version'
orden 'dotnet tool restore'
orden 'dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q'
paso "2.2 La base está vacía: las tres migraciones, pendientes"
orden "dotnet ef migrations list $P"
paso "2.3 Falla provocada: levantar la API sin migrar"
levantar_api
pedido "curl $API/capas"
pedido "curl '$API/api/tramos?ruta=RN9999'"
parar_api
echo '(el registro de la API: la excepción de la base)'
grep -m 1 -o 'Npgsql.PostgresException.*' /tmp/api.log
paso "2.4 Migrar y sembrar"
orden "dotnet ef database update $P"
orden "dotnet ef migrations list $P"
paso "2.5 La segunda vez no aplica nada"
orden "dotnet ef database update $P"
paso "2.6 Levantar: la API lee la semilla"
levantar_api
pedido "curl '$API/api/tramos?ruta=RN9999'"
pedido "curl $API/api/tramos/00000000-0000-0000-0000-999900200000"
parar_api
