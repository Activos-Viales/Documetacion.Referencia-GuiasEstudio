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
- Q: ¿Con qué respuesta se rechaza un código presente pero con formato inválido (`RX12`, `RN9999004`), y cuál si falta? → A: El formato del código es una regla del dominio: 422, con un mensaje que indica el formato esperado. Un código que falta, vacío o sólo con espacios, es un dato obligatorio que falta: 400.
- Q: ¿Con qué respuesta se rechaza una superficie que no está en el catálogo (`Asfalto`, `pavimentada`, ` Pavimentada`) o que falta? → A: La superficie la valida el contrato de la API: 400 en ambos casos, con las superficies admitidas en el mensaje y sin guardar nada.
- Q: ¿Qué se responde cuando un mismo pedido tiene errores de forma (400) y también viola reglas del alta (422)? → A: Primero se valida la forma del pedido (el contrato); si falla, 400 con todos los motivos de forma y no se evalúan las reglas. Si la forma está bien, se evalúan las reglas y, si alguna falla, 422 con todos los motivos de las reglas juntos.
- Q: ¿Cómo se consulta un tramo, qué datos muestra y quién puede consultar? → A: Un tramo por su identificador (el que asigna el sistema al darlo de alta) y los tramos de una ruta, ordenados por progresiva de origen. Se muestran el identificador, el código, la superficie como palabra del catálogo y las dos progresivas, y nada más (ni fecha ni autor, que quedan guardados, ni longitud). Un identificador que no existe: «no encontrado» (404). Usuario de consulta y de carga: 200; sin identificar: 401. Reemplaza la respuesta 10 de la primera vuelta (consulta por código). *(Ampliada por el cambio de intención de abajo: también se consulta un tramo por su código.)*
- Q: ¿Qué queda fuera del alcance de esta funcionalidad? → A: La geometría, la baja, la modificación, los bacheos y el alta desde QGIS.

### Cambio de intención 2026-12-09 (pedido desde E2, alta de bacheo)

- Q: ¿Se puede consultar un tramo por su código? → A: Sí. Para dar de alta un bacheo (E2), la persona de carga nombra el tramo por su código («Dado el tramo `RN99990020`…»), así que el sistema permite consultar un tramo por su código, además de por identificador y por ruta. El código se normaliza como en el alta (se quitan los espacios alrededor y se pasa a mayúsculas): `rn99990020` encuentra `RN99990020`. Si no hay ningún tramo con ese código, responde «no encontrado» (404); un código con formato inválido tampoco tiene tramo y también responde 404 (no 400 ni 422: es una consulta, no un alta). Devuelve los mismos cinco datos que la consulta por identificador. Pueden consultar el usuario de consulta y el de carga (200); sin usuario identificado, 401. No es un defecto de la vuelta anterior: cambia lo que se quiere, y la respuesta anterior sobre la consulta queda ampliada, no anulada.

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
con los mismos datos, con identificador, fecha y autor asignados por el sistema.

**Acceptance Scenarios**:

1. **CA-1.1** [U][I] — **Dado** que existe la ruta `RN9999` y no existe en la red ningún tramo
   con el código `RN99990040`, **cuando** la persona de carga da de alta el tramo `RN99990040`,
   con superficie `Pavimentada`, progresiva inicial 12,350 km y progresiva final 18,900 km,
   **entonces** el alta se acepta (201), el sistema le asigna un identificador y el tramo queda
   guardado en la red con exactamente esos datos y como tramo de la ruta `RN9999`.
2. **CA-1.2** [I] — **Dado** un alta aceptada, **cuando** se revisa el tramo guardado en la base,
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

1. **CA-2.1** [U] — **Dado** un tramo sin código (falta, vacío o sólo espacios), **cuando** se
   intenta darlo de alta, **entonces** se rechaza (400) indicando que el código es obligatorio.
