# EJ-N12.21 · El diseño conversacional del asistente vial, antes del código

**Qué demuestra.** Cómo se decide, sin escribir una línea de código, qué contesta un asistente, qué deriva y qué rechaza. Es el mapa conversacional del asistente de inspección, el que vive dentro del panel de tramos de la guía 1:
- el **inventario** de lo que hace el inspector y dónde lo hace hoy (14 tareas, tres de ellas *no se hará*);
- el **mapa de anillos**: 21 intenciones, cada una con su anillo, su riesgo, sus roles, la respuesta que le toca y lo que no promete, más la lista de no promesas;
- el **glosario** con los sinónimos de quien recién empieza, incluidos tres falsos amigos («superficie del bache», «bacheo» como obra y el nombre de una ruta en lugar de su código);
- el **catálogo cerrado de destinos y herramientas**: 12 destinos y 4 herramientas, con los argumentos que arma el código;
- una **batería inicial** de 24 preguntas literales, cada una apuntando a una sola fila, con preguntas de «no sé» y de «afuera».

**Temas.** T-N12.2.2 (anillos de competencia) y T-N12.2.3 (vocabulario y destinos), del capítulo U-N12.2. T-N12.2.4 (el código elige, el modelo redacta) usa la columna «Argumentos que arma el código».

**Los datos son ILUSTRATIVOS.** Zonas, rutas, códigos, progresivas y áreas son los del conjunto de ejemplo del caso de estudio (sección 3.1): inventados. Las preguntas de la batería también.

**No hay código.** Es un ejemplo de documento: no tiene `src/` ni `tests/`, y no corre ningún contenedor. Su `SALIDA.md` registra la verificación del mapa contra los criterios de terminado de la plantilla y contra las páginas del panel de EJ-N4.20.

## Índice

- [Qué hay en la carpeta](#qué-hay-en-la-carpeta)
- [Precondiciones](#precondiciones)
- [Cómo se usa](#cómo-se-usa)
- [Cómo se verifica](#cómo-se-verifica)
- [Resultado esperado](#resultado-esperado)
- [Quién lo usa después](#quién-lo-usa-después)
- [Fuentes](#fuentes)

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `Plantilla-Mapa-Conversacional.md` | La plantilla vacía: las cuatro tablas (inventario, anillos, glosario, destinos) y la batería inicial, cada una con sus columnas y su criterio de terminado |
| `Mapa-Conversacional-Asistente-Vial.md` | La plantilla llena para el asistente vial |
| `verificar.sh` | La verificación del mapa: ocho controles, en `bash`, `awk`, `sed` y `grep` |
| `SALIDA.md` | La salida de la verificación y de tres fallas provocadas |

## Precondiciones

- Haber leído U-N12.1 (si hace falta un modelo) y tener a mano el caso de estudio: las historias (sección 3.2), el diccionario v1 (sección 4), el catálogo (sección 5) y la matriz nivel × operación (sección 6).
- El panel de EJ-N4.20 (`Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`): sus páginas son los destinos del mapa.
- Para verificar: `bash` 5, GNU `awk`, GNU `sed` y GNU `grep`. En macOS, `grep` y `sed` son los de BSD y pueden comportarse distinto (SIN VERIFICAR en macOS).

## Cómo se usa

1. Leé la plantilla de punta a punta, con sus criterios de terminado.
2. Antes de mirar el mapa lleno, escribí el tuyo para dos o tres tareas del inspector: el inventario, sus intenciones y la batería que las prueba.
3. Comparalo con `Mapa-Conversacional-Asistente-Vial.md`. Si lo tuyo es distinto, buscá la razón en las columnas «Riesgo», «Roles» y «No promete».
4. Pasá tu mapa por `verificar.sh` (abajo). Las tablas tienen que tener las columnas de la plantilla, en el mismo orden, y las filas tienen que empezar con su id (`| I-01 |`).

## Cómo se verifica

Desde esta carpeta:

```bash
bash verificar.sh Mapa-Conversacional-Asistente-Vial.md ../../01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages
echo "código de salida: $?"
```

El segundo argumento es la carpeta de las páginas del panel: el control 8 comprueba que cada pantalla *publicada* del catálogo sea una página de verdad.

## Resultado esperado

La salida termina con `sin fallas` y el código de salida es 0. Los controles 5 a 7 dejan además dos datos a la vista: los tres destinos *pendientes*, que ninguna respuesta ofrece, y los 15 sinónimos de 21 que todavía tienen fuente «diseño, a confirmar». Una falla se imprime como `FALLA: …` y el código de salida es 1. La salida completa y las tres fallas provocadas están en `SALIDA.md`.

## Quién lo usa después

- **La consola del panel** (EJ-N12.26, U-N12.9): sus respuestas fijas salen de las intenciones y de los destinos de este mapa.
- **La batería de aceptación** (EJ-N12.23, U-N12.6): parte de la batería inicial y le suma la respuesta esperada, el criterio firmado y las corridas.
- **Las herramientas** (U-N12.5): H-01 a H-04 dicen qué tienen que devolver.
- De lectura: el asistente de Lab-E2E (EJ-N12.19), que tiene los mismos cuatro anillos en su código.

## Fuentes

- La guía de diseño conversacional de Lab-Documentos, `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Conversational-Design-Framework-Guide.md`, revisión `19fa5b9`: los anillos (sección 3.1) y las plantillas A.1 a A.4 de su Anexo A, de donde sale la plantilla de esta carpeta.
- El asistente de Lab-E2E, en `origin/main` (`1f02f40`): `src/MovilidadUrbana.Web/Domain/Asistente/Anillo.cs` (los cuatro anillos en código) y `src/MovilidadUrbana.Web/Application/Asistente/`.
