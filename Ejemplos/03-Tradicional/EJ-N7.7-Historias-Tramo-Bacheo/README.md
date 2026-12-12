# EJ-N7.7 · Historias del tramo y del bacheo, con sus criterios

**Qué demuestra.** Cómo quedan escritas las historias de un compromiso real de tamaño chico: nueve historias, cada una con su rol, lo que quiere y para qué, y sus criterios «dado, cuando, entonces», ordenadas con los campos de la plantilla de historia de usuario de la guía 3. Son las historias HC-1 a HC-9 del caso de estudio, copiadas palabra por palabra: el modelo terminado contra el que el lector compara las suyas.

**Temas.** T-N7.3.3 (historia de usuario) y T-N7.3.4 (criterio de aceptación), del capítulo U-N7.3. T-N7.3.1 (épica) usa la tabla de épicas del documento.

**Los datos son ILUSTRATIVO.** Zonas, rutas, códigos, progresivas y áreas son inventados: son el conjunto de ejemplo del caso (sección 3.1), el mismo que siembran los ejemplos de la guía 1.

**No hay código.** Es un ejemplo de documento: no tiene `src/` ni `tests/`, no compila ni corre. Su `SALIDA.md` registra la verificación del documento contra la plantilla, no una ejecución.

## Índice

- [Qué hay en la carpeta](#qué-hay-en-la-carpeta)
- [Precondiciones](#precondiciones)
- [Cómo se usa](#cómo-se-usa)
- [Cómo se verifica](#cómo-se-verifica)
- [Resultado esperado](#resultado-esperado)
- [Quién lo usa después](#quién-lo-usa-después)

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `Historias-Tramo-Bacheo.md` | Las nueve historias: el texto del caso y, debajo, la ficha con los campos de la plantilla. Al principio, la tabla de épicas |
| `SALIDA.md` | La verificación del documento: estructura, campos, copia fiel, criterios, forma de cada historia, remisiones, y dos fallas provocadas |

## Precondiciones

- Haber leído el capítulo U-N7.2 (problema, visión y Product Goal): las historias bajan de ahí.
- Tener a mano `Caso-De-Estudio.md` (sección 3.2, las historias; sección 3.1, los datos) y la plantilla de historia de usuario de la guía 3.
- Para la verificación: una terminal con `bash`, `awk`, `sed`, `grep` y `diff` (Linux, macOS o Git Bash en Windows). No hace falta ningún contenedor.

## Cómo se usa

1. Escribí tus historias para la porción del tramo con superficie (E1) y del bacheo (E2), con la plantilla, sin mirar este documento.
2. Compará cada una con la de aquí, campo por campo: ¿el rol es una persona o un componente? ¿La acción nombra una tecnología? ¿Cada criterio se puede mostrar ante un compañero?
3. Si la tuya es distinta, no cambies esta: el código de las guías 1 y 2 está escrito contra el texto del caso.

## Cómo se verifica

Desde la raíz del repo, con la orden de `SALIDA.md` (sección «La orden»), pasándole la ruta de `Caso-De-Estudio.md` y la de `Historias-Tramo-Bacheo.md`. Revisa ocho cosas:

1. que estén las nueve historias, cada una con su ficha y los doce campos;
2. que el texto de cada historia sea el del caso, palabra por palabra (un `diff` vacío);
3. que la ficha cuente los mismos criterios que el texto;
4. qué historias no tienen la forma «Como…, quiero…, para…»;
5. el rol de cada historia;
6. qué palabras técnicas aparecen en la línea de la historia;
7. qué palabras técnicas aparecen en los criterios;
8. que las remisiones por id lleven a un ejemplo que existe.

## Resultado esperado

- 9 historias, 9 fichas y 12 campos en cada una; 31 criterios.
- El `diff` contra el caso, vacío.
- Una historia sin «para…»: HC-8. Se deja como está y se explica en su nota.
- Palabras técnicas en la línea de HC-7 («panel», «API») y de HC-9 («contenedores»), y en cinco criterios. No se corrigen aquí: son preguntas para el capítulo 3 (¿qué parte es necesidad de quien usa y qué parte es una decisión de diseño?).
- Si se toca una palabra de un criterio, el paso 2 lo muestra con el `diff` (falla provocada A de `SALIDA.md`). Si se escribe una historia con un componente como rol y una tecnología como acción, los pasos 4 a 6 la marcan (falla provocada B).

## Quién lo usa después

- **Capítulo 4** (U-N7.4) completa «Tareas por capa»; **capítulo 5** (U-N7.5), «Lugar en el backlog» y «Refinamiento»; **capítulo 8**, «Casos que demuestran cada criterio» y «Estado frente al terminado».
- **La guía 2** (U-N5.6) convierte cada criterio en un caso de prueba: EJ-N5.9 (`../../02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/`) ya lo hace con HC-2 y HC-5, con la misma numeración (HC-2.3 es el tercer criterio de HC-2).