2. **CA-2.2** [U] — **Dado** un tramo cuyo código, ya normalizado, no tiene exactamente 10
   caracteres o no empieza con `RN`, `RH` o `RI` seguido de ocho dígitos (por ejemplo, `RX12` o
   `RN9999004`), **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando el
   formato esperado.
3. **CA-2.3** [U] — **Dado** un tramo sin superficie o con una superficie distinta de
   `Pavimentada` y `NoPavimentada` escritas exactamente así (por ejemplo, `pavimentada`,
   ` Pavimentada` o `Asfalto`), **cuando** se intenta darlo de alta, **entonces** se rechaza
   (400) indicando las superficies admitidas, y no se guarda nada.
4. **CA-2.4** [U] — **Dado** un tramo con progresiva inicial negativa, **cuando** se intenta
   darlo de alta, **entonces** se rechaza (422) indicando que las progresivas no pueden ser
   negativas.
5. **CA-2.5** [U] — **Dado** un tramo cuya progresiva final es igual o menor que la inicial,
   **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando que la progresiva
   final debe ser mayor que la inicial.
6. **CA-2.6** [U] — **Dado** un tramo con una progresiva de más de tres decimales (precisión
   menor al metro), **cuando** se intenta darlo de alta, **entonces** se rechaza (422) indicando
   la precisión admitida.
7. **CA-2.7** [U] — **Dado** un pedido bien formado que viola varias reglas del alta a la vez,
   **cuando** se intenta darlo de alta, **entonces** se rechaza (422) informando todos los
   motivos de las reglas juntos, no sólo el primero.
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
12. **CA-2.12** [I] — **Dado** un pedido con errores de forma (por ejemplo, superficie `Asfalto`
    y sin código) que además viola reglas del alta (por ejemplo, progresiva inicial negativa),
    **cuando** se intenta darlo de alta, **entonces** se rechaza (400) informando todos los
    motivos de forma y ninguno de las reglas, porque las reglas no llegan a evaluarse.
13. **CA-2.13** [U] — **Dado** un tramo con una progresiva mayor que 999999,999 km (por ejemplo,
    progresiva final 1000000,000 km), **cuando** se intenta darlo de alta, **entonces** se
    rechaza (422) indicando el máximo admitido.

---

### User Story 3 - Consultar los tramos de la red (Priority: P2)

Como usuario de consulta o de carga, quiero consultar un tramo por su identificador o por su
código y ver los tramos de una ruta ordenados por progresiva de origen, para comprobar lo que se
cargó, conocer la red y nombrar un tramo por su código en las funcionalidades que siguen (el alta
de un bacheo, E2).

**Why this priority**: es el «para qué» del alta (que el tramo se pueda consultar), pero sólo
tiene valor una vez que el alta existe.

**Independent Test**: con tramos ya dados de alta, se consulta por identificador, por código y por
ruta y se verifica que los datos devueltos coinciden con los guardados y que no se muestra nada
más.

**Acceptance Scenarios**:

1. **CA-3.1** [I] — **Dado** que existe el tramo `RN99990040`, **cuando** se lo consulta por el
   identificador que le asignó el sistema en el alta, **entonces** se obtienen su identificador,
   su código, su superficie como palabra del catálogo (`Pavimentada`) y sus progresivas inicial y
   final, y ningún otro dato (ni fecha ni autor del alta, ni longitud).
2. **CA-3.2** [I] — **Dado** que no existe ningún tramo con un identificador dado, **cuando** se
   lo consulta, **entonces** se responde «no encontrado» (404).
3. **CA-3.3** [I] — **Dado** que la ruta `RN9999` tiene tres tramos cargados en cualquier orden,
   **cuando** se consultan los tramos de esa ruta, **entonces** se obtienen los tres ordenados
   por progresiva de origen ascendente, cada uno con los mismos datos que en CA-3.1.
4. **CA-3.4** [I] — **Dado** una ruta existente sin tramos cargados, **cuando** se consultan sus
   tramos, **entonces** se obtiene una lista vacía (no un error).
