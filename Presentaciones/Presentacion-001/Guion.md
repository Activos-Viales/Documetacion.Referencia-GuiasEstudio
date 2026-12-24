# Guion de la Presentación 001: el material de estudio y el proyecto

Para quien expone. Dos horas con los pasantes: primero, todo el material; después, el proyecto que tienen que construir y cómo lo van a llevar en Jira.

Cada bloque dice **qué mostrar** (la lámina, por su archivo en `Laminas/`; el orden de proyección está en `Laminas/LEEME.md`), **qué decir** (frases cortas, para leer en voz alta) y **cuánto tiempo**.

## Agenda (2 horas)

| Hora | Bloque | Minutos |
| --- | --- | --- |
| 0:00 – 0:10 | 1. Qué es el material y para qué sirve | 10 |
| 0:10 – 0:20 | 2. El mapa del conjunto y las rutas de lectura | 10 |
| 0:20 – 0:55 | 3. Las piezas, una por una: guías 1 a 7 (la 8, dentro de la 5), Entorno y Mapas | 35 |
| 0:55 – 1:10 | 4. Las dos formas de desarrollar: la tradicional y SDD | 15 |
| 1:10 – 1:20 | 5. El entorno, con la IA local | 10 |
| 1:20 – 1:30 | Pausa | 10 |
| 1:30 – 1:45 | 6. El proyecto que tienen que construir | 15 |
| 1:45 – 2:00 | 7. Cómo siguen: los dos planes y Jira desde cero | 15 |
| | **Total** | **120** |

Si el tiempo aprieta, el bloque 3 se acorta: las guías 6 y 7 pueden ir en una frase cada una, porque no entran en el compromiso de la práctica.

---

## 1. Qué es el material y para qué sirve (10 min)

**Qué mostrar:**
1. `Laminas/01-Portada.png`, la portada: el título y las dos partes de la reunión.
2. `Laminas/02-LC-00-vista-entera.png`, la pizarra del conjunto, entera. Es para señalarla, no para leerla.
3. `Laminas/03-LC-00-caso-E1-a-E4.png`, el caso de estudio, primera mitad.
4. `Laminas/04-LC-00-caso-E5-a-E7.png`, el caso, segunda mitad.

**Qué decir:**
- Con la portada: hoy son dos partes. Primero, todo el material de estudio. Después de la pausa, el proyecto que tienen que construir y cómo lo van a llevar.
- Con la vista entera: esto es el mapa de todo el material de estudio que preparamos para ustedes. No hace falta leerlo ahora; lo vamos a recorrer por pedazos.
- Miren el mapa como un mapa de rutas. Cada guía es una ciudad. Los caminos son las rutas de lectura.
- Son ocho guías y dos complementos. En total, noventa y ocho unidades.
- No son un libro para leer de punta a punta. Son guías de consulta: las abren cuando el trabajo les pide un tema.
- Probablemente la práctica use una parte chica, cerca de un veinte por ciento. Pero cada guía está completa, por si quieren ir más lejos.
- Cada tema tiene una sola guía dueña. Si otra guía lo necesita, lo nombra en una línea y los manda a la dueña. Así no leen lo mismo dos veces.
- Hay tres guías centrales: la arquitectura en .NET, la guía 1; el desarrollo tradicional, la guía 3; y el desarrollo con especificaciones, SDD, la guía 5. Las demás se apoyan en esas.
- Con el caso: todo gira alrededor de un caso, un organismo vial que necesita saber en qué estado están sus caminos. Los datos del caso son inventados, pero el problema es real.
- El caso está dibujado como un tramo de camino. Los mojones son las etapas del sistema que se construye, una tras otra.

---

## 2. El mapa del conjunto y las rutas de lectura (10 min)

**Qué mostrar:** `Laminas/05-Rutas-de-lectura.png`, la lámina con las rutas: qué lee cada uno y en qué orden.

**Qué decir:**
- No hay una sola forma de leer. Hay rutas según quién sos y qué necesitás.
- La de ustedes es la ruta de la práctica. Entran por el caso: primero entienden el problema, después las herramientas.
- El orden, en pocas palabras:
  - primero, la base: C# y Git;
  - después, la guía 3: cómo se pasa de un problema a una lista de lo que hay que hacer; con dos unidades de Mapas;
  - después, la guía 1: cómo se arma la aplicación en capas, y cómo se documentan las decisiones;
  - después, Scrum y las primeras pruebas;
  - después, el entorno con contenedores y un esqueleto que funcione de punta a punta;
  - después, la base de datos, la API, la identidad y el panel;
  - al final, usabilidad y la guía de instalación.
