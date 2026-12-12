#!/bin/bash
# 80-id3.sh · lo corre la imagen de PostGIS una sola vez, al final: después de la base de ID-1 (20, 30 y 50), de las
# cuentas del técnico y de consulta con la geometría (40, EJ-N9.4) y de la capa publicada con la regla (70, EJ-N9.5).
# Lo único que ID-3 cambia en la base: la API (tramos_app) tenía UPDATE sobre toda la tabla de tramos (30-esquema.sh de
# ID-1), y con eso podía mover la línea de un tramo. Se le quita: le queda lo que hereda de tramos_aplicacion, que es
# modificar las columnas del caso y marcar la baja ("DadoDeBaja"), nunca "Geometria". La línea la dibuja el técnico.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
REVOKE UPDATE ON "Tramos" FROM tramos_app;
SQL
