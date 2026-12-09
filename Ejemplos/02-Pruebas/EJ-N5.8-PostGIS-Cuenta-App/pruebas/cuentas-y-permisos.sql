-- cuentas-y-permisos.sql · lo que la base dice de sus cuentas: quién entra, quién es superusuario, en qué rol está cada
-- una, qué puede hacer la cuenta de la aplicación con cada tabla y de quién son las tablas con disparador.
-- Se corre con la cuenta de administración, sobre la base levantada (la orden está en el README.md).
SELECT r.rolname AS cuenta, r.rolcanlogin AS entra, r.rolsuper AS superusuario,
       coalesce((SELECT string_agg(g.rolname, ', ') FROM pg_auth_members m JOIN pg_roles g ON g.oid = m.roleid
                 WHERE m.member = r.oid), '') AS en_los_roles
FROM pg_roles r WHERE r.rolname LIKE 'tramos%' ORDER BY 1;

SELECT t AS tabla, p AS permiso, has_table_privilege('tramos_app', format('%I', t), p) AS tramos_app
FROM unnest(ARRAY['Tramos', 'Bacheos']) t, unnest(ARRAY['SELECT', 'INSERT', 'UPDATE', 'DELETE']) p
ORDER BY 1, 2;

SELECT t.tgname AS disparador, t.tgrelid::regclass AS tabla, pg_get_userbyid(c.relowner) AS duenia_de_la_tabla
FROM pg_trigger t JOIN pg_class c ON c.oid = t.tgrelid WHERE NOT t.tgisinternal;
