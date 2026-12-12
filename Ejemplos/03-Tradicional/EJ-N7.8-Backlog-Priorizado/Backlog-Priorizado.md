# Product Backlog del caso: compromiso, Bloques y horizonte

La lista priorizada que pide la tarea 4 del Plan de Trabajo de la PPS: «una lista priorizada de historias separada en compromiso, Bloques 1 a 3 del alcance de ampliación y etapas del horizonte, y su reparto en tres incrementos —el primero, sin datos espaciales, es el del compromiso; el segundo y el tercero son los Bloques 1 y 2—» (Plan de Trabajo, tarea 4).

Las historias HC-1 a HC-9 son las del caso de estudio (`01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.2), con sus datos ILUSTRATIVOS. Lo que va en los Bloques y en el horizonte sale del Plan de Trabajo (§2.3, §7 y Anexo A.5). El orden dentro de los Bloques 1 y 2 es una propuesta de este ejemplo, salvo dos cosas: los tipos de elemento, que siguen el orden del organismo, y lo que obliga una dependencia. El orden del Bloque 3 y el del horizonte son los del Plan.

## Índice

1. [La lista](#la-lista)
2. [Qué demuestra cada incremento](#qué-demuestra-cada-incremento)
3. [Dónde el orden no es por valor](#dónde-el-orden-no-es-por-valor)
4. [Si las horas no alcanzan](#si-las-horas-no-alcanzan)

## La lista

Cada fila es un ítem. «Lugar en el backlog» toma uno de cinco valores: Compromiso, Bloque 1, Bloque 2, Bloque 3 u Horizonte. «Refinamiento» dice qué le falta al ítem para poder elegirlo en un período. «Depende de» lleva sólo números de fila, para que la orden 4 del `README.md` pueda controlarla. Lo que no es un ítem va aquí: HC-1 y HC-2 dependen de las zonas y las rutas cargadas como datos iniciales; la señal horizontal (13) depende del bacheo (5) por el patrón común de los elementos; la Etapa 1 (33) toma lo que no se logre de los Bloques 1 a 3, y la Etapa 5 (37), los tipos que se hayan implementado.

| Orden | Ítem | Lugar en el backlog | Incremento | Refinamiento | Depende de |
| --- | --- | --- | --- | --- | --- |
| 1 | HC-1 · Consultar zonas y rutas | Compromiso | 1.º | Con criterios en el caso | — |
| 2 | HC-2 · Dar de alta un tramo con su superficie | Compromiso | 1.º | Con criterios en el caso | — |
| 3 | HC-3 · Consultar un tramo y los tramos de una ruta | Compromiso | 1.º | Con criterios en el caso | 2 |
| 4 | HC-4 · Modificar un tramo | Compromiso | 1.º | Con criterios en el caso | 2, 3 |
| 5 | HC-5 · Dar de alta un bacheo sobre un tramo | Compromiso | 1.º | Con criterios en el caso | 2 |
| 6 | HC-6 · Modificar un bacheo | Compromiso | 1.º | Con criterios en el caso | 5 |
| 7 | HC-7 · Quien consulta ve todo y no modifica | Compromiso | 1.º | Con criterios en el caso | 2, 5 |
| 8 | HC-8 · Fecha y autor sin suplantación | Compromiso | 1.º | Con criterios en el caso | 2, 4, 5, 6 |
| 9 | HC-9 · Levantar el sistema desde cero en otra computadora | Compromiso | 1.º | Con criterios en el caso | 1 a 8 |
| 10 | Geometría de los tramos | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 2 |
| 11 | Corrección de la geometría desde QGIS, con cuentas individuales | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 12 | Fecha y autor por la vía de QGIS | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 8, 11 |
| 13 | Segundo tipo de elemento: señal horizontal | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 5 |
| 14 | Bajas lógicas | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 2, 5 |
| 15 | Mapa web de consulta sobre OpenStreetMap | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 16 | Sólo lectura desde QGIS y capas publicadas, con la cuenta de consulta | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 17 | Respaldo probado | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 9 |
| 18 | Alta de tramos desde QGIS con ruta y código, su completado y la corrección del código | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 11 |
| 19 | Estado de tramo incompleto | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 18 |
| 20 | Tercer tipo de elemento: señal vertical | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 21 | Cuarto tipo de elemento: banquina | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 22 | Quinto tipo de elemento: alcantarilla | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 23 | Sexto tipo de elemento: defensa | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 24 | Control de tipos del mapa y capas publicadas de los elementos | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 15, 20 |
| 25 | Capa de cruce y archivo KMZ en QGIS, y prueba exploratoria del costo de importar KMZ, en una rama que no se integra, de 4 h como máximo | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 10 |
| 26 | Ficha del tramo en el visualizador | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 15 |
| 27 | Importación de archivos KMZ al sistema (opcional) | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 25 |
| 28 | Alta, modificación y baja de zonas y rutas desde el panel | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 1 |
| 29 | Proyecto de QGIS guardado en la base | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 16 |
| 30 | Pantalla de alta de usuarios | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 7 |
| 31 | Listado de inventario exportable | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 5 |
| 32 | Análisis preliminar de la Etapa 2 | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 1 a 25 |
| 33 | Etapa 1 · Inventario web completo | Horizonte | — | Propuesta: la estima el plan siguiente | 10 a 32 |
| 34 | Etapa 2 · Evaluación y priorización | Horizonte | — | Propuesta: la estima el plan siguiente | 33 |
| 35 | Etapa 3 · Planificación anual | Horizonte | — | Propuesta: la estima el plan siguiente | 34 |
| 36 | Etapa 4 · Tipos restantes y consolidación | Horizonte | — | Propuesta: la estima el plan siguiente | 33 |
| 37 | Etapa 5 · Inventario móvil | Horizonte | — | Propuesta: la estima el plan siguiente | 13, 20 a 23, 33 |

Tres cosas para leer la lista:
- **Arriba, el detalle; abajo, la idea.** Las historias del compromiso traen criterios «dado, cuando, entonces» en el caso. Las de los Bloques 1 y 2 sólo están listadas: «se listan priorizadas y se completan al empezar cada bloque» (Plan de Trabajo, Anexo D.2), en la preparación del bloque, que dura 4 h y empieza por «completar sus historias» (§7). La tarea 2 del Plan pide listarlas «con su título y su criterio principal»; aquí va sólo el título, porque el caso de estudio todavía no da las historias de los Bloques (sección 2). Escribir el criterio principal de cada una queda como ejercicio. El Bloque 3 es una lista de objetivos y el horizonte, una lista de propuestas para otros planes.
- **Hay tres incrementos y cinco lugares.** El Bloque 3 no tiene incremento propio: lo que se logre «se reconoce y lo que no, queda para la Etapa 1» (Plan de Trabajo, §2.3). El horizonte no es compromiso de esta práctica (Anexo A.5).
- **La lista no es el plan del proyecto.** Cambia: un ítem del Bloque 1 se completa recién cuando se prepara el bloque, y un ítem del Bloque 3 que no se alcanza baja a la Etapa 1.

## Qué demuestra cada incremento

Las horas son acumuladas por practicante (Plan de Trabajo, §7).

| Incremento | Ítems | Se demuestra en | Qué se ve |
| --- | --- | --- | --- |
| 1.º | 1 a 9 (compromiso) | Encuentro 3, a las 51 h | «compromiso demostrado y validado por el tutor de la entidad (consulta de zonas y rutas; alta, modificación y consulta del tramo y del bacheo o daño de pavimento, sin geometría; un usuario de consulta no puede modificar; fecha y autor registrados desde la aplicación)» |
| 2.º | 10 a 17 (Bloque 1) | Encuentro de ampliación 1, a las 92 h | Bajas lógicas, señal horizontal, mapa, respaldo, edición desde QGIS con fecha y autor, y la cuenta de consulta con su prueba de acceso |
| 3.º | 18 a 25 (Bloque 2) | Encuentro de ampliación 2, a las 128 h (porción C: 132 h) | Los tipos tercero a sexto, el control de tipos del mapa, las capas publicadas de los elementos, el alta de tramos desde QGIS con ruta y código, su completado y la corrección del código, la capa de cruce y el archivo KMZ en QGIS, y el informe de la prueba exploratoria |

Con el 2.º y el 3.º incremento y su aceptación (136 h; porción C: 140 h), la etapa base queda completa. «El cumplimiento del plan no depende de que un practicante supere el mínimo» (Plan de Trabajo, §2.3).

## Dónde el orden no es por valor

El orden de la lista sigue el valor para el organismo, salvo donde una dependencia obliga:
- **La geometría (10) va primero en el Bloque 1.** El mapa (15), la corrección desde QGIS (11) y las capas (16) la necesitan. El Plan la pone como hito a las 68 h, al principio del bloque.
- **HC-9 (9) va última en el compromiso.** Levantar el sistema desde cero sólo prueba algo cuando existe lo que hay que levantar.
- **La matriz de permisos de la cuenta de consulta** se define al empezar el Bloque 1 (tarea 4), antes de 16.
- **El control de tipos del mapa (24)** necesita el mapa (15) y más de un tipo cargado (20).

## Si las horas no alcanzan

Los tipos de elemento se abordan en el orden del organismo. Si las horas no alcanzan, quedan sin abordar «siempre los últimos de la lista —la defensa y después la alcantarilla—, por acta y con aviso al organismo» (Plan de Trabajo, §2.3). En la lista, son los ítems 23 y 22: el recorte se lee de abajo hacia arriba.
