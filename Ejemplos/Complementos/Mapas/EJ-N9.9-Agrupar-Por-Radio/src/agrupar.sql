-- EJ-N9.9 · Agrupar por radio y avisar por cercanía.
\echo == agrupar.sql
\pset footer off

-- La regla del caso: se agrupan las observaciones cercanas Y de la misma clasificación; las ubicadas por mojón,
-- si coinciden en ruta, progresiva y clasificación. El radio es un parámetro: se cambia sin tocar la consulta.
CREATE FUNCTION grupos(radio_m float8)
RETURNS TABLE (grupo text, clasificacion text, ids int[], como text) LANGUAGE sql STABLE AS $$
    WITH por_gps AS (
        SELECT id, clasificacion,
               -- ST_ClusterWithinWin: dos puntos quedan en el mismo grupo si están a menos de radio_m,
               -- directamente o a través de otros (encadenado). Se mide en 5348: metros.
               ST_ClusterWithinWin(ST_Transform(geometria, 5348), radio_m)
                   OVER (PARTITION BY clasificacion) AS n
        FROM observacion WHERE geometria IS NOT NULL
    )
    SELECT 'gps ' || clasificacion || ' ' || n, clasificacion, array_agg(id ORDER BY id), 'radio ' || radio_m || ' m'
    FROM por_gps GROUP BY clasificacion, n
    UNION ALL
    SELECT 'mojón ' || ruta || ' km ' || progresiva || ' ' || clasificacion, clasificacion, array_agg(id ORDER BY id),
           'misma ruta, progresiva y clasificación'
    FROM observacion WHERE geometria IS NULL GROUP BY ruta, progresiva, clasificacion
    ORDER BY 3
$$;

\echo
\echo -- 1 · las distancias que importan, en metros (5348 y elipsoide)
SELECT a.id AS de, b.id AS a, a.clasificacion || ' / ' || b.clasificacion AS clasificaciones,
       round(ST_Distance(ST_Transform(a.geometria, 5348), ST_Transform(b.geometria, 5348))::numeric, 2) AS m_5348,
       round(ST_Distance(a.geometria::geography, b.geometria::geography)::numeric, 2) AS m_geography
FROM observacion a JOIN observacion b ON (a.id, b.id) IN ((1,2), (1,3), (4,5), (5,6), (4,6), (6,7))
ORDER BY 1, 2;

\echo
\echo -- 2 · radio 50 m, el valor por defecto (un supuesto a calibrar)
SELECT * FROM grupos(50);

\echo
\echo -- 3 · el mismo pedido con radio 20 m: se cambia el número, no la consulta
SELECT * FROM grupos(20);

\echo
\echo -- 4 · radio 100 m
SELECT * FROM grupos(100);

\echo
\echo -- 5 · el aviso por cercanía: ¿el agente está a menos de la distancia de aviso de la zona?
SELECT p.id AS posicion, z.aviso_m,
       round(ST_Distance(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348))::numeric, 2) AS m_5348,
       ST_DWithin(ST_Transform(p.geometria, 5348), ST_Transform(z.geometria, 5348), z.aviso_m) AS avisa
FROM posicion_agente p CROSS JOIN zona_interes z ORDER BY 1;

\echo
\echo -- 6 · cuánto anticipa el aviso: 300 m a 60 km/h, en segundos
SELECT 300 / (60 / 3.6) AS segundos_a_60_kmh;
