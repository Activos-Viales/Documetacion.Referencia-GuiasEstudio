-- EJ-N9.5 · Las cuentas de las vías no pueden apagar la regla de la provincia: ALTER TABLE es una orden de estructura,
-- y sólo la da la dueña de la tabla (o la administración). Se corre con cada cuenta, por TCP y con su clave, después de
-- los pasos 1 y 2 de correr.sh. Si una cuenta pudiera, la regla quedaría apagada: la última línea lo muestra.
SELECT session_user;
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia";
\echo SQLSTATE: :SQLSTATE
SELECT tgname, tgenabled FROM pg_trigger WHERE tgname = 'TR_Tramos_Provincia';
