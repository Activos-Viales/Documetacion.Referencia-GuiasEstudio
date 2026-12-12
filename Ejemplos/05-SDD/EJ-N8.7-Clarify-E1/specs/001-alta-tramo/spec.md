# Feature Specification: Alta de tramo de ruta

**Feature Branch**: `001-alta-tramo`

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero dar de alta un tramo de una ruta con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar; cada criterio de aceptación tiene que quedar cubierto por una prueba automatizada que se pueda correr (unitaria para las reglas del tramo, y de integración contra PostgreSQL con PostGIS real para lo que se guarda), y la spec tiene que pedir esas pruebas."

> Los datos de ejemplo de esta especificación (rutas, códigos, progresivas) son ILUSTRATIVOS:
> sirven para ejercitar las reglas y no representan activos reales.

## Clarifications

### Session 2026-12-09

- Q: ¿Qué formato tiene el código del tramo y cómo se relaciona con la ruta a la que pertenece? → A: Exactamente 10 caracteres: los 6 primeros son el código de la ruta (`RN`, `RH` o `RI` seguido de cuatro dígitos) y los 4 últimos, dígitos de orden. Antes de validar se quitan los espacios del principio y del final y se pasa a mayúsculas. La ruta no se carga aparte: se toma del código y tiene que existir; si no existe, el alta se rechaza como una regla más, igual que el código repetido.
- Q: ¿Qué valores de superficie se admiten y cómo se comparan con lo que se carga? → A: Sólo `Pavimentada` o `NoPavimentada`, con esa palabra exacta (sin pasarla a mayúsculas ni recortarla); cualquier otro valor se rechaza sin guardar nada.
- Q: ¿Se controla que dos tramos de la misma ruta superpongan sus progresivas? → A: No, en esta versión no se controla.
- Q: ¿Quién puede dar de alta un tramo y qué recibe quien no puede? → A: Sólo el usuario de carga. Un usuario de consulta recibe «sin permiso» (403) y uno sin identificar, «no identificado» (401). El panel pasa por la API, así que vale igual para los dos.
- Q: ¿Qué respuesta devuelve la API según el resultado del alta? → A: Alta correcta: 201. Pedido mal formado o sin un dato obligatorio: 400. Una regla del alta que no se cumple (código repetido, ruta que no existe, progresivas): 422. En ningún rechazo se guarda nada.

## User Scenarios & Testing *(mandatory)*

Cada criterio de aceptación lleva un identificador (`CA-x.y`) y la clase de prueba automatizada
que lo cubre: **[U]** prueba unitaria de las reglas del tramo, sin base de datos ni pantalla;
**[I]** prueba de integración contra la base real del sistema (ver FR-013 a FR-016).

### User Story 1 - Dar de alta un tramo válido (Priority: P1)

Como persona de carga, quiero dar de alta un tramo de una ruta indicando su código, su
superficie y sus progresivas inicial y final, para que el tramo quede incorporado a la red vial.

**Why this priority**: sin alta no hay red; es la primera pieza de la que dependen la consulta y
cualquier funcionalidad posterior sobre tramos.

**Independent Test**: se da de alta un tramo con datos válidos y se verifica que queda guardado
con los mismos datos, con fecha y autor asignados por el sistema.

**Acceptance Scenarios**:

1. **CA-1.1** [U][I] — **Dado** que existe la ruta `RN9999` y no existe en la red ningún tramo
   con el código `RN99990040`, **cuando** la persona de carga da de alta el tramo `RN99990040`,
   con superficie `Pavimentada`, progresiva inicial 12,350 km y progresiva final 18,900 km,
   **entonces** el alta se acepta (201) y el tramo queda guardado en la red con exactamente esos
   datos y como tramo de la ruta `RN9999`.
2. **CA-1.2** [I] — **Dado** un alta aceptada, **cuando** se consulta el tramo guardado,
   **entonces** tiene registrada la fecha y hora del alta tomada del reloj del sistema y como
   autor a la persona autenticada que la hizo, aunque quien da de alta haya informado otra
   fecha u otro autor.
3. **CA-1.3** [U][I] — **Dado** que la persona de carga escribe el código con espacios alrededor
   o en minúsculas (`  rn99990040 `), **cuando** da de alta el tramo, **entonces** el código se
   guarda normalizado (`RN99990040`).
