# Feature Specification: Registro de tramos de la red vial

**Feature Branch**: `20261210-010322-registro-tramo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un tramo nuevo (Priority: P1)

Como persona de carga, quiero registrar un tramo indicando su código, su tipo de superficie y sus
progresivas inicial y final, para que quede incorporado a la red vial del organismo.

**Why this priority**: Sin el alta no hay tramos en la red; es la condición para cualquier
consulta o uso posterior de los datos.

**Independent Test**: Se prueba completo registrando un tramo válido y verificando que el sistema
confirma el alta y lo devuelve con los mismos datos, la longitud calculada, la fecha y el autor.

**Acceptance Scenarios**:

1. **Dado** que no existe un tramo con el código `T-0001`, **Cuando** la persona de carga registra
   el tramo `T-0001` con superficie «Pavimento asfáltico», progresiva inicial 12,000 km y progresiva
   final 15,500 km, **Entonces** el sistema confirma el alta y el tramo queda en la red con una
   longitud de 3,500 km.
2. **Dado** que la persona de carga registra un tramo válido, **Cuando** el alta se confirma,
   **Entonces** el tramo queda con la fecha y hora del alta tomadas del servidor y con la persona
   autenticada como autora, aunque el pedido haya informado otros valores.
3. **Dado** que ya existe en la red un tramo con el código `T-0001`, **Cuando** la persona de carga
   intenta registrar otro tramo con el código `t-0001`, **Entonces** el sistema rechaza el alta,
   indica que el código ya está en uso y la red no cambia.
4. **Dado** un pedido de alta con progresiva final 10,000 km y progresiva inicial 12,000 km,
   **Cuando** la persona de carga lo envía, **Entonces** el sistema rechaza el alta e indica que la
   progresiva final debe ser mayor que la inicial.
5. **Dado** un pedido de alta sin código, sin superficie o con una superficie que no está en la
   lista admitida, **Cuando** la persona de carga lo envía, **Entonces** el sistema rechaza el
   alta e identifica cada dato faltante o inválido.
6. **Dado** un pedido de alta con una progresiva negativa, **Cuando** la persona de carga lo envía,
   **Entonces** el sistema rechaza el alta e indica que las progresivas no pueden ser negativas.

---

### User Story 2 - Consultar los tramos de la red (Priority: P2)

Como persona que consulta la red, quiero ver un tramo por su código y la lista de tramos
registrados, para saber qué tramos existen y con qué superficie y progresivas.

**Why this priority**: Es el «para qué» de la historia: el alta sólo aporta valor si el tramo se
puede consultar después. Depende de que exista al menos un tramo registrado.

**Independent Test**: Con tramos ya registrados, se consulta uno por su código y la lista
completa, y se verifica que los datos coinciden con los cargados.

**Acceptance Scenarios**:

1. **Dado** que el tramo `T-0001` está registrado, **Cuando** se lo consulta por su código,
   **Entonces** el sistema devuelve su código, superficie, progresivas inicial y final, longitud,
   fecha de alta y autor.
2. **Dado** que se consulta el código `T-9999`, que no existe, **Cuando** se pide el tramo,
   **Entonces** el sistema informa que el tramo no existe.
3. **Dado** que hay varios tramos registrados, **Cuando** se pide la lista de la red,
   **Entonces** el sistema devuelve todos los tramos ordenados por código.
4. **Dado** que no hay tramos registrados, **Cuando** se pide la lista de la red, **Entonces** el
   sistema devuelve una lista vacía, sin error.

---

### Edge Cases

- Código con espacios al principio o al final: se recortan antes de validar; `" T-0001 "` equivale
  a `T-0001`.
- Códigos que difieren sólo en mayúsculas y minúsculas: se consideran el mismo código.
- Progresiva inicial igual a la final: se rechaza (un tramo debe tener longitud mayor que cero).
- Progresivas con más de tres decimales: se rechazan (la precisión admitida es el metro).
- Dos personas registran el mismo código al mismo tiempo: sólo un alta prospera; la otra recibe
  el aviso de código en uso.
- El pedido informa fecha o autor: esos valores se ignoran y se usan los del servidor.
- Pedido de alta sin persona autenticada: se rechaza sin registrar nada.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir a una persona de carga autenticada registrar un tramo con
  código, superficie, progresiva inicial y progresiva final, todos obligatorios.
- **FR-002**: El código DEBE ser único en la red sin distinguir mayúsculas de minúsculas, tener
  entre 1 y 20 caracteres tras recortar espacios y usar sólo letras, dígitos y guiones.
- **FR-003**: La superficie DEBE elegirse de la lista admitida: Pavimento asfáltico, Pavimento de
  hormigón, Ripio, Tierra.
- **FR-004**: Las progresivas DEBEN expresarse en kilómetros con hasta tres decimales, no ser
  negativas, y la final DEBE ser estrictamente mayor que la inicial.
- **FR-005**: El sistema DEBE calcular la longitud del tramo como la diferencia entre la progresiva
  final y la inicial, sin que la persona de carga la informe.
- **FR-006**: Ante datos inválidos, el sistema DEBE rechazar el alta completa, no registrar nada
  e indicar cada dato con error y el motivo.
- **FR-007**: Toda alta DEBE registrar la fecha y hora tomadas del reloj del servidor y como autor
  la identidad autenticada; los valores informados por el cliente se ignoran.
- **FR-008**: El sistema DEBE permitir consultar un tramo por su código (sin distinguir mayúsculas
  de minúsculas) e informar cuando no existe.
- **FR-009**: El sistema DEBE permitir listar todos los tramos de la red ordenados por código.
- **FR-010**: Un tramo registrado DEBE estar disponible para la consulta inmediatamente después
  de confirmado el alta.
- **FR-011**: Las reglas de validación del alta DEBEN aplicarse igual sin importar el medio por el
  que se registre el tramo.

### Key Entities

- **Tramo**: porción de la red vial identificada por un código único. Atributos: código,
  superficie, progresiva inicial (km), progresiva final (km), longitud (derivada), fecha de alta y
  autor del alta.
- **Superficie**: tipo de capa de rodamiento del tramo, de una lista cerrada (Pavimento asfáltico,
  Pavimento de hormigón, Ripio, Tierra).
- **Red vial**: el conjunto de todos los tramos registrados; es lo que se consulta.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga registra un tramo válido en menos de 1 minuto desde que tiene
  los datos a mano.
- **SC-002**: El 100 % de los pedidos con datos inválidos de los escenarios de aceptación se
  rechaza sin modificar la red, y el mensaje identifica el dato con error.
- **SC-003**: El 100 % de los tramos registrados tiene fecha y autor asignados por el servidor,
  verificable en la consulta.
- **SC-004**: Un tramo recién registrado aparece en la consulta por código y en la lista en menos
  de 2 segundos.
- **SC-005**: Ninguna prueba de registro concurrente con el mismo código termina con dos tramos
  con ese código en la red.

## Assumptions

- La persona de carga ya está autenticada; la gestión de usuarios y permisos está fuera del
  alcance. Consultar requiere estar autenticado, pero no el rol de carga.
- El tramo no se asocia en esta historia a una ruta ni a otra entidad; por eso no se valida la
  superposición de progresivas entre tramos. Si los tramos deben pertenecer a una ruta y no
  superponerse, conviene definirlo con `/speckit-clarify` antes del plan.
- La geometría (trazado sobre el mapa) del tramo no se carga en esta historia; se agregará en una
  historia posterior.
- La lista de superficies es fija para esta historia; administrarla queda fuera del alcance.
- La modificación y la baja de tramos quedan fuera del alcance; tendrán sus propias historias.
- El volumen esperado de la red es de miles de tramos, no millones; la lista completa no requiere
  paginación en esta historia.
- Los datos de ejemplo (códigos, progresivas) son ILUSTRATIVOS.
