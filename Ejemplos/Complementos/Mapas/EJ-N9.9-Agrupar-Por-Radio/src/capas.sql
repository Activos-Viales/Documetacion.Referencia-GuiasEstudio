-- EJ-N9.9 · Las capas y las observaciones del ejemplo. Todo ILUSTRATIVO: el tramo usa la línea del de EJ-N6.6 (allí, RN99990040), y las
-- observaciones se ubican a una distancia conocida, en metros, para que cada agrupamiento se pueda comprobar a mano.
-- Se guarda en EPSG:4326 (grados) y se mide en EPSG:5348 (POSGAR 2007, faja 6, metros), como en EJ-N9.2.
\echo == capas.sql: la extensión, el tramo, las observaciones y una zona de interés
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE tramo (
    codigo    text PRIMARY KEY,
    geometria geometry(LineString, 4326)
);
INSERT INTO tramo VALUES ('RN99990020', ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326));

-- Un punto sobre el tramo: a la fracción «f» del dibujo, corrido «este_m» y «norte_m» metros.
-- Se calcula en 5348, donde la unidad es el metro, y se guarda en 4326.
CREATE FUNCTION sobre_el_tramo(f float8, este_m float8 DEFAULT 0, norte_m float8 DEFAULT 0)
RETURNS geometry(Point, 4326) LANGUAGE sql STABLE AS $$
    SELECT ST_Transform(
             ST_Translate(ST_LineInterpolatePoint(ST_Transform(geometria, 5348), f), este_m, norte_m),
             4326)::geometry(Point, 4326)
    FROM tramo WHERE codigo = 'RN99990020'
$$;

-- Una observación se ubica con el GPS (geometria) o, sin GPS, por el mojón: ruta y progresiva.
CREATE TABLE observacion (
    id            int PRIMARY KEY,
    clasificacion text NOT NULL,
    geometria     geometry(Point, 4326),
    ruta          text,
    progresiva    numeric(9,3),
    CHECK (geometria IS NOT NULL OR (ruta IS NOT NULL AND progresiva IS NOT NULL))
);

INSERT INTO observacion (id, clasificacion, geometria) VALUES
    (1, 'bache',  sobre_el_tramo(0.20)),
    (2, 'bache',  sobre_el_tramo(0.20, 30, 0)),   -- a 30 m de la 1
    (3, 'fisura', sobre_el_tramo(0.20, 0, 10)),   -- a 10 m de la 1, pero de otra clasificación
    (4, 'bache',  sobre_el_tramo(0.50)),
    (5, 'bache',  sobre_el_tramo(0.50, 0, 40)),   -- a 40 m de la 4
    (6, 'bache',  sobre_el_tramo(0.50, 0, 80)),   -- a 40 m de la 5 y a 80 m de la 4
    (7, 'bache',  sobre_el_tramo(0.80));          -- sola
INSERT INTO observacion (id, clasificacion, ruta, progresiva) VALUES
    (8,  'bache',  'RN9999', 3.250),
    (9,  'bache',  'RN9999', 3.250),
    (10, 'fisura', 'RN9999', 3.250),
    (11, 'bache',  'RN9999', 3.300);

-- La zona de interés que marca planeamiento, con su distancia de aviso (300 m por defecto: un supuesto a calibrar).
CREATE TABLE zona_interes (
    id        int PRIMARY KEY,
    nota      text NOT NULL,
    geometria geometry(Point, 4326) NOT NULL,
    aviso_m   int NOT NULL DEFAULT 300 CHECK (aviso_m > 0)
);
INSERT INTO zona_interes (id, nota, geometria) VALUES (1, 'verificar el bache del relevamiento anterior', sobre_el_tramo(0.30));

-- Dónde está el agente: cuatro posiciones sobre el mismo eje este-oeste que la zona, a 450, 301, 299 y 150 m.
CREATE TABLE posicion_agente (
    id        int PRIMARY KEY,
    geometria geometry(Point, 4326) NOT NULL
);
INSERT INTO posicion_agente VALUES
    (1, sobre_el_tramo(0.30, -450, 0)),
    (2, sobre_el_tramo(0.30, -301, 0)),
    (3, sobre_el_tramo(0.30, -299, 0)),
    (4, sobre_el_tramo(0.30, -150, 0));

SELECT f_table_name AS capa, type AS tipo, srid FROM geometry_columns ORDER BY 1;