- Ese orden sigue el plan de la práctica en su versión actual. Si el plan cambia, cambia la ruta, no las guías.
- Para un tema suelto hay otra ruta: van por la pregunta que tienen y caen en la sección que lo explica.

---

## 3. Las piezas, una por una (35 min, unos 4 minutos por pieza)

Para cada pieza: la pregunta con la que abre, y en qué estado está hoy. Las pizarras de las guías son borradores: se pueden mejorar con lo que ustedes digan.

### 3.1 Guía 1: arquitectura limpia en .NET (5 min)

**Qué mostrar:**
1. `Laminas/06-LC-00-guia-1-arriba.png` y `Laminas/07-LC-00-guia-1-abajo.png`, la guía 1 en el mapa.
2. `Laminas/08-LG-03-como-leer-una-pizarra.png`, cómo se lee cualquier pizarra de guía.
3. `Laminas/09-LG-01-primer-paso.png`, la guía 1 por dentro: su primer paso.

**Qué decir:**
- La guía 1 arranca con esta pregunta: ¿dónde va cada pieza del alta de un tramo, y quién puede depender de quién?
- Es la arquitectura del sistema: capas, y reglas sobre qué capa conoce a cuál.
- Es la base de las dos formas de desarrollar que vamos a ver después. Las dos construyen esta misma arquitectura.
- Hoy está escrita y armada, con sus ejemplos: treinta y siete capítulos.
- La parte de la base de datos, con EF Core, trae también cómo escribir SQL propio, tres estrategias para el esquema y cómo pasar una base que ya existe a migraciones.
- Antes de entrar a una guía por dentro, cómo se lee su pizarra: cada paso es un capítulo, de arriba abajo. A la izquierda, la pregunta del paso y sus temas; en el centro, la caja gris con lo que deja el paso; a la derecha, un ejemplo del caso. Lo que está a trazos es opcional para la práctica.
- Este es el primer paso de la guía 1: el C# que hace falta para seguirla.

### 3.2 Guía 2: pruebas (4 min)

**Qué mostrar:** `Laminas/10-LC-00-guia-2.png`, en el mapa, y `Laminas/11-LG-02-paso-1.png`, por dentro.

**Qué decir:**
- La pregunta: ¿cómo sé, sin abrir la pantalla, que lo que prometimos sigue siendo cierto después de cada cambio?
- Es la guía de las pruebas automáticas: qué prueba lleva cada capa.
- Hoy está escrita y armada, con sus ejemplos.

### 3.3 Guía 3: desarrollo tradicional (4 min)

**Qué mostrar:** `Laminas/12-LC-00-guia-3.png`, en el mapa. De apoyo, `Laminas/13-LG-03-paso-1.png`, por dentro.

**Qué decir:**
- La pregunta es la más simple de todas: ¿qué problema queremos resolver?
- De ahí se baja, paso a paso, hasta las tareas del equipo: el problema, la visión, el objetivo, las épicas, las historias, las tareas, el backlog y los sprints.
- Esta guía la van a usar sí o sí: el relevamiento de requerimientos y la planificación con Scrum son parte de la práctica.
- Hoy está escrita y armada, con sus ejemplos.

### 3.4 Guía 4: agentes (4 min)

**Qué mostrar:** `Laminas/14-LC-00-guia-4.png`, en el mapa, y `Laminas/15-LG-04-paso-1.png`, por dentro.

**Qué decir:**
- La pregunta: ¿qué piezas hacen falta para que un asistente consulte un tramo y anote un bache por mí?
- Habla de agentes de IA, de habilidades y de memoria, y de cómo los arma cada herramienta.
- Es la primera parte del camino con SDD: si van a trabajar con un agente, empiezan por acá.
- Hoy está escrita y armada, con sus ejemplos: sus seis capítulos.

### 3.5 Guía 5: desarrollo con SDD (5 min)

