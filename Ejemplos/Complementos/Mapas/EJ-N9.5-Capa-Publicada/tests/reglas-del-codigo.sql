-- EJ-N9.5 · Las dos reglas del código (T-N9.3.4, criterio de la guía): el formato y la ruta igual a su prefijo.
-- Todo dentro de una transacción que se deshace (ROLLBACK): la base queda como estaba y capa-y-reglas.sql no cambia.
-- Se corre con la cuenta de administración, después de los datos del paso 2. Cada vía entra con SET SESSION
-- AUTHORIZATION, que cambia la sesión entera a esa cuenta: sus permisos y el autor que pone la base (session_user).
-- Con ON_ERROR_ROLLBACK, un error deshace sólo su orden y la prueba sigue; VERBOSITY terse deja una línea por error.
\set ON_ERROR_ROLLBACK on
\set VERBOSITY terse
\pset null '(sin dato)'
BEGIN;
\echo '--- administración: los dos CHECK sobre la tabla con los datos del paso 2 (si una fila no cumple, no entran)'
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_CodigoFormato"
    CHECK ("Codigo" ~ '^R[NHI][0-9]{8}$');
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_RutaDelCodigo"
    CHECK (left("Codigo", 6) = "RutaCodigo");
\echo SQLSTATE: :SQLSTATE
SET SESSION AUTHORIZATION tramos_tecnico;
\echo '--- tramos_tecnico: el ejemplo del caso, código RN99990050 con la ruta RH0001'
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
VALUES ('3f1c2a10-0000-4000-8000-000000000080', 'RN99990050', 2, 0, 3, 'RH0001');
\echo SQLSTATE: :SQLSTATE
\echo '--- tramos_tecnico: un código con otro formato (RN9999005, siete dígitos)'
UPDATE "Tramos" SET "Codigo" = 'RN9999005' WHERE "Codigo" = 'RN99990030';
\echo SQLSTATE: :SQLSTATE
\echo '--- tramos_tecnico: un tramo sin código ni ruta (queda incompleto)'
INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm")
VALUES ('3f1c2a10-0000-4000-8000-000000000090', 2, 30, 33);
\echo SQLSTATE: :SQLSTATE
RESET SESSION AUTHORIZATION;
SET SESSION AUTHORIZATION tramos_app;
\echo '--- tramos_app: el alta de la aplicación, con código y ruta que cumplen'
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                      "AutorDelAlta", "AutorDeLaModificacion")
VALUES ('3f1c2a10-0000-4000-8000-0000000000a0', 'RN99980020', 1, 8, 12, 'RN9998', 'ana.carga', 'ana.carga');
\echo SQLSTATE: :SQLSTATE
RESET SESSION AUTHORIZATION;
\echo '--- lo que quedó en la tabla, dentro de la transacción'
SELECT "Codigo", "RutaCodigo", "Codigo" IS NULL OR "RutaCodigo" IS NULL AS incompleto, "AutorDelAlta"
FROM "Tramos" ORDER BY "Codigo";
ROLLBACK;
SELECT count(*) AS reglas_del_codigo_despues_del_rollback FROM pg_constraint
WHERE conrelid = '"Tramos"'::regclass AND conname IN ('CK_Tramos_CodigoFormato', 'CK_Tramos_RutaDelCodigo');
