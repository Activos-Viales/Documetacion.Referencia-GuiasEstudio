# Instructivo: Jira desde cero, para cargar y usar los planes

Para quien expone y para el equipo de la práctica. No hace falta saber nada de Jira ni de métodos ágiles: lo que se necesita se explica acá. Son siete pasos. El paso 3 es una prueba: se importa un archivo chico antes de cargar un plan.

**Los archivos** (en esta misma carpeta):
- `Prueba-Jira.csv`: cinco filas para probar la importación. Se usa primero.
- `Plan-Ejecucion-Tradicional.csv` y `Plan-Ejecucion-SDD.csv`: un plan cada uno. Se carga **uno solo**, el que elija el equipo.

**Cómo leer los menús.** Los menús se escriben en inglés, como figuran en la documentación oficial de Atlassian (la lista está al final). El signo › quiere decir «y después». Si Jira se ve en castellano, los nombres pueden cambiar. Atlassian llama ahora **space** («espacio») a lo que antes era el proyecto, y **work item** («elemento de trabajo») a lo que antes era la incidencia. No hay capturas de pantalla porque los menús cambian seguido: si algo no aparece donde dice, revisen la sección «Lo que no está confirmado».

## 1. Las palabras, antes de empezar

- **Backlog.** Es la lista de todo lo que hay que hacer, ordenada por prioridad. Está viva: cambia mientras trabajan.
- **Épica** (Epic). Es un pedazo grande de trabajo, por ejemplo, «los tramos». Agrupa historias.
- **Historia** (Story). Es algo chico que el usuario puede usar. Lleva sus criterios de aceptación: *dado* tal cosa, *cuando* hago tal otra, *entonces* pasa esto.
- **Tarea** (Task). Es trabajo que no es una historia, por ejemplo, levantar el entorno.
- **Subtarea** (Sub-task). Es un pedazo de una historia, por ejemplo, la parte de una capa.
- **Padre** (Parent). Es lo que está arriba: la épica es el padre de la historia, y la historia es el padre de la subtarea.
- **Sprint.** Es un período corto y fijo, por ejemplo, dos semanas. Al empezar, se eligen qué historias del backlog entran. Al terminar, se muestra lo que funciona.
- **Puntos** (Story points). Es un número que dice cuánto cuesta una historia comparada con las otras. No son horas.
- **Tablero** (board). Son columnas como «por hacer», «en curso» y «hecho». Cada tarjeta es un elemento de trabajo, y se mueve de izquierda a derecha.
- **Burndown.** Es un gráfico que muestra cuánto trabajo falta a lo largo del sprint. Si baja, vamos bien.

## 2. Qué trae cada archivo

Los tres archivos tienen las mismas columnas, salvo cuántas veces se repite Labels: dos en la prueba y en el plan tradicional, cinco en el plan SDD. Son archivos CSV: texto con los valores separados por comas, una fila por elemento de trabajo. Se abren con cualquier planilla de cálculo, pero si los editan, guárdenlos otra vez como CSV en UTF-8, para que no se rompan las tildes.

| Columna | Qué lleva | Campo de Jira al que va |
| --- | --- | --- |
| Work item ID | un número único por fila: 1, 2, 3… | Work item ID |
| Work type | `Epic`, `Story`, `Task` o `Sub-task` | Work type |
| Summary | el título (es la única obligatoria) | Summary |
| Parent | el número de la fila del padre; vacío si no tiene | Parent |
| Description | la descripción; en las historias, los criterios «dado, cuando, entonces» | Description |
| Labels (dos veces; cinco en el SDD) | las etiquetas, una por columna; qué significa cada una está en la lista de abajo | Labels |
| Story points | los puntos; vacío en las épicas y las subtareas | Story point estimate o Story Points |

Tres reglas del formato, según Atlassian:
- **Los padres van antes que los hijos:** primero las épicas, después las historias y las tareas, y al final las subtareas.
- **Parent reemplaza a «Epic Link»:** la épica de una historia se indica en la columna Parent, no en una columna aparte.
- **Una etiqueta por columna:** para varias etiquetas, la columna Labels se repite con el mismo nombre. Si una fila tiene menos etiquetas, las columnas que sobran quedan vacías.