**Qué mostrar:** `Laminas/16-LC-00-guia-5.png`, en el mapa, y `Laminas/17-LG-05E-especificar.png`, por dentro: el paso de especificar. Para la guía 8, el último minuto, `Laminas/17a-LG-08-pedido-como-issue.png`, por dentro: su primer paso.

**Qué decir:**
- La pregunta: quiero que el sistema haga esto, ¿cómo lo llevo, con mi agente, a un código que cumpla la especificación?
- SDD quiere decir desarrollo guiado por especificaciones. Se escribe primero qué tiene que hacer el sistema, y el código sale de ahí.
- Usamos Spec Kit, una herramienta que se usa en la industria.
- Hoy está escrita y armada sobre Spec Kit, con sus ejemplos. En el bloque 4 la comparamos con la forma tradicional.
- La guía 8, SDD en equipo, es una especialización de la 5: tiene su cuerpo completo y profundiza este mismo tema. En el mapa es la ciudad satélite, la franja chica colgada de la 5.
- Su pregunta: llega un pedido y somos varios, ¿cómo lo llevamos, cada uno con su agente, hasta un cambio revisado y fusionado?
- Agrega el trabajo en equipo: el pedido entra como issue, el issue se vuelve una spec con su dueño, y la spec, un cambio que otro revisa y que se fusiona.
- Hoy está escrita y armada, con sus ejemplos.

### 3.6 Guía 6: la IA dentro de la aplicación (3 min)

**Qué mostrar:** `Laminas/18-LC-00-guia-6.png`, en el mapa, y `Laminas/19-LG-06-donde-vive-la-ia.png`, por dentro.

**Qué decir:**
- La pregunta es honesta: ¿hace falta un modelo de IA?
- Muchas veces la respuesta es que no. La guía enseña a decidirlo, y si hace falta, cómo meterlo sin atar la aplicación a un proveedor.
- Hoy está escrita y armada, con sus ejemplos. Uno de sus capítulos es el del entorno de IA local, que vemos en el bloque 5.
- También enseña a buscar en los documentos propios: un modelo que redacta, otro que da los vectores y un almacén para guardarlos, y una búsqueda que combina palabras y significado.
- No es parte del compromiso de la práctica. Queda para quien quiera ir más lejos.

### 3.7 Guía 7: aplicaciones móviles (3 min)

**Qué mostrar:** `Laminas/20-LC-00-guia-7.png`, en el mapa, y `Laminas/21-LG-07-paso-1.png`, por dentro.

**Qué decir:**
- La pregunta: ¿cómo anota la cuadrilla un problema del camino sin señal, y cómo llega a la oficina sin perderse ni repetirse?
- Es una aplicación de celular que trabaja sin conexión y sincroniza cuando vuelve la señal.
- El plan deja la captura móvil para una etapa posterior. Es opcional, pero la guía está, por si la práctica se extiende.
- Hoy tiene sus dos partes escritas, con sus ejemplos. La parte 2 es la integración: un toque en el celular crea el hallazgo, y la API de la guía 1 lo recibe. Eso está probado en el navegador; desde el teléfono, todavía sin verificar.
- Lo que UICascaron, la base de la app, todavía no ofrece, como el audio, el video y el GPS, va marcado «A CONSTRUIR».

### 3.8 Complemento: Entorno (4 min)

**Qué mostrar:** `Laminas/22-LC-00-complementos.png`, los dos complementos en el mapa, y `Laminas/23-LG-ENT-paso-1.png`, Entorno por dentro.

**Qué decir:**
- La pregunta: ¿cómo hago que el sistema que construimos entre tres levante igual en una computadora que nunca lo tuvo?
- Es Git, contenedores con Docker, y cómo se levanta todo con un solo comando.
- Esto lo van a necesitar todos, y temprano: el cierre de la práctica se prueba en otra computadora, desde cero.
- Hoy está escrito y armado, con sus ejemplos: sus seis capítulos.

### 3.9 Complemento: Mapas y GIS (3 min)

**Qué mostrar:** `Laminas/24-LG-MAP-paso-1.png`, Mapas por dentro (en el mapa, sigue la 22).

**Qué decir:**
- La pregunta: ¿sólo mostrar dónde está, o también gestionarlo por su ubicación?
- Es lo geográfico: la base con PostGIS, el mapa en la web y QGIS.
- Las dos primeras unidades se leen temprano, junto con la guía 3. Lo demás, cuando la práctica llegue a la geometría.
- Hoy está escrito y armado, con sus ejemplos.

