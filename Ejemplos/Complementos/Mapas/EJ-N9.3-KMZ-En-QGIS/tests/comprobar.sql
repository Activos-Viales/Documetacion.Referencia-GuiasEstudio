-- EJ-N9.3 · La consulta que muestra capa, autor y fecha, y las comprobaciones (ON_ERROR_STOP).
\set ON_ERROR_STOP 1
\pset null '(sin dato)'
SELECT 'tramo'                                      AS capa,
       codigo,
       modificado_por                               AS autor,
       to_char(modificado_el AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS') || ' UTC' AS fecha,
       ST_AsText(geometria, 5)                      AS geometria,
       ST_NDims(geometria)                          AS dimensiones,
       ST_SRID(geometria)                           AS srid,
       round(ST_Length(geometria::geography)::numeric, 1) AS largo_m
FROM tramo ORDER BY codigo;

DO $$
DECLARE r record;
BEGIN
    SELECT * INTO r FROM tramo WHERE codigo = 'RN99990030';
    IF r.geometria IS NULL           THEN RAISE EXCEPTION 'RN99990030 sigue sin geometría'; END IF;
    IF r.modificado_por <> 'tecnico' THEN RAISE EXCEPTION 'autor: % (se esperaba tecnico)', r.modificado_por; END IF;
    IF ST_NDims(r.geometria) <> 2    THEN RAISE EXCEPTION 'la línea guardada tiene % dimensiones', ST_NDims(r.geometria); END IF;
    IF ST_NPoints(r.geometria) <> 3  THEN RAISE EXCEPTION 'la línea guardada tiene % puntos', ST_NPoints(r.geometria); END IF;
    SELECT * INTO r FROM tramo WHERE codigo = 'RN99990020';
    IF r.modificado_por <> 'postgres' THEN RAISE EXCEPTION 'RN99990020 cambió de autor: %', r.modificado_por; END IF;
    RAISE NOTICE 'comprobaciones de EJ-N9.3: todas en verde';
END $$;
