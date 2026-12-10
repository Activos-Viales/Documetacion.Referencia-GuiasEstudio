# Plantilla de historia de usuario (guía 3)

**Para qué sirve.** Para escribir una historia de usuario del caso, o de cualquier proyecto, con sus criterios de aceptación y una ficha que la sigue desde que se escribe hasta que se da por terminada. Cada campo trae la pregunta que lo completa.

**Cómo se usa.** La historia se escribe primero como texto: el título, la frase «Como…, quiero…, para…» y sus criterios «dado, cuando, entonces». Debajo va la ficha, con doce campos. El capítulo 3 de la guía completa los siete primeros; los demás los completa el capítulo que los enseña, y hasta entonces dicen «se completa en el capítulo n». El modelo terminado son las historias HC-1 a HC-9 del caso, en el ejemplo EJ-N7.7 (`Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/`).

## El texto de la historia

```markdown
**<Id> · <Título>** (<escenarios>, <contexto>; etapa <In>). Como <rol>, quiero <acción>, para <beneficio>.
- Dado <situación de partida, con un dato concreto>, cuando <acción>, entonces <resultado que se puede ver>.
- Dado <…>, cuando <…>, entonces <…>.
```

| Parte | Pregunta que la completa |
| --- | --- |
| Id y título | ¿Cómo la nombro sin nombrar tecnología? |
| Escenarios, contexto y etapa | ¿En qué escenario del marco vive, qué contexto la cambia y en qué etapa se cierra? |
| Como <rol> | ¿Quién la usa o la necesita? Un rol, nunca un componente |
| quiero <acción> | ¿Qué quiere hacer, dicho sin tecnología? |
| para <beneficio> | ¿Qué gana cuando está hecha? |
| Cada criterio | ¿Qué dato de partida, qué acción y qué resultado observable? Uno por regla |

## La ficha

| Campo de la plantilla | Pregunta que lo completa | Se completa en |
| --- | --- | --- |
| Id y título | ¿Cómo la nombro sin nombrar tecnología? | Capítulo 3 (T-N7.3.3) |
| Épica | ¿Qué capacidad grande la contiene? Si no tiene, ¿por qué: es una regla que vale para todas, un entregable de operación? | Capítulo 3 (T-N7.3.1 y T-N7.3.3) |
| Escenario, contexto y etapa | ¿En qué escenario, con qué contexto y en qué etapa? | Capítulo 3 (T-N7.3.3) |
| Rol | ¿Quién la usa o la necesita? | Capítulo 3 (T-N7.3.3) |
| Acción («quiero…») | ¿Qué hace? | Capítulo 3 (T-N7.3.3) |
| Beneficio («para…») | ¿Para qué? Si la historia no lo dice, la ficha dice por qué | Capítulo 3 (T-N7.3.3) |
| Criterios «dado, cuando, entonces» | ¿Cómo sabe un compañero que está cumplida? Se numeran por su lugar: HC-n.k es el `CA-k` | Capítulo 3 (T-N7.3.4) |
| Tareas por capa | ¿Qué trabajo de implementación pide, capa por capa? | se completa en el capítulo 4 |
| Lugar en el backlog | ¿Compromiso, Bloque 1, 2 o 3, u horizonte? | se completa en el capítulo 5 |
| Refinamiento | ¿Qué falta para poder elegirla en un período? | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | ¿Qué caso de la guía 2 demuestra cada criterio? | se completa en el capítulo 8 |
| Estado frente al terminado | ¿Cuáles de los seis puntos de la definición de terminado cumple? | se completa en el capítulo 8 |

```markdown
| Campo de la plantilla | <Id> |
| --- | --- |
| Id y título | <Id> · <Título> |
| Épica | <épica (objetivo de producto n)> o «Ninguna: <motivo>» |
| Escenario, contexto y etapa | <E…, C…; etapa I…> |
| Rol | <rol> |
| Acción («quiero…») | <acción> |
| Beneficio («para…») | <beneficio> |
| Criterios «dado, cuando, entonces» | <Id>.1, <Id>.2, …, en el orden del texto de arriba (<n> criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |
```

## Lista de verificación

**Al escribirla (capítulo 3)**
- [ ] El rol es una persona o un grupo, no un componente («sistema», «API»).
- [ ] La acción no nombra tecnología, salvo cuando la palabra técnica nombra la necesidad misma (en el caso, HC-7 y HC-9); los demás detalles técnicos van en los criterios o en las tareas.
- [ ] Tiene su «para…», o la ficha dice por qué no.
- [ ] La épica está dicha, o el motivo de que no tenga.
- [ ] Cada criterio tiene dato, acción y resultado observable; hay uno por regla.
- [ ] Ningún criterio repite un punto de la definición de terminado, salvo en una historia que sale de un objetivo del Plan con su propia demostración, y la ficha lo dice (en el caso, HC-8 y HC-9).
- [ ] Ningún criterio fija un mensaje o un código de error que no salió de una corrida.
- [ ] La ficha cuenta los mismos criterios que el texto.

**Al cerrarla (capítulos 4, 5 y 8)**
- [ ] Cada tarea cuelga de esta historia y tiene su capa.
- [ ] Tiene su lugar en el backlog.
- [ ] Cada criterio tiene al menos un caso que lo demuestra.
- [ ] Cumple los seis puntos de la definición de terminado.
