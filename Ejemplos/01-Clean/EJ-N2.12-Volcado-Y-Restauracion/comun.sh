# comun.sh: lo cargan los otros guiones, que corren dentro de un contenedor postgis/postgis:18-3.7.
# Las órdenes de administración van por el socket del contenedor, como postgres; las de cada cuenta, por TCP y con
# su clave, como entraría la aplicación.
export PGUSER=postgres

# Arranca el servidor de la imagen en segundo plano y espera a que acepte conexiones por TCP. Durante la primera
# inicialización la imagen levanta un servidor temporal que sólo escucha en el socket: por eso se espera el TCP.
arrancar_servidor() {
  docker-entrypoint.sh postgres > /tmp/servidor.log 2>&1 &
  SERVIDOR=$!
  until pg_isready -h 127.0.0.1 -q; do sleep 1; done
}
parar_servidor() { kill "$SERVIDOR"; wait "$SERVIDOR"; }

paso() { printf '\n### %s\n' "$*"; }

# orden '<línea de shell>': la muestra como se escribe, la corre y muestra su código de salida.
orden() { local rc; printf '$ %s\n' "$1"; bash -c "$1" 2>&1; rc=$?; echo "[rc=$rc]"; return $rc; }

# sql <cuenta> [clave] <<'SQL' … SQL: corre el SQL de la entrada en la base tramos y se detiene en el primer error.
# Sin clave entra postgres por el socket; con clave, la cuenta por TCP.
sql() {
  local cuenta=$1 clave=${2:-} texto destino=(-d tramos -X -v ON_ERROR_STOP=1)
  texto=$(cat)
  if [ -z "$clave" ]; then
    printf '$ psql -d tramos <<SQL\n%s\nSQL\n' "$texto"
    printf '%s\n' "$texto" | psql "${destino[@]}" 2>&1
  else
    printf '$ PGPASSWORD=%s psql -h 127.0.0.1 -U %s -d tramos <<SQL\n%s\nSQL\n' "$clave" "$cuenta" "$texto"
    printf '%s\n' "$texto" | PGPASSWORD=$clave psql -h 127.0.0.1 -U "$cuenta" "${destino[@]}" 2>&1
  fi
  echo "[rc=$?]"
}
