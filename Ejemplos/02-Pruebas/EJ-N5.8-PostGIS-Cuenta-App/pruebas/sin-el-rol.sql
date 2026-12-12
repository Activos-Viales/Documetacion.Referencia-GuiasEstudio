-- sin-el-rol.sql · la falla provocada 2 (SALIDA.md): la cuenta de la aplicación con los permisos sueltos que le da
-- hoy la base del sistema (ID-1, db/30-esquema.sh) en lugar del rol tramos_aplicacion. Se corre con la cuenta de
-- administración, sobre la base ya levantada, y se deshace con «down -v».
REVOKE tramos_aplicacion FROM tramos_app;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
SELECT r.rolname AS cuenta,
       pg_has_role('tramos_app', 'tramos_aplicacion', 'MEMBER') AS en_el_rol_de_la_aplicacion,
       has_table_privilege('tramos_app', '"Tramos"', 'INSERT') AS inserta_tramos,
       has_table_privilege('tramos_app', '"Bacheos"', 'INSERT') AS inserta_bacheos
FROM pg_roles r WHERE r.rolname = 'tramos_app';
