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

