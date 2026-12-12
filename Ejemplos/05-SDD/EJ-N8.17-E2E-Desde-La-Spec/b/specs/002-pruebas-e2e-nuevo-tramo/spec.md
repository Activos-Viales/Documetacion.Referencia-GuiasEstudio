# Feature Specification: Pruebas de punta a punta de la pantalla «Nuevo tramo»

**Feature Branch**: `002-pruebas-e2e-nuevo-tramo`

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Quiero la batería de pruebas de punta a punta de la pantalla «Nuevo tramo» del panel, que ya existe (la funcionalidad `001-alta-tramo`). Esta funcionalidad no cambia el sistema: lo que se entrega es la batería. Cada caso se prueba como lo haría la persona, en un navegador: ingresa con su token, abre «Nuevo tramo» desde el menú, carga los datos, guarda y lee lo que la pantalla le muestra. Los casos salen de los criterios de `specs/001-alta-tramo/spec.md`: el alta de un tramo válido, que la pantalla confirma y que después aparece en la consulta de la ruta; un pedido con errores de forma (por ejemplo, sin superficie), con el motivo junto al campo; un pedido que viola varias reglas a la vez, con todos los motivos juntos; un código que ya existe; un usuario de consulta, que no puede dar de alta. Las pruebas se piden: cada criterio de esta spec tiene que tener su prueba automatizada de punta a punta, que corre contra el sistema levantado con `compose.yaml`. Sin el sistema levantado, las pruebas quedan ignoradas: no fallan."

> Los datos de ejemplo de esta especificación (rutas, códigos, progresivas, usuarios) son
> ILUSTRATIVOS: sirven para ejercitar la pantalla y no representan activos ni personas reales.

## Clarifications

### Session 2026-12-09

- Q: Si la batería encuentra un defecto del panel, ¿se corrige el panel en esta funcionalidad, se entrega la batería con esa prueba en rojo y la corrección va en otro cambio, o se marca la prueba como pendiente? → A: La prueba queda en rojo, la batería se entrega así y la corrección del panel va en otro cambio; no se marca como pendiente ni se corrige el panel aquí (FR-016 de la 001 y FR-009 de esta spec).

## User Scenarios & Testing *(mandatory)*

Esta funcionalidad no agrega comportamiento al sistema: entrega una batería de pruebas que
demuestra, desde un navegador, que la pantalla «Nuevo tramo» cumple lo que ya pide
`specs/001-alta-tramo/spec.md`. Por eso cada criterio de abajo (`E2E-x.y`) indica entre
corchetes el criterio de la 001 del que sale, y todos se cubren con una prueba automatizada
**de punta a punta [E]**: un navegador real contra el sistema levantado con `compose.yaml`,
haciendo lo que haría la persona.

**Recorrido común de cada caso [E]** (lo que «la persona» hace en todos los criterios de abajo):

1. Abre el panel e ingresa en «Ingresar» pegando su token (de carga o de consulta, según el caso).
2. Abre «Nuevo tramo» **desde el menú** del panel (no escribiendo la dirección).
3. Carga los datos del caso en el formulario y aprieta «Guardar».
4. Lee lo que la pantalla le muestra: la confirmación, los motivos junto a cada campo o el aviso.
5. Cuando el caso lo pide, abre «Tramos de una ruta» desde el menú, consulta la ruta y lee la lista.

El resultado se juzga **sólo por lo que la pantalla muestra**; la batería no mira la base ni las
respuestas de la API para decidir si un caso pasa.

### User Story 1 - El alta de un tramo válido se confirma y aparece en la ruta (Priority: P1)

Como persona de carga, quiero comprobar que al dar de alta un tramo válido desde «Nuevo tramo»
la pantalla me lo confirma y que después lo encuentro en la consulta de su ruta, para confiar en
que lo que cargo por el panel queda en la red.

**Why this priority**: es el camino feliz de la pantalla; si falla, el panel no sirve para cargar.

**Independent Test**: con una ruta existente y un usuario de carga, se recorre el alta de un tramo
válido y se verifica la confirmación y su aparición en «Tramos de una ruta».

**Acceptance Scenarios**:

