#!/bin/bash
# probar-permisos.sh: lo que cada cuenta puede y no puede hacer en la base tramos. Corre igual en la base de ayer
# y en la restaurada. Lo que se permite no cambia ningún dato: cada UPDATE vuelve a escribir el mismo valor.
. "$(dirname "$0")/comun.sh"

sql tramos_consulta guias-consulta <<'SQL'
SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo";
SQL
sql tramos_consulta guias-consulta <<'SQL'
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
sql tramos_app guias-app <<'SQL'
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
sql tramos_app guias-app <<'SQL'
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990030';
SQL
sql tramos_app guias-app <<'SQL'
ALTER TABLE "Tramos" ADD COLUMN "Nota" text;
SQL
sql tramos_tecnico guias-tecnico <<'SQL'
UPDATE "Tramos" SET "RutaCodigo" = "RutaCodigo" WHERE "Codigo" = 'RN99990030';
SQL
sql tramos_tecnico guias-tecnico <<'SQL'
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
