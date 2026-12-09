-- EJ-N9.2 · Las capas del caso: un tipo de geometría por capa y un solo sistema de referencia.
-- Datos ILUSTRATIVOS: los códigos y progresivas son los del conjunto de ejemplo del caso; la línea es
-- inventada (no es una ruta real). El sistema de referencia del proyecto es «(dato a completar)»: aquí
-- se guarda en EPSG:4326 (WGS 84, grados) y se mide en EPSG:5348 (POSGAR 2007 / Argentina faja 6),
-- los dos como parámetro ILUSTRATIVO.

\echo '== capas.sql: la extensión y dos capas'
CREATE EXTENSION IF NOT EXISTS postgis;

-- Capa 1: el tramo es una línea. La columna dice el tipo (LineString) y el sistema (4326).
CREATE TABLE tramo (
    id              serial PRIMARY KEY,
    codigo          text NOT NULL UNIQUE,
    prog_inicio_km  numeric(8,3) NOT NULL,   -- dato de negocio: dónde empieza, en km de la ruta
    prog_fin_km     numeric(8,3) NOT NULL,
    geometria       geometry(LineString, 4326) -- dato cartográfico: puede faltar
);

-- Capa 2: el bacheo es un punto. Otro tipo de elemento, otra capa, con su propio tipo de geometría.
CREATE TABLE bacheo (
    id              serial PRIMARY KEY,
    tramo_id        int NOT NULL REFERENCES tramo(id),
    progresiva_km   numeric(8,3) NOT NULL,
    area_m2         numeric(6,2) NOT NULL,
    geometria       geometry(Point, 4326)
);

\echo '== los datos del ejemplo'
-- RN99990020: de 0 a 12,5 km según sus progresivas, con una línea dibujada.
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990020', 0, 12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326));

-- RN99990030: de 12,5 a 20 km según sus progresivas, todavía sin dibujo.
INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria)
VALUES ('RN99990030', 12.5, 20, NULL);

-- El bacheo del caso: sobre RN99990020, en el km 3,25, de 1,80 m². Su punto se dibujó aparte.
INSERT INTO bacheo (tramo_id, progresiva_km, area_m2, geometria)
SELECT id, 3.25, 1.80, ST_GeomFromText('POINT(-58.387 -34.6052)', 4326)
FROM tramo WHERE codigo = 'RN99990020';

\echo '== qué capas quedaron declaradas (geometry_columns)'
SELECT f_table_name AS capa, f_geometry_column AS columna, type AS tipo, srid
FROM geometry_columns ORDER BY 1;
