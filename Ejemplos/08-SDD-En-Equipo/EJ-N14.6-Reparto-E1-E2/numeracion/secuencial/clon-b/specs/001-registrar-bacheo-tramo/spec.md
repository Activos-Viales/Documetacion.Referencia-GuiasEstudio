# Feature Specification: Registrar un bacheo en un tramo existente

**Feature Branch**: `001-registrar-bacheo-tramo`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo."

> Los datos de los ejemplos (tramos, progresivas, áreas, personas) son ILUSTRATIVOS.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Registrar un bacheo en un tramo (Priority: P1)

Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, indicando su
progresiva y su área, para que quede en el inventario de ese tramo.

La persona de carga elige un tramo ya dado de alta, informa en qué progresiva está el bacheo
y cuántos metros cuadrados ocupa, y confirma. El sistema valida los datos contra el tramo y,
si son correctos, agrega el bacheo al inventario de ese tramo con la fecha y el autor de la
carga.

**Why this priority**: es el objetivo de la historia. Sin el alta del bacheo no hay inventario
que consultar; esta porción sola ya entrega valor.

**Independent Test**: con un tramo de prueba existente, se registra un bacheo con progresiva y
área válidas y se verifica que el bacheo queda asociado a ese tramo con los datos informados,
la fecha y el autor.

**Acceptance Scenarios**:

1. **Dado** el tramo «T-001» que va de la progresiva 10+000 a la 15+000, **cuando** la persona
   de carga registra un bacheo en la progresiva 12+350 con un área de 4,50 m², **entonces** el
   bacheo queda en el inventario de «T-001» con esa progresiva y esa área.
2. **Dado** el tramo «T-001» (10+000 a 15+000), **cuando** la persona de carga registra un
   bacheo exactamente en la progresiva 10+000 o en la 15+000, **entonces** el bacheo se acepta,
   porque los extremos pertenecen al tramo.
3. **Dado** el tramo «T-001» (10+000 a 15+000), **cuando** la persona de carga registra un
   bacheo en la progresiva 16+200, **entonces** el sistema rechaza el registro, indica que la
   progresiva está fuera del tramo (muestra el rango válido) y no agrega nada al inventario.
4. **Dado** un tramo existente, **cuando** la persona de carga registra un bacheo con área 0
   o negativa, **entonces** el sistema rechaza el registro indicando que el área debe ser
   mayor que cero y no agrega nada al inventario.
5. **Dado** que no existe ningún tramo con el identificador indicado, **cuando** la persona de
   carga intenta registrar un bacheo sobre él, **entonces** el sistema rechaza el registro
   indicando que el tramo no existe.
6. **Dado** un registro de bacheo aceptado, **cuando** se lo consulta, **entonces** tiene como
   fecha de carga la del servidor en el momento del registro y como autor la persona
   autenticada que lo cargó, aunque quien llama haya enviado otra fecha u otro autor.
7. **Dado** una solicitud de registro sin progresiva o sin área, **cuando** se la envía,
   **entonces** el sistema la rechaza indicando qué dato falta.

---

### User Story 2 - Consultar el inventario de bacheos de un tramo (Priority: P2)

Como persona de carga, quiero ver los bacheos registrados en un tramo para comprobar que el que
cargué quedó en su inventario.

**Why this priority**: permite verificar el resultado de la historia 1 («que quede en el
inventario») y detectar cargas duplicadas, pero no agrega datos nuevos.

**Independent Test**: con un tramo que tiene bacheos cargados, se consulta su inventario y se
verifica que aparecen todos, con su progresiva, su área, su fecha y su autor.

**Acceptance Scenarios**:

1. **Dado** el tramo «T-001» con bacheos en las progresivas 14+100 y 12+350, **cuando** se
   consulta su inventario, **entonces** se ven los dos bacheos ordenados por progresiva
   (12+350 primero), cada uno con su área, su fecha de carga y su autor.
2. **Dado** un tramo existente sin bacheos, **cuando** se consulta su inventario,
   **entonces** se informa que el tramo no tiene bacheos registrados (lista vacía, no error).
3. **Dado** dos tramos con bacheos, **cuando** se consulta el inventario de uno, **entonces**
   no aparecen los bacheos del otro.

---

### Edge Cases

- Progresiva con más precisión que el metro (por ejemplo 12+350,4): se rechaza; la progresiva
  se informa en metros enteros.
- Progresiva mal escrita (por ejemplo «12350» sin el «+», o «12+1500»): se rechaza indicando el
  formato esperado `km+mmm`.
- Área con más de dos decimales: se rechaza; el área se informa con hasta dos decimales.
- Dos bacheos en la misma progresiva del mismo tramo: se aceptan los dos (pueden ser bacheos
  distintos, por ejemplo en carriles diferentes); el inventario muestra ambos.
