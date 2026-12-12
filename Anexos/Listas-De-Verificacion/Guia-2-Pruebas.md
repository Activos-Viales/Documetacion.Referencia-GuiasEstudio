# Listas de verificación · Guía 2, Pruebas

Estas listas **no enseñan**: son las de la guía, copiadas tal como están para tenerlas a mano al producir o revisar un artefacto. Cada una remite a su tema, donde está qué significa cada casilla y por qué. Se usan después de haber leído el tema, no en su lugar.

La guía 2 manda aquí sus listas de verificación: la de cada tema, que cierra su parte 7, incluidas la del caso de prueba ([T-N5.6.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-6-1)) y la del plan de pruebas de una página ([T-N5.7.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-7-1)).

**Índice.**
- [T-N5.1.1 La pregunta de la prueba](#t-n5-1-1-lista)
- [T-N5.1.2 Los tres niveles](#t-n5-1-2-lista)
- [T-N5.1.3 Pirámide y trofeo](#t-n5-1-3-lista)
- [T-N5.1.4 La prueba depende de la capa](#t-n5-1-4-lista)
- [T-N5.2.1 Unitaria pura](#t-n5-2-1-lista)
- [T-N5.2.2 Stub, fake y mock](#t-n5-2-2-lista)
- [T-N5.2.3 Unitarias de autorización](#t-n5-2-3-lista)
- [T-N5.3.1 `WebApplicationFactory`](#t-n5-3-1-lista)
- [T-N5.4.1 Por qué base real](#t-n5-4-1-lista)
- [T-N5.4.2 Casos del Plan por alcance](#t-n5-4-2-lista)
- [T-N5.4.3 Aislar la base](#t-n5-4-3-lista)
- [T-N5.5.1 E2E con Playwright](#t-n5-5-1-lista)
- [T-N5.5.4 Escribir y estabilizar un caso E2E en Blazor Server](#t-n5-5-4-lista)
- [T-N5.5.2 Componentes con bUnit](#t-n5-5-2-lista)
- [T-N5.5.3 Móvil (C2)](#t-n5-5-3-lista)
- [T-N5.6.1 Criterio y caso](#t-n5-6-1-lista)
- [T-N5.6.2 Del requerimiento al caso](#t-n5-6-2-lista)
- [T-N5.6.3 Definición de terminado](#t-n5-6-3-lista)
- [T-N5.6.4 Aceptación del compromiso](#t-n5-6-4-lista)
- [T-N5.7.1 Plan de pruebas](#t-n5-7-1-lista)
- [T-N5.7.2 Usabilidad breve](#t-n5-7-2-lista)
- [T-N5.7.3 Requisitos no funcionales](#t-n5-7-3-lista)
- [T-N5.8.1 Suites en el pipeline](#t-n5-8-1-lista)
- [T-N5.8.2 Pruebas generadas con IA](#t-n5-8-2-lista)

## Qué es una prueba y sus tipos (U-N5.1)

<a id="t-n5-1-1-lista"></a>
### La pregunta de la prueba (T-N5.1.1)

Tema: [T-N5.1.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-1-1), parte 7.

- [ ] Cada criterio de la historia tiene al menos una pregunta.
- [ ] Cada pregunta se contesta con sí o no, sin que una persona mire.
- [ ] Cada prueba tiene una sola acción bajo prueba, y su nombre dice la pregunta.
- [ ] Si la prueba se pone en rojo, la línea `Failed` alcanza para saber qué promesa se rompió.

<a id="t-n5-1-2-lista"></a>
### Los tres niveles (T-N5.1.2)

Tema: [T-N5.1.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-1-2), parte 7.

- [ ] Cada pregunta tiene su nivel, elegido por lo que necesita ver.
- [ ] Ninguna prueba que toca la base está anotada como unitaria.
- [ ] Ninguna prueba en proceso está anotada como E2E.
- [ ] Para cada nivel elegido está dicho qué deja de ver.

<a id="t-n5-1-3-lista"></a>
### Pirámide y trofeo (T-N5.1.3)

Tema: [T-N5.1.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-1-3), parte 7.

- [ ] La cuenta sale de los nombres de las pruebas o de la salida, no de memoria.
- [ ] Las pruebas que no ejercitan reglas (las de referencias) están aparte.
- [ ] Cada nivel en cero dice si es un hueco o algo que llega después.

<a id="t-n5-1-4-lista"></a>
### La prueba depende de la capa (T-N5.1.4)

Tema: [T-N5.1.4](../../Guias/02-Pruebas/Pruebas.md#t-n5-1-4), parte 7.

- [ ] Cada regla de la historia tiene su fila, y las de dos defensas, dos filas.
- [ ] Ninguna prueba levanta más de lo que su capa pide.
- [ ] Cada regla que vive en la base tiene una prueba contra la base.
- [ ] La corrida muestra cuántas pasaron, fallaron y quedaron ignoradas.

## Unitarias y dobles (U-N5.2)

<a id="t-n5-2-1-lista"></a>
### Unitaria pura (T-N5.2.1)

Tema: [T-N5.2.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-2-1), parte 7.

- [ ] La prueba no referencia Infrastructure, la API, el panel ni ningún paquete de base.
- [ ] Cada prueba tiene una sola acción y afirma sobre la salida de la regla.
- [ ] Están los dos lados del límite, y el nulo o vacío si la regla los admite.
- [ ] Se vio en rojo con la regla rota, con el mensaje anotado, y volvió al verde.
- [ ] El código de producción se referencia; no se copió.

<a id="t-n5-2-2-lista"></a>
### Stub, fake y mock (T-N5.2.2)

Tema: [T-N5.2.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-2-2), parte 7.

- [ ] Cada doble reemplaza un puerto recibido por constructor, no el sistema bajo prueba.
- [ ] El comentario de la clase dice su papel (stub, fake, spy o mock).
- [ ] Ninguna regla que vive en la base se da por probada con un doble.
- [ ] Si el doble es un spy o un mock, la llamada que verifica es la promesa de la regla.
- [ ] El doble se lee entero; si necesita pruebas propias, sobra.

<a id="t-n5-2-3-lista"></a>
### Unitarias de autorización (T-N5.2.3)

Tema: [T-N5.2.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-2-3), parte 7.

- [ ] Cada regla de permisos con lógica propia tiene sus casos por los dos lados y el del dato que falta.
- [ ] La unitaria no levanta host ni base: arma el contexto con la cuenta y el recurso.
- [ ] Se vio en rojo con la condición rota.
- [ ] Las políticas declaradas tienen su prueba en proceso, no una unitaria.

## Integración en proceso de la API (U-N5.3)

<a id="t-n5-3-1-lista"></a>
### `WebApplicationFactory` (T-N5.3.1)

Tema: [T-N5.3.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-3-1), parte 7.

- [ ] La prueba arranca la API con `WebApplicationFactory<Program>` y le habla con el cliente de la fábrica.
- [ ] La cadena de conexión de la prueba es propia de las pruebas y la prueba comprueba que la API la usa.
- [ ] La base es el motor del proyecto, en un contenedor, y cada prueba la deja en el mismo estado.
- [ ] Cada código esperado sale del caso de estudio (HC-2 o la matriz), no de una corrida.
- [ ] El alta válida comprueba el 201 y su `Location`; el rechazo, su código y que no se escribió nada.
- [ ] Cada prueba se vio en rojo una vez, con la falla provocada anotada.
- [ ] Las pruebas que piden base llevan su categoría, y la corrida dice cuántas se saltearon.

## Integración contra PostGIS real (U-N5.4)

<a id="t-n5-4-1-lista"></a>
### Por qué base real (T-N5.4.1)

Tema: [T-N5.4.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-4-1), parte 7.

- [ ] La base es PostgreSQL con PostGIS, con la imagen fija del sistema.
- [ ] La cadena de las pruebas es propia y entra con la cuenta de la aplicación.
- [ ] Una prueba comprueba la cuenta: no superusuario, en su rol, sin el rol de la dueña.
- [ ] Lo escrito se lee con SQL, no con la entidad en memoria.
- [ ] Cada prueba negativa exige `42501` y deshace su intento.
- [ ] Las pruebas que piden base llevan su categoría.
- [ ] La suite se vio en rojo con otra cuenta, y la salida lo muestra.

<a id="t-n5-4-2-lista"></a>
### Casos del Plan por alcance (T-N5.4.2)

Tema: [T-N5.4.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-4-2), parte 7.

- [ ] Cada caso del compromiso escribe con la cuenta de la aplicación y lee con SQL.
- [ ] El autor esperado es una persona fija, y la fecha se compara con el reloj de la base.
- [ ] La modificación intenta reescribir el alta, y la prueba comprueba que no cambió.
- [ ] Cada prueba de autor se vio en rojo con la cuenta sin su rol.
- [ ] El criterio que no se puede probar todavía está nombrado, con lo que falta.
- [ ] Los casos de los Bloques están en su ficha, con sus criterios.

<a id="t-n5-4-3-lista"></a>
### Aislar la base (T-N5.4.3)

Tema: [T-N5.4.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-4-3), parte 7.

- [ ] Cada corrida empieza con un volumen nuevo y termina con `down -v`.
- [ ] Al terminar, no queda ningún contenedor ni volumen del proyecto.
- [ ] El esquema sale de las migraciones, con su script de generación.
- [ ] La base no se publica en la computadora.
- [ ] Las pruebas esperan a la base lista, y la salida muestra `Total tests`.
- [ ] Las claves no están en el repositorio.
- [ ] La variante con Testcontainers, si se usa, tiene su propia `SALIDA.md`.

## E2E y componentes (U-N5.5)

<a id="t-n5-5-1-lista"></a>
### E2E con Playwright (T-N5.5.1)

Tema: [T-N5.5.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-5-1), parte 7.

- [ ] La promesa está escrita con verbo y desenlace, y sale de un criterio de la historia.
- [ ] El caso tiene llegar, actuar y verificar, y verifica lo que la persona ve.
- [ ] Hay al menos una aserción positiva y una sobre lo que no tenía que pasar.
- [ ] Si la promesa es «queda registrado», el caso recarga.
- [ ] Ningún borde de una regla del dominio se prueba por la pantalla.
- [ ] Se lo vio fallar una vez.

<a id="t-n5-5-4-lista"></a>
### Escribir y estabilizar un caso E2E en Blazor Server (T-N5.5.4)

Tema: [T-N5.5.4](../../Guias/02-Pruebas/Pruebas.md#t-n5-5-4), parte 7; la lista frente a una prueba intermitente.

- [ ] El caso navega con el ayudante que espera el testigo.
- [ ] Ninguna pausa fija; toda verificación es `Expect(…)`.
- [ ] Los localizadores son rol y nombre, o `data-testid`; ninguno por clase de CSS.
- [ ] El caso no depende de datos ni del orden de otro.
- [ ] Cultura y zona horaria fijadas.
- [ ] Se lo corrió solo y repetido, y se leyó la traza del fallo.

<a id="t-n5-5-2-lista"></a>
### Componentes con bUnit (T-N5.5.2)

Tema: [T-N5.5.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-5-2), parte 7.

- [ ] La prueba dibuja el componente; si no, es una unitaria.
- [ ] Los servicios externos son dobles declarados.
- [ ] Ninguna espera fija.
- [ ] Busca por rol, `id` o `data-testid`, no por clase de diseño.
- [ ] Verifica el elemento, no el marcado entero.
- [ ] Se la vio fallar una vez.
- [ ] Lo que pide navegador está anotado para la E2E.

<a id="t-n5-5-3-lista"></a>
### Móvil (C2) (T-N5.5.3)

Tema: [T-N5.5.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-5-3), parte 7.

- [ ] Cada verificación está en la tabla de reparto, con su motivo.
- [ ] El ViewModel se prueba sin referenciar el proyecto MAUI, con dobles de navegación y de avisos.
- [ ] Todo control que toca la prueba de dispositivo tiene `AutomationId` único.
- [ ] Las esperas son por condición; el teclado se cierra antes de tocar.
- [ ] La evidencia nombra el dispositivo y trae una captura por prueba.
- [ ] La suite de dispositivo se vio fallar una vez.

## Del criterio al caso; terminado (U-N5.6)

<a id="t-n5-6-1-lista"></a>
### Criterio y caso (T-N5.6.1)

Tema: [T-N5.6.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-6-1), parte 7.

- [ ] Cada criterio de la historia está en la lista de criterios, copiado sin cambios.
- [ ] Cada criterio tiene al menos una prueba que cubre todo su «entonces», o queda «parte» o «sin cobertura» a la vista.
- [ ] Cada caso tiene un id `TC-` estable y su nivel.
- [ ] Cada prueba que cubre todo se vio fallar alguna vez.
- [ ] Ningún criterio se cambió para que una prueba pasara.

<a id="t-n5-6-2-lista"></a>
### Del requerimiento al caso (T-N5.6.2)

Tema: [T-N5.6.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-6-2), parte 7.

- [ ] Cada criterio que se propone sale de una fila de esta hoja.
- [ ] Ningún criterio nombra un elemento de la pantalla.
- [ ] Lo que la historia no dice está anotado como pregunta para quien la escribió.

<a id="t-n5-6-3-lista"></a>
### Definición de terminado (T-N5.6.3)

Tema: [T-N5.6.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-6-3), parte 7.

- [ ] Están los seis puntos, con el texto de la definición acordada.
- [ ] Cada celda dice su evidencia y su veredicto.
- [ ] Lo que hace una persona y no deja rastro en el repositorio dice «no se puede mostrar desde el repo».
- [ ] La tabla distingue «aceptada» de «terminada».

<a id="t-n5-6-4-lista"></a>
### Aceptación del compromiso (T-N5.6.4)

Tema: [T-N5.6.4](../../Guias/02-Pruebas/Pruebas.md#t-n5-6-4), parte 7.

- [ ] Cada historia del compromiso tiene su fila en la sección 2.
- [ ] Ningún criterio queda «sin caso» o «no corrió» sin explicación.
- [ ] La revisión del código y el entorno están en la sección 1.
- [ ] La sección 5 está firmada.

## Plan, usabilidad y defectos (U-N5.7)

<a id="t-n5-7-1-lista"></a>
### Plan de pruebas (T-N5.7.1)

Tema: [T-N5.7.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-7-1), parte 7.

- [ ] Cabe en una página y remite a la matriz para los casos.
- [ ] Cada exclusión tiene motivo, riesgo aceptado y hasta cuándo.
- [ ] Las firmas tienen fecha anterior a la primera corrida de la porción.
- [ ] Cada criterio de salida tiene umbral y quién autoriza su excepción; los que el Plan de Trabajo deja al equipo dicen quién los fija.
- [ ] La fila de usabilidad nombra la tarea y el perfil del participante del Plan de Trabajo.

<a id="t-n5-7-2-lista"></a>
### Usabilidad breve (T-N5.7.2)

Tema: [T-N5.7.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-7-2), parte 7.

- [ ] La consigna nombra la tarea entera y no nombra botones ni menús.
- [ ] Cada participante tiene las dos partes anotadas, y cada «con ayuda» dice qué se dijo.
- [ ] Cada defecto tiene pasos para volver a verlo y una traza que existe.
- [ ] Ningún defecto cerrado queda sin su verificación; ningún rechazado, sin su motivo.
- [ ] El informe da «k de n» de la tarea entera, con el número de participantes.
- [ ] Ningún nombre de participante: P1, P2…

<a id="t-n5-7-3-lista"></a>
### Requisitos no funcionales (T-N5.7.3)

Tema: [T-N5.7.3](../../Guias/02-Pruebas/Pruebas.md#t-n5-7-3), parte 7.

- [ ] Cada métrica de la tarea 4 tiene su fila, con enunciado y verificación.
- [ ] Ninguna celda de umbral tiene un número sin quién lo fijó; las vacías dicen «lo fija la tarea 4».
- [ ] La cobertura se cuenta por regla, no por líneas.
- [ ] Hay una prueba de arquitectura por capa, corre en cada integración y se la vio en rojo.
- [ ] La lista de referencias se revisa además de la prueba.

## Prueba en CI y como verificación de la spec (U-N5.8)

<a id="t-n5-8-1-lista"></a>
### Suites en el pipeline (T-N5.8.1)

Tema: [T-N5.8.1](../../Guias/02-Pruebas/Pruebas.md#t-n5-8-1), parte 7.

- [ ] Cada proyecto de pruebas que tiene que correr en la CI está en la solución de las suites.
- [ ] Toda prueba que pide algo más que el SDK lleva su categoría; las unitarias, ninguna.
- [ ] El filtro deja afuera sólo lo que el paso no puede correr, y cada exclusión tiene su motivo escrito.
- [ ] La salida dice `Running selected tests`, y cada `Test run for` tiene sus totales sin `Skipped`.
- [ ] La corrida en rojo provocado nombra la prueba que falla ([T-N5.8.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-8-2)).
- [ ] El filtro `paths` del workflow incluye las carpetas de las que dependen las suites.

<a id="t-n5-8-2-lista"></a>
### Pruebas generadas con IA (T-N5.8.2)

Tema: [T-N5.8.2](../../Guias/02-Pruebas/Pruebas.md#t-n5-8-2), parte 7.

- [ ] La prueba se vio en rojo con un cambio chico, que compila, en la regla que nombra.
- [ ] El rojo es el de su aserción, con el valor esperado y el obtenido.
- [ ] Con ese cambio falla sólo esa prueba, o las de esa regla.
- [ ] La regla se repuso y la suite volvió al verde.
- [ ] Si la generó un asistente, quedaron la herramienta, el modelo, la versión y la fecha.
