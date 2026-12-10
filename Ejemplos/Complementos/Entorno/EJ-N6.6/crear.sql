-- EJ-N6.6 · paso «crear»: la extensión, la tabla y un tramo sintético.
-- Los datos son ILUSTRATIVO: el código y la línea no son de ninguna ruta real.
\echo '-- versiones'
SELECT version();
CREATE EXTENSION IF NOT EXISTS postgis;
SELECT postgis_lib_version() AS postgis;

\echo '-- la tabla y el tramo sintético'
CREATE TABLE tramo (
  id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  codigo     text NOT NULL UNIQUE,
  superficie text NOT NULL,
  geom       geometry(LineString, 4326) NOT NULL
);

INSERT INTO tramo (codigo, superficie, geom)
VALUES ('RN99990040', 'Pavimentada',
        ST_GeomFromText('LINESTRING(-58.4000 -34.6000, -58.3500 -34.6200)', 4326));

SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
       round(ST_Length(geom::geography)) AS metros
FROM tramo;
