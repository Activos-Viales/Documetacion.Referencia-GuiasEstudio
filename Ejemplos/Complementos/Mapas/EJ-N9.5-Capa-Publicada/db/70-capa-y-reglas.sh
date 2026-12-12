#!/bin/bash
# 70-capa-y-reglas.sh · lo corre la imagen de PostGIS una sola vez, después de la base de EJ-N9.4 (20 a 60).
# Aplica src/capa-y-reglas.sql como la dueña de las tablas.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /ej95/src/capa-y-reglas.sql
SQL
