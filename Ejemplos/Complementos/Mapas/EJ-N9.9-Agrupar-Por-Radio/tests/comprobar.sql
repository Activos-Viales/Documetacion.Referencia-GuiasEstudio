-- EJ-N9.9 · Comprobaciones: si alguna no se cumple, psql termina con error (ON_ERROR_STOP).
\echo == comprobar.sql
CREATE FUNCTION grupos_como_texto(radio_m float8) RETURNS text LANGUAGE sql STABLE AS $$
    SELECT string_agg(array_to_string(ids, ','), ' | ' ORDER BY ids) FROM grupos(radio_m)
$$;

DO $$
DECLARE
    t text; d float8; n int;
BEGIN
    -- Las distancias del armado son las pedidas (en 5348, con 1 cm de tolerancia).
    SELECT ST_Distance(ST_Transform(a.geometria, 5348), ST_Transform(b.geometria, 5348)) INTO d
    FROM observacion a, observacion b WHERE a.id = 4 AND b.id = 6;
    IF abs(d - 80) > 0.01 THEN RAISE EXCEPTION 'distancia 4-6: se esperaban 80 m, da %', d; END IF;

    -- Radio 50: 1 y 2 juntas (30 m); 3 sola (otra clasificación, a 10 m); 4, 5 y 6 juntas por encadenamiento
    -- (4 y 6 están a 80 m); 7 sola; por mojón, 8 y 9 juntas, 10 sola (fisura) y 11 sola (otra progresiva).
    t := grupos_como_texto(50);
    IF t <> '1,2 | 3 | 4,5,6 | 7 | 8,9 | 10 | 11' THEN RAISE EXCEPTION 'radio 50: %', t; END IF;

    -- Radio 20: ninguna observación con GPS queda con otra.
    t := grupos_como_texto(20);
    IF t <> '1 | 2 | 3 | 4 | 5 | 6 | 7 | 8,9 | 10 | 11' THEN RAISE EXCEPTION 'radio 20: %', t; END IF;

    -- ST_ClusterDBSCAN con minpoints 1 da los mismos grupos que ST_ClusterWithinWin sobre estos datos.
    -- Cada par de observaciones está junto con un método si y sólo si lo está con el otro.
    SELECT count(*) INTO n FROM (
        SELECT id, clasificacion,
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER w AS a,
               ST_ClusterDBSCAN(ST_Transform(geometria, 5348), eps => 50, minpoints => 1) OVER w AS b
        FROM observacion WHERE geometria IS NOT NULL
        WINDOW w AS (PARTITION BY clasificacion)) p
    JOIN (
        SELECT id, clasificacion,
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER w AS a,
               ST_ClusterDBSCAN(ST_Transform(geometria, 5348), eps => 50, minpoints => 1) OVER w AS b
        FROM observacion WHERE geometria IS NOT NULL
        WINDOW w AS (PARTITION BY clasificacion)) q
      ON p.clasificacion = q.clasificacion AND p.id < q.id
    WHERE (p.a = q.a) <> (p.b = q.b);
    IF n <> 0 THEN RAISE EXCEPTION 'DBSCAN (minpoints 1) y ClusterWithinWin difieren en % pares', n; END IF;

    -- El aviso: a 299 m avisa, a 301 m no.
    SELECT count(*) INTO n FROM posicion_agente p, zona_interes z
    WHERE ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m);
    IF n <> 2 THEN RAISE EXCEPTION 'avisos: se esperaban 2 (299 y 150 m), hay %', n; END IF;
    PERFORM 1 FROM posicion_agente p, zona_interes z
    WHERE p.id = 2 AND ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m);
    IF FOUND THEN RAISE EXCEPTION 'la posición a 301 m no tendría que avisar'; END IF;

    RAISE NOTICE 'comprobar.sql: todas en verde';
END $$;
