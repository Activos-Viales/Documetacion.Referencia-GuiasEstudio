-- geometria-y-permisos.sql · se aplica como la dueña de las tablas (tramos_duenio), sobre el esquema del caso.
-- Lo usan EJ-N9.4 y EJ-N9.5 por su ruta. Se puede volver a aplicar: no rompe nada si ya está.
\set ON_ERROR_STOP 1

-- La geometría del tramo, como la suma la migración Geometria de la guía 1 (EJ-N2.10): una línea en EPSG:4326,
-- que puede faltar. El sistema de referencia es ILUSTRATIVO: el del organismo es «(dato a completar)».
ALTER TABLE "Tramos" ADD COLUMN IF NOT EXISTS "Geometria" geometry(LineString, 4326);

-- QGIS (rol tramos_qgis): da de alta tramos y, de un tramo existente, cambia sólo la geometría, la ruta y el código.
-- La migración de la trazabilidad le había dado UPDATE sobre la tabla entera; aquí se cambia por permisos de columna.
-- No borra: nadie tiene DELETE sobre "Tramos".
REVOKE UPDATE ON "Tramos" FROM tramos_qgis;
GRANT UPDATE ("Geometria", "RutaCodigo", "Codigo") ON "Tramos" TO tramos_qgis;

-- La aplicación (rol tramos_aplicacion) no toca la geometría de un tramo existente: puede modificar todas las
-- columnas menos esa. El INSERT queda sobre la tabla entera, porque EF Core nombra todas las columnas en el alta,
-- también la geometría, con NULL (EJ-N2.10): ese límite queda a la vista en la salida.
REVOKE UPDATE ON "Tramos" FROM tramos_aplicacion;
GRANT UPDATE ("Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
              "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion")
    ON "Tramos" TO tramos_aplicacion;

-- Consulta: lee las tablas del negocio y no modifica nada.
GRANT SELECT ON "Zonas", "Rutas", "Tramos", "Bacheos" TO tramos_consulta;
