# Guion de la Presentación 002: el material de estudio y el sistema que reciben

Para quien expone. Dos horas con un grupo que **hereda** un sistema: no arranca de cero, recibe lo que construyó otro grupo, en la etiqueta `id1-i5`, y lo continúa. Primero, todo el material; después, lo que reciben, levantado en vivo desde la etiqueta, y el tablero que heredan.

Es la hermana de la [Presentación 001](../Presentacion-001/Guion.md), que es para un grupo que construye desde cero. Las cinco primeras partes son las mismas, con las mismas láminas (en `../Presentacion-001/Laminas/`); cambian las dos últimas. No hace falta haber visto la 001.

Cada bloque dice **qué mostrar** (la lámina, por su ruta), **qué decir** (frases cortas, para leer en voz alta) y **cuánto tiempo**.

## Agenda (2 horas)

| Hora | Bloque | Minutos |
| --- | --- | --- |
| 0:00 – 0:10 | 1. Qué es el material y para qué sirve | 10 |
| 0:10 – 0:20 | 2. El mapa del conjunto y la ruta de quien recibe | 10 |
| 0:20 – 0:55 | 3. Las piezas, una por una: guías 1 a 7 (la 8, dentro de la 5), Entorno y Mapas | 35 |
| 0:55 – 1:10 | 4. Las dos formas de desarrollar: la tradicional y SDD | 15 |
| 1:10 – 1:20 | 5. El entorno, con la IA local | 10 |
| 1:20 – 1:30 | Pausa | 10 |
| 1:30 – 1:45 | 6. Lo que reciben, en vivo desde la etiqueta | 15 |
| 1:45 – 2:00 | 7. El tablero que heredan | 15 |
| | **Total** | **120** |

Si el tiempo aprieta, el bloque 3 se acorta: las guías 6 y 7 pueden ir en una frase cada una.

**Antes de la reunión** (para el bloque 6), según el README de PdC-1, «Cómo se corre»:
- Un clon del repositorio, en la rama. Ahí están el traspaso y este guion; no hace falta cambiar de etiqueta.
- El archivo de variables, `cero.env`, junto al clon y fuera de él, con permisos 600. Es una copia de `.env.example` de ID-1 con las claves completas, `CUENTAS_DE_PRUEBA_CLAVE` incluida, más `ETIQUETA_ID1`: una etiqueta de imagen que el equipo no tenga.
- Que no exista el directorio `cero`, ni un volumen o una imagen de ensayos anteriores con esa `ETIQUETA_ID1`. Al terminar, la orden borra el volumen y las imágenes, pero no el directorio: después de un ensayo, borrar `cero` o cambiar la etiqueta.
- Las imágenes base de los contenedores, ya bajadas. Sin eso, el bloque 6 depende de la red.

---

## 1. Qué es el material y para qué sirve (10 min)

**Qué mostrar:**
1. `Laminas/01-Portada.png`, la portada de esta presentación: el título y las dos partes.
2. `../Presentacion-001/Laminas/02-LC-00-vista-entera.png`, la pizarra del conjunto, entera. Es para señalarla, no para leerla.
3. `../Presentacion-001/Laminas/03-LC-00-caso-E1-a-E4.png` y `../Presentacion-001/Laminas/04-LC-00-caso-E5-a-E7.png`, el caso de estudio, en dos mitades.

**Qué decir:**
- Con la portada: hoy son dos partes. Primero, todo el material de estudio. Después de la pausa, el sistema que reciben y cómo lo siguen.
- Con la vista entera: esto es el mapa de todo el material. No hace falta leerlo ahora; lo vamos a recorrer por pedazos.
- Miren el mapa como un mapa de rutas. Cada guía es una ciudad. Los caminos son las rutas de lectura.
- Son ocho guías y dos complementos. En total, noventa y nueve unidades.
- No son un libro para leer de punta a punta. Son guías de consulta: las abren cuando el trabajo les pide un tema.
- Cada tema tiene una sola guía dueña. Si otra guía lo necesita, lo nombra en una línea y los manda a la dueña.
- Hay tres guías centrales: la arquitectura en .NET, la guía 1; el desarrollo tradicional, la guía 3; y el desarrollo con especificaciones, SDD, la guía 5.
- Con el caso: todo gira alrededor de un organismo vial que necesita saber en qué estado están sus caminos. Los datos son inventados; el problema es real.
- Los mojones del camino son las etapas del sistema, los incrementos, de I0 a I7. **El sistema que ustedes reciben llega hasta I5.** Lo que sigue, desde I6, es de ustedes.
- Cada etapa tiene pruebas de concepto que la demuestran. La lámina muestra ocho; hoy son nueve. La novena es la de ustedes: un grupo que no escribió el sistema lo recibió y lo continuó.

