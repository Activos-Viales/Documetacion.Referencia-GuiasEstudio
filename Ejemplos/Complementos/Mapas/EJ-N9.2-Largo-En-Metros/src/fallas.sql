-- EJ-N9.2 · Fallas provocadas: lo que la columna con tipo y sistema rechaza (y lo que no).
-- Se corre sin ON_ERROR_STOP: cada orden muestra su error y, después, su código (SQLSTATE; 00000 es «sin error»).

\echo '== F1 · un punto en la capa de tramos (que es de líneas)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('POINT(-58.3 -34.65)', 4326));
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F2 · una línea en la capa de bacheos (que es de puntos)'
INSERT INTO bacheo (tramo_id, progresiva_km, area_m2, geometria)
SELECT id, 4, 1.00, ST_GeomFromText('LINESTRING(-58.39 -34.6, -58.38 -34.61)', 4326)
FROM tramo WHERE codigo = 'RN99990020';
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F3 · una línea en otro sistema (5348, en metros) en la columna de 4326'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
SELECT 'RN99990040', 20, 31.5, ST_Transform(ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.3 -34.65)', 4326), 5348);
\echo 'SQLSTATE:' :SQLSTATE

\echo '== F4 · la misma línea sin sistema declarado (SRID 0)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.3 -34.65)'));
\echo 'SQLSTATE:' :SQLSTATE
SELECT codigo, ST_SRID(geometria) AS srid_guardado FROM tramo WHERE codigo = 'RN99990040';
DELETE FROM tramo WHERE codigo = 'RN99990040';

\echo '== F5 · una línea en metros (como de 5348) sin sistema declarado (SRID 0)'
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990040', 20, 31.5, ST_GeomFromText('LINESTRING(6460000 6170000, 6464500 6166700)'));
\echo 'SQLSTATE:' :SQLSTATE
SELECT codigo, ST_SRID(geometria) AS srid_guardado, ST_AsText(geometria) AS como_quedo
FROM tramo WHERE codigo = 'RN99990040';
DELETE FROM tramo WHERE codigo = 'RN99990040';