1. **E2E-1.1** [E] *(de CA-1.1 y SC-003 de la 001)* — **Dado** que existe la ruta de la corrida
   (por ejemplo `RN9999`) y no tiene ningún tramo con el código `RN99990040`, **cuando** la
   persona de carga carga en «Nuevo tramo» el código `RN99990040`, superficie `Pavimentada`,
   progresiva inicial 12,350 y final 18,900 y guarda, **entonces** la pantalla muestra «Tramo
   creado» con un identificador y exactamente ese código, esa superficie y esas progresivas; y
   **cuando** a continuación abre «Tramos de una ruta» y consulta `RN9999`, **entonces** el tramo
   aparece en la lista con los mismos datos.
2. **E2E-1.2** [E] *(de CA-1.3 de la 001)* — **Dado** la misma situación, **cuando** la persona
   escribe el código con espacios alrededor y en minúsculas (`  rn99990040 `) y guarda,
   **entonces** la confirmación y la lista de la ruta muestran el código normalizado
   (`RN99990040`).

---

### User Story 2 - Un pedido con errores de forma muestra el motivo junto al campo (Priority: P2)

Como persona de carga, quiero comprobar que si me falta un dato obligatorio la pantalla me dice
cuál, junto al campo, y no guarda nada, para saber qué corregir.

**Why this priority**: es el rechazo más común al cargar; sin el motivo junto al campo la persona
no sabe qué corregir (SC-005 de la 001).

**Independent Test**: se guarda el formulario sin un dato obligatorio y se verifica el motivo junto
al campo, la ausencia de confirmación y que el tramo no aparece en la ruta.

**Acceptance Scenarios**:

1. **E2E-2.1** [E] *(de CA-2.3 y CA-2.11 de la 001)* — **Dado** un usuario de carga y una ruta
   existente, **cuando** carga un código válido y libre y progresivas válidas pero deja la
   superficie sin elegir y guarda, **entonces** junto al campo «Superficie» aparece el motivo, que
   nombra las superficies admitidas (`Pavimentada` y `NoPavimentada`), no aparece «Tramo creado»,
   y en «Tramos de una ruta» ese código no figura.
2. **E2E-2.2** [E] *(de CA-2.1 y CA-2.11 de la 001)* — **Dado** un usuario de carga, **cuando**
   deja el código vacío, completa el resto con datos válidos y guarda, **entonces** junto al campo
   «Código» aparece el motivo de que el código es obligatorio y no aparece «Tramo creado».
3. **E2E-2.3** [E] *(de CA-2.12 de la 001)* — **Dado** un usuario de carga, **cuando** deja la
   superficie sin elegir y además carga una progresiva inicial negativa y guarda, **entonces**
   aparece el motivo junto a «Superficie» y **ningún** motivo junto a las progresivas, porque las
   reglas no llegan a evaluarse.

---

### User Story 3 - Un pedido que viola varias reglas muestra todos los motivos juntos (Priority: P2)

Como persona de carga, quiero que cuando mi tramo viola varias reglas la pantalla me muestre todos
los motivos a la vez, para corregirlos en un solo intento.

**Why this priority**: evita que la persona corrija de a un error por vez; es lo que la 001 pide
explícitamente (CA-2.7).

**Independent Test**: se guarda un tramo bien formado que viola varias reglas y se verifica que
todos los motivos aparecen juntos en la misma pantalla.

**Acceptance Scenarios**:

1. **E2E-3.1** [E] *(de CA-2.4, CA-2.5, CA-2.6, CA-2.7 y CA-2.11 de la 001)* — **Dado** un usuario
   de carga y una ruta existente, **cuando** carga un código válido y libre, superficie
   `Pavimentada`, progresiva inicial -1 y final -2,0001 y guarda, **entonces** la pantalla muestra,
   en el mismo resultado y junto a los campos de progresivas, los tres motivos: que las
   progresivas no pueden ser negativas, que la final debe ser mayor que la inicial y la precisión
   admitida; no aparece «Tramo creado» y el código no figura en la ruta.
2. **E2E-3.2** [E] *(de CA-2.2 y CA-2.7 de la 001)* — **Dado** un usuario de carga, **cuando**
   carga el código `RX12`, superficie `Pavimentada`, progresiva inicial -1 y final 5 y guarda,
   **entonces** la pantalla muestra a la vez el motivo del formato esperado junto a «Código» y el
   de progresiva negativa junto a las progresivas.