4. **CA-1.4** [I] — **Dado** un usuario de consulta, **cuando** intenta dar de alta un tramo
   válido, **entonces** se rechaza con «sin permiso» (403) y no se guarda nada.
5. **CA-1.5** [I] — **Dado** un pedido de alta sin usuario identificado, **cuando** se procesa,
   **entonces** se rechaza con «no identificado» (401) y no se guarda nada.

---

### User Story 2 - Rechazar un tramo inválido (Priority: P1)

Como persona de carga, quiero que el sistema rechace un tramo con datos incorrectos y me diga
qué está mal, para que la red no quede con tramos inconsistentes.

**Why this priority**: un tramo mal cargado contamina la red; las reglas del tramo son parte del
mismo alta y no pueden entregarse después.

**Independent Test**: se intenta dar de alta un tramo que viola cada regla y se verifica que el
alta se rechaza con un motivo claro y que no se guarda nada.

**Acceptance Scenarios**:

1. **CA-2.1** [U] — **Dado** un tramo sin código (vacío o sólo espacios), **cuando** se intenta
   darlo de alta, **entonces** se rechaza (400) indicando que el código es obligatorio.
2. **CA-2.2** [U] — **Dado** un tramo cuyo código, ya normalizado, no tiene exactamente 10
   caracteres o no empieza con `RN`, `RH` o `RI` seguido de ocho dígitos (por ejemplo, `RX12` o
   `RN9999004`), **cuando** se intenta darlo de alta, **entonces** se rechaza indicando el
   formato admitido.
3. **CA-2.3** [U] — **Dado** un tramo sin superficie o con una superficie distinta de
   `Pavimentada` y `NoPavimentada` escritas exactamente así (por ejemplo, `pavimentada`,
   ` Pavimentada` o `Asfalto`), **cuando** se intenta darlo de alta, **entonces** se rechaza
   indicando las superficies admitidas (sin superficie: 400).
4. **CA-2.4** [U] — **Dado** un tramo con progresiva inicial negativa, **cuando** se intenta
   darlo de alta, **entonces** se rechaza (422) indicando que las progresivas no pueden ser
   negativas.
5. **CA-2.5** [U] — **Dado** un tramo cuya progresiva final es igual o menor que la inicial,
   **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando que la progresiva
   final debe ser mayor que la inicial.
6. **CA-2.6** [U] — **Dado** un tramo con una progresiva de más de tres decimales (precisión
   menor al metro), **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando
   la precisión admitida.
7. **CA-2.7** [U] — **Dado** un tramo que viola varias reglas a la vez, **cuando** se intenta
   darlo de alta, **entonces** el rechazo informa todos los motivos juntos, no sólo el primero.
8. **CA-2.8** [I] — **Dado** que ya existe en la red el tramo `RN99990040`, **cuando** se intenta
   dar de alta otro tramo con el código `RN99990040` (o `rn99990040`), **entonces** se rechaza
   (422) indicando que el código ya existe, y el tramo existente no cambia.
9. **CA-2.9** [I] — **Dado** que no existe la ruta `RN1234`, **cuando** se intenta dar de alta el
   tramo `RN12340010`, **entonces** se rechaza (422) indicando que la ruta no existe.
10. **CA-2.10** [I] — **Dado** que dos personas de carga dan de alta al mismo tiempo dos tramos
    con el mismo código, **cuando** ambas altas se procesan, **entonces** exactamente una se
    acepta y la otra se rechaza por código duplicado.
11. **CA-2.11** [I] — **Dado** cualquier alta rechazada, **cuando** se consulta la red,
    **entonces** no quedó guardado ningún dato de ese tramo (ni parcial).

---

### User Story 3 - Consultar los tramos de la red (Priority: P2)

Como persona de carga (o cualquier usuario autenticado), quiero consultar un tramo por su código
y ver los tramos de una ruta ordenados por progresiva, para comprobar lo que se cargó y conocer
la red.

**Why this priority**: es el «para qué» del alta (que el tramo se pueda consultar), pero sólo
tiene valor una vez que el alta existe.

**Independent Test**: con tramos ya dados de alta, se consulta por código y por ruta y se verifica
que los datos devueltos coinciden con los guardados.

