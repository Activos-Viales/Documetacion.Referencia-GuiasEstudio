# Plan de ejecución tradicional: el proyecto con Scrum

Este plan baja el proyecto de la práctica por el mapa-simple de la guía 3: del problema a las épicas, de las épicas a las historias, de las historias a las tareas por capa, y de ahí al backlog y a los sprints. Trae su archivo para cargarlo en Jira, `Plan-Ejecucion-Tradicional.csv`; cómo se carga está en `Instructivo-Jira.md`.

**El alcance** es el mismo que el del plan con SDD: el compromiso de las 60 horas, completo y en sprints, y los Bloques 1, 2 y 3 como épicas sin desglosar, en el horizonte. Sale del plan de trabajo de la práctica, en su versión actual.

**Las historias** son las del caso de estudio de las guías (HC-1 a HC-9), con sus datos de ejemplo, que son inventados. Son el punto de partida: en la tarea 2 ustedes escriben las suyas a partir de las entrevistas, y éstas se ajustan o se reemplazan.

## 1. El descenso, paso por paso

| Paso del mapa-simple | La pregunta | En este proyecto |
| --- | --- | --- |
| 1 · Problema | ¿Qué problema queremos resolver? | El organismo vial quiere dejar su sistema anterior y tener uno web propio, abierto, documentado y que se pueda mantener sin depender de un proveedor. |
| 2 · Visión | ¿Qué producto imaginamos para resolverlo? | Un sistema que registra la red (zonas, rutas y tramos) y lo que cuelga de cada tramo, con un usuario que consulta y otro que carga, y que sabe siempre quién cargó qué y cuándo. |
| 3 · Product Goal | ¿Cuál es el gran objetivo del producto en esta etapa? | Iniciar el módulo de red vial e inventario. |
| 4 · Épicas | ¿Qué grandes capacidades necesita el producto? | E1 a E10 (sección 3). |
| 5 · Historias | ¿Qué puede hacer un usuario concreto? | HC-1 a HC-9, con sus criterios «dado, cuando, entonces» (sección 3). |
| 6 · Tareas técnicas | ¿Qué trabajo de implementación hace falta? | Las subtareas por capa de cada historia, en el orden de terminado (sección 4). |
| 7 · Product Backlog | ¿Qué trabajo conocido existe para hacer evolucionar el producto? | Todo lo del archivo CSV, ordenado: compromiso primero, después los bloques. |
| 8 · Sprint Backlog | ¿Qué subconjunto de ese trabajo vamos a completar ahora? | Lo que trae la etiqueta del sprint (sección 2). Lo que se aprende vuelve al backlog. |

## 2. Los sprints

El plan de la práctica no pone fechas: fija sus puntos de control en horas acumuladas por practicante, y cada encuentro se hace cuando los tres llegaron a esas horas. Por eso, en este plan, **un sprint es el tramo de horas entre dos encuentros**, y la fecha de cierre la pone el encuentro.

