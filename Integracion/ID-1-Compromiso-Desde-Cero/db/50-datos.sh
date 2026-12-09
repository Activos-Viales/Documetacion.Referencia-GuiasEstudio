#!/bin/bash
# 50-datos.sh · lo corre la imagen de PostGIS una sola vez, después de 30-esquema.sh (desde I4).
# Carga el conjunto de datos de ejemplo (el sembrar.sql de EJ-N4.20, ILUSTRATIVO) conectada como la dueña de las
# tablas, no como la cuenta de administración. Desde I4 los tramos y los bacheos tienen autor, y el disparador de la
# trazabilidad firma con su propio nombre a toda cuenta que no es la aplicación: lo sembrado queda a nombre de
# «tramos_duenio», con la fecha de la base. Con la cuenta de administración no se podría: es superusuario, la base la
# trata como si fuera la aplicación, y el alta sin autor se rechaza.
# En el arranque, el servidor temporal sólo escucha por el socket y confía en las cuentas locales: no pide la clave.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username tramos_duenio --dbname "$POSTGRES_DB" -f /datos/sembrar.sql