**Qué quiere decir cada etiqueta.** Sirven para filtrar el backlog:
- `prueba`: sólo en el archivo de prueba, para encontrar y borrar esos elementos.
- `sprint-1` a `sprint-4`: el sprint previsto (ver el párrafo de abajo).
- `sin-sprint`: en el SDD, lo que está fuera del compromiso y no tiene sprint todavía.
- `compromiso`: lo que se hace en las 60 horas y se evalúa.
- `bloque-1`, `bloque-2` y `bloque-3`: lo que viene después, si hay tiempo; no se evalúa.
- `horizonte`: en el tradicional, las épicas de los bloques, que todavía no tienen dueño.
- `porcion-a`, `porcion-b` y `porcion-c`: de quién es (A, la red; B, el inventario; C, el acceso y la trazabilidad). `equipo`: lo común, que hacen los tres.
- `sdd`: todo lo del plan SDD, para distinguirlo si alguna vez conviven los dos.
- `spec-001` a `spec-004`: en el SDD, la especificación a la que pertenece.

El sprint no va en una columna Sprint. Esa columna pide el número interno de un sprint que ya exista en Jira, y ese número recién se conoce después de crearlo. Por eso cada historia y cada tarea traen su sprint previsto como **etiqueta** (`sprint-1`, `sprint-2`…), y en el paso 5 se pasan a mano.

## 3. Los pasos

### Paso 1. Crear el sitio de Jira Cloud gratuito y sumar al equipo

1. Una persona crea el sitio de Jira Cloud con el plan **Free**, desde la página del plan gratuito de Atlassian. El plan Free admite **hasta 10 usuarios** y trae tableros Scrum y Kanban y el backlog. Alcanza para el equipo, los tutores y quien expone.
2. Quien crea el sitio invita al resto desde la administración, en admin.atlassian.com. Hay dos versiones de esa pantalla:
   - **Versión original:** Invite › Users. Se escriben los correos, se elige un rol, se marcan las aplicaciones (Jira) y se termina con Invite users.
   - **Versión centralizada:** se elige la organización, después Directory › Users › Invite users. Se escriben los correos, se eligen los roles por aplicación y se termina con Invite users.
3. Cada invitado acepta el correo y entra.

Para invitar hay que ser administrador de la organización. Que quien crea el sitio quede como administrador no está confirmado (ver la sección del final). En la práctica, quien lo crea es quien hace los pasos 2 a 4.

### Paso 2. Crear el espacio Scrum

1. En la barra de la izquierda, pasen el mouse por **Spaces** y elijan **Create space**.
2. En la biblioteca de plantillas, busquen la de **Scrum** (está entre las de software) y elijan **Use template**.
3. Pónganle un nombre al espacio, por ejemplo, el del proyecto.
4. Elijan **Company-managed** (administrado por la empresa) y terminen con **Create**.

**Por qué recomendamos Company-managed.** Es una recomendación nuestra, no una regla de Jira. La forma de importar las épicas con sus historias colgando (paso 4) está documentada para este tipo de espacio. Además, el burndown y el informe del sprint salen directos. El otro tipo, **Team-managed** (administrado por el equipo), es más simple de configurar, pero el informe del sprint pide armar antes un tablero aparte.

Para crear un espacio Company-managed hay que ser administrador de Jira. Si esa opción no aparece, lo más probable es que quien entró no sea administrador: que lo haga quien creó el sitio.

### Paso 3. Probar

Antes de cargar un plan, carguen `Prueba-Jira.csv` siguiendo el paso 4. Tiene cinco filas:

| Fila | Tipo | Padre | Para probar |
| --- | --- | --- | --- |
| 1 | Epic | — | que entre la épica |
| 2 y 3 | Story | 1 | que las historias cuelguen de la épica y traigan sus puntos |
| 4 | Sub-task | 3 | que la subtarea cuelgue de la historia |
| 5 | Task | — | una tarea suelta |

