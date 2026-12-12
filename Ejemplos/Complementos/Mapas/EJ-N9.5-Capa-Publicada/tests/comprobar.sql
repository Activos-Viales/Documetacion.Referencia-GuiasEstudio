-- EJ-N9.5 · Las comprobaciones finales (ON_ERROR_STOP). Se corre con la cuenta de administración.
\set ON_ERROR_STOP 1
\pset null '(sin dato)'
SELECT coalesce("Codigo", '(sin código)') AS codigo, "DadoDeBaja" AS baja, "AutorDelAlta" AS alta_por,
       "AutorDeLaModificacion" AS modificado_por,
       to_char("FechaDeModificacion" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS modificado_el,
       ST_AsText("Geometria", 5) AS geometria,
       ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1)) AS dentro
FROM "Tramos" ORDER BY "Codigo" NULLS LAST;
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM capa_tramos c JOIN "Tramos" t USING ("Id") WHERE t."DadoDeBaja") THEN
        RAISE EXCEPTION 'la capa publicada muestra una baja'; END IF;
    IF (SELECT count(*) FROM capa_tramos) <> (SELECT count(*) FROM "Tramos" WHERE NOT "DadoDeBaja") THEN
        RAISE EXCEPTION 'la capa no tiene todos los tramos vigentes'; END IF;
    IF EXISTS (SELECT 1 FROM "Tramos" WHERE "Geometria" IS NOT NULL
               AND NOT ST_CoveredBy("Geometria", (SELECT limite FROM limite_provincia WHERE id = 1))) THEN
        RAISE EXCEPTION 'hay una línea fuera de la provincia'; END IF;
    IF NOT EXISTS (SELECT 1 FROM capa_tramos WHERE "Incompleto") THEN
        RAISE EXCEPTION 'el tramo sin código ni ruta no sale como incompleto'; END IF;
    RAISE NOTICE 'comprobaciones de EJ-N9.5: todas en verde';
END $$;