---

### User Story 4 - Un código que ya existe se rechaza y el tramo existente no cambia (Priority: P2)

Como persona de carga, quiero que la pantalla me avise si el código ya está en la red, sin tocar el
tramo que ya estaba, para no duplicar ni pisar tramos.

**Why this priority**: protege la red de duplicados, que la 001 prohíbe (FR-003).

**Independent Test**: con un tramo ya existente, se intenta otro alta con el mismo código y se
verifica el motivo junto al código y que la ruta sigue mostrando el tramo original.

**Acceptance Scenarios**:

1. **E2E-4.1** [E] *(de CA-2.8 de la 001)* — **Dado** que ya existe en la ruta de la corrida el
   tramo `RN99990040` con superficie `Pavimentada` y progresivas 12,350 a 18,900, **cuando** la
   persona de carga intenta dar de alta otro tramo con el código `RN99990040`, superficie
   `NoPavimentada` y progresivas 20 a 25,5, **entonces** junto al campo «Código» aparece el motivo
   de que el código ya existe, no aparece «Tramo creado», y en «Tramos de una ruta» hay un solo
   tramo `RN99990040`, con sus datos originales.
2. **E2E-4.2** [E] *(de CA-2.8 de la 001)* — **Dado** la misma situación, **cuando** el código se
   escribe `rn99990040`, **entonces** el resultado es el mismo que en E2E-4.1.

---

### User Story 5 - Un usuario de consulta no puede dar de alta (Priority: P2)

Como responsable del sistema, quiero comprobar que un usuario de consulta que usa «Nuevo tramo» no
logra dar de alta un tramo y ve que no tiene permiso, para confiar en que el panel respeta los
permisos de la API.

**Why this priority**: es el único control de permisos que la persona ve en esta pantalla
(FR-017 de la 001).

**Independent Test**: se ingresa con un token de consulta, se intenta un alta válida y se verifica
el aviso de «sin permiso» y que el tramo no aparece en la ruta.

**Acceptance Scenarios**:

1. **E2E-5.1** [E] *(de CA-1.4 y CA-2.11 de la 001)* — **Dado** un usuario de consulta que ingresó
   con su token y una ruta existente, **cuando** abre «Nuevo tramo» desde el menú, carga un tramo
   válido con un código libre y guarda, **entonces** la pantalla muestra el aviso de «sin
   permiso», no aparece «Tramo creado», y en «Tramos de una ruta» (que el usuario de consulta sí
   puede ver) ese código no figura.

---

### User Story 6 - Sin el sistema levantado, la batería queda ignorada (Priority: P1)

Como integrante del equipo que corre las pruebas en su equipo sin el sistema levantado, quiero que
las pruebas de punta a punta queden ignoradas en lugar de fallar, para que el comando único de
pruebas siga sirviendo sin obligarme a levantar todo.

**Why this priority**: si la batería falla cuando el sistema no está levantado, rompe el comando
único de pruebas de la 001 (FR-013, FR-016) para todo el equipo.

**Independent Test**: con el sistema apagado se corre el comando único de pruebas y se verifica
que las pruebas de punta a punta figuran como ignoradas, con el motivo, y que el comando termina
sin error. Este criterio se verifica por **demostración** (constitución VIII), no con una prueba de
punta a punta, porque describe cómo se comporta la batería misma.

**Acceptance Scenarios**:

1. **E2E-6.1** [demostración] — **Dado** que el sistema de `compose.yaml` no está levantado,
   **cuando** se corre el comando único de pruebas, **entonces** cada prueba de la batería figura
   como ignorada (ni aprobada ni fallida), el informe dice que se ignoró porque el sistema no
   responde, y el comando termina sin error si el resto de las pruebas pasa.
2. **E2E-6.2** [demostración] — **Dado** que el sistema está levantado, **cuando** se corre el
   mismo comando, **entonces** las pruebas de la batería se ejecutan (ninguna queda ignorada) y,
   si alguna falla, el comando termina con error.

---

### Edge Cases

- **Sistema a medias**: si responde el panel pero no la API (o al revés), la batería se trata como
  «sistema no levantado» y queda ignorada, diciendo qué parte no responde.
- **Sistema levantado pero sin navegador disponible** para la batería: las pruebas **fallan** con un
  mensaje que lo dice; ignorarlas escondería que la batería no corre aunque el sistema está arriba.