**Salió bien si:**
- aparecen los cinco elementos, con el título que empieza con «Prueba -»;
- las dos historias muestran la épica «Prueba - Los tramos» como padre;
- la subtarea aparece dentro de «Prueba - Dar de alta un tramo»;
- las historias muestran 3 y 5 puntos y las etiquetas `prueba` y `sprint-1`;
- la tarea suelta muestra 2 puntos. Si no los muestra, vean la sección «Lo que no está confirmado».

Si algo de esto falla, se corrige la importación (el paso 4) antes de tocar el plan. Al terminar, borren los cinco elementos: la etiqueta `prueba` sirve para encontrarlos.

### Paso 4. Importar el CSV

Lo hace un **administrador de Jira**, con el importador del sistema:

1. Settings › System › **External System Import** › **CSV**. Si aparece una experiencia nueva, la documentación indica volver a la anterior («switch to the old experience»).
2. Elijan el archivo CSV. En las opciones avanzadas (Advanced), confirmen que la codificación sea **UTF-8** y el separador sea la **coma**.
3. Elijan el espacio del paso 2 como destino.
4. Digan qué columna va a qué campo, como en la tabla de la sección 2: Work item ID, Work type, Summary, Parent, Description, Labels y Story points.
5. Si **Parent** no aparece en la lista de campos, activen las subtareas en Settings › System › Work items › Sub-Tasks, y vuelvan a empezar la importación.
6. Terminen la importación y revisen el resultado como en el paso 3.

**El límite por archivo.**
- Este importador no tiene máximo, pero Atlassian recomienda hasta **1500 elementos** por archivo. Los planes tienen muchos menos.
- Existe otro importador más simple, que no pide ser administrador: Filters › Search work items › More actions (•••) › Import work items from CSV. Admite **250 elementos por archivo**, pero **no arma la relación padre-hijo**. Sirve sólo si se acepta colgar a mano las historias de sus épicas.

**Lo que no se importa:**
- **Los sprints:** se crean a mano en el paso 5.
- **El orden del backlog:** las historias no conservan el orden del archivo, así que se ordenan a mano, arrastrándolas.
- **Los estados nuevos:** sólo se usan los que ya tiene el espacio.
- **Los tipos nuevos:** sólo se usan los que ya tiene el espacio.

### Paso 5. Crear los sprints y pasar las historias y las tareas

1. Abran el **Backlog** del espacio y elijan **Create sprint**. Aparece una lista vacía arriba del backlog: ése es el sprint.
2. Creen tantos sprints como etiquetas `sprint-N` traiga el plan, o sólo el primero, y los demás cuando llegue el momento.
3. Busquen en el backlog las historias y las tareas con la etiqueta `sprint-1` y arrástrenlas a la lista del sprint. En los sprints 1, 2 y 4 no hay historias, sólo tareas. Para mover varias juntas, selecciónenlas con **Ctrl** (o **Cmd** en Mac).
4. Las subtareas no se mueven solas: toman el sprint de su padre. Atlassian lo dice así: «it automatically inherits its value from the parent issue». Cuando pasan una historia o una tarea al sprint, sus subtareas entran con ella.

### Paso 6. Empezar el sprint y mover el tablero

1. En el backlog, elijan **Start sprint**. Hace falta que el sprint tenga al menos una historia o una tarea.
2. Pongan el nombre, las fechas de inicio y de fin y, si quieren, el objetivo («Sprint goal»). Terminen con **Start**.
3. Durante el sprint, abran el **tablero**. Cada uno mueve su tarjeta de columna cuando cambia su estado: cuando la empieza, la pasa a «en curso», y cuando la termina, a «hecho». Lo que queda en la última columna cuenta como hecho.
4. Una tarjeta se pasa a «hecho» sólo si cumple la definición de terminado del proyecto. No alcanza con que el código esté escrito.

### Paso 7. Mirar el avance y cerrar el sprint