**Cierre del bloque.** De apoyo, si alguien pregunta cómo se ve el sistema terminado: `Laminas/25-LC-00-panel-v2.png`, el panel y su asistente.
- Resumiendo: las ocho guías y los dos complementos están escritos y armados, con sus ejemplos; la guía 7, con sus dos partes, marca «A CONSTRUIR» lo que UICascaron todavía no ofrece. Todo está en borrador: se mejora con lo que ustedes digan.

---

## 4. Las dos formas de desarrollar: la tradicional y SDD (15 min)

**Qué mostrar:**
1. `Laminas/26-LC-00-mapa-simple-1-a-4.png` y `Laminas/27-LC-00-mapa-simple-5-a-8.png`, el camino tradicional: el mapa-simple de la guía 3, en dos mitades.
2. `Laminas/28-LG-05E-arbol-del-proyecto.png`, SDD (Spec Kit): lo que queda en el repositorio por cada funcionalidad. Spec Kit es una herramienta abierta: la creó GitHub y la mantiene con su comunidad. No es una norma.
3. `Laminas/29-LG-05-mapa-en-dos-niveles.png`, la variante, SDD ágil: el mapa en dos niveles. Va con la frase de la variante.
4. La lámina del CDD, la tercera de la serie. No está en esta carpeta: la abre quien expone desde su repositorio del CDD. Cada paso trae una nota «Frente a SDD» que sirve para comparar.

**Qué decir:**
- Hay dos caminos para construir el mismo sistema. Los dos llegan a la misma arquitectura de la guía 1.
- Con el mapa-simple: el camino tradicional baja con preguntas: ¿qué problema hay?, ¿qué queremos lograr?, ¿qué épicas?, ¿qué historias?, ¿qué tareas? Al final, un sprint entrega un pedazo que funciona, y lo que aprendimos vuelve arriba.
- Ese camino lo van a usar igual: el relevamiento y la planificación con Scrum los tienen que hacer.
- Con el árbol de Spec Kit: el camino con SDD parte de una funcionalidad: «quiero que el sistema haga esto». Se escribe la especificación, después el plan, después las tareas, y recién ahí el código y las pruebas.
- En SDD, cada persona trabaja con su agente, una funcionalidad por vez. La especificación sirve para diseñar y también para probar.
- Lo que no cambia entre los dos: el esqueleto, el entorno, el contrato de la API, la definición de terminado y los datos de prueba.
- Lo que cambia es el camino: en uno, la historia se parte en tareas; en el otro, la historia se vuelve una especificación.
- Del lado de SDD hay una serie, para comparar. La primera es SDD (Spec Kit), la que acaban de ver. Spec Kit es una herramienta abierta: la creó GitHub y la mantiene con su comunidad. No es una norma. La segunda es una variante, SDD ágil: el mismo descenso del producto, pero cada porción se ejecuta con SDD. Se llama ágil porque los agentes que intervienen trabajan con métodos ágiles, con Scrum, backlog y sprints, aunque el flujo arma la especificación entera antes de codificar; no quiere decir que Spec Kit no sea ágil. La tercera es la evolución, el CDD: está armada con el mismo molde, y en cada paso dice qué cambia frente a la anterior. Pónganlas lado a lado: lo que se repite en las tres es el corazón de SDD.
- Para quien quiera comparar otra manera de especificar con agentes, el material trae un complemento de consulta, CDD: el mismo pedido especificado de cuatro maneras, con una tabla que las compara. Es opcional: no está en la ruta de la práctica.
- Cómo se reparte el SDD entre varias personas lo trae la guía 8, SDD en equipo, la que vimos junto con la 5.

---

## 5. El entorno, con la IA local (10 min)

**Qué mostrar:** `Laminas/30-LC-00-stack-en-corte.png`, el stack en capas, con la IA local o en la nube; después, de vuelta, `Laminas/19-LG-06-donde-vive-la-ia.png`.

