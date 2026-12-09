#!/bin/bash
# 20-cuentas.sh · lo corre la imagen de PostGIS una sola vez: cuando el volumen está vacío y crea la base.
# Las cuentas del sistema: la dueña de las tablas y la de la aplicación. Las claves llegan del entorno del servicio
# (compose.yaml las toma del archivo .env, que no está en el repositorio) y no quedan escritas en ningún archivo.
# Se pasan a psql como variables (-v) y se escriben con :'variable', que las pone entre comillas.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_duenio="$TRAMOS_DUENIO_CLAVE" -v clave_app="$TRAMOS_APP_CLAVE" <<'SQL'
CREATE ROLE tramos_duenio LOGIN PASSWORD :'clave_duenio';  -- dueña de las tablas: aplica el esquema
CREATE ROLE tramos_app    LOGIN PASSWORD :'clave_app';     -- la API: lee, da de alta y modifica tramos; no borra
-- La base pasa a ser de la dueña; con PostgreSQL 15 o más, el esquema public es de quien es dueño de la base.
ALTER DATABASE tramos OWNER TO tramos_duenio;
SQL