- Quien llama no está autenticado: se rechaza el registro; no puede haber escritura sin autor.
- Dos personas registran bacheos en el mismo tramo al mismo tiempo: se registran los dos, cada
  uno con su autor.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema DEBE permitir registrar un bacheo asociado a un tramo existente,
  con una progresiva y un área.
- **FR-002**: El sistema DEBE rechazar el registro si el tramo indicado no existe.
- **FR-003**: El sistema DEBE aceptar la progresiva sólo si está dentro del rango del tramo,
  extremos incluidos (progresiva inicial ≤ progresiva del bacheo ≤ progresiva final).
- **FR-004**: El sistema DEBE aceptar la progresiva en el formato `km+mmm` (kilómetros, «+»,
  tres dígitos de metros), con precisión de un metro, y rechazar cualquier otro formato.
- **FR-005**: El sistema DEBE aceptar el área sólo si es mayor que cero, expresada en metros
  cuadrados con hasta dos decimales.
- **FR-006**: El sistema DEBE rechazar el registro si falta la progresiva o el área.
- **FR-007**: Ante un rechazo, el sistema DEBE informar el motivo de cada dato inválido (y, en
  el caso de la progresiva fuera del tramo, el rango válido) y no DEBE agregar nada al inventario.
- **FR-008**: Todo bacheo registrado DEBE guardar la fecha de carga (reloj del servidor) y el
  autor (identidad autenticada), ignorando los valores que informe quien llama.
- **FR-009**: El sistema DEBE permitir más de un bacheo en la misma progresiva de un tramo.
- **FR-010**: El sistema DEBE permitir consultar los bacheos de un tramo, ordenados por
  progresiva, mostrando progresiva, área, fecha de carga y autor de cada uno.
- **FR-011**: Las mismas validaciones DEBEN aplicarse igual sea cual sea el medio por el que se
  registra el bacheo (pantalla u otro cliente).

### Key Entities

- **Tramo**: segmento de la red vial ya dado de alta, identificado de forma única y delimitado
  por una progresiva inicial y una progresiva final. Esta funcionalidad sólo lo lee.
- **Bacheo**: reparación puntual registrada sobre un tramo. Atributos: tramo al que pertenece,
  progresiva (en metros desde el origen, mostrada como `km+mmm`), área en m², fecha de carga y
  autor. Un tramo tiene cero o más bacheos; cada bacheo pertenece a exactamente un tramo.
- **Inventario del tramo**: el conjunto de bacheos registrados sobre un tramo.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Una persona de carga registra un bacheo válido en menos de 1 minuto desde que
  elige el tramo.
- **SC-002**: El 100 % de los bacheos con progresiva fuera del tramo, área no positiva o tramo
  inexistente se rechazan y ninguno aparece en el inventario.
- **SC-003**: El 100 % de los bacheos aceptados aparecen en el inventario de su tramo, y sólo
  en ese, inmediatamente después del registro.
- **SC-004**: El 100 % de los bacheos registrados tienen fecha de carga y autor asignados por
  el sistema, nunca los enviados por quien llama.
- **SC-005**: En la primera prueba con usuarios, al menos 9 de cada 10 personas de carga
  registran un bacheo correcto en el primer intento sin ayuda.

## Assumptions

- **Dependencia**: el alta de tramos (con su identificador y sus progresivas inicial y final)
  se especifica e implementa por separado y antes que esta funcionalidad; hoy el repositorio
  sólo tiene el esqueleto de capas.
- La progresiva se mide en metros desde el origen de la ruta y se presenta como `km+mmm`; un
  tramo cubre un rango continuo de progresivas, con la inicial menor que la final.
- La progresiva identifica un punto, no un intervalo: el bacheo no se ubica por progresiva
  inicial y final.
- Esta funcionalidad no exige ubicar el bacheo con coordenadas geográficas; si hiciera falta
  ubicarlo sobre la geometría del tramo, se deriva de la progresiva en otra funcionalidad.
- No se controla que el área sea coherente con las dimensiones del tramo (no hay tope máximo
  de área en esta versión).
- Quedan fuera de alcance la modificación y la baja de bacheos, la fecha de ejecución de la
  obra, el carril, el tipo de material y las fotos; se especificarán aparte si se necesitan.
- «Persona de carga» es cualquier usuario autenticado con permiso de escritura; esta
  funcionalidad no define roles nuevos.
- Se siguen los principios de la constitución: la regla vive en el centro, se expone en la
  API antes que en la pantalla y la escritura registra fecha y autor desde el servidor.
