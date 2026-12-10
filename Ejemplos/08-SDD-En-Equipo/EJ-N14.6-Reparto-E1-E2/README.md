# EJ-N14.6 · El reparto de E1 y E2

**Qué demuestra.** Cómo quedan repartidas dos funcionalidades entre dos personas con la convención de la guía 8: una spec, un issue padre, una rama, un PR y un dueño con su agente. Tiene dos partes:

- **(a) La tabla de reparto.** El alta de tramo (E1) y el alta de bacheo (E2), cada una con su dueño, su issue padre, su rama y su PR, y quién revisa: E1 toca el esquema, y la revisan dos personas; y, al lado, el mismo trabajo repartido «de palabra». Está en esta carpeta, con la orden que la comprueba.
- **(b) La corrida de la numeración.** Dos clones de un mismo remoto abren cada uno su spec, sin `push` entre ellos, para medir si las dos toman el mismo número, y la repetición con la numeración por fecha y hora. Corrió con Spec Kit `v1.4.9` y un agente de código (Claude Code); su salida está en `SALIDA.md` §5. En modo secuencial, las dos specs toman el `001`.

**Tema.** T-N14.5.1 (la convención de la guía), del capítulo U-N14.5 de la guía 8, «SDD en equipo». La parte (b) es de T-N14.5.2.

**Los datos son ILUSTRATIVO.** Las personas (Ana, Bruno y Carla), los números de issue y de PR y la carpeta de E2 son inventados. La carpeta de E1, `specs/001-alta-tramo`, y las tareas T075 y T076 son las de la guía 5 (`Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/`).

**No hay código del caso.** Es un ejemplo de documento: no tiene `src/` ni `tests/`. Su `SALIDA.md` registra la comprobación de las dos tablas y la corrida de la numeración, no una ejecución contra GitHub.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `reparto.md` | La tabla de reparto: una fila por spec, y los issues de tarea que se reparten |
| `reparto-malo.md` | La versión mala: dos dueños para una spec, «el equipo» para la otra, una rama y un PR para las dos |
| `comprobar.py` | La orden que comprueba una tabla contra la convención |
| `numeracion/` | La parte (b): cada sesión del agente pasada a texto (`sesiones/`) y la carpeta de spec que dejó en cada clon, por modo |
| `SALIDA.md` | La salida de la orden sobre las dos tablas, la corrida de la numeración, y lo que no dicen |

## Precondiciones

- Haber leído T-N14.2.2 (el issue padre, la dependencia y la asignación) y T-N14.5.1.
- Para la comprobación: Python 3, sin paquetes. La salida registrada se obtuvo con Python 3.13.18, en Linux (`SALIDA.md` §6; la primera, con 3.13.5). No hace falta una cuenta de GitHub ni un contenedor.

## Cómo se usa

1. Copiá `reparto.md` y cambiá las filas por las specs de tu equipo. Las columnas no se cambian.
2. Corré `python3 comprobar.py tu-reparto.md`.
3. Leé las líneas `FALTA` y `AVISO`. Una falta rompe la convención; un aviso es algo que quien coordina tiene que mirar.

## Resultado esperado

El de `SALIDA.md`: `reparto.md` no tiene faltas y tiene tres avisos, uno sobre E2, que todavía no tiene PR, y dos sobre el issue `#19`; `reparto-malo.md` tiene nueve faltas y tres avisos.

## Lo que este ejemplo no muestra

- **El reparto en GitHub:** el issue padre con su asignado, los issues de tarea colgados como sub-issues, el PR con su línea `Closes #n` y el issue que se cierra al fusionar. Eso se captura con la publicación del repositorio de guías (EJ-N14.7).
- **Si el reparto es bueno.** La orden mira que la tabla sea coherente; no sabe si las dos specs son de verdad independientes ni si el dueño puede con la suya.
