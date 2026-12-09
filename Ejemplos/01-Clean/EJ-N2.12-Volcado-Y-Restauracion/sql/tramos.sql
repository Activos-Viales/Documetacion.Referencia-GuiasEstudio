-- Los dos tramos del conjunto de ejemplo, dados de alta con la cuenta de la aplicación.
-- Superficie: 1 = pavimentada, 2 = no pavimentada (el enum de Domain).
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") VALUES
    ('3f1c2a10-0000-4000-8000-000000000020', 'RN99990020', 1, 0, 12.5, 'RN9999'),
    ('3f1c2a10-0000-4000-8000-000000000030', 'RN99990030', 2, 12.5, 20, 'RN9999');
