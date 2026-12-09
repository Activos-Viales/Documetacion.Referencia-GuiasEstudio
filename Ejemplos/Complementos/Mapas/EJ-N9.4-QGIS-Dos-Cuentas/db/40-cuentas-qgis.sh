#!/bin/bash
# 40-cuentas-qgis.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh y 30-esquema.sh (EJ-N5.8).
# Las dos cuentas individuales que se conectan desde QGIS: la del técnico y la de consulta. Las claves llegan del
# entorno del contenedor (correr.sh las toma de un archivo fuera del repositorio) y no quedan escritas en ningún archivo.
# El técnico entra en el rol tramos_qgis, que creó 20-cuentas.sh y que usa el disparador de la trazabilidad:
# a quien no está en tramos_aplicacion, la base le firma el cambio con el nombre de su cuenta.
# Después, como la dueña, aplica la geometría y los permisos por columna (geometria-y-permisos.sql).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_tecnico="$TRAMOS_TECNICO_CLAVE" -v clave_consulta="$TRAMOS_CONSULTA_CLAVE" <<'SQL'
CREATE ROLE tramos_tecnico  LOGIN PASSWORD :'clave_tecnico';   -- el técnico QGIS: una persona, una cuenta
CREATE ROLE tramos_consulta LOGIN PASSWORD :'clave_consulta';  -- consulta (nivel 1): sólo lee
GRANT tramos_qgis TO tramos_tecnico;
SET ROLE tramos_duenio;
\i /ej/db/geometria-y-permisos.sql
SQL
