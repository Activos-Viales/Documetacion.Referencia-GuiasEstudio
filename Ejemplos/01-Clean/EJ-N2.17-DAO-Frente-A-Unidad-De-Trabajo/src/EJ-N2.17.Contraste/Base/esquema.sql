-- Las cuatro tablas del caso, como las deja la cadena (migraciones Inicial y Bacheos de EJ-N3.3),
-- escritas a mano: en el mundo del DAO, el SQL lo escribe uno. Se borran y se vuelven a crear en cada corrida.
DROP TABLE IF EXISTS "Bacheos", "Tramos", "Rutas", "Zonas";

CREATE TABLE "Zonas" (
    "Id"     integer               NOT NULL,
    "Nombre" character varying(60) NOT NULL,
    CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");

CREATE TABLE "Rutas" (
    "Codigo" character varying(6)   NOT NULL,
    "Nombre" character varying(100) NOT NULL,
    "ZonaId" integer                NOT NULL,
    CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
    CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "Tramos" (
    "Id"                  uuid                  NOT NULL,
    "Codigo"              character varying(10),
    "Superficie"          integer               NOT NULL,
    "ProgresivaOrigenKm"  numeric(9,3)          NOT NULL,
    "ProgresivaDestinoKm" numeric(9,3)          NOT NULL,
    "RutaCodigo"          character varying(6),
    CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
    CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
);
-- El código no se repite: la base es la segunda defensa (diccionario de datos v1, fila «Código»).
CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");

CREATE TABLE "Bacheos" (
    "Id"           uuid         NOT NULL,
    "TramoId"      uuid         NOT NULL,
    "ProgresivaKm" numeric(9,3) NOT NULL,
    "AreaM2"       numeric(7,2) NOT NULL,
    "Estado"       integer      NOT NULL,
    CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
);

-- Variante D: el acto en la base. Un procedimiento que valida, bloquea la fila del tramo, escribe las dos
-- tablas y asienta: si una instrucción falla, PostgreSQL deshace todo el CALL. Desde .NET es una sola orden,
-- sin ninguna transacción abierta por el programa. Es una forma ILUSTRATIVA, no una recomendación.
CREATE OR REPLACE PROCEDURE registrar_bacheo_y_completar_tramo(
    p_bacheo uuid, p_tramo uuid, p_progresiva numeric, p_area numeric, p_codigo varchar)
LANGUAGE plpgsql AS $$
DECLARE
    t "Tramos"%ROWTYPE;
BEGIN
    SELECT * INTO t FROM "Tramos" WHERE "Id" = p_tramo FOR UPDATE;   -- bloquea la fila hasta el final
    IF NOT FOUND THEN
        RAISE EXCEPTION 'El tramo % no existe', p_tramo;
    END IF;
    IF t."Codigo" IS NOT NULL THEN
        RAISE EXCEPTION 'El tramo ya tiene código';
    END IF;
    IF p_progresiva < t."ProgresivaOrigenKm" OR p_progresiva > t."ProgresivaDestinoKm" THEN
        RAISE EXCEPTION 'El bacheo tiene que estar dentro del tramo';
    END IF;
    INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado")
    VALUES (p_bacheo, p_tramo, p_progresiva, p_area, 1);
    UPDATE "Tramos" SET "Codigo" = p_codigo, "RutaCodigo" = left(p_codigo, 6) WHERE "Id" = p_tramo;
END
$$;
