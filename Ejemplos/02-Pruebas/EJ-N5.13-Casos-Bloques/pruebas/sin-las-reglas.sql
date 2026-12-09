-- sin-las-reglas.sql · EJ-N5.13 · La falla provocada: la misma base, sin las reglas que prueban las pruebas de los Bloques.
-- Se corre con la cuenta de administración, sobre una base nueva, ANTES de las pruebas: cada prueba tiene que verse en
-- rojo. Después la base se tira (down -v). Nunca sobre una base que se use.
\set ON_ERROR_STOP 1
BEGIN;
-- 1 · Las cuentas de consulta y de QGIS y la aplicación, con todos los permisos sobre las tablas (también DELETE).
GRANT SELECT, INSERT, UPDATE, DELETE ON "Tramos", "Bacheos" TO tramos_consulta, tramos_qgis, tramos_aplicacion;
-- 2 · El técnico, dentro del rol de la dueña (puede apagar disparadores) y del de la aplicación (la base le cree el autor).
GRANT tramos_duenio TO tramos_tecnico;
GRANT tramos_aplicacion TO tramos_tecnico;
-- 3 · La regla de la provincia apagada (el disparador queda, sin efecto) y sin el índice único del código.
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia";
DROP INDEX "IX_Tramos_Codigo";
-- 4 · La capa publicada como la tabla tal cual: con las bajas y sin marcar los incompletos (mismas columnas).
CREATE OR REPLACE VIEW capa_tramos AS
SELECT t."Id", t."Codigo", t."RutaCodigo", r."Nombre" AS "Ruta", z."Nombre" AS "Zona",
       t."ProgresivaOrigenKm", t."ProgresivaDestinoKm",
       CASE t."Superficie" WHEN 1 THEN 'pavimentada' WHEN 2 THEN 'no pavimentada' END AS "Superficie",
       false AS "Incompleto",
       round(ST_Length(t."Geometria"::geography)::numeric, 1) AS "LargoDelDibujoM",
       t."Geometria"
FROM "Tramos" t
LEFT JOIN "Rutas" r ON r."Codigo" = t."RutaCodigo"
LEFT JOIN "Zonas" z ON z."Id" = r."ZonaId";
COMMIT;
\echo 'la base quedó sin las reglas: las pruebas tienen que dar rojo'
