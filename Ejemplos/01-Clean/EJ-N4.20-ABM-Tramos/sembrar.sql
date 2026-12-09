-- El conjunto de ejemplo del caso de estudio (ILUSTRATIVO), para levantar la API con datos y usar el panel a mano,
-- más 21 tramos de la ruta RN9998, también ILUSTRATIVOS, para que la lista tenga tres páginas de 10.
-- Va después de «dotnet ef database update»: las tablas las crean las migraciones. Se corre una vez, sobre la base vacía.
-- Los números de la superficie y del estado son los códigos del catálogo v1: 1 Pavimentada, 2 NoPavimentada; 1 Detectado.
BEGIN;
INSERT INTO "Zonas" ("Id", "Nombre") VALUES (1, 'Zona Norte'), (2, 'Zona Sur');
INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId") VALUES
    ('RN9999', 'Ruta de ejemplo', 1),
    ('RN9998', 'Ruta del puerto', 1),
    ('RH0001', 'Ruta del sur', 2);
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") VALUES
    ('8f1c2a3e-0000-4000-8000-000000000020', 'RN99990020', 1, 0, 12.5, 'RN9999'),
    ('8f1c2a3e-0000-4000-8000-000000000030', 'RN99990030', 2, 12.5, 20, 'RN9999');
INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") VALUES
    ('0b1c2d3e-0000-4000-8000-000000000325', '8f1c2a3e-0000-4000-8000-000000000020', 3.25, 1.80, 1);
-- RN99980010 a RN99980210: de 5 en 5 km, pavimentados los pares y no pavimentados los impares.
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
SELECT ('8f1c2a3e-0000-4000-8000-9998' || lpad((n * 10)::text, 8, '0'))::uuid,
       'RN9998' || lpad((n * 10)::text, 4, '0'),
       CASE WHEN n % 2 = 0 THEN 1 ELSE 2 END,
       (n - 1) * 5, n * 5, 'RN9998'
FROM generate_series(1, 21) AS n;
COMMIT;
