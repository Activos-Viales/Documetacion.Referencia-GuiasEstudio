-- El conjunto de datos de ejemplo del caso de estudio (ILUSTRATIVO): zonas y rutas, que carga la dueña.
INSERT INTO "Zonas" ("Id", "Nombre") VALUES (1, 'Zona Norte'), (2, 'Zona Sur');
INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId") VALUES
    ('RN9999', 'Ruta de ejemplo', 1),
    ('RN9998', 'Ruta del puerto', 1),
    ('RH0001', 'Ruta del sur', 2);