5. **CA-3.5** [I] — **Dado** un usuario de consulta o un usuario de carga, **cuando** consulta un
   tramo existente o los tramos de una ruta, **entonces** obtiene la respuesta (200).
6. **CA-3.6** [I] — **Dado** un pedido de consulta sin usuario identificado, **cuando** se
   procesa, **entonces** se rechaza con «no identificado» (401).
7. **CA-3.7** [U][I] — **Dado** que existe el tramo `RN99990020`, de 0 a 12,500 km, **cuando** se
   lo consulta por su código escrito `RN99990020`, o con espacios alrededor y en minúsculas
   (`  rn99990020 `), **entonces** se obtienen los mismos cinco datos que en CA-3.1 (identificador,
   código `RN99990020`, superficie como palabra del catálogo y progresivas 0,000 y 12,500) y
   ningún otro dato.
8. **CA-3.8** [U][I] — **Dado** que no existe ningún tramo con el código `RN99990099`, **cuando**
   se lo consulta por código, **entonces** se responde «no encontrado» (404); y **dado** un código
   con formato inválido (por ejemplo, `RX12` o `RN9999002`), **cuando** se lo consulta por código,
   **entonces** también se responde «no encontrado» (404), no un error de forma (400) ni de regla
   (422).
9. **CA-3.9** [I] — **Dado** un usuario de consulta o un usuario de carga, **cuando** consulta por
   código un tramo existente, **entonces** obtiene la respuesta (200).
10. **CA-3.10** [I] — **Dado** un pedido de consulta por código sin usuario identificado,
    **cuando** se procesa, **entonces** se rechaza con «no identificado» (401).

---

### Edge Cases

- Progresivas en el límite: inicial 0,000 km se acepta; final igual a inicial se rechaza (CA-2.5);
  999999,999 km se acepta y un valor mayor se rechaza (CA-2.13).
- Tramos de la misma ruta cuyas progresivas se superponen no se controlan en esta versión: el
  alta no se rechaza por superposición.
- El mismo código no puede repetirse en todo el sistema (CA-2.8).
- Códigos que difieren sólo en mayúsculas/minúsculas o espacios alrededor son el mismo código.
- Un código que falta, vacío o sólo con espacios es un dato obligatorio que falta (400, CA-2.1);
  un código presente con formato inválido viola una regla del dominio (422, CA-2.2).
- La superficie no se normaliza: `pavimentada` o ` Pavimentada` se rechazan con 400 (CA-2.3).
- Un pedido con errores de forma y de reglas a la vez recibe sólo el 400 con los motivos de
  forma (CA-2.12).
- Un código bien formado cuya ruta (sus 6 primeros caracteres) no existe se rechaza (CA-2.9).
- Altas simultáneas con el mismo código: la regla se cumple igual (CA-2.10); la red nunca queda
  con códigos duplicados.
- Una persona no identificada recibe 401 y un usuario de consulta recibe 403 al dar de alta,
  tanto desde la API como desde el panel (CA-1.4, CA-1.5); en la consulta, ambos usuarios
  reciben 200 y el no identificado 401 (CA-3.5, CA-3.6; por código, CA-3.9, CA-3.10).
- Un identificador de tramo que no existe se responde con «no encontrado» (404, CA-3.2).
- En la consulta por código, el código se normaliza como en el alta (`  rn99990020 ` encuentra
  `RN99990020`, CA-3.7). Un código sin tramo y un código con formato inválido se responden igual,
  «no encontrado» (404, CA-3.8): el 422 del formato del código (CA-2.2) es sólo del alta.

## Requirements *(mandatory)*

### Functional Requirements

**Alta y reglas del tramo**

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada dar de alta un tramo
  indicando código, superficie, progresiva inicial y progresiva final. Al aceptar el alta, el
  sistema DEBE asignarle un identificador propio.
