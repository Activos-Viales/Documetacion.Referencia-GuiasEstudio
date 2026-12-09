#!/bin/bash
# Los mismos seis pedidos contra cualquiera de las tres versiones. Uso: ./pedidos.sh [url base]
# Cada línea: el método y la ruta, la respuesta y, entre corchetes, el código HTTP.
B=${1:-http://localhost:5000}
p(){ printf '%s %s %s -> ' "$1" "$2" "${3:-}"; curl -s -X "$1" "$B$2" -H 'Content-Type: application/json' ${3:+-d "$3"} -w ' [%{http_code}]\n'; }
p GET /tramos
p POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p POST /tramos '{"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5}'
p POST /tramos '{"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5}'
p GET /tramos
