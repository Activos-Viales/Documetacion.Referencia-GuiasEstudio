-- EJ-N9.5 · El técnico cambia de rol dentro de la sesión y la base sigue firmando con su cuenta (session_user).
-- Se corre con la cuenta del técnico, tramos_tecnico, por TCP y con su clave, después de los pasos 1 y 2 de correr.sh.
-- El cambio va dentro de una transacción que se deshace (ROLLBACK): la base queda como estaba.
\pset null '(sin dato)'
\echo --- antes: RN99980010 lo modificó por última vez la aplicación
SELECT "Codigo", "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99980010';
BEGIN;
SELECT session_user, current_user;
\echo --- tramos_tecnico toma el rol tramos_qgis y corrige la línea de RN99980010
SET ROLE tramos_qgis;
SELECT session_user, current_user;
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.45 -34.5, -58.41 -34.56)', 4326)
WHERE "Codigo" = 'RN99980010';
\echo SQLSTATE: :SQLSTATE
SELECT "Codigo", "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99980010';
ROLLBACK;
\echo --- un rol del que no es miembro no se puede tomar: el técnico no pasa a ser la aplicación
SET ROLE tramos_aplicacion;
\echo SQLSTATE: :SQLSTATE
SELECT session_user, current_user;
