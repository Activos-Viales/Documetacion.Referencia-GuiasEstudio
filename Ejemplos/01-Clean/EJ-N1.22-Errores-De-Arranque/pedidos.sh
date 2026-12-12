#!/bin/bash
# Los pedidos de EJ-N1.22. Uso: ./pedidos.sh [url base]
# Cada línea: quién pide, el método y la ruta, la respuesta y, entre corchetes, el código HTTP.
B=${1:-http://localhost:5000}
p(){ printf '%-6s %s %s -> ' "${1:--}" "$2" "$3"; curl -s -X "$2" "$B$3" -H 'Content-Type: application/json' ${1:+-H "X-Usuario: $1"} ${4:+-d "$4"} -w ' [%{http_code}]\n'; }
p ana  POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p beto POST /tramos '{"codigo":"RN99990050","superficie":"NoPavimentada","desde":31.5,"hasta":40}'
p ""   POST /tramos '{"codigo":"RN99990060","superficie":"NoPavimentada","desde":40,"hasta":45}'
p ""   GET  /tramos