---

## 2. El mapa del conjunto y la ruta de quien recibe (10 min)

**Qué mostrar:** `../Presentacion-001/Laminas/05-Rutas-de-lectura.png`, las rutas de lectura. La lámina es anterior a la ruta nueva: la RL-8 se cuenta con la tabla de [`Rutas-De-Lectura.md`, sección 10](../../02-Mapa-Conceptual/Rutas-De-Lectura.md#10-rl-8--recibo-un-sistema-hecho), abierta en pantalla.

**Qué decir:**
- No hay una sola forma de leer. Hay rutas según quién sos y qué necesitás. Hoy son ocho.
- La de ustedes es la ruta 8: «Recibo un sistema hecho».
- Tiene dos tareas. Leer el traspaso que les dejaron y llevarlo a la práctica: levantar el sistema, verificarlo y decidir qué tocar. Y, al irse, escribir el propio para el grupo que siga.
- Son cinco pasos:
  1. el traspaso, el caso y lo que quedó sin decidir: ¿qué reciben y qué falta?;
  2. levantar el sistema desde la última etiqueta, y leer el código ajeno sin tocarlo: ¿levanta como dice el traspaso, y pasan sus pruebas?;
  3. las decisiones heredadas, los ADR, y el orden de lo pendiente: ¿qué se toca primero?;
  4. una pieza del incremento siguiente, no el incremento entero;
  5. el traspaso propio.
- En sesenta horas, como guía y no como horario: de la 1 a la 16, el traspaso; de la 17 a la 24, levantar y leer; de la 25 a la 32, los ADR y lo pendiente; de la 33 a la 51, la pieza nueva; de la 52 a la 60, el traspaso propio y la defensa.
- Lo que la ruta salta: las guías que enseñan a construir desde cero lo que ya está hecho. Se consultan cuando el código recibido lo pide.
- Para un tema suelto hay otra entrada: van por la pregunta que tienen. «¿Cómo empiezo con un sistema que hizo otro grupo?» es una de esas preguntas.

---

## 3. Las piezas, una por una (35 min, unos 4 minutos por pieza)

Para cada pieza: la pregunta con la que abre, y en qué estado está hoy. Las láminas son las de la 001.

### 3.1 Guía 1: arquitectura limpia en .NET (5 min)

**Qué mostrar:** `../Presentacion-001/Laminas/06-LC-00-guia-1-arriba.png` y `../Presentacion-001/Laminas/07-LC-00-guia-1-abajo.png`, en el mapa; `../Presentacion-001/Laminas/08-LG-03-como-leer-una-pizarra.png`, cómo se lee una pizarra; `../Presentacion-001/Laminas/09-LG-01-primer-paso.png`, por dentro.

**Qué decir:**
- La pregunta: ¿dónde va cada pieza del alta de un tramo, y quién puede depender de quién?
- Es la arquitectura del sistema que reciben: capas, y reglas sobre qué capa conoce a cuál.
- Treinta y siete capítulos, escritos y armados, con sus ejemplos.
- Para ustedes, dos lugares primero. El capítulo U-N1.9 toma un alta que ya está escrita y la lee sin cambiarla: es el ejercicio de leer código que ya existe antes de tocarlo.
- Y la sección T-N1.7.4: recibí un ADR que no escribí, ¿lo sigo o lo cambio? Se lee por su estado, su contexto y su «Deja de valer si», con sus pruebas corridas sobre la etiqueta recibida. Si sigue valiendo, se sigue; si no, se escribe un ADR nuevo. El viejo no se edita.
- Cómo se lee una pizarra: cada paso es un capítulo, de arriba abajo. A la izquierda, la pregunta y sus temas; en el centro, lo que deja el paso; a la derecha, un ejemplo del caso. Lo que está a trazos es opcional.

### 3.2 Guía 2: pruebas (4 min)

**Qué mostrar:** `../Presentacion-001/Laminas/10-LC-00-guia-2.png` y `../Presentacion-001/Laminas/11-LG-02-paso-1.png`.

**Qué decir:**
- La pregunta: ¿cómo sé, sin abrir la pantalla, que lo que prometimos sigue siendo cierto después de cada cambio?
- Para quien recibe, es la red de seguridad: las pruebas que dejó el otro grupo les dicen si rompieron algo.
- Escrita y armada, con sus ejemplos.

### 3.3 Guía 3: desarrollo tradicional (4 min)

**Qué mostrar:** `../Presentacion-001/Laminas/12-LC-00-guia-3.png`, en el mapa, y `../Presentacion-001/Laminas/13-LG-03-paso-1.png`, por dentro.

**Qué decir:**
- La pregunta: ¿qué problema queremos resolver? De ahí se baja hasta las tareas del equipo: visión, épicas, historias, tareas, backlog y sprints.
- Para ustedes, el capítulo que manda es el 9, U-N7.8: «El traspaso: entregar y recibir un sistema». En la pizarra está aparte, como paso 9, fuera del eje.
- Tiene tres secciones: qué lleva un traspaso y cómo se llena; cómo se recibe, levantando desde la etiqueta y verificando antes de cambiar; y cómo lo pendiente se vuelve la lista de trabajo propia.
- Trae la plantilla, `Plantilla-Traspaso.md`, con siete partes: el estado de cada incremento, las decisiones con su ADR, lo que queda por construir, cómo se levanta desde cero, los issues abiertos, quién toma cada perfil, y dónde están las claves, sin escribirlas.
- Y trae un traspaso lleno, el ejemplo EJ-N7.14, sobre la etiqueta `id1-i5`. Es el que vamos a usar después de la pausa.

### 3.4 Guía 4: agentes (4 min)

**Qué mostrar:** `../Presentacion-001/Laminas/14-LC-00-guia-4.png` y `../Presentacion-001/Laminas/15-LG-04-paso-1.png`.

**Qué decir:**
- La pregunta: ¿qué piezas hacen falta para que un asistente consulte un tramo y anote un bache por mí?
- Agentes de IA, habilidades y memoria. Es la primera parte del camino con SDD.
- Seis capítulos, escritos y armados, con sus ejemplos.

### 3.5 Guía 5: desarrollo con SDD, y la guía 8 (5 min)

**Qué mostrar:** `../Presentacion-001/Laminas/16-LC-00-guia-5.png` y `../Presentacion-001/Laminas/17-LG-05E-especificar.png`; para la guía 8, `../Presentacion-001/Laminas/17a-LG-08-pedido-como-issue.png`.

**Qué decir:**
- La pregunta: quiero que el sistema haga esto, ¿cómo lo llevo, con mi agente, a un código que cumpla la especificación?
- SDD quiere decir desarrollo guiado por especificaciones. Usamos Spec Kit, una herramienta abierta que se usa en la industria.
- La guía 8, SDD en equipo, es una especialización de la 5: el pedido entra como issue, el issue se vuelve una spec con su dueño, y la spec, un cambio que otro revisa.
- Para quien recibe sirve una parte concreta: los dueños del repositorio, el archivo `CODEOWNERS`. El sistema que reciben no lo tiene; la guía 8 trae una plantilla.

### 3.6 Guía 6: la IA dentro de la aplicación (3 min)

**Qué mostrar:** `../Presentacion-001/Laminas/18-LC-00-guia-6.png` y `../Presentacion-001/Laminas/19-LG-06-donde-vive-la-ia.png`.

**Qué decir:**
- La pregunta: ¿hace falta un modelo de IA? Muchas veces, no. La guía enseña a decidirlo.
- En el sistema que reciben, la capa de IA queda fuera de las etapas I0 a I7. Es para quien quiera ir más lejos.

### 3.7 Guía 7: aplicaciones móviles (3 min)

**Qué mostrar:** `../Presentacion-001/Laminas/20-LC-00-guia-7.png` y `../Presentacion-001/Laminas/21-LG-07-paso-1.png`.

**Qué decir:**
- La pregunta: ¿cómo anota la cuadrilla un problema del camino sin señal, y cómo llega a la oficina sin perderse?
- Una aplicación de celular que trabaja sin conexión. Es opcional; la guía está por si el trabajo se extiende.
- Lo que la base de la app todavía no ofrece, como el audio, el video y el GPS, va marcado «A CONSTRUIR».

### 3.8 Complemento: Entorno (4 min)

**Qué mostrar:** `../Presentacion-001/Laminas/22-LC-00-complementos.png` y `../Presentacion-001/Laminas/23-LG-ENT-paso-1.png`.

**Qué decir:**
- La pregunta: ¿cómo hago que el sistema levante igual en una computadora que nunca lo tuvo?
- Git, contenedores con Docker, y todo levantado con pocos comandos.
- Para ustedes es lo primero: lo que reciben se levanta así, desde cero. Lo vamos a ver en vivo.
- Qué es una etiqueta de Git: la marca que congela el código de un incremento. Las del sistema van de `id1-i1` a `id1-i5`.

### 3.9 Complemento: Mapas y GIS (3 min)

**Qué mostrar:** `../Presentacion-001/Laminas/24-LG-MAP-paso-1.png`.

**Qué decir:**
- La pregunta: ¿sólo mostrar dónde está, o también gestionarlo por su ubicación?
- La base con PostGIS, el mapa en la web y QGIS.
- Para ustedes importa pronto: el incremento siguiente, I6, es el de la geometría y el mapa.

**Cierre del bloque.** De apoyo: `../Presentacion-001/Laminas/25-LC-00-panel-v2.png`, el panel y su asistente.
- Las ocho guías y los dos complementos están escritos y armados, con sus ejemplos. Todo está en borrador: se mejora con lo que ustedes digan.

---

## 4. Las dos formas de desarrollar: la tradicional y SDD (15 min)

**Qué mostrar:** `../Presentacion-001/Laminas/26-LC-00-mapa-simple-1-a-4.png` y `../Presentacion-001/Laminas/27-LC-00-mapa-simple-5-a-8.png`, el camino tradicional; `../Presentacion-001/Laminas/28-LG-05E-arbol-del-proyecto.png`, SDD (Spec Kit); de apoyo, `../Presentacion-001/Laminas/29-LG-05-mapa-en-dos-niveles.png`, la variante SDD ágil.

**Qué decir:**
- Hay dos caminos para construir el mismo sistema. Los dos llegan a la misma arquitectura de la guía 1.
- El tradicional baja con preguntas: ¿qué problema hay?, ¿qué épicas?, ¿qué historias?, ¿qué tareas? Cada sprint entrega un pedazo que funciona.
- El de SDD parte de una funcionalidad: se escribe la especificación, después el plan, después las tareas, y recién ahí el código.
- Lo que no cambia entre los dos: el esqueleto, el entorno, el contrato de la API, la definición de terminado y los datos de prueba.
- El sistema que reciben se construyó por el camino tradicional. Ustedes pueden seguir la pieza nueva por cualquiera de los dos: la arquitectura es la misma.
- La variante SDD ágil y el complemento CDD son para comparar; son opcionales.

---

## 5. El entorno, con la IA local (10 min)

**Qué mostrar:** `../Presentacion-001/Laminas/30-LC-00-stack-en-corte.png`; después, de vuelta, `../Presentacion-001/Laminas/19-LG-06-donde-vive-la-ia.png`.

**Qué decir:**
- Se puede tener un asistente de IA corriendo en la propia computadora, sin mandar nada afuera.
- Con dieciséis gigas de memoria entra un modelo chico, de unos cuatro mil millones de parámetros, comprimido.
- Se arma con contenedores, igual que el sistema: un motor, Ollama, y una sola puerta que sólo atiende a la propia máquina.
- El modelo se baja una vez; después funciona sin conexión. Qué tan rápido responde se mide en cada máquina.
- Es opcional. Sirve para probar las guías 4, 5 y 6 sin un servicio pago.

---

## Pausa (10 min)

**Qué mostrar:** nada. Quien expone comprueba que el clon, el archivo de variables y las imágenes base están listos para el bloque 6.

---

## 6. Lo que reciben, en vivo desde la etiqueta (15 min)

**Qué mostrar:**
1. `Laminas/31-Lo-que-reciben.png`: los incrementos hechos, el comando, lo que tiene que dar y los defectos.
2. En pantalla, el traspaso: [`TRASPASO.md`](../../Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/TRASPASO.md), secciones 1, 3, 4 y la firma. Está en la rama, en `Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/`, y no dentro de `id1-i5`: es el ejemplo lleno del material.
3. Una terminal, en el clon, que sigue en la rama.

**Qué decir: qué está hecho (3 min)**
- Ahora, lo que reciben. Todo sale del traspaso que dejó el grupo anterior.
- Hay seis etapas hechas. I0, del problema a la lista, no tiene código ni etiqueta. Las otras cinco tienen una etiqueta cada una:
  - I1, el esqueleto, `id1-i1`;
  - I2, el tramo, `id1-i2`;
  - I3, el bacheo, `id1-i3`;
  - I4, los niveles de usuario y el autor de cada cambio, `id1-i4`;
  - I5, el cierre desde cero, `id1-i5`. Ésta es la que reciben.
- Cada fila del traspaso dice qué pruebas pasaron y en qué salida está la corrida. Todo se puede comprobar con `git show` sobre la etiqueta.

**Qué hacer y decir: levantarlo (5 min, en vivo)**
- No cambiamos de etiqueta en este clon. Una sola orden, la de la prueba de concepto PdC-1, clona `id1-i5` en un directorio nuevo. Se corre desde su carpeta, `Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/`:

  ```bash
  bash pruebas/desde-cero.sh <dirección-del-repositorio> id1-i5 ../../../../cero ../../../../cero.env
  ```

- La orden recibe cuatro cosas: la dirección del repositorio (el clon local sirve, como en PdC-9), la etiqueta, el directorio nuevo y el archivo de variables.
- Si se detiene con «ALTO» y la salida 3, falló una condición; el mensaje dice cuál. Lo más común: el directorio `cero` ya existe.
- Mientras corre, decir: clona la etiqueta, construye las imágenes sin caché, levanta la base, la API y el panel, y corre las pruebas.
- Lo que tiene que dar:
  - «comprobaciones: 96 bien, 0 mal»;
  - un paso 7 en rojo, a propósito: vuelve a levantar sin borrar la base, y la prueba tiene que fallar. Si no falla, eso es lo raro;
  - al final, código de salida 0.
- En la prueba del grupo que recibió sin los autores, esto tardó unos tres minutos, con las imágenes base ya bajadas.
- El camino largo está en `INSTALACION.md`, sección 8, dentro de la etiqueta. Se lee en `cero/Integracion/ID-1-Compromiso-Desde-Cero/` o con `git show id1-i5:Integracion/ID-1-Compromiso-Desde-Cero/INSTALACION.md`: copiar `.env.example` a un archivo fuera del repositorio, completar las claves, `build --no-cache`, `up -d --wait` y `probar.sh`.
- PdC-1 no corre la aceptación. Va aparte, con `pruebas/aceptacion.sh`, la última orden de esa sección 8, y sobre **otra** base nueva, porque `probar.sh` escribe en la base. Tiene que dar 304 pruebas en verde, 5 ignoradas y ninguna en rojo. Y aun así sale con 1: hay cuatro criterios que la matriz no cubre entera, HC-7.3, HC-8.3, HC-9.1 y RNF-M.1. Ese 1 está declarado.

**Si la red o la máquina fallan:** no se improvisa. Se abre [`SALIDA.md` de PdC-9](../../Integracion/Pruebas-De-Concepto/PdC-9-Continuar-Sin-Los-Autores/SALIDA.md), sección 2: la corrida A es esta misma orden, con «96 bien, 0 mal», el paso 7 en rojo y salida 0; la corrida B es la aceptación, con 304 en verde, 5 ignoradas y 0 en rojo. Se dice: esto corrió el 22 de diciembre, en un clon nuevo, un grupo que no escribió el sistema.

**Qué decir: los defectos declarados (3 min)**
- El traspaso no esconde lo que no anda. Tiene tres defectos con nombre:
  - **D1:** la aceptación de HC-9 falló en la primera corrida de I5. El error era de la prueba, no del alta, y se arregló. Lo que sigue abierto es HC-9.1, cubierta en parte.
  - **D2:** en las etiquetas `id1-i3` e `id1-i4`, el `README.md` describe I2.
  - **D3:** en `id1-i5`, el `README.md` tiene dos frases viejas, y una salida dice «309 en verde» cuando son 304 en verde y 5 ignoradas. Manda la salida.
- Un defecto declarado no es una sorpresa: es trabajo con dueño.

**Qué decir: lo que queda y la firma (4 min)**
- Lo que sigue es I6: la geometría, el mapa y QGIS con autor, las historias HC-10 a HC-14.
- No se hace I6 entero. Se toma **una pieza**. El grupo que recibió sin los autores sumó una: el primer criterio de HC-10, la capa del mapa, `GET /api/capa`. Vio su prueba en rojo, después en verde, y lo anterior siguió pasando: 305 en verde, una más.
- Otro grupo ya construyó I6 entero sobre esta misma etiqueta: está en [`Integracion/ID-3-Tramo-En-El-Mapa/`](../../Integracion/ID-3-Tramo-En-El-Mapa/). Es una referencia, no trabajo hecho para ustedes: ustedes deciden si siguen ese camino.
- También quedan pendientes: los cuatro criterios parciales, un ADR propio, el `CODEOWNERS` y corregir D2 y D3, en la rama, sin mover etiquetas.
- **El recibido se firma después de comprobar,** no antes. Son cinco casillas: levantó con PdC-1; corrió la aceptación sobre una base nueva; vio D2 y D3; buscó en el traspaso palabras como «password» y sólo aparecen nombres de variables; y abrió cada ADR y cada fuente.
- Las claves nunca están en el traspaso. Está dónde viven, quién las entrega y los nombres de las variables, sin valores.

---

## 7. El tablero que heredan (15 min)

**Qué mostrar:**
- `Laminas/32-El-tablero-que-heredan.png`: hecho, abierto y por tomar, con el dueño saliente y el entrante.
- Si hay un tablero de Jira para la demostración, abierto en pantalla. Si no lo hay, se arma antes de la reunión (abajo).
- En pantalla, el traspaso, sección 5, y la plantilla, [`Plantilla-Traspaso.md`](../../Guias/03-Desarrollo-Tradicional/Plantilla-Traspaso.md).

**Qué decir: leer antes de cambiar (5 min)**
- El tablero que reciben ya existe y tiene historia. No se empieza de nuevo: primero se lee.
- Tres preguntas, en este orden: qué está hecho, qué quedó abierto, y de quién era cada cosa.
- Hecho: las épicas de I0 a I5, del problema a la lista hasta el cierre desde cero.
- Abierto: los issues que deja el traspaso, uno por pendiente. Cada uno dice su dueño saliente y quién lo toma.
- Por tomar: la épica del bloque siguiente, la geometría y el mapa. Ahí sale la pieza.
- El orden de lo pendiente no se hereda sin pensarlo. Primero, lo que dio distinto al verificar. Después, los criterios sin caso o cubiertos en parte. Recién entonces, la pieza del incremento siguiente.
- Cada ítem conserva su origen: «parte 3 del traspaso», «issue tal».

**Qué decir: las palabras de Jira, para leer (4 min)**
- Jira es la herramienta donde el equipo lleva su trabajo. Estas palabras sirven para leer un tablero que hizo otro.
- **Backlog:** la lista de todo lo que hay que hacer, por prioridad. La que reciben ya tiene historia.
- **Épica:** un pedazo grande, por ejemplo, «los tramos». En el tablero heredado, cada etapa hecha es una épica cerrada.
- **Historia:** algo que el usuario puede usar, con sus criterios: dado, cuando, entonces.
- **Tarea y subtarea:** lo que hizo falta para terminar una historia, capa por capa.
- **Sprint:** un período corto. Los sprints cerrados dicen qué se terminó y cuándo.
- **Tablero:** las columnas por hacer, en curso y hecho. Lo que está en hecho tuvo que cumplir la definición de terminado.

**Cómo se arma el tablero de la demostración** (antes de la reunión, sin archivos nuevos). Con lo que trae la 001: el [instructivo](../Presentacion-001/Instructivo-Jira.md) y sus archivos.
1. Probar con [`Prueba-Jira.csv`](../Presentacion-001/Prueba-Jira.csv), como dice el instructivo, paso 3.
2. Importar [`Plan-Ejecucion-Tradicional.csv`](../Presentacion-001/Plan-Ejecucion-Tradicional.csv), paso 4. Sus épicas E1 a E6 son las etapas I0 a I5.
3. Crear un sprint para lo heredado, con las historias y las tareas de E1 a E6; empezarlo, moverlas a «hecho» y cerrarlo con Complete sprint (pasos 5 a 7).
4. Abrir a mano los issues de la sección 5 del traspaso, con su dueño.
5. Dejar en el backlog la épica E8, el bloque 1: de ahí sale la pieza.
6. Dejar también en el backlog E7, E9 y E10. E7, documentación, traspaso y defensa, es el cierre de ustedes: su propio traspaso y su defensa. E9 y E10 son los bloques 2 y 3, ampliaciones para más adelante.

**Qué decir: el traspaso propio (6 min)**
- Ustedes también se van a ir. El último paso de la ruta es dejar su propio traspaso.
- Se copia la plantilla como `TRASPASO.md`, en la raíz del repositorio y **dentro de la etiqueta que entregan**. El que vimos hoy vive en `Ejemplos/` porque es el ejemplo del material; el de ustedes viaja con su código. Siete partes, cada dato con la salida o el archivo que lo respalda.
- Se comprueba con una pregunta: alguien que no lo construyó, con el traspaso como única ayuda, ¿lo levanta, corre sus pruebas y sabe qué hacer primero?
- Cada pregunta que el documento no responde es una falla del traspaso.
- La prueba de concepto PdC-9 lo midió. El grupo que recibió hizo trece preguntas. Cinco eran un dato que faltaba o estaba mal en el traspaso, y se corrigieron. Las otras estaban en un archivo citado, o eran de la prueba.
- Y dejó una lección para el propio: el traspaso decía cómo levantar el sistema, pero no cómo se trabaja en su código. Sumen una parte «cómo se sigue construyendo»: el mapa del código, las convenciones y cómo correr una prueba sola.

---

## Cierre: dónde sigue cada uno

- **La ruta:** la RL-8, «Recibo un sistema hecho», en [`Rutas-De-Lectura.md`, sección 10](../../02-Mapa-Conceptual/Rutas-De-Lectura.md#10-rl-8--recibo-un-sistema-hecho).
- **El traspaso:** el que reciben, [EJ-N7.14](../../Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/TRASPASO.md); cómo se lee y se escribe, en [U-N7.8](../../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-8); la plantilla, para el propio.
- **El ejemplo de recibir sin los autores:** [PdC-9](../../Integracion/Pruebas-De-Concepto/PdC-9-Continuar-Sin-Los-Autores/README.md), con su salida y su pieza de I6.
- Lo que construyan lo va a continuar otro grupo. Por eso el traspaso no es un trámite del final: se escribe para que quien siga no tenga que preguntar.
