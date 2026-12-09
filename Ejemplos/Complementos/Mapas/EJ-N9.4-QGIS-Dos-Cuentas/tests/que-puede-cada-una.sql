-- EJ-N9.4 · Qué puede cada cuenta sobre "Tramos", según la base. Se corre con la cuenta de administración.
\pset null '(sin dato)'
SELECT r.rolname AS cuenta, r.rolsuper AS superusuario,
       coalesce((SELECT string_agg(g.rolname, ', ') FROM pg_auth_members m JOIN pg_roles g ON g.oid = m.roleid
                 WHERE m.member = r.oid), '') AS en_los_roles
FROM pg_roles r WHERE r.rolname IN ('tramos_app', 'tramos_tecnico', 'tramos_consulta') ORDER BY 1;

SELECT p.permiso,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_app', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_app', '"Tramos"', p.columna, p.permiso) END      AS tramos_app,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_tecnico', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_tecnico', '"Tramos"', p.columna, p.permiso) END  AS tramos_tecnico,
       CASE WHEN p.columna IS NULL THEN has_table_privilege('tramos_consulta', '"Tramos"', p.permiso)
            ELSE has_column_privilege('tramos_consulta', '"Tramos"', p.columna, p.permiso) END AS tramos_consulta,
       coalesce(p.columna, '(la tabla)') AS sobre
FROM (VALUES (1, 'SELECT', NULL), (2, 'INSERT', NULL), (3, 'UPDATE', 'Geometria'), (4, 'UPDATE', 'Codigo'),
             (5, 'UPDATE', 'RutaCodigo'), (6, 'UPDATE', 'ProgresivaOrigenKm'), (7, 'UPDATE', 'AutorDeLaModificacion'),
             (8, 'DELETE', NULL)) AS p(orden, permiso, columna)
ORDER BY p.orden;
