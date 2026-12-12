-- Las cuentas de la base del caso: una por vía (T-N2.2.2), más la dueña del esquema.
-- No viajan en el volcado de una base: tienen que existir en el servidor antes de restaurarlo.
-- Las claves son ILUSTRATIVAS.
CREATE ROLE tramos_duenio   LOGIN PASSWORD 'guias-duenio';   -- dueña de las tablas: aplica las migraciones
CREATE ROLE tramos_app      LOGIN PASSWORD 'guias-app';      -- la aplicación: lee, da de alta y modifica tramos; no borra
CREATE ROLE tramos_tecnico  LOGIN PASSWORD 'guias-tecnico';  -- el técnico QGIS: da de alta tramos y corrige su código y su ruta
CREATE ROLE tramos_consulta LOGIN PASSWORD 'guias-consulta'; -- consulta: sólo lee