- **FR-002**: El código DEBE ser obligatorio y tener exactamente 10 caracteres: los 6 primeros
  son el código de su ruta (`RN`, `RH` o `RI` seguido de cuatro dígitos) y los 4 últimos,
  dígitos de orden. Antes de validarlo se le quitan los espacios del principio y del final y se
  pasa a mayúsculas, y DEBE guardarse así normalizado. Que falte (o quede vacío tras recortarlo)
  es un error de forma (400); que tenga un formato inválido es una regla del dominio (422) y el
  mensaje DEBE indicar el formato esperado.
- **FR-003**: El código DEBE ser único en todo el sistema, sin distinguir mayúsculas de
  minúsculas; si ya existe, el alta se rechaza indicando que el código ya existe.
- **FR-004**: La ruta del tramo NO se carga aparte: son los 6 primeros caracteres del código, y
  DEBE existir; si no existe, el alta se rechaza.
- **FR-005**: La superficie DEBE ser un valor del catálogo, `Pavimentada` o `NoPavimentada`,
  comparado exactamente (sin pasarlo a mayúsculas ni recortarlo). La valida el contrato de la
  API: si falta o no está en el catálogo, el pedido se rechaza con 400, indicando las
  superficies admitidas.
- **FR-006**: Las progresivas se expresan en kilómetros con hasta tres decimales y como máximo
  999999,999 km (el decimal 9,3 del diccionario del caso); la inicial DEBE ser mayor o igual que
  cero y la final DEBE ser estrictamente mayor que la inicial. Una progresiva mayor que el máximo
  es una regla del alta que no se cumple (422).
- **FR-007**: En esta versión NO se controla que tramos de la misma ruta superpongan sus
  intervalos de progresivas.
- **FR-008**: Ante un alta inválida, el sistema DEBE rechazarla de forma comprensible para la
  persona de carga, y NO DEBE guardar ningún dato del tramo. La validación es en dos pasos:
  primero la forma del pedido (el contrato); si falla, se responde 400 con todos los motivos de
  forma y no se evalúan las reglas. Si la forma está bien, se evalúan las reglas del alta y, si
  alguna falla, se responde 422 con todos los motivos de las reglas juntos.
- **FR-009**: La regla de unicidad del código DEBE cumplirse también ante altas simultáneas.
- **FR-010**: Toda alta DEBE registrar la fecha y hora (del reloj del sistema) y el autor (la
  persona autenticada); los valores de fecha o autor que informe quien da de alta se ignoran.
- **FR-017**: Sólo el usuario de carga DEBE poder dar de alta tramos. Un usuario de consulta
  DEBE recibir «sin permiso» (403) y uno no identificado, «no identificado» (401). El panel da
  de alta a través de la API, por lo que la regla es la misma en ambos.
- **FR-018**: La API DEBE responder al alta con: 201 si se acepta; 400 si el pedido está mal
  formado (falta un dato obligatorio, código vacío o superficie fuera del catálogo); 422 si no
  se cumple una regla del alta (formato del código, código repetido, ruta que no existe,
  progresivas). En ningún rechazo se guarda nada.

**Consulta**

- **FR-011**: El sistema DEBE permitir consultar un tramo por su identificador (el asignado en
  el alta). Si el identificador no existe, DEBE responder «no encontrado» (404).
- **FR-012**: El sistema DEBE permitir consultar los tramos de una ruta ordenados por
  progresiva de origen ascendente; una ruta sin tramos devuelve una lista vacía.
- **FR-021**: El sistema DEBE permitir consultar un tramo por su código. Antes de buscarlo, el
  código se normaliza como en el alta (FR-002: se quitan los espacios del principio y del final y
  se pasa a mayúsculas). Si no hay ningún tramo con ese código, o el código no tiene el formato de
  FR-002, DEBE responder «no encontrado» (404). Devuelve los mismos datos que la consulta por
  identificador (FR-019) y la pueden hacer los mismos usuarios (FR-020).
- **FR-019**: La consulta DEBE mostrar de cada tramo sólo su identificador, su código, su
  superficie como palabra del catálogo y sus progresivas inicial y final. NO DEBE mostrar la
  fecha ni el autor del alta (que quedan guardados) ni la longitud.