**Qué decir:**
- Se puede tener un asistente de IA corriendo en la propia computadora, sin mandar nada afuera.
- Con sus máquinas, dieciséis gigas de memoria, entra un modelo chico, de unos cuatro mil millones de parámetros, comprimido.
- Se arma con contenedores, igual que el sistema: un motor, Ollama, en su red interna, y una sola puerta que sólo atiende a la propia máquina. Nadie de afuera llega.
- El modelo se baja una vez, con internet. Después queda guardado y funciona sin conexión.
- ¿Cómo saben que está listo? Le piden la lista de modelos y tiene que aparecer el suyo.
- ¿Qué tan rápido responde? Eso se mide en cada máquina. No se lo creen a nadie: lo miden ustedes.
- Desde ahí lo puede usar la aplicación, o el editor, si quieren.
- De vuelta en la pizarra de la guía 6: la primera pregunta sigue siendo si hace falta un modelo. Si hace falta, éste es un lugar donde puede vivir: en la propia máquina.
- Es opcional para la práctica. Sirve para probar las guías 4, 5 y 6 sin depender de un servicio pago.

---

## Pausa (10 min)

**Qué mostrar:** nada. La pausa no lleva lámina.

---

## 6. El proyecto que tienen que construir (15 min)

**Qué mostrar:** `Laminas/31-El-proyecto.png`, la lámina del proyecto.

**Qué decir:**
- Ahora, el trabajo. Esto sale del plan de la práctica, en su versión actual.
- **Para quién:** un organismo vial provincial que quiere dejar su sistema viejo y tener uno web propio: abierto, documentado y que se pueda mantener sin depender de un proveedor.
- **Qué construyen:** el módulo de red vial e inventario. Zonas, rutas y tramos con su superficie, y lo que cuelga de cada tramo, empezando por los baches. Siempre con quién cargó qué y cuándo.
- **Con qué:** C# con .NET 10 en arquitectura limpia; un panel en Blazor; una API web con su documentación OpenAPI; PostgreSQL con PostGIS; mapas con Leaflet sobre OpenStreetMap; QGIS conectado a la base; y Docker. Todo de código abierto.
- **Quiénes:** ustedes tres. Cada uno, sesenta horas como mínimo, con un tope de veinte por semana. Tienen un tutor de la facultad y un tutor del organismo, que aprueba lo que hacen.
- **El compromiso:** son las primeras sesenta horas, y es lo único que se evalúa. Relevamiento, catálogo, diseño, la consulta de zonas y rutas, el tramo con superficie, los baches, dos niveles de usuario, fecha y autor en cada cambio, la API y el panel en contenedores, con pruebas contra la base real, y la documentación y la defensa.
- Si sobra tiempo, hay bloques siguientes: la geometría y el mapa, más tipos de elementos, carga desde QGIS. No llegar a eso no cuenta en contra.
- **Cada uno lleva una porción**, una funcionalidad que atraviesa todas las capas, y es referente de un tema:
  - porción A, la red: zonas, rutas y tramos; referente de contenedores e instalación;
  - porción B, el inventario: el catálogo y los baches; referente de pruebas;
  - porción C, el acceso: los niveles de usuario y el autor de cada cambio; referente de datos y seguridad.
- Una sugerencia: cada referente puede apoyarse en su pieza. A, en el complemento de Entorno; B, en la guía 2; C, en la parte de datos y seguridad de la guía 1.
- **Los encuentros:** a las dieciséis horas, el catálogo validado; a las treinta y dos, el diseño y el plan; a las cincuenta y una, el compromiso validado; a las sesenta, la demostración y la defensa.
- **Terminado quiere decir seis cosas.** Una historia está terminada cuando:
  1. sus criterios se mostraron funcionando ante un compañero;
  2. la regla está en la capa de aplicación, con pruebas unitarias;
  3. está en la API y, si escribe datos, se probó contra la base real antes de la pantalla;
  4. está revisada e integrada, y el sistema levanta desde cero;
  5. cada escritura deja fecha y autor;
  6. la documentación y el registro de avance están al día.
- **El cierre:** en otra computadora, con los contenedores desde cero, tiene que andar lo de las tres porciones.
- **Cómo se evalúa:** el organismo evalúa el resultado, en el tercer encuentro. La facultad evalúa a cada uno: lo que entregó, su porción, sus revisiones, su registro de avance y su defensa. En la defensa cada uno explica su porción y la de otro.
- Hay una sola condición para aprobar, la misma para los tres: el compromiso de las sesenta horas. Si falta algo que tenía que dar el organismo, no cuenta en contra.

---

## 7. Cómo siguen: los dos planes y Jira desde cero (15 min)

