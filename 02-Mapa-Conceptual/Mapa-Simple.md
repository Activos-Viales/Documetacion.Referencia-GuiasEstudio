# El mapa simple

<a id="ms-que-es"></a>
## Qué es

El mapa simple es una imagen, `mapa-simple.png`, en esta misma carpeta. Su título dice lo que muestra: «cómo se desciende desde una necesidad del negocio hasta las tareas que implementa el equipo». Es la cadena de preguntas de la línea tradicional (la línea B del [marco, §7](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)): cada paso hace una pregunta, la respuesta deja un artefacto, y ese artefacto lleva a la pregunta siguiente.

Es además el modelo de forma de todo el conjunto. Cada guía tiene una lámina que tiene que permitir entender su tema como el mapa simple permite entender el ciclo de desarrollo, y la lámina del conjunto copia su manera de bajar paso a paso ([`README.md`](README.md#mc-metodo), §2.5).

Esta página no enseña el descenso: lo enseña la guía 3. Aquí se dice de dónde sale la imagen, cómo se lee y dónde la usan las guías.

<a id="ms-indice"></a>
## Índice

1. [De dónde sale](#ms-procedencia)
2. [Cómo se lee](#ms-como-se-lee)
3. [Lo que la guía 3 corrige](#ms-correcciones)
4. [Dónde lo usan las guías](#ms-donde)
5. [Fuentes](#ms-fuentes)

---

<a id="ms-procedencia"></a>
## 1. De dónde sale

**El original.** Lo armó el responsable de estas guías como resumen del ciclo de desarrollo de software, antes de que se escribiera el temario, y de él partió el temario. Mezcla Scrum con conceptos de la gestión de proyectos, como el hito, que el mismo mapa aclara que no es de Scrum; por eso la guía 3 lo contrasta con *The Scrum Guide* ([sección 3](#ms-correcciones)). Es un archivo BMP, `mapa-simple.bmp`, de 2732 × 3068 píxeles y 25.145.382 bytes. No está en este repositorio y no se modifica: queda en la documentación de la construcción de las guías, junto al pedido que les dio origen.

**La copia de esta carpeta.** `mapa-simple.png` es una copia en PNG, un formato de imagen comprimido sin pérdida que los navegadores muestran. Tiene el mismo tamaño en píxeles que el original y es idéntica a él píxel a píxel: comparadas las dos imágenes, no hay ningún píxel distinto. Sólo cambia la compresión: la copia pesa 378.996 bytes, unas 66 veces menos. La copia se hizo para que el mapa se pueda ver en el navegador.

**El dominio del ejemplo.** Los ejemplos del mapa son de otro dominio: los reclamos ciudadanos de una municipalidad («Los reclamos llegan por teléfono y se pierden»). No son el caso de estudio. Las guías toman del mapa sólo la forma del recorrido; el mismo descenso, hecho sobre el caso vial, es el ejemplo EJ-N7.6 de la guía 3 (`Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/`).

<a id="ms-como-se-lee"></a>
## 2. Cómo se lee

El mapa se lee de arriba abajo y tiene tres franjas verticales.

- **En el centro, el recorrido.** Una columna de cajas grises, unidas por flechas, nombra el artefacto de cada paso: «Problema / Necesidad», «Visión del negocio», «Product Goal», «Épicas», «Análisis Funcional» y «Análisis Técnico», «Historias de Usuario» y «Trabajo Técnico», «Product Backlog», «Sprint Planning», «Sprint Goal» y «Sprint Backlog», y al final «Desarrollo del Sprint», «Incremento del Producto», «Sprint Review», «Sprint Retrospective» y «Backlog Refinement».
- **A la izquierda, el paso y su pregunta.** Cada paso lleva su número y la pregunta que responde.
- **A la derecha, el ejemplo.** Cada paso se ilustra con el dominio de los reclamos.

Los nombres en inglés son los de Scrum, el marco de trabajo que sigue el mapa; la guía 3 explica cada uno, y los del período, en [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6).

Los pasos, con su pregunta, tal como están escritos en el mapa:

| Paso | Pregunta | Artefacto que deja |
| --- | --- | --- |
| 1 · Problema | ¿Qué problema queremos resolver? | Problema / Necesidad |
| 2 · Visión | ¿Qué producto imaginamos para resolverlo? | Visión del negocio |
| 3 · Product Goal | ¿Cuál es el gran objetivo del producto en esta etapa? | Product Goal |
| 4 · Épica | ¿Qué grandes capacidades necesita el producto? | Épicas |
| Historia de usuario (sin número) | ¿Qué puede hacer un usuario concreto? | Historias de usuario |
| Identificación del trabajo (sin número) | ¿Qué trabajo de implementación hace falta? | Tareas técnicas |
| 5 · Se convierten funcionalidades en elementos del backlog | (sin pregunta) | — |
| 7 · Product Backlog | ¿Qué trabajo conocido existe para hacer evolucionar el producto? | Product Backlog |
| Sprint (sin número) | ¿Qué subconjunto de ese trabajo vamos a completar ahora? | — |
| 8 · Sprint Planning | ¿Qué trabajo vamos a realizar en este Sprint y cómo vamos a hacerlo? | Sprint Goal y Sprint Backlog |
| 9 · Sprint Goal | ¿Qué valor concreto queremos entregar al finalizar este Sprint? | Sprint Goal |
| 10 · Sprint Backlog | ¿Cuál es el trabajo comprometido para cumplir el Sprint Goal? | Sprint Backlog |

La numeración salta del 5 al 7: el mapa no tiene un rótulo «Paso 6». La lámina del conjunto numera sus propias cajas, del 1 al 8, y la guía 3 tiene su lámina con su numeración; la equivalencia entre las dos está en la apertura de la guía 3.

**Los recuadros al costado.** Además del recorrido, el mapa trae recuadros que explican un punto:
- en el paso 4, que «el análisis funcional y técnico ocurren en paralelo»: mientras el analista habla con el usuario, el arquitecto ya pregunta si hace falta autenticación o una API, y «los dos generan trabajo que termina en el Product Backlog»;
- a la derecha del paso 4, «Descubrir funcionalidades»: las reuniones con los usuarios, que dejan sus pedidos;
- en el paso 5, las dos maneras de trabajar, lado a lado: «En metodologías tradicionales se intentaba definir al inicio» todo, y «En Scrum se asume que el conocimiento aparece progresivamente»;
- a la izquierda, a media altura, el hito (*milestone*): «Un hito es un punto de control importante que indica que se alcanzó un objetivo significativo», y no es trabajo ni tiene duración;
- abajo, la «Dependencia mutua entre Sprint Goals y Sprint Backlog»: los dos se ajustan juntos en la misma reunión.

**La vuelta.** Desde «Backlog Refinement», una flecha sube por el borde derecho y vuelve al «Product Backlog», con el rótulo «se realimenta»: después de cada período, lo aprendido vuelve a la lista. Por eso el recorrido no es una cascada: es un ciclo.

<a id="ms-correcciones"></a>
## 3. Lo que la guía 3 corrige

El mapa se aparta de *The Scrum Guide* en algunos puntos, y la guía 3 los corrige con el mapa a la vista:
- la pregunta del paso 8 no pregunta por qué vale la pena el período ([T-N7.6.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-6-1));
- el objetivo del período va dentro del Sprint Backlog, no en un paso aparte ([T-N7.6.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-6-3));
- el refinamiento es continuo, no un paso posterior a la Retrospective ([T-N7.5.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2));
- Scrum pide una reunión diaria que el mapa no dibuja; la guía 3 dice qué la reemplaza en la práctica profesional supervisada (PPS) ([T-N7.6.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-6-4)).

El detalle, con las citas, está en [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6).

<a id="ms-donde"></a>
## 4. Dónde lo usan las guías

En las guías, el mapa es el ejemplo EJ-N7.1.

| Dónde | Qué toma del mapa |
| --- | --- |
| Guía 3, apertura | El recorrido de su lámina, que sigue el del mapa con sus dos correcciones |
| [T-N7.1.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-1-3) | Las dos maneras de trabajar del paso 5: la que define todo al inicio y la de Scrum |
| [U-N7.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) ([T-N7.4.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-1) y [T-N7.4.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-2)) | El análisis funcional y técnico en paralelo, y la pregunta del trabajo de implementación |
| [U-N7.5](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) ([T-N7.5.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1) y [T-N7.5.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2)) | El paso 5, el Product Backlog y la vuelta del refinamiento |
| [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6) | Los pasos 8, 9 y 10 y el recorrido del período |
| La lámina del conjunto | El descenso de la guía 3, en ocho cajas ([`README.md`](README.md#mc-metodo), §2.5) |

La guía 5 no sigue este recorrido: parte de una funcionalidad ya elegida, y su mapa propio es [`Mapa-De-La-Estructura-SDD.md`](Mapa-De-La-Estructura-SDD.md). La comparación entre las dos líneas está en `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md`.

<a id="ms-fuentes"></a>
## 5. Fuentes

- `mapa-simple.png`, en esta carpeta: los rótulos, las preguntas y los recuadros citados en la [sección 2](#ms-como-se-lee) están transcriptos de la imagen.
- La guía 3 del repositorio, en las secciones que nombra la [sección 4](#ms-donde).
- *The Scrum Guide*, de Ken Schwaber y Jeff Sutherland, versión de noviembre de 2020, citada por la guía 3.