**Acceptance Scenarios**:

1. **CA-3.1** [I] — **Dado** que existe el tramo `RN99990040`, **cuando** se lo consulta por su
   código (en cualquier combinación de mayúsculas y minúsculas), **entonces** se obtienen su
   ruta, código, superficie, progresivas, fecha de alta y autor.
2. **CA-3.2** [I] — **Dado** que no existe ningún tramo con el código `RN99999999`, **cuando** se
   lo consulta, **entonces** se informa que el tramo no existe.
3. **CA-3.3** [I] — **Dado** que la ruta `RN9999` tiene tres tramos cargados en cualquier orden,
   **cuando** se consultan los tramos de esa ruta, **entonces** se obtienen los tres ordenados
   por progresiva inicial ascendente.
4. **CA-3.4** [I] — **Dado** una ruta existente sin tramos cargados, **cuando** se consultan sus
   tramos, **entonces** se obtiene una lista vacía (no un error).

---

### Edge Cases

- Progresivas en el límite: inicial 0,000 km se acepta; final igual a inicial se rechaza (CA-2.5).
- Tramos de la misma ruta cuyas progresivas se superponen no se controlan en esta versión: el
  alta no se rechaza por superposición.
- El mismo código no puede repetirse en todo el sistema (CA-2.8).
- Códigos que difieren sólo en mayúsculas/minúsculas o espacios alrededor son el mismo código.
- La superficie no se normaliza: `pavimentada` o ` Pavimentada` se rechazan (CA-2.3).
- Un código bien formado cuya ruta (sus 6 primeros caracteres) no existe se rechaza (CA-2.9).
- Altas simultáneas con el mismo código: la regla se cumple igual (CA-2.10); la red nunca queda
  con códigos duplicados.
- Una persona no identificada recibe 401 y un usuario de consulta recibe 403, tanto desde la API
  como desde el panel (CA-1.4, CA-1.5).

## Requirements *(mandatory)*

### Functional Requirements

**Alta y reglas del tramo**

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada dar de alta un tramo
  indicando código, superficie, progresiva inicial y progresiva final.
- **FR-002**: El código DEBE ser obligatorio y tener exactamente 10 caracteres: los 6 primeros
  son el código de su ruta (`RN`, `RH` o `RI` seguido de cuatro dígitos) y los 4 últimos,
  dígitos de orden. Antes de validarlo se le quitan los espacios del principio y del final y se
  pasa a mayúsculas, y DEBE guardarse así normalizado.
- **FR-003**: El código DEBE ser único en todo el sistema, sin distinguir mayúsculas de
  minúsculas; si ya existe, el alta se rechaza indicando que el código ya existe.
- **FR-004**: La ruta del tramo NO se carga aparte: son los 6 primeros caracteres del código, y
  DEBE existir; si no existe, el alta se rechaza.
- **FR-005**: La superficie DEBE ser un valor del catálogo, `Pavimentada` o `NoPavimentada`,
  comparado exactamente (sin pasarlo a mayúsculas ni recortarlo).
- **FR-006**: Las progresivas se expresan en kilómetros con hasta tres decimales; la inicial
  DEBE ser mayor o igual que cero y la final DEBE ser estrictamente mayor que la inicial.
- **FR-007**: En esta versión NO se controla que tramos de la misma ruta superpongan sus
  intervalos de progresivas.
- **FR-008**: Ante un alta inválida, el sistema DEBE rechazarla informando todos los motivos de
  forma comprensible para la persona de carga, y NO DEBE guardar ningún dato del tramo.
- **FR-009**: La regla de unicidad del código DEBE cumplirse también ante altas simultáneas.
- **FR-010**: Toda alta DEBE registrar la fecha y hora (del reloj del sistema) y el autor (la
  persona autenticada); los valores de fecha o autor que informe quien da de alta se ignoran.
- **FR-017**: Sólo el usuario de carga DEBE poder dar de alta tramos. Un usuario de consulta
  DEBE recibir «sin permiso» (403) y uno no identificado, «no identificado» (401). El panel da
  de alta a través de la API, por lo que la regla es la misma en ambos.
- **FR-018**: La API DEBE responder al alta con: 201 si se acepta; 400 si el pedido está mal
  formado o le falta un dato obligatorio; 422 si no se cumple una regla del alta (código
  repetido, ruta que no existe, progresivas). En ningún rechazo se guarda nada.

