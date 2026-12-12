-- EJ-N9.5 · Falla provocada: la misma línea fuera de la provincia, con la regla apagada. Todo dentro de una
-- transacción que se deshace (ROLLBACK): la base queda como estaba. Se corre con la cuenta de administración.
\pset null '(sin dato)'
BEGIN;
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia";
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)
WHERE "Codigo" = 'RN99990030';
SELECT "Codigo", ST_AsText("Geometria", 5) AS geometria,
       ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1)) AS dentro_de_la_provincia
FROM "Tramos" WHERE "Codigo" = 'RN99990030';
ROLLBACK;
SELECT "Codigo", ST_AsText("Geometria", 5) AS geometria_despues_del_rollback FROM "Tramos" WHERE "Codigo" = 'RN99990030';