1. **Reports › Burndown Chart:** muestra cuánto trabajo falta día a día. Sale de los puntos de las historias y las tareas, y sólo existe en los tableros Scrum.
2. **Reports › Sprint report:** muestra qué se terminó y qué no. Está en el menú a la izquierda del tablero.
3. Al terminar el período, elijan **Complete sprint**. Lo que no se terminó vuelve al backlog o pasa al sprint siguiente.
4. Después, empiecen el sprint siguiente desde el paso 5.

**Una costumbre que pide el plan de la práctica:** al abrir y al cerrar cada sesión de trabajo, anoten en la tarea qué hicieron y qué falta. Les lleva menos de diez minutos.

## 4. Lo que no está confirmado

Esto no lo encontramos en la documentación oficial que leímos. Si no coincide con lo que ven, manda lo que ven:
- que quien crea el sitio Free quede como administrador del sitio y de Jira;
- que el importador del sistema (External System Import) esté disponible en el plan Free;
- los pasos exactos para crear el sitio desde la página del plan gratuito;
- que las columnas del tablero Scrum se llamen, de entrada, To Do, In Progress y Done;
- qué nombre tiene el campo de puntos en cada tipo de espacio: Atlassian nombra «Story point estimate» y «Story Points». Al mapear, elijan el que aparezca;
- que el campo de puntos esté disponible en las tareas (Task), además de en las historias. Importa porque los sprints 1, 2 y 4 sólo tienen tareas: si las tareas quedan sin puntos, el burndown de esos sprints sale vacío, y el avance se mira por las tarjetas que llegan a «hecho». El paso 3 lo muestra: la tarea de prueba trae 2 puntos;
- que los tipos se llamen `Epic`, `Story`, `Task` y `Sub-task` si Jira está en castellano. Si el espacio los llama distinto, el valor de la columna Work type tiene que coincidir con el nombre que usa el espacio.

## 5. Fuentes

Son la documentación oficial de Atlassian, consultada el 9/12/2026. La mayoría de las páginas no tienen fecha.
- El plan Free: https://www.atlassian.com/software/free y https://support.atlassian.com/jira-cloud-administration/docs/explore-jira-cloud-plans/
- Invitar usuarios: https://support.atlassian.com/jira-cloud-administration/docs/create-edit-and-delete-users/
- Crear un espacio: https://support.atlassian.com/jira-software-cloud/docs/create-a-new-project/
- Espacios de equipo y de empresa: https://support.atlassian.com/jira-software-cloud/docs/what-are-team-managed-and-company-managed-spaces/
- El importador simple: https://support.atlassian.com/jira-software-cloud/docs/create-issues-using-the-csv-importer/
- El importador del sistema: https://support.atlassian.com/jira-cloud-administration/docs/import-data-from-a-csv-file/
- Preparar el CSV: https://support.atlassian.com/jira-software-cloud/docs/prepare-a-csv-file-for-import/
- Columnas y campos: https://support.atlassian.com/jira-software-cloud/docs/mapping-csv-data-to-jira-fields/
- Épicas e hijos en el CSV (3/7/2026): https://support.atlassian.com/jira/kb/keep-issue-parent-child-mapping-during-csv-import-to-jira-cloud/
- El sprint en el CSV (28/10/2025): https://support.atlassian.com/jira/kb/add-a-jira-work-item-to-a-future-sprint-without-losing-closed-sprints/
- Las subtareas toman el sprint del padre (26/9/2025): https://support.atlassian.com/jira/kb/subtask-is-not-permitted-message-seen-when-trying-to-create-a-subtask-under-a-standard-issue/
- Sprints: https://support.atlassian.com/jira-software-cloud/docs/enable-sprints/ y https://support.atlassian.com/jira-software-cloud/docs/plan-a-sprint/
- Burndown: https://support.atlassian.com/jira-software-cloud/docs/view-and-understand-the-burndown-chart/
- Informe del sprint (26/9/2025): https://support.atlassian.com/jira/kb/view-the-sprint-report-for-team-managed-projects-in-jira-cloud/
