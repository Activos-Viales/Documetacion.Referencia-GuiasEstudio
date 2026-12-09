#!/bin/bash
# 30-esquema.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh.
# Aplica el esquema como la dueña (SET ROLE) y da a la API sólo los permisos que usa.
# esquema.sql es el script idempotente de las migraciones de EJ-N3.16, generado con dotnet ef (ver README.md).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /esquema/esquema.sql
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
-- Desde I3, la porción B: la API da de alta bacheos (HC-5) y los modifica (HC-6). Tampoco los borra.
GRANT INSERT, UPDATE ON "Bacheos" TO tramos_app;
SQL
