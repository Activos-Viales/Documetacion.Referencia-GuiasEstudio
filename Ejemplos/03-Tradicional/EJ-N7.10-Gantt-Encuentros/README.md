# EJ-N7.10 · El plan por horas de una porción, con sus Encuentros

Ejemplo de la guía 3, capítulo U-N7.7 «Hitos, dependencias y riesgos por horas», en sus tres temas: T-N7.7.1 (el hito), T-N7.7.2 (el plan por horas) y T-N7.7.3 (las dependencias y los riesgos). Escenario E7: del problema a las tareas del equipo, sin código.

**Qué demuestra.** El plan de la porción B (el alta del bacheo, E2) dentro del compromiso de 60 horas: un `gantt` en mermaid en horas acumuladas, con los cuatro Encuentros (16, 32, 51 y 60 h) y los contrastes (32, 36 y 45 h) como hitos sin duración; la dependencia del tramo de la porción A escrita con `after` (la barra del bacheo empieza donde termina el hito de A: se ve por la posición, no por una flecha); las dependencias y los riesgos en tablas, cada riesgo con el hito donde se mira; y un seguimiento a las 41 horas, con el plan redibujado y el registro de avance (ILUSTRATIVO).

**Es un documento, no código.** No tiene `src/` ni `tests/` y no entra en `Ejemplos.sln`. No se ejecuta: `SALIDA.md` registra lo que se verificó del documento.

## Archivos

| Archivo | Qué tiene |
| --- | --- |
| `Plan-Por-Horas-Porcion-B.md` | El documento: las horas del compromiso, el `gantt` de la porción B, los hitos, las dependencias, los riesgos, el seguimiento y los pasos para armar el de otra porción |
| `Contraejemplo.md` | El mismo plan con tres errores: fechas, un hito con duración y un riesgo dibujado como tarea |
| `SALIDA.md` | La verificación del documento y del contraejemplo, con las órdenes y su salida |

## Precondiciones

- Haber leído U-N7.5: el incremento y el terminado.
- Los datos del caso: las porciones y los escenarios E1, E2 y E7 del marco de referencia.

## Cómo se ve el diagrama

Cualquier visor de Markdown que dibuje mermaid (GitHub, por ejemplo) muestra los `gantt`. El dibujo de estos dos todavía no se capturó: queda SIN VERIFICAR hasta la publicación.

## Fuente de los datos

El Plan de Trabajo de la PPS (versión final del 2026-11-19): §7 «Cronograma» y su Figura 2; §2.5 (los Encuentros); Anexos B (definición de terminado), D.1, D.2, D.4 y F. El reparto de las horas 37 a 49 de la porción B se deduce del orden de integración del Anexo D.2. Lo inventado va ILUSTRATIVO: el seguimiento a las 41 horas y las fechas del contraejemplo.
