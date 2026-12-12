-- capa-y-reglas.sql · EJ-N9.5 · La capa publicada y la regla de la provincia, en la base.
-- Se aplica como la dueña de las tablas (tramos_duenio), sobre el esquema del caso con la geometría y las cuentas de
-- EJ-N9.4 (db/geometria-y-permisos.sql y db/40-cuentas-qgis.sh). Se puede volver a aplicar: no rompe nada si ya está.
-- Lo leen por su ruta, sin copiarlo, las pruebas de la guía 2 (EJ-N5.13) y la integración ID-3.
-- El límite de la provincia y los datos son ILUSTRATIVOS; el sistema de referencia también (EPSG:4326).
\set ON_ERROR_STOP 1

-- 1 · La baja lógica, como la suma la migración Trazabilidad de la guía 1 (EJ-N2.11). Si la base ya la trae, no hace nada.
ALTER TABLE "Tramos" ADD COLUMN IF NOT EXISTS "DadoDeBaja" boolean NOT NULL DEFAULT false;
-- La baja la da la aplicación (U-N2.5); QGIS no da de baja ni borra.
GRANT UPDATE ("DadoDeBaja") ON "Tramos" TO tramos_aplicacion;

-- 2 · El límite de la provincia: una capa de un solo polígono. ILUSTRATIVO: un rectángulo, no el límite real.
CREATE TABLE IF NOT EXISTS limite_provincia (
    id      integer PRIMARY KEY,
    nombre  text NOT NULL,
    limite  geometry(Polygon, 4326) NOT NULL
);
INSERT INTO limite_provincia (id, nombre, limite)
VALUES (1, 'Provincia de ejemplo', ST_MakeEnvelope(-58.6, -34.8, -58.2, -34.4, 4326))
ON CONFLICT (id) DO NOTHING;
GRANT SELECT ON limite_provincia TO tramos_consulta, tramos_qgis, tramos_aplicacion;

-- 3 · La regla: una línea que no queda entera dentro de la provincia no se guarda, venga de QGIS, de la aplicación o
-- de quien sea. ST_CoveredBy(A, B) es verdadero si ningún punto de A queda afuera de B (referencia de PostGIS).
-- SECURITY DEFINER: la función corre con los permisos de la dueña, así que quien edita no necesita leer el límite.
CREATE OR REPLACE FUNCTION tramos_dentro_de_la_provincia() RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $$
BEGIN
    IF NEW."Geometria" IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM limite_provincia p WHERE ST_CoveredBy(NEW."Geometria", p.limite)) THEN
        RAISE EXCEPTION 'el tramo % queda fuera de la provincia', coalesce(NEW."Codigo", '(sin código)')
            USING ERRCODE = 'check_violation',
                  HINT = 'La línea tiene que quedar entera dentro del límite de la provincia.';
    END IF;
    RETURN NEW;
END $$;
DROP TRIGGER IF EXISTS "TR_Tramos_Provincia" ON "Tramos";
CREATE TRIGGER "TR_Tramos_Provincia" BEFORE INSERT OR UPDATE OF "Geometria" ON "Tramos"
    FOR EACH ROW EXECUTE FUNCTION tramos_dentro_de_la_provincia();

-- 4 · La capa publicada: lo que abre quien sólo consulta y lo que muestra el mapa. Sin bajas, con los catálogos
-- legibles (ruta, zona, superficie) y las claves de cruce (código de ruta, código de tramo, progresivas).
-- El tramo sin ruta o sin código sale marcado como incompleto. El largo del dibujo, en metros (geography).
CREATE OR REPLACE VIEW capa_tramos AS
SELECT t."Id",
       t."Codigo",
       t."RutaCodigo",
       r."Nombre"                                                   AS "Ruta",
       z."Nombre"                                                   AS "Zona",
       t."ProgresivaOrigenKm",
       t."ProgresivaDestinoKm",
       CASE t."Superficie" WHEN 1 THEN 'pavimentada' WHEN 2 THEN 'no pavimentada' END AS "Superficie",
       (t."Codigo" IS NULL OR t."RutaCodigo" IS NULL)               AS "Incompleto",
       round(ST_Length(t."Geometria"::geography)::numeric, 1)       AS "LargoDelDibujoM",
       t."Geometria"
FROM "Tramos" t
LEFT JOIN "Rutas" r ON r."Codigo" = t."RutaCodigo"
LEFT JOIN "Zonas" z ON z."Id" = r."ZonaId"
WHERE NOT t."DadoDeBaja";
GRANT SELECT ON capa_tramos TO tramos_consulta, tramos_qgis, tramos_aplicacion;
