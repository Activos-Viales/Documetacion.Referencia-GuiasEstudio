#!/bin/bash
# 2-restaurar-sin-cuentas.sh: FALLA PROVOCADA. El volcado de texto en un contenedor limpio al que nadie le creó
# las cuentas.
. "$(dirname "$0")/comun.sh"
arrancar_servidor

paso "1. El contenedor limpio: sólo la cuenta de la imagen"
orden 'psql -X -c "\du"'

paso "2. Restaurar con ON_ERROR_STOP: se detiene en el primer error"
orden 'createdb tramos'
orden 'psql -X -q -v ON_ERROR_STOP=1 -d tramos -f /respaldo/tramos.sql'
orden 'psql -X -d tramos -c "\dt"'

paso "3. Restaurar sin ON_ERROR_STOP, en una base nueva: sigue, y termina con 0"
orden 'dropdb tramos && createdb tramos'
orden 'psql -X -q -d tramos -f /respaldo/tramos.sql'

paso "4. Lo que quedó: los datos están; los dueños y los permisos, no"
orden 'psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt'
sql postgres <<'SQL'
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL
sql tramos_app guias-app <<'SQL'
SELECT count(*) FROM "Tramos";
SQL

parar_servidor