**Consulta**

- **FR-011**: El sistema DEBE permitir a un usuario autenticado consultar un tramo por su
  código, sin distinguir mayúsculas de minúsculas, e informar cuando no existe.
- **FR-012**: El sistema DEBE permitir consultar los tramos de una ruta ordenados por
  progresiva inicial ascendente; una ruta sin tramos devuelve una lista vacía.

**Verificación automatizada** (pedida explícitamente por quien solicita la funcionalidad)

- **FR-013**: Cada criterio de aceptación de esta especificación (`CA-1.1` a `CA-3.4`) DEBE
  quedar cubierto por al menos una prueba automatizada que se pueda ejecutar con un único
  comando, y cada prueba DEBE nombrar el criterio que cubre para poder trazarla.
- **FR-014**: Las reglas del tramo (FR-002, FR-005 y FR-006) DEBEN tener pruebas unitarias que
  se ejecuten sin base de datos ni pantalla; los criterios marcados **[U]** se cubren así.
- **FR-015**: Todo lo que se guarda y todo lo que depende de lo guardado (alta aceptada, fecha y
  autor, permisos, código único, ruta que existe, altas simultáneas, ausencia de datos parciales
  y consulta) DEBE tener pruebas de integración contra PostgreSQL con PostGIS real, la misma base
  que usa el sistema en producción, levantada para la prueba; NO se admite una base en memoria
  ni un sustituto. Los criterios marcados **[I]** se cubren así.
- **FR-016**: Una prueba que falla DEBE bloquear la integración del cambio; la funcionalidad no
  se considera terminada mientras algún criterio no tenga su prueba en verde.

### Key Entities *(include if feature involves data)*

- **Tramo**: porción de una ruta delimitada por dos progresivas. Atributos: código (único en el
  sistema; sus 6 primeros caracteres identifican la ruta), superficie, progresiva inicial,
  progresiva final, fecha de alta y autor del alta.
- **Ruta**: camino de la red identificado por su código (`RN`, `RH` o `RI` seguido de cuatro
  dígitos, por ejemplo `RN9999`); agrupa sus tramos. Debe existir antes del alta de sus tramos;
  en esta funcionalidad no tiene alta propia.
- **Superficie**: tipo de calzada del tramo, tomado del catálogo cerrado `Pavimentada` /
  `NoPavimentada`.
- **Red vial**: conjunto de todos los tramos dados de alta.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El 100 % de los criterios de aceptación (`CA-1.1` a `CA-3.4`) tienen al menos una
  prueba automatizada asociada, y todas pasan en una ejecución completa lanzada con un único
  comando desde un entorno recién levantado.
- **SC-002**: Una persona de carga completa el alta de un tramo válido en menos de 1 minuto.
- **SC-003**: Un tramo dado de alta se puede consultar inmediatamente después del alta, sin
  esperas ni pasos adicionales.
- **SC-004**: Cero tramos inválidos en la red: ninguna combinación de entradas o de altas
  simultáneas deja códigos duplicados, tramos de rutas inexistentes ni progresivas
  inconsistentes.
- **SC-005**: En cada rechazo, la persona de carga puede identificar qué corregir a partir del
  mensaje, sin ayuda externa, en el 100 % de los motivos de rechazo definidos.

## Assumptions

- La «persona de carga» es el usuario de carga, el único con permiso para dar de alta tramos; se
  usa el mecanismo de autenticación del sistema. La consulta está disponible para cualquier
  usuario autenticado.
- Las rutas ya existen en el sistema antes del alta de sus tramos; el alta de rutas queda fuera
  de alcance.
- La geometría (trazado) del tramo no se carga en esta funcionalidad; se incorporará en una
  funcionalidad posterior. Igualmente, las pruebas de integración corren contra la base real con
  su extensión espacial, como exige la constitución del proyecto.
- Las progresivas se cargan en kilómetros con precisión de metro (tres decimales).
- Modificación y baja de tramos quedan fuera de alcance de esta funcionalidad.
- El orden de entrega sigue la constitución: regla con pruebas unitarias, luego su exposición
  con pruebas, y recién después la pantalla de carga.
