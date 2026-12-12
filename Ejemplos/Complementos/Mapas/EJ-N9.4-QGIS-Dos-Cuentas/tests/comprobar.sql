-- EJ-N9.4 · La consulta que muestra capa, autor y fecha, y las comprobaciones (ON_ERROR_STOP).
\set ON_ERROR_STOP 1
\pset null '(sin dato)'
SELECT 'Tramos'                                                                      AS capa,
       "Codigo"                                                                      AS codigo,
       "AutorDelAlta"                                                                AS alta_por,
       to_char("FechaDeAlta" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC'  AS alta_el,
       "AutorDeLaModificacion"                                                       AS modificado_por,
       to_char("FechaDeModificacion" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS modificado_el,
       ST_AsText("Geometria", 5)                                                     AS geometria,
       "ProgresivaOrigenKm"                                                          AS prog_origen_km
FROM "Tramos" ORDER BY "Codigo";

DO $$
DECLARE r record;
BEGIN
    IF (SELECT count(*) FROM "Tramos") <> 2 THEN RAISE EXCEPTION 'se borró un tramo'; END IF;
    FOR r IN SELECT * FROM "Tramos" LOOP
        IF r."Geometria" IS NULL THEN RAISE EXCEPTION '% sigue sin línea', r."Codigo"; END IF;
        IF r."AutorDeLaModificacion" <> 'tramos_tecnico' THEN
            RAISE EXCEPTION '% · modificación firmada por % (se esperaba tramos_tecnico)', r."Codigo", r."AutorDeLaModificacion";
        END IF;
        IF r."FechaDeModificacion" <= r."FechaDeAlta" THEN RAISE EXCEPTION '% · la fecha de modificación no avanzó', r."Codigo"; END IF;
    END LOOP;
    IF (SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990020') <> 'ana.carga' THEN RAISE EXCEPTION 'cambió el autor del alta'; END IF;
    IF (SELECT "ProgresivaOrigenKm" FROM "Tramos" WHERE "Codigo" = 'RN99990030') <> 12.5 THEN RAISE EXCEPTION 'cambió la progresiva'; END IF;
    IF (SELECT ST_AsText("Geometria", 5) FROM "Tramos" WHERE "Codigo" = 'RN99990020') <> 'LINESTRING(-58.4 -34.6,-58.35 -34.62)' THEN
        RAISE EXCEPTION 'la línea de RN99990020 no es la que dibujó el técnico';
    END IF;
    RAISE NOTICE 'comprobaciones de EJ-N9.4: todas en verde';
END $$;
