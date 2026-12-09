#!/bin/bash
# 1-origen.sh: la base «de ayer». Crea las cuentas, la base con el esquema de las migraciones de EJ-N2.7, los
# permisos y los datos del caso; muestra lo que cada cuenta puede, y la vuelca en dos formatos en /respaldo.
. "$(dirname "$0")/comun.sh"
arrancar_servidor

paso "1. Las cuentas, y la base vacía con su dueña"
orden 'psql -X -v ON_ERROR_STOP=1 -f sql/cuentas.sql'
orden 'createdb --owner=tramos_duenio tramos'

paso "2. El esquema: el script de las migraciones de EJ-N2.7, aplicado por la dueña"
orden 'head -c 3 generado/esquema.sql | od -An -tx1'
orden 'PGPASSWORD=guias-duenio psql -X -q -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f generado/esquema.sql'

paso "3. Los permisos de cada cuenta y los datos del caso"
orden 'PGPASSWORD=guias-duenio psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f sql/permisos.sql'
orden 'PGPASSWORD=guias-duenio psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f sql/datos.sql'
orden 'PGPASSWORD=guias-app psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_app -d tramos -f sql/tramos.sql'

paso "4. La base de ayer: dueños y permisos (se guardan para compararlos después) y filas"
orden 'psql -X -d tramos -c "\dt" -c "\dp" > /respaldo/permisos-origen.txt; cat /respaldo/permisos-origen.txt'
sql postgres <<'SQL'
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL

paso "5. Lo que cada cuenta puede y no puede, en la base de ayer"
bash probar-permisos.sh

paso "6. El volcado lógico, en los dos formatos: texto (SQL) y personalizado"
orden 'pg_dump -d tramos -f /respaldo/tramos.sql'
orden 'pg_dump -d tramos --format=custom -f /respaldo/tramos.dump'
orden 'ls -l /respaldo'

paso "7. Qué trae el volcado de texto: tablas, dueños, permisos, datos y el historial de migraciones"
orden 'grep -nE "^(CREATE TABLE|ALTER TABLE .* OWNER TO|GRANT|COPY)" /respaldo/tramos.sql'
orden 'grep -c "CREATE ROLE" /respaldo/tramos.sql'

paso "8. Leer el volcado personalizado sin restaurarlo: su índice"
orden 'pg_restore --list /respaldo/tramos.dump'

paso "9. Las cuentas no van en el volcado de la base: se vuelcan aparte, con pg_dumpall"
orden 'pg_dumpall --roles-only --no-role-passwords'

parar_servidor
