#!/bin/bash
# 20-cuentas.sh · lo corre la imagen de PostGIS una sola vez: cuando el volumen está vacío y crea la base.
# Las cuentas, como en la base del sistema (ID-1): la dueña de las tablas y la de la aplicación. Las claves llegan
# del entorno del servicio (compose.yaml las toma del archivo de variables, que no está en el repositorio).
#
# Lo que se suma a ID-1: los dos roles de la trazabilidad, que la migración Trazabilidad de EJ-N3.15 usa
# (tramos_aplicacion y tramos_qgis), se crean aquí, con la cuenta de administración, porque la dueña no puede crear
# roles; la migración los encuentra y no los vuelve a crear. Y la cuenta de la aplicación entra en el rol
# tramos_aplicacion: de ese rol saca sus permisos, y por ese rol la base le cree el autor que manda.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_duenio="$TRAMOS_DUENIO_CLAVE" -v clave_app="$TRAMOS_APP_CLAVE" <<'SQL'
CREATE ROLE tramos_duenio LOGIN PASSWORD :'clave_duenio';  -- dueña de las tablas: aplica el esquema
CREATE ROLE tramos_app    LOGIN PASSWORD :'clave_app';     -- la API: lee, da de alta y modifica; no borra
CREATE ROLE tramos_aplicacion NOLOGIN;                     -- los permisos de la vía de la aplicación
CREATE ROLE tramos_qgis       NOLOGIN;                     -- los de la vía de QGIS (aquí no escribe nadie con él)
GRANT tramos_aplicacion TO tramos_app;
-- La base pasa a ser de la dueña; con PostgreSQL 15 o más, el esquema public es de quien es dueño de la base.
ALTER DATABASE tramos OWNER TO tramos_duenio;
SQL
