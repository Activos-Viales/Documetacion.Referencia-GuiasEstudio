#!/bin/bash
# 31-permiso-de-baja.sh · lo corre la imagen de PostGIS una sola vez, después de 30-esquema.sh de ID-1.
# El ABM del panel (EJ-N4.20) da de baja tramos con DELETE, y ID-1 le dio a la API sólo SELECT, INSERT y UPDATE.
# Este permiso no es de la IA: lo pide el ABM. Va en la tabla de delta como «modificada por otro motivo».
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
GRANT DELETE ON "Tramos" TO tramos_app;
SQL
