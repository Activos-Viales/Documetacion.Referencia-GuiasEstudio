# EJ-N9.1 · Las piezas del mapa: API de mapas o GIS

Es el ejemplo de U-N9.1, «Mapas, APIs de mapas y GIS»: T-N9.1.1 (API de mapas), T-N9.1.2 (GIS / SIG) y T-N9.1.3 (las piezas en el esquema de capas). La pregunta que responde: **¿qué pieza del proyecto muestra dónde está un tramo, cuál lo gestiona y lo analiza, y cuál no hace ninguna de las dos cosas?**

## Qué trae

| Archivo | Qué es |
| --- | --- |
| `Piezas.md` | La tabla que clasifica cada pieza, el esquema de capas con las piezas del proyecto, lo que el esquema general trae y el proyecto no usa, y el criterio para defender la tabla |
| `SALIDA.md` | Las búsquedas que comprueban, en esta solución, la columna «Dónde está», con su salida |

No tiene `src/` ni `tests/`: es un ejemplo sin código. Lo que lo comprueba es `SALIDA.md`: cada pieza que la tabla ubica en la solución aparece en el archivo que dice, y las que todavía no están no aparecen.

## Cómo se usa

1. Leé `Piezas.md` §1 tapando las columnas «Clase» y «Por qué», y clasificá cada pieza vos.
2. Compará con la tabla. Si una fila no coincide, buscá la necesidad que cubre la pieza: es lo que decide la clase.
3. Defendé la tabla ante un compañero con el criterio de §4.
4. Corré las búsquedas de `SALIDA.md` desde la raíz del repositorio y comparalas con la columna «Dónde está».

## Lo que usa de otros ejemplos

No copia nada. Sólo señala archivos de EJ-N2.10 (la geometría del tramo), EJ-N4.21 (el mapa sobre la costura), EJ-N5.8 (la base con la cuenta de QGIS) y EJ-N6.6 (PostGIS en contenedor). Las piezas que todavía no están en la solución, como el fondo de OpenStreetMap y QGIS conectado a la base, se construyen en EJ-N9.3 a EJ-N9.6.
