-- EJ-N9.3 · La base de prueba: la capa de tramos y la cuenta con que edita el técnico.
-- Datos ILUSTRATIVOS. Autor y fecha con un disparador: mecanismo ILUSTRATIVO (en el caso lo decide el ADR
-- de la guía 1); aquí sólo sirve para ver quién y cuándo pegó la línea.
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
CREATE TRIGGER tramo_autor BEFORE INSERT OR UPDATE ON tramo
    FOR EACH ROW EXECUTE FUNCTION marcar_autor();

INSERT INTO tramo (codigo, prog_inicio_km, prog_fin_km, geometria) VALUES
    ('RN99990020', 0,    12.5, ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)),
    ('RN99990030', 12.5, 20,   NULL);

-- La cuenta del técnico: lee la capa y sólo puede cambiar la geometría.
-- La contraseña llega del entorno (TECNICO_PASSWORD); no queda escrita en ningún archivo.
\getenv tecnico_pw TECNICO_PASSWORD
CREATE ROLE tecnico LOGIN PASSWORD :'tecnico_pw';
GRANT SELECT ON tramo TO tecnico;
GRANT UPDATE (geometria) ON tramo TO tecnico;

SELECT codigo, geometria IS NULL AS sin_geometria, modificado_por FROM tramo ORDER BY codigo;
