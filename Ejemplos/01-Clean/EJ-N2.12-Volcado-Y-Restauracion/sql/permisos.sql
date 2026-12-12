-- Los permisos de cada cuenta sobre las tablas que creó la migración. Los corre la dueña.
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app, tramos_tecnico, tramos_consulta;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
GRANT INSERT ON "Tramos" TO tramos_tecnico;
GRANT UPDATE ("Codigo", "RutaCodigo") ON "Tramos" TO tramos_tecnico;
