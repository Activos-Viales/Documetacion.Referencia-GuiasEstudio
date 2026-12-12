-- EJ-N9.10 · La base de prueba de la prueba exploratoria: la capa de tramos y tres cuentas.
-- Datos ILUSTRATIVOS. Autor y fecha con un disparador: mecanismo ILUSTRATIVO (en el caso lo decide el ADR
-- de la guía 1). Las contraseñas llegan del entorno; no quedan escritas en ningún archivo.
\set ON_ERROR_STOP 1
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE tramo (
    id              serial PRIMARY KEY,
    codigo          text NOT NULL UNIQUE,
    prog_inicio_km  numeric(8,3) NOT NULL,
    prog_fin_km     numeric(8,3) NOT NULL,
    geometria       geometry(LineString, 4326),
    modificado_por  text NOT NULL DEFAULT current_user,
    modificado_el   timestamptz NOT NULL DEFAULT now()
);
CREATE FUNCTION marcar_autor() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    NEW.modificado_por := current_user;
    NEW.modificado_el  := now();
    RETURN NEW;
END $$;
CREATE TRIGGER tramo_autor BEFORE INSERT OR UPDATE ON tramo FOR EACH ROW EXECUTE FUNCTION marcar_autor();

INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria) VALUES
    ('RN99990020', 0,    12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)),
    ('RN99990030', 12.5, 20,   NULL);

-- La cuenta de la importación: lee los tramos y sólo puede cambiar la geometría.
\getenv importador_pw IMPORTADOR_PASSWORD
CREATE ROLE importador_kmz LOGIN PASSWORD :'importador_pw';
GRANT SELECT ON tramo TO importador_kmz;
GRANT UPDATE (geometria) ON tramo TO importador_kmz;

-- La cuenta de la aplicación, como en la guía 1: escribe los datos de negocio, no la geometría.
\getenv app_pw APP_PASSWORD
CREATE ROLE app_tramos LOGIN PASSWORD :'app_pw';
GRANT SELECT, INSERT (codigo, prog_inicio_km, prog_fin_km) ON tramo TO app_tramos;
GRANT UPDATE (codigo, prog_inicio_km, prog_fin_km) ON tramo TO app_tramos;
GRANT USAGE ON SEQUENCE tramo_id_seq TO app_tramos;

SELECT codigo, geometria IS NULL AS sin_geometria FROM tramo ORDER BY codigo;