- **Corridas repetidas sobre la misma base**: el volumen de la base de `compose.yaml` conserva los
  datos entre corridas y el sistema no tiene baja de tramos; la batería no puede depender de una
  base vacía ni chocar con códigos de corridas anteriores (ver FR-008).
- **Respuesta lenta del panel** (por ejemplo, el primer pedido tras levantar): la batería espera a
  que la pantalla muestre un resultado hasta un tiempo máximo razonable antes de dar el caso por
  fallido; nunca da por bueno un caso sin haber leído el resultado en pantalla.
- **Defecto encontrado por la batería**: si un caso falla porque la pantalla no cumple la 001 (por
  ejemplo, un motivo que no aparece junto a su campo), la prueba queda en rojo y el informe lo
  muestra. La batería se entrega con esa prueba en rojo y la corrección del panel va en otro
  cambio; la prueba no se marca como pendiente ni ignorada, y el panel no se corrige dentro de
  esta funcionalidad (ver FR-013 de esta especificación).
- **Datos que el formulario no permite**: la superficie se elige de una lista cerrada, así que una
  superficie fuera del catálogo (`Asfalto`) no se puede cargar desde la pantalla; ese caso de la
  001 queda cubierto por sus pruebas de API y no por esta batería.

## Requirements *(mandatory)*

### Functional Requirements

**Cobertura y trazabilidad**

- **FR-001**: Cada criterio `E2E-1.1` a `E2E-5.1` de esta especificación DEBE tener al menos una
  prueba automatizada de punta a punta, y cada prueba DEBE nombrar el criterio que cubre y el de
  la 001 del que sale, para poder trazarla.
- **FR-002**: Los criterios `E2E-6.1` y `E2E-6.2` DEBEN demostrarse corriendo el comando único de
  pruebas con el sistema apagado y con el sistema levantado; la demostración se documenta.

**Cómo prueba la batería**

- **FR-003**: Cada prueba DEBE actuar como la persona, en un navegador real: ingresar con su token
  en «Ingresar», abrir «Nuevo tramo» y «Tramos de una ruta» desde el menú, completar los campos,
  apretar «Guardar» y leer la pantalla. NO DEBE llamar a la API ni leer la base para decidir si el
  caso pasa.
- **FR-004**: Lo que el caso necesita de antemano (la ruta existente, el tramo ya cargado de
  E2E-4.x y los tokens de carga y de consulta) PUEDE prepararse fuera de la pantalla bajo prueba,
  con los medios que el sistema levantado ofrece para desarrollo (la emisión de tokens de
  desarrollo y la carga de la ruta en la base, como indica el quickstart de la 001, porque el
  sistema no tiene alta de rutas). El tramo ya existente de E2E-4.x DEBE darse de alta por el
  propio panel, como lo haría la persona.
- **FR-005**: La batería DEBE correr contra el sistema levantado con `compose.yaml`, en las
  direcciones que ese archivo publica, y DEBE permitir indicar otras direcciones sin cambiar las
  pruebas.

**Sistema no levantado**

- **FR-006**: Antes de ejecutar los casos, la batería DEBE comprobar que el panel y la API
  responden. Si alguno no responde, cada prueba de la batería DEBE quedar **ignorada** (no
  aprobada ni fallida), con un motivo que diga qué no respondió, y la comprobación NO DEBE demorar
  la corrida más de lo indicado en SC-003.
- **FR-007**: Con el sistema levantado, una verificación que no se cumple DEBE hacer fallar la
  prueba, y el comando único de pruebas de la 001 (FR-013) DEBE terminar con error.

**Independencia de los casos**

- **FR-008**: Cada prueba DEBE preparar sus propios datos y NO DEBE depender del orden ni del
  resultado de otras pruebas. Los códigos de ruta y de tramo que use DEBEN ser propios de esa
  corrida, de modo que la batería se pueda correr varias veces seguidas sobre el mismo sistema sin
  vaciar la base y sin chocar con datos de corridas anteriores.

**Alcance y entorno**

- **FR-009**: Esta funcionalidad NO DEBE cambiar el sistema: ni el panel, ni la API, ni las reglas,
  ni la base, ni `compose.yaml`. Lo que se entrega es la batería y lo que ella necesita para correr.