**Qué mostrar:**
- `Laminas/32-Dos-planes.png`, la lámina que compara los dos planes.
- Si hay tiempo, abiertos en pantalla: `Plan-Ejecucion-Tradicional.md` y `Plan-Ejecucion-SDD.md`, con sus archivos `Plan-Ejecucion-Tradicional.csv` y `Plan-Ejecucion-SDD.csv`; el instructivo, `Instructivo-Jira.md`; y el archivo de prueba, `Prueba-Jira.csv`.

**Qué decir: los dos planes (4 min)**
- Les dejamos el mismo proyecto planificado de dos formas, para que comparen.
- El primero es el plan tradicional, con Scrum. Tiene épicas, historias con sus criterios, tareas por capa y sprints.
- El segundo es el plan con SDD. Cada funcionalidad es una especificación, con su plan y sus tareas.
- Los dos cubren el mismo alcance. Al final de cada uno hay una tabla con qué cambia y qué no.
- Cada plan trae su archivo para cargarlo en Jira, uno por plan.
- Paso a paso, todo está en el instructivo de Jira. No hace falta saber nada de Jira para seguirlo.

**Qué decir: las palabras de Jira (4 min)**
- Jira es una herramienta para llevar el trabajo de un equipo. El plan de la práctica pide un registro de avance en un gestor de incidencias: ese lugar va a ser Jira.
- **Backlog:** la lista de todo lo que hay que hacer, ordenada por prioridad. Está viva: cambia mientras trabajan.
- **Épica:** un pedazo grande de trabajo, por ejemplo, «los tramos».
- **Historia:** algo chico que el usuario puede usar, con sus criterios: dado tal cosa, cuando hago tal otra, entonces pasa esto.
- **Tarea y subtarea:** lo que hace falta para terminar una historia, capa por capa.
- **Sprint:** un período corto y fijo. Al empezar, eligen qué historias del backlog entran. Al terminar, muestran lo que funciona.
- **Tablero:** las columnas por hacer, en curso y hecho. Cada tarjeta se mueve de izquierda a derecha.

**Qué decir: cómo se carga y se usa, en siete pasos (7 min)**
1. Crean un sitio de Jira Cloud con el plan gratuito. Admite hasta diez usuarios, así que entramos todos.
2. Crean un espacio de software de tipo Scrum. Les recomendamos uno de los que administra la empresa: es una recomendación nuestra, no una regla de Jira. Elegimos ése porque ahí está documentado cómo importar las épicas con sus historias colgando, y los informes del sprint salen directos.
3. Antes de los planes, prueban con el archivo de prueba, que tiene pocas filas. Si eso entra bien, cargan el plan.
4. Para importar, un administrador entra en Settings, System, External System Import, y elige CSV. Elige el archivo y el espacio, y dice qué columna va a qué campo: el resumen, el tipo, el padre, la descripción, las etiquetas y los puntos. Las épicas van primero en el archivo, después las historias, y al final las subtareas.
5. Los sprints no vienen en el archivo: se crean a mano, en el backlog, con Create sprint. Cada historia y cada tarea traen una etiqueta con el sprint previsto, por ejemplo «sprint-1». Filtran por esa etiqueta y arrastran las historias y las tareas al sprint. Las subtareas entran solas, con su padre.
6. Empiezan el sprint con Start sprint: le ponen nombre, fechas y un objetivo. Durante el sprint, mueven las tarjetas en el tablero.
7. Para ver el avance, van a Reports: el Burndown Chart muestra cuánto trabajo falta a lo largo del sprint, y el Sprint report muestra qué se terminó. Al cerrar, Complete sprint: lo que no se terminó vuelve al backlog o pasa al sprint siguiente.

- Una costumbre que pide el plan: al abrir y al cerrar cada sesión de trabajo, dejan anotado en la tarea qué hicieron y qué falta. Les lleva menos de diez minutos.
- Con esto, la próxima vez nos sentamos con el plan que elijan cargado en Jira y el primer sprint armado.
- Lo que construyan lo puede continuar otro grupo. Por eso importa el traspaso de la tarea 9 del Plan: que quien siga encuentre qué está hecho, qué falta y cómo retomarlo. Para un grupo que recibe un sistema hecho está la [Presentación 002](../Presentacion-002/Guion.md).
