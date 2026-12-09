#!/bin/bash
# 20-cuentas.sh · lo corre la imagen de PostGIS una sola vez: cuando el volumen está vacío y crea la base.
# Las cuentas del sistema: la dueña de las tablas y la de la aplicación. Las claves llegan del entorno del servicio
# (compose.yaml las toma del archivo .env, que no está en el repositorio) y no quedan escritas en ningún archivo.
# Se pasan a psql como variables (-v) y se escriben con :'variable', que las pone entre comillas.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_duenio="$TRAMOS_DUENIO_CLAVE" -v clave_app="$TRAMOS_APP_CLAVE" <<'SQL'
CREATE ROLE tramos_duenio LOGIN PASSWORD :'clave_duenio';  -- dueña de las tablas: aplica el esquema
CREATE ROLE tramos_app    LOGIN PASSWORD :'clave_app';     -- la API: lee, da de alta y modifica tramos; no borra
-- Desde I4, los dos roles de la trazabilidad (los de EJ-N3.15 y EJ-N5.8), sin login. La migración Trazabilidad los
-- crea si faltan, pero la aplica la dueña, que no puede crear roles: por eso nacen aquí, con la cuenta de administración.
-- La base confía en el autor que manda una cuenta de tramos_aplicacion (lo toma de la identidad); cualquier otra
-- cuenta firma con su propio nombre.
CREATE ROLE tramos_aplicacion NOLOGIN;                     -- los permisos de la vía de la aplicación
CREATE ROLE tramos_qgis       NOLOGIN;                     -- los de la vía de QGIS (en I4 no escribe nadie con él)
GRANT tramos_aplicacion TO tramos_app;
-- La base pasa a ser de la dueña; con PostgreSQL 15 o más, el esquema public es de quien es dueño de la base.
ALTER DATABASE tramos OWNER TO tramos_duenio;
SQL
