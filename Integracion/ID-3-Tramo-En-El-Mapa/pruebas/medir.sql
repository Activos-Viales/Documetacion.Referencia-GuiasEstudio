-- EJ-N9.I · El largo de cada tramo publicado, medido de dos formas (EJ-N9.2): con geography, como lo da la capa
-- publicada, y en la faja 6 (EPSG:5348). El dato se guarda en 4326; el SRC de medición es ILUSTRATIVO.
-- Lo corre la cuenta de consulta.
SELECT "Codigo",
       "LargoDelDibujoM"                                                     AS "Largo con geography (m)",
       round(ST_Length(ST_Transform("Geometria", 5348))::numeric, 1)         AS "Largo en 5348 (m)",
       "ProgresivaDestinoKm" - "ProgresivaOrigenKm"                          AS "Por progresivas (km)"
FROM capa_tramos
WHERE "Geometria" IS NOT NULL
ORDER BY "Codigo";