Es una adaptación, y conviene decirla: la Scrum Guide dice que los sprints «are fixed length events of one month or less to create consistency» (https://scrumguides.org/scrum-guide.html, consultada el 9/12/2026). Acá los sprints no duran lo mismo, porque mandan los encuentros. Con 20 horas por semana, cada uno dura entre media semana y una semana.

| Sprint | Horas | Objetivo del sprint (Sprint Goal) | Qué entra | Cierra con |
| --- | --- | --- | --- | --- |
| `sprint-1` | 1 a 16 | El organismo valida el catálogo v1 y queda acordado qué entra en la carga inicial. | E1: entrevistas, proceso actual, glosario, dominio, catálogo, historias (tareas 1 y 2) | Encuentro 1 |
| `sprint-2` | 17 a 32 | Cada uno levanta el esqueleto de punta a punta, y el diseño y el plan quedan aprobados. | E2: entorno y esqueleto (tarea 5); E1: arquitectura, diccionario, informe preliminar, lista priorizada y matriz de permisos (tareas 3 y 4) | Encuentro 2 |
| `sprint-3` | 33 a 51 | El compromiso funciona: consulta de zonas y rutas, tramo y bacheo sin geometría, la consulta no modifica y cada escritura deja fecha y autor. | E2: primera integración; E3, E4 y E5: las tres porciones en paralelo; E6: base, datos, desde cero y aceptación (tareas 5 a 8) | Encuentro 3 |
| `sprint-4` | 52 a 60 | El organismo recibe el sistema documentado y cada uno defiende su porción y la de otro. | E7: documentación, traspaso y defensa (tareas 9 y 10) | Encuentro 4 |

**Puntos de control dentro del sprint 3,** que no son trabajo sino hitos: a las 36 horas, la primera integración de cada uno aprobada; a las 39, el tramo integrado en el modelo y la base, sin pantalla (A); a las 45, el bacheo integrado (B) y el autor aplicado en el tramo y extendido al bacheo (C); de 46 a 49, aceptación y usabilidad breve; 50 y 51, reserva.

**Los eventos de Scrum en este proyecto:**
- **Sprint Review:** el encuentro que cierra cada sprint. La del sprint 3 es la importante: el encuentro 3 valida el compromiso.
- **Daily Scrum:** lo reemplaza la rutina del plan: al abrir y al cerrar cada sesión, menos de diez minutos, dejan en la incidencia qué hicieron, qué falta y qué necesitan; y cada 8 horas trabajadas, una reunión de seguimiento de 30 minutos como máximo.
- **Sprint Planning y Retrospective:** el plan de la práctica no los pide. Se pueden hacer al empezar y al cerrar cada sprint, si el equipo quiere.
- **Ramas cortas:** cada rama, 8 horas de trabajo como máximo y 7 días corridos.

## 3. Épicas e historias

Las etiquetas `porcion-a`, `porcion-b`, `porcion-c` y `equipo` dicen de quién es cada cosa. Cada uno lleva una porción, una funcionalidad que atraviesa todas las capas: A, la red; B, el inventario; C, el acceso y la trazabilidad.

| Épica | Qué agrupa | Sprints |
| --- | --- | --- |
| E1 · Del problema a la lista | Relevamiento, catálogo, historias, arquitectura, diccionario, lista priorizada y matriz de permisos; sin código | 1 y 2 |
| E2 · Entorno y esqueleto | Entorno con versiones fijas, esqueleto con una entidad de ejemplo, primera integración | 2 y 3 |
| E3 · La red (A) | HC-1 a HC-4 y la carga inicial | 3 |
| E4 · El inventario (B) | El patrón común de los elementos, HC-5 y HC-6 | 3 |
| E5 · Acceso y trazabilidad (C) | HC-7 y HC-8 | 3 |
| E6 · El compromiso desde cero | Base, datos y usuarios; HC-9; aceptación y usabilidad | 3 |
| E7 · Documentación, traspaso y defensa | Manual, documentos finales, traspaso, estudio, defensa | 4 |
| E8 · Bloque 1 | Geometría, mapa, QGIS con autor, bajas lógicas, respaldo | horizonte |
| E9 · Bloque 2 | Tipos 3.º a 6.º, tramo incompleto, alta desde QGIS, prueba de KMZ | horizonte |
| E10 · Bloque 3 | Ficha del tramo, importación de KMZ opcional, alta, baja y cambio de zonas y rutas | horizonte |

Las historias, con sus criterios completos:

**HC-1 · Consultar zonas y rutas** (A). Como persona de consulta, quiero ver las zonas y las rutas de cada una, para ubicar un tramo antes de cargarlo o de buscarlo.
- Dado el conjunto de ejemplo, cuando pido las rutas de la zona 1, entonces veo `RN9999` y `RN9998`, y no veo `RH0001`.
- Dado cualquier usuario, cuando intenta crear, cambiar o borrar una zona o una ruta, entonces el sistema lo rechaza: esa operación no existe en esta versión.

**HC-2 · Dar de alta un tramo con su superficie** (A). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie fuera del catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza.

**HC-3 · Consultar un tramo y los tramos de una ruta** (A). Como persona de consulta, quiero ver un tramo y la lista de los tramos de una ruta, para saber qué hay registrado.
- Dado el tramo `RN99990020`, cuando lo pido, entonces veo su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más.
- Dado un identificador que no existe, cuando lo pido, entonces el sistema responde que no lo encontró.
- Dada la ruta `RN9999`, cuando pido sus tramos, entonces veo `RN99990020` y `RN99990030`.

**HC-4 · Modificar un tramo** (A). Como persona de carga, quiero corregir la superficie o las progresivas de un tramo, para que el registro siga al camino.
- Dado el tramo `RN99990030`, cuando cambio su superficie a pavimentada, entonces la consulta muestra la superficie nueva.
- Dado un cambio que rompe una regla, como un destino menor que el origen, cuando lo guardo, entonces el sistema lo rechaza y el tramo queda como estaba.

**HC-5 · Dar de alta un bacheo sobre un tramo** (B). Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

**HC-6 · Modificar un bacheo** (B). Como persona de carga, quiero corregir el área de un bacheo y marcarlo reparado, para que el inventario diga su estado.
- Dado el bacheo del conjunto de ejemplo, cuando corrijo su área a 2,10 m², entonces la consulta muestra el área nueva.
- Dado un bacheo detectado, cuando lo marco reparado, entonces su estado pasa a reparado.
- Dado un bacheo ya reparado, cuando intento marcarlo reparado otra vez, entonces el sistema lo rechaza.

**HC-7 · Quien consulta ve todo y no modifica** (C). Como organismo, quiero que un usuario de consulta pueda leer toda la información y no pueda cambiar nada, ni desde el panel ni llamando a la API, para que los datos sólo los cargue quien tiene ese permiso.
- Dado un usuario de nivel 1, cuando consulta un tramo, entonces lo ve.
- Dado un usuario de nivel 1, cuando intenta dar de alta un tramo o un bacheo por la API, entonces el sistema responde que no tiene permiso.
- Dado un usuario de nivel 1 en el panel, cuando intenta la misma operación, entonces recibe la misma negativa, porque el panel pasa por la API.
- Dado alguien que no se identificó, cuando intenta cualquier operación, entonces el sistema le pide que se identifique.

**HC-8 · Fecha y autor sin suplantación** (C). Como organismo, quiero saber quién dio de alta y quién modificó por última vez cada tramo y cada bacheo, y cuándo, sin que nadie pueda registrar a nombre de otro.
- Dado un usuario de carga identificado, cuando da de alta un tramo, entonces el tramo guarda su nombre de cuenta como autor del alta y la fecha del servidor.
- Dado un pedido de alta que trae en el cuerpo otro autor, cuando se guarda, entonces el autor que queda es el de la identidad.
- Dado un tramo modificado, cuando lo consulto con sesión, entonces veo la fecha y el autor de la última modificación; los valores anteriores no se guardan.
- Dado un usuario de carga identificado, cuando da de alta o modifica un bacheo, entonces el bacheo guarda su nombre de cuenta y la fecha del servidor, y un autor que venga en el cuerpo no cuenta.

**HC-9 · Levantar el sistema desde cero en otra computadora** (equipo). Como tutor, quiero ver el sistema funcionando en una computadora que nunca lo tuvo, sólo con contenedores, para comprobar que no depende de la máquina de nadie.
- Dado un clon limpio del repositorio y una computadora con contenedores y sin datos previos, cuando sigo los pasos del README, entonces la base se crea, se migra y se siembra con el conjunto de ejemplo, sin pasos a mano.
- Dado el sistema recién levantado, cuando consulto las rutas de la zona 1, doy de alta un tramo, lo modifico y lo consulto, entonces todo funciona como en HC-1 a HC-4.
- Dado el sistema recién levantado, cuando corro las pruebas de integración, entonces cada escritura de tramo y de bacheo se prueba contra PostgreSQL con PostGIS real, no contra una base simulada.

**Las tareas que no son historias** (tipo Task en Jira): el trabajo de análisis y documentación de las tareas 1 a 4, 9 y 10 del plan, el entorno y el esqueleto, la carga inicial, el patrón común de los elementos, la base con sus datos y la aceptación. Cada una cuelga de su épica y dice en la descripción a qué tarea del plan pertenece.

## 4. De la historia a las tareas por capa

Una historia no es una sola tarea: se parte en subtareas, una por capa, y se hacen **en el orden de la definición de terminado**. Así, cuando termina la última, la historia ya cumple los seis puntos.

| Orden | Subtarea | Punto de terminado que cubre |
| --- | --- | --- |
| 1 | **Aplicación:** las reglas y el caso de uso, con pruebas unitarias | 2: la regla está en la capa de aplicación, con pruebas |
| 2 | **Infraestructura:** la tabla, la migración y el repositorio | (lo necesita la siguiente) |
| 3 | **API:** el endpoint y, si escribe, la prueba de integración contra PostgreSQL con PostGIS real | 3: está en la API y se probó contra la base real antes de la pantalla |
| 4 | **Panel:** la pantalla en Blazor, que llama a la API | (la pantalla va después de la API) |
| 5 | **Terminado:** los criterios mostrados ante un compañero, la revisión y la integración, el sistema levanta desde cero, la documentación y el registro de avance al día | 1, 4 y 6 |

El punto 5 de terminado, fecha y autor en cada escritura, lo construye C en HC-8, y cada historia que escribe lo cumple cuando se integra.

Las variantes: en HC-7 las subtareas son las políticas en el servidor, una prueba por celda de la matriz de permisos y la misma negativa en el panel; en HC-9, los contenedores que crean, migran y siembran solos, el README, las pruebas de integración de todas las escrituras y el ensayo en otra computadora. El esqueleto (E2) tiene una subtarea por capa y una más para los contenedores.

## 5. Las estimaciones

Cada historia y cada tarea trae **puntos**, un número que compara cuánto cuesta una con las otras; no son horas. Son una estimación inicial de este plan: el equipo las revisa al planificar cada sprint. Las épicas y las subtareas no llevan puntos. Por sprint suman:

| Sprint | Puntos | Comentario |
| --- | --- | --- |
| `sprint-1` | 19 | Sólo análisis, sin código |
| `sprint-2` | 20 | Mitad entorno y esqueleto, mitad diseño y plan |
| `sprint-3` | 50 | Las tres porciones en paralelo: A suma 16, B 11, C 13 y lo del equipo 10. A carga más: la reserva de las horas 50 y 51 está para absorber un atraso, y lo que no se logre pasa a la Etapa 1, sin contar en contra. |
| `sprint-4` | 12 | Documentación y defensa |

Lo que manda son las horas del plan, no los puntos. Los puntos sirven para el gráfico de avance del sprint en Jira (el burndown).

## 6. El archivo para Jira

`Plan-Ejecucion-Tradicional.csv` tiene 89 filas: 10 épicas, 9 historias, 22 tareas y 48 subtareas. Sigue el formato de `Instructivo-Jira.md` y de la documentación de Atlassian que éste cita:
- **Columnas:** `Work item ID`, `Work type`, `Summary`, `Parent`, `Description`, `Labels` dos veces y `Story points`.
- **Work item ID:** 1 a 89, uno por fila, en el orden del archivo.
- **Work type:** `Epic`, `Story`, `Task` o `Sub-task`.
- **Parent:** el número del padre. Las historias y las tareas cuelgan de su épica; las subtareas, de su historia o tarea.
- **El orden:** primero las épicas, después las historias y las tareas, y al final las subtareas, porque el padre tiene que aparecer antes que sus hijos.
- **Description:** el «como…, quiero…, para…» y los criterios, numerados («Criterio 1: dado…, cuando…, entonces…»), en una sola línea.
- **Labels:** la primera, el sprint previsto (`sprint-1` a `sprint-4`) o, en las épicas, `compromiso`, `bloque-1`, `bloque-2` o `bloque-3`; la segunda, de quién es (`porcion-a`, `porcion-b`, `porcion-c`, `equipo` u `horizonte`).
- **El sprint no va en una columna:** la columna Sprint pide el número interno de un sprint que ya exista. Se crean los sprints a mano, se filtra por la etiqueta y se arrastran las historias y tareas.
- UTF-8, separado por comas; los textos con comas van entre comillas.

**Sin verificar:**
- Que los saltos de línea dentro de una celda se importen bien: por eso cada descripción va en una sola línea.
- Que el campo de puntos esté disponible para el tipo Task, además de Story, en el espacio que creen. Si no aparece, esos puntos quedan vacíos, y el avance de los sprints 1, 2 y 4 se mira por las tareas que llegan a la columna de hecho.
- El nombre del campo de puntos: Atlassian nombra «Story point estimate» y «Story Points»; al mapear, elijan el que aparezca.

## 7. Qué cambia y qué no frente al plan con SDD

Los dos planes salen del mismo plan de la práctica y del mismo caso de estudio. Esta comparación está igual al final de los dos documentos, y la lámina `Laminas/32-Dos-planes.png` la resume.

**Lo que no cambia**

| Tema | En los dos planes |
| --- | --- |
| Lo que se evalúa | El compromiso de 60 horas: la red (A), el bacheo (B), el acceso con fecha y autor (C) y el sistema que levanta desde cero. |
| Las historias | HC-1 a HC-9, con los mismos criterios «dado, cuando, entonces» y los mismos datos de ejemplo, que son inventados. |
| Quién lleva qué | Cada pasante, una porción que atraviesa todas las capas (A, B o C); lo común es del equipo. En Jira se filtra por `porcion-a`, `porcion-b`, `porcion-c` y `equipo`. Una diferencia de etiqueta: HC-9 lleva `equipo` en el tradicional y `porcion-a` en el SDD, porque A conduce la spec 004; en los dos la hacen los tres. |
| Los sprints | Cuatro, uno entre cada par de encuentros: horas 1 a 16, 17 a 32, 33 a 51 y 52 a 60. Cada uno cierra con un encuentro. |
| El trabajo que no es código | Relevamiento, catálogo, diseño, lista priorizada, documentación, traspaso y defensa se hacen igual. |
| La definición de terminado | Los mismos seis puntos del plan de la práctica. |
| La arquitectura | Las mismas capas (aplicación, infraestructura, API y panel en Blazor) sobre PostgreSQL con PostGIS, y las escrituras probadas contra esa base real. |
| La rutina | Al abrir y al cerrar cada sesión, diez minutos como máximo, el avance queda anotado en Jira. |
| Cómo se carga en Jira | Las columnas del instructivo; el padre antes que el hijo; el sprint como etiqueta; los sprints se crean a mano y las historias se arrastran. |

**Lo que cambia**

| Tema | Tradicional (Scrum) | SDD (Spec Kit) |
| --- | --- | --- |
| Cómo se agrupa el trabajo | Siete épicas por capacidad (E1 a E7). | Una épica por spec (001 a 004), más dos de base (la 1 y la 2) y una de cierre. |
| Cómo se parte una historia | Cinco subtareas por capa, en el orden de terminado: aplicación, infraestructura, API, panel y terminado. | Tres subtareas: implementar, pruebas y converge. Antes, por cada spec, una tarea «Spec, plan y tareas» con seis subtareas, una por paso. |
| Quién propone las tareas técnicas | El equipo, a mano, al partir la historia. | El agente, en `tasks.md`. Esas tareas quedan en el repositorio y no se copian a Jira. |
| Dónde está el detalle | En Jira: la historia y sus subtareas. | En el repositorio: `spec.md`, `plan.md` y `tasks.md`. Jira lleva el seguimiento. |
| El sprint 2 | Entorno, esqueleto, diseño y plan. | Lo mismo, más Spec Kit, la constitución y las cuatro specs con su plan y sus tareas. |
| La revisión entre compañeros | Al terminar cada historia, en la subtarea «Terminado». | También antes de implementar: los otros dos revisan la spec y el plan de cada porción. |
| Herramientas de más | Ninguna. | Spec Kit 1.4.9 (con Python 3.11 o más y `uv`) y un agente. Que funcione con un modelo local en sus máquinas está sin verificar. |
| Si cambia lo que se pide | Se edita la historia o se suma una al backlog. | Primero se cambia la spec, después el plan y las tareas, y recién ahí la historia de Jira. |
| El horizonte (no se evalúa) | Bloques 1, 2 y 3: tres épicas sin desglosar (E8, E9 y E10). | Bloques 1, 2 y 3: trece épicas «Spec futura», una por funcionalidad; la del Bloque 3 agrupa las suyas. |
| Los puntos propuestos | 101 en total: 19, 20, 50 y 12 por sprint. | 97 en total: 10, 28, 47 y 12 por sprint. |
| El archivo para Jira | 89 filas: 10 épicas, 9 historias, 22 tareas y 48 subtareas. Dos columnas `Labels`. | 99 filas: 20 épicas, 9 historias, 19 tareas y 51 subtareas. Cinco columnas `Labels`: suma `sdd`, el bloque y la spec. |
| El riesgo propio | Partir mal una historia a mano; en el sprint 3, la porción A carga más. | Que la revisión de las specs frene el trabajo. Cómo se integran dos specs que tocan el mismo código lo trae la guía 8 ([T-N14.5.1](../../Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-1)); Spec Kit no. |

**Sobre los puntos.** Son una propuesta de cada plan y sólo comparan tareas dentro del mismo plan: no dicen cuál de los dos lleva menos trabajo. Lo que manda son las horas. La misma historia puede venir estimada distinto: HC-3 vale 3 puntos en el tradicional y 2 en el SDD. El equipo los ajusta en la primera planificación.
