-- EJ-N9.2 · Comprobaciones: si alguna no se cumple, psql termina con error (ON_ERROR_STOP).
DO $$
DECLARE
    grados float8; m5348 float8; mgeo float8; n int;
BEGIN
    -- Cada capa con un solo tipo de geometría y el mismo sistema de referencia.
    SELECT count(*) INTO n FROM geometry_columns
    WHERE (f_table_name, type, srid) IN (('tramo','LINESTRING',4326), ('bacheo','POINT',4326), ('alcantarilla','POINT',4326));
    IF n <> 3 THEN RAISE EXCEPTION 'capas: se esperaban 3 declaradas con su tipo y 4326, hay %', n; END IF;

    SELECT ST_Length(geometria), ST_Length(ST_Transform(geometria, 5348)), ST_Length(geometria::geography)
      INTO grados, m5348, mgeo
    FROM tramo WHERE codigo = 'RN99990020';
    -- En 4326 el número sale en grados: muy chico para ser metros o kilómetros de un tramo de 5 km.
    IF grados >= 1 THEN RAISE EXCEPTION 'largo en 4326: % no parece estar en grados', grados; END IF;
    -- En metros, el plano de la faja y el elipsoide difieren en menos de 2 m sobre unos 5 km.
    IF m5348 NOT BETWEEN 5000 AND 5200 THEN RAISE EXCEPTION 'largo en 5348 fuera de rango: %', m5348; END IF;
    IF mgeo  NOT BETWEEN 5000 AND 5200 THEN RAISE EXCEPTION 'largo geography fuera de rango: %', mgeo; END IF;
    IF abs(m5348 - mgeo) >= 2 THEN RAISE EXCEPTION 'diferencia 5348 - geography: % m', m5348 - mgeo; END IF;

    -- El tramo sin dibujo existe y no tiene largo medido.
    SELECT count(*) INTO n FROM tramo WHERE codigo = 'RN99990030' AND geometria IS NULL;
    IF n <> 1 THEN RAISE EXCEPTION 'RN99990030 sin geometría: se esperaba 1, hay %', n; END IF;

    -- Las fallas provocadas no dejaron filas.
    SELECT count(*) INTO n FROM tramo WHERE codigo = 'RN99990040';
    IF n <> 0 THEN RAISE EXCEPTION 'quedó RN99990040'; END IF;
    SELECT count(*) INTO n FROM bacheo;
    IF n <> 1 THEN RAISE EXCEPTION 'bacheos: se esperaba 1, hay %', n; END IF;

    RAISE NOTICE 'comprobaciones de EJ-N9.2: todas en verde (4326 = % grados; 5348 = % m; geography = % m)',
        round(grados::numeric, 6), round(m5348::numeric, 3), round(mgeo::numeric, 3);
END $$;
