-- EJ-N9.2 · Medir el tramo: en grados, en metros sobre el plano de la faja y en metros sobre el elipsoide.
\pset null '(sin dato)'

\echo '== 1 · los dos sistemas de referencia, como los trae la base (spatial_ref_sys)'
SELECT auth_name || ':' || auth_srid AS src,
       split_part(srtext, '"', 2)     AS nombre,
       proj4text
FROM spatial_ref_sys WHERE srid IN (4326, 5348) ORDER BY srid;

\echo '== 2 · el largo del tramo dibujado, de tres maneras'
SELECT codigo,
       ST_Length(geometria)                       AS largo_en_4326_grados,
       ST_Length(ST_Transform(geometria, 5348))   AS largo_en_5348_m,
       ST_Length(geometria::geography)            AS largo_geography_m,
       ST_Length(ST_Transform(geometria, 5348)) - ST_Length(geometria::geography) AS diferencia_m
FROM tramo WHERE codigo = 'RN99990020';

\echo '== 3 · progresiva frente a geometría: el largo de negocio y el largo del dibujo'
SELECT codigo,
       (prog_fin_km - prog_inicio_km) * 1000              AS largo_por_progresivas_m,
       round(ST_Length(geometria::geography)::numeric, 1) AS largo_del_dibujo_m,
       round(((prog_fin_km - prog_inicio_km) * 1000 - ST_Length(geometria::geography))::numeric, 1)
                                                          AS diferencia_m
FROM tramo ORDER BY codigo;

\echo '== 4 · el tramo sin dibujo sigue en la red: se ubica por progresivas y no tiene largo medido'
SELECT codigo, prog_inicio_km, prog_fin_km,
       geometria IS NULL                    AS sin_geometria,
       ST_Length(geometria::geography)      AS largo_del_dibujo_m
FROM tramo WHERE codigo = 'RN99990030';

\echo '== 5 · el km 3,25 del bacheo, ubicado sobre el dibujo de dos maneras'
-- a) como fracción del rango de progresivas: 3,25 / 12,5 del dibujo
-- b) como distancia sobre el dibujo: 3.250 m medidos desde el inicio de la línea
-- La última columna mide lo mismo que la anterior, pero sobre geometry: en el plano de los grados, sin pasar a metros.
WITH t AS (
    SELECT geometria, prog_inicio_km, prog_fin_km, ST_Length(geometria::geography) AS largo_m
    FROM tramo WHERE codigo = 'RN99990020'
), b AS (
    SELECT bacheo.geometria AS punto_dibujado, bacheo.progresiva_km FROM bacheo
)
SELECT round(((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::numeric, 4) AS fraccion_por_progresivas,
       round((b.progresiva_km * 1000 / t.largo_m)::numeric, 4)                                        AS fraccion_por_metros,
       ST_AsText(ST_LineInterpolatePoint(t.geometria, ((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::float8), 5) AS punto_a,
       ST_AsText(ST_LineInterpolatePoint(t.geometria, b.progresiva_km * 1000 / t.largo_m), 5)                                                AS punto_b,
       round(ST_Distance(ST_LineInterpolatePoint(t.geometria, ((b.progresiva_km - t.prog_inicio_km) / (t.prog_fin_km - t.prog_inicio_km))::float8)::geography,
                         ST_LineInterpolatePoint(t.geometria, b.progresiva_km * 1000 / t.largo_m)::geography)::numeric, 1)                  AS distancia_a_b_m,
       round(ST_Distance(b.punto_dibujado::geography, t.geometria::geography)::numeric, 1)                                                 AS punto_dibujado_a_la_linea_m,
       ST_Distance(b.punto_dibujado, t.geometria)                                                                                          AS punto_dibujado_a_la_linea_en_geometry
FROM t, b;

\echo '== 6 · «a menos de 20»: en 4326 el 20 son grados; con geography, metros'
-- Un punto de prueba a unos 800 m del tramo (ILUSTRATIVO).
WITH p AS (SELECT ST_GeomFromText('POINT(-58.38 -34.6)', 4326) AS g)
SELECT round(ST_Distance(t.geometria::geography, p.g::geography)::numeric, 1) AS distancia_m,
       ST_DWithin(t.geometria, p.g, 20)                                        AS a_menos_de_20_en_4326,
       ST_DWithin(t.geometria::geography, p.g::geography, 20)                  AS a_menos_de_20_m
FROM tramo t, p WHERE t.codigo = 'RN99990020';

\echo '== 7 · lo que no pide reproyectar: si dos geometrías se cruzan da lo mismo en 4326 y en 5348'
WITH cruce AS (SELECT ST_GeomFromText('LINESTRING(-58.38 -34.58, -58.37 -34.64)', 4326) AS g)
SELECT ST_Intersects(t.geometria, cruce.g)                                         AS se_cruzan_en_4326,
       ST_Intersects(ST_Transform(t.geometria, 5348), ST_Transform(cruce.g, 5348)) AS se_cruzan_en_5348
FROM tramo t, cruce WHERE t.codigo = 'RN99990020';

\echo '== 8 · sumar un tipo de elemento es sumar una capa: la alcantarilla, como punto'
CREATE TABLE alcantarilla (
    id            serial PRIMARY KEY,
    tramo_id      int NOT NULL REFERENCES tramo(id),
    progresiva_km numeric(8,3) NOT NULL,
    geometria     geometry(Point, 4326)
);
SELECT f_table_name AS capa, f_geometry_column AS columna, type AS tipo, srid
FROM geometry_columns ORDER BY 1;
\d tramo
