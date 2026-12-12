#!/bin/bash
# 30-esquema.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh.
# Aplica el esquema como la dueña (SET ROLE). esquema.sql es el script de las tres migraciones del caso de EJ-N3.15
# (Inicial, Bacheos y Trazabilidad), generado con dotnet ef (generar-esquema.sh): trae las tablas, los permisos de
# tramos_aplicacion sin DELETE y el disparador de la fecha y del autor. La cuenta de la aplicación no recibe ningún
# permiso suelto: los tiene por el rol (20-cuentas.sh).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /esquema/esquema.sql
SQL