- **FR-020**: Pueden consultar el usuario de consulta y el usuario de carga (200); un pedido
  sin usuario identificado DEBE recibir «no identificado» (401).

**Verificación automatizada** (pedida explícitamente por quien solicita la funcionalidad)

- **FR-013**: Cada criterio de aceptación de esta especificación (`CA-1.1` a `CA-3.10`) DEBE
  quedar cubierto por al menos una prueba automatizada que se pueda ejecutar con un único
  comando, y cada prueba DEBE nombrar el criterio que cubre para poder trazarla.
- **FR-014**: Las reglas del tramo (FR-002 y FR-006) y la validación de forma del pedido
  (código obligatorio y superficie del catálogo, FR-002 y FR-005) DEBEN tener pruebas unitarias
  que se ejecuten sin base de datos ni pantalla; los criterios marcados **[U]** se cubren así.
- **FR-015**: Todo lo que se guarda y todo lo que depende de lo guardado (alta aceptada, fecha y
  autor, permisos, código único, ruta que existe, altas simultáneas, ausencia de datos parciales
  y consulta) DEBE tener pruebas de integración contra PostgreSQL con PostGIS real, la misma base
  que usa el sistema en producción, levantada para la prueba; NO se admite una base en memoria
  ni un sustituto. Los criterios marcados **[I]** se cubren así.
- **FR-016**: Una prueba que falla DEBE bloquear la integración del cambio: el comando único de
  FR-013 (`dotnet test`) termina con error si alguna prueba falla, y el cambio no se integra por
  la revisión de la definición de terminado de la constitución («un cambio que no cumple alguna
  no se integra»). La integración continua queda fuera de esta funcionalidad. La funcionalidad
  no se considera terminada mientras algún criterio no tenga su prueba en verde.

### Key Entities *(include if feature involves data)*

- **Tramo**: porción de una ruta delimitada por dos progresivas. Atributos: identificador
  (asignado por el sistema en el alta), código (único en el sistema; sus 6 primeros caracteres
  identifican la ruta), superficie, progresiva inicial, progresiva final, fecha de alta y autor
  del alta. La fecha y el autor se guardan pero no se muestran en la consulta.
- **Ruta**: camino de la red identificado por su código (`RN`, `RH` o `RI` seguido de cuatro
  dígitos, por ejemplo `RN9999`); agrupa sus tramos. Debe existir antes del alta de sus tramos;
  en esta funcionalidad no tiene alta propia.
- **Superficie**: tipo de calzada del tramo, tomado del catálogo cerrado `Pavimentada` /
  `NoPavimentada`.
- **Red vial**: conjunto de todos los tramos dados de alta.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El 100 % de los criterios de aceptación (`CA-1.1` a `CA-3.10`) tienen al menos una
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
  usa el mecanismo de autenticación del sistema. La consulta está disponible para el usuario de
  consulta y el usuario de carga (FR-020), por identificador, por ruta y por código (FR-021).
- La consulta por código (FR-021) se suma por un cambio de intención que viene del alta de un
  bacheo (E2), donde el tramo se nombra por su código. Esta funcionalidad sólo entrega la
  consulta; el alta del bacheo sigue fuera de alcance.
- Las rutas ya existen en el sistema antes del alta de sus tramos; el alta de rutas queda fuera
  de alcance.
- Fuera de alcance de esta funcionalidad: la geometría (trazado) del tramo, la baja, la
  modificación, los bacheos, el alta desde QGIS y la integración continua (FR-016). Igualmente, las pruebas de integración corren
  contra la base real con su extensión espacial, como exige la constitución del proyecto.
- Las progresivas se cargan en kilómetros con precisión de metro (tres decimales), hasta
  999999,999 km (FR-006).
- El orden de entrega sigue la constitución: regla con pruebas unitarias, luego su exposición
  con pruebas, y recién después la pantalla de carga.
