-- EJ-N9.9 · Fallas provocadas: cada una cambia UNA cosa de la consulta buena (src/agrupar.sql).
\echo == fallas.sql
\pset footer off

\echo
\echo -- F1 · el radio en el sistema guardado (4326): «50» son 50 grados, no 50 metros
SELECT clasificacion, n AS grupo, array_agg(id ORDER BY id) AS ids
FROM (SELECT id, clasificacion, ST_ClusterWithinWin(geometria, 50) OVER (PARTITION BY clasificacion) AS n
      FROM observacion WHERE geometria IS NOT NULL) g
GROUP BY clasificacion, n ORDER BY 3;

\echo
\echo -- F2 · sin separar por clasificación: la fisura 3 cae en el grupo de los baches 1 y 2
SELECT n AS grupo, array_agg(id ORDER BY id) AS ids, array_agg(DISTINCT clasificacion) AS clasificaciones
FROM (SELECT id, clasificacion, ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER () AS n
      FROM observacion WHERE geometria IS NOT NULL) g
GROUP BY n ORDER BY 2;

\echo
\echo -- F3 · todas las observaciones a la misma ventana: las ubicadas por mojón no tienen geometría y quedan sin grupo
SELECT id, clasificacion, ruta, progresiva,
       ST_ClusterWithinWin(ST_Transform(geometria, 5348), 50) OVER (PARTITION BY clasificacion) AS grupo
FROM observacion ORDER BY id;
