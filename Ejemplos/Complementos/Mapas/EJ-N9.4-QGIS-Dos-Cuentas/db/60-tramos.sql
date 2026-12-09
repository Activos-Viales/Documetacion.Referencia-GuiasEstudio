-- 60-tramos.sql · lo corre la imagen una sola vez, después de las zonas y las rutas (50-datos.sql, de EJ-N2.12).
-- Los dos tramos del conjunto de ejemplo, dados de alta por la aplicación, sin dibujo: la línea la pone el técnico
-- desde QGIS. La aplicación informa el autor (la persona de la sesión); la base le cree porque su cuenta está en el
-- rol tramos_aplicacion. Autores y datos ILUSTRATIVOS.
SET SESSION AUTHORIZATION tramos_app;
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                      "AutorDelAlta", "AutorDeLaModificacion") VALUES
    ('3f1c2a10-0000-4000-8000-000000000020', 'RN99990020', 1, 0,    12.5, 'RN9999', 'ana.carga',  'ana.carga'),
    ('3f1c2a10-0000-4000-8000-000000000030', 'RN99990030', 2, 12.5, 20,   'RN9999', 'beto.carga', 'beto.carga');
RESET SESSION AUTHORIZATION;
