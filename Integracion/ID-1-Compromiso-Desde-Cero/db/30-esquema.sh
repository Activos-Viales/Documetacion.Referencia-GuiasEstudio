#!/bin/bash
# 30-esquema.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh.
# Aplica el esquema como la dueña (SET ROLE) y da a la API sólo los permisos que usa.
# esquema.sql es el script idempotente de las migraciones del caso y cuentas.sql el de las cuentas (el esquema
# «identidad», desde I4), los dos generados con dotnet ef desde la solución de ID-1 (db/generar-esquema.sh).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /esquema/esquema.sql
\i /esquema/cuentas.sql
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
-- Desde I3, la porción B: la API da de alta bacheos (HC-5) y los modifica (HC-6). Tampoco los borra.
GRANT INSERT, UPDATE ON "Bacheos" TO tramos_app;
-- Desde I4, las cuentas de las personas (ASP.NET Core Identity), en su esquema: la API las lee, las crea en el primer
-- arranque, y al ingresar anota los intentos fallidos y el sello de seguridad. En las tablas del caso, tramos_app
-- además hereda los permisos de tramos_aplicacion (los da la migración Trazabilidad): tampoco ahí borra.
GRANT USAGE ON SCHEMA identidad TO tramos_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA identidad TO tramos_app;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA identidad TO tramos_app;
SQL