- **FR-010**: La batería DEBE correr con el mismo comando único de pruebas de la 001 (FR-013): no
  se agrega un comando aparte para correrla.
- **FR-011**: Cuando una prueba falla, el informe DEBE decir qué criterio falló, qué se esperaba
  ver y qué mostró la pantalla, y DEBE conservar una captura de la pantalla en ese momento.
- **FR-012**: Toda herramienta que la batería incorpore (incluido el navegador que maneja) DEBE
  tener licencia de código abierto reconocida por la OSI (constitución I).
- **FR-013**: Si una prueba falla porque la pantalla no cumple la 001 (un defecto del panel), la
  prueba DEBE quedar en rojo y la batería se entrega así; la corrección del panel va en otro
  cambio. La prueba NO DEBE marcarse como pendiente ni ignorada, ni debilitarse su verificación,
  y el panel NO DEBE corregirse dentro de esta funcionalidad (FR-009). Como dice FR-016 de la 001,
  esa prueba en rojo bloquea la integración.

### Key Entities *(include if feature involves data)*

- **Caso de la batería**: una prueba de punta a punta; nombra su criterio `E2E-x.y` y el de la 001
  del que sale, y termina aprobada, fallida o ignorada.
- **Persona simulada**: el usuario de carga o de consulta que la prueba encarna, identificado por
  el token que pega en «Ingresar».
- **Datos de la corrida**: la ruta y los códigos de tramo que usa una corrida, distintos de los de
  cualquier otra corrida; quedan en la base porque el sistema no tiene baja.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El 100 % de los criterios `E2E-1.1` a `E2E-5.1` tienen su prueba de punta a punta, y
  todas pasan en una corrida del comando único contra un sistema recién levantado con
  `compose.yaml` cuyo panel cumple la 001; una prueba que falla por un defecto del panel queda en
  rojo según FR-013 de esta especificación.
- **SC-002**: Con el sistema apagado, el 100 % de las pruebas de la batería figuran como ignoradas,
  0 como fallidas, y el comando termina sin error si el resto de las pruebas pasa.
- **SC-003**: Con el sistema apagado, la batería agrega menos de 30 segundos a la corrida; con el
  sistema levantado, la batería completa termina en menos de 5 minutos.
- **SC-004**: Dos corridas seguidas de la batería sobre el mismo sistema, sin vaciar la base, dan el
  mismo resultado.
- **SC-005**: En el caso del alta válida, la pantalla muestra la confirmación en menos de 1 minuto
  desde que la persona empieza a cargar los datos (SC-002 de la 001).
- **SC-006**: Cada uno de los cinco casos pedidos (alta válida, errores de forma, varias reglas,
  código existente y usuario de consulta) se puede trazar desde su prueba hasta al menos un
  criterio de la 001.

## Assumptions

- La pantalla «Nuevo tramo», «Ingresar», «Tramos de una ruta» y el menú del panel son los que
  entregó la 001; la batería los prueba tal como están.
- El sistema levantado con `compose.yaml` corre en modo de desarrollo y ofrece la emisión de tokens
  de desarrollo y la clave de firma de desarrollo de ese archivo; la batería obtiene así los tokens
  de carga y de consulta.
- Como el sistema no tiene alta ni baja de rutas o tramos, la batería prepara su ruta cargándola en
  la base (como el quickstart de la 001) y deja en la base los datos que crea; se marcan como datos
  de prueba ILUSTRATIVOS. Una ruta nueva por corrida alcanza para muchas corridas (hay miles de
  códigos de ruta posibles).
- «Sistema levantado» quiere decir que el panel y la API responden en sus direcciones; la batería
  no levanta ni apaga el sistema.
- La batería es una pieza de pruebas nueva; el plan DEBE justificar frente a la constitución
  (sección «Pila y capas»: un proyecto de pruebas por capa) dónde vive, y aclarar que no contradice
  el principio VI («la API se prueba en proceso, sin puerto»), que rige las pruebas de la API y no
  estas, que prueban la pantalla.
- Fuera de alcance: cambios al sistema, el caso «sin usuario identificado» (401) desde la pantalla
  (no se pidió), las altas simultáneas, la consulta por identificador o por código, otras
  pantallas, y la integración continua (igual que en la 001).
