# EJ-N14.5 · Tres pedidos, clasificados

**Qué demuestra.** Cómo se clasifica un pedido que llega con el trabajo en marcha, y qué camino sigue cada clase: un defecto contra lo acordado, una idea a evaluar y un cambio de intención. Y, al lado, la misma clasificación hecha de apuro, con dos errores.

**Tema.** El capítulo U-N14.4 (el requerimiento nuevo) de la guía 8, «SDD en equipo»: T-N14.4.1 lo clasifica, T-N14.4.2 sigue el defecto y T-N14.4.3, el cambio de intención.

**Los datos son ILUSTRATIVO.** Los criterios son los de las historias HC-2, HC-5 y HC-6 del caso de estudio. Los pedidos, las personas, los números de issue y el estado del trabajo son inventados. El defecto del pedido 1 no describe el comportamiento de ningún ejemplo de las guías.

**No hay código del caso.** Es un ejemplo de documento: no tiene `src/` ni `tests/`. Su `SALIDA.md` registra la comprobación de los pedidos y de la clasificación, no una ejecución contra GitHub ni con un agente.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `lo-acordado.md` | Contra qué se clasifica: el estado del trabajo, los criterios aceptados de HC-2 y HC-5 y el alcance del caso |
| `pedido-1-defecto.md` | El alta de tramo acepta un tramo que termina donde empieza (issue `#31`) |
| `pedido-2-idea.md` | Un puntaje de prioridad de reparación por tramo (issue `#32`); es la idea de EJ-N14.4 |
| `pedido-3-cambio-de-intencion.md` | Falta poder corregir un bacheo y marcarlo reparado (issue `#33`); es la historia HC-6 |
| `clasificacion.md` | La clasificación de los tres: clase, lo acordado que toca, por qué, camino, quién decide que entra y cómo se anota |
| `clasificacion-apurada.md` | La versión mala: la clase que propuso quien hizo el pedido, sin mirar lo acordado |
| `cotejar.py` | La orden que coteja una clasificación contra lo acordado |
| `SALIDA.md` | La salida de las órdenes, y lo que no dicen |

## Precondiciones

- Haber leído T-N14.3.2 (el issue de entrada) y tener al lado la carpeta de EJ-N14.3, que trae el formulario y su orden.
- Para la comprobación: Python 3 con PyYAML. La salida registrada se obtuvo con Python 3.13.5 y PyYAML 6.0.2. No hace falta una cuenta de GitHub, un agente ni un contenedor.

## Cómo se usa

1. Leé `lo-acordado.md` y los tres pedidos, sin abrir `clasificacion.md`.
2. Escribí tu clasificación en un archivo, con un bloque por pedido (`## nombre-del-archivo.md`) y los siete campos de `clasificacion.md`.
3. Corré `python3 cotejar.py lo-acordado.md tu-clasificacion.md`.
4. Compará tu clasificación con `clasificacion.md`, campo por campo. Donde no coincidan, buscá qué pregunta de T-N14.4.1 respondiste distinto.

## Resultado esperado

El de `SALIDA.md`: los tres pedidos pasan el formulario; la clasificación del ejemplo no tiene faltas; la apurada tiene una, y un segundo error que la orden no ve.

## Lo que este ejemplo no muestra

- El veredicto de la idea: lo da la corrida de EJ-N14.4.
- La reparación del defecto con la extensión `bug`, ni la spec del pedido 3: ninguna se corrió.
- Los tres issues dentro de un repositorio de GitHub, con su tipo, su etiqueta y su comentario: se capturan con la publicación del repositorio de guías (EJ-N14.7).
