#!/bin/bash
# 3-restaurar-con-cuentas.sh: el contenedor limpio con las cuentas creadas antes. Restaura el volcado de texto con
# psql y el personalizado con pg_restore, y compara dueños y permisos con los de la base de ayer.
. "$(dirname "$0")/comun.sh"
arrancar_servidor

paso "1. Primero las cuentas, con el mismo script que en la base de ayer"
orden 'psql -X -v ON_ERROR_STOP=1 -f sql/cuentas.sql'

paso "2. La base vacía, de la misma dueña, y el volcado de texto con psql, restaurado por la dueña"
orden 'createdb -T template0 --owner=tramos_duenio tramos'
orden 'PGPASSWORD=guias-duenio psql -X -q -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f /respaldo/tramos.sql'

paso "3. Dueños y permisos: los de la base de ayer"
orden 'psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"'
sql postgres <<'SQL'
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory";
SQL

paso "4. Lo que cada cuenta puede y no puede, en la base restaurada"
bash probar-permisos.sh

paso "5. El volcado personalizado, con pg_restore, en una base nueva"
orden 'dropdb tramos && createdb -T template0 --owner=tramos_duenio tramos'
orden 'pg_restore --exit-on-error -d tramos /respaldo/tramos.dump'
orden 'psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"'
sql postgres <<'SQL'
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL

parar_servidor
