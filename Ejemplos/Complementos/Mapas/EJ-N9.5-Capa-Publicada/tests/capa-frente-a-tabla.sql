-- EJ-N9.5 · Lo que ve la cuenta de consulta: la capa publicada y, como falla provocada, la tabla con las bajas.
\pset null '(sin dato)'
\echo '== la capa publicada (capa_tramos): lo que muestra el mapa'
SELECT "Codigo", "RutaCodigo", "Ruta", "Zona", "ProgresivaOrigenKm" AS km_origen, "ProgresivaDestinoKm" AS km_destino,
       "Superficie", "Incompleto", "LargoDelDibujoM" AS largo_dibujo_m
FROM capa_tramos ORDER BY "Codigo" NULLS LAST;
\echo '== falla provocada: la tabla "Tramos", que trae también las bajas'
SELECT "Codigo", "DadoDeBaja", "AutorDeLaModificacion" AS modificado_por FROM "Tramos" ORDER BY "Codigo" NULLS LAST;
\echo '== cuántos hay en cada una'
SELECT (SELECT count(*) FROM capa_tramos) AS en_la_capa, (SELECT count(*) FROM "Tramos") AS en_la_tabla,
       (SELECT count(*) FROM "Tramos" WHERE "DadoDeBaja") AS bajas;
