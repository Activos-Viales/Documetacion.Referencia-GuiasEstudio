CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE TABLE "Zonas" (
        "Id" integer NOT NULL,
        "Nombre" character varying(60) NOT NULL,
        CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE TABLE "Rutas" (
        "Codigo" character varying(6) NOT NULL,
        "Nombre" character varying(100) NOT NULL,
        "ZonaId" integer NOT NULL,
        CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
        CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE TABLE "Tramos" (
        "Id" uuid NOT NULL,
        "Codigo" character varying(10),
        "Superficie" integer NOT NULL,
        "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
        "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
        "RutaCodigo" character varying(6),
        CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
        CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
        CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209052518_Inicial', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209054648_Bacheos') THEN
    CREATE TABLE "Bacheos" (
        "Id" uuid NOT NULL,
        "TramoId" uuid NOT NULL,
        "ProgresivaKm" numeric(9,3) NOT NULL,
        "AreaM2" numeric(7,2) NOT NULL,
        "Estado" integer NOT NULL,
        CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209054648_Bacheos') THEN
    CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209054648_Bacheos') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209054648_Bacheos', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    ALTER TABLE "Tramos" ADD "AutorDeLaModificacion" character varying(100) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    ALTER TABLE "Tramos" ADD "AutorDelAlta" character varying(100) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    ALTER TABLE "Tramos" ADD "FechaDeAlta" timestamp with time zone NOT NULL DEFAULT (now());
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    ALTER TABLE "Tramos" ADD "FechaDeModificacion" timestamp with time zone NOT NULL DEFAULT (now());
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    ALTER TABLE "Tramos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                         ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;

    DO $$
    BEGIN
      IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
        CREATE ROLE tramos_aplicacion NOLOGIN;
      END IF;
      IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
        CREATE ROLE tramos_qgis NOLOGIN;
      END IF;
    END $$;

    GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
    GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
    GRANT SELECT, INSERT, UPDATE ON "Bacheos" TO tramos_aplicacion;

    CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
    BEGIN
      IF TG_OP = 'INSERT' THEN
        NEW."FechaDeAlta" := now();
      ELSE
        NEW."FechaDeAlta" := OLD."FechaDeAlta";
        NEW."AutorDelAlta" := OLD."AutorDelAlta";
      END IF;
      NEW."FechaDeModificacion" := now();
      IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
        IF TG_OP = 'INSERT' THEN
          NEW."AutorDelAlta" := session_user;
        END IF;
        NEW."AutorDeLaModificacion" := session_user;
      END IF;
      RETURN NEW;
    END $$;

    CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
      FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209113244_Trazabilidad') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209113244_Trazabilidad', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    ALTER TABLE "Bacheos" ADD "AutorDeLaModificacion" character varying(100) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    ALTER TABLE "Bacheos" ADD "AutorDelAlta" character varying(100) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    ALTER TABLE "Bacheos" ADD "FechaDeAlta" timestamp with time zone NOT NULL DEFAULT (now());
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    ALTER TABLE "Bacheos" ADD "FechaDeModificacion" timestamp with time zone NOT NULL DEFAULT (now());
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    ALTER TABLE "Bacheos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                          ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;
    CREATE TRIGGER "TR_Bacheos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Bacheos"
      FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209224918_TrazabilidadDelBacheo') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209224918_TrazabilidadDelBacheo', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    CREATE TABLE "EstadosDeBacheo" (
        "Codigo" integer NOT NULL,
        "Nombre" character varying(40) NOT NULL,
        "Descripcion" character varying(100) NOT NULL,
        CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    CREATE TABLE "Superficies" (
        "Codigo" integer NOT NULL,
        "Nombre" character varying(40) NOT NULL,
        "Descripcion" character varying(100) NOT NULL,
        CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    CREATE TABLE "TiposDeActivo" (
        "Codigo" integer NOT NULL,
        "Nombre" character varying(60) NOT NULL,
        "Naturaleza" character varying(10),
        CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
    VALUES (1, 'Registrado, sin reparar', 'Detectado');
    INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
    VALUES (2, 'Registrado como reparado', 'Reparado');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
    VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
    INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
    VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (1, 'Puntual', 'Bacheo o daño de pavimento');
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (2, 'Lineal', 'Señal horizontal');
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (3, 'Puntual', 'Señal vertical');
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (4, 'Lineal', 'Banquina');
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (5, NULL, 'Alcantarilla');
    INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
    VALUES (6, NULL, 'Defensa');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209233015_CatalogoV1') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209233015_CatalogoV1', '10.0.12');
    END IF;
END $EF$;
COMMIT;

