-- EJ-N6.6 · paso «leer»: en un contenedor nuevo, ¿sigue el tramo?
SELECT extname, extversion FROM pg_extension WHERE extname = 'postgis';

SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
       round(ST_Length(geom::geography)) AS metros
FROM tramo;
