# SALIDA · EJ-N8.7

**Fecha:** 2026-12-09. **Herramientas:** Spec Kit 1.4.9 (el repo de EJ-N8.6); Claude Code 2.1.310, modelo `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`). Las respuestas del practicante (`respuestas-clarify.md`, ILUSTRATIVO) se escribieron antes de la sesión.

## 1. La consigna (literal)

```text
/speckit-clarify Sin interfaz interactiva: no puedo contestarte en vivo. Las respuestas del practicante, escritas antes de esta sesión, están abajo, entre las líneas «---». Para cada pregunta que te hagas, tomá la respuesta de ese texto y registrala en la spec como pide el comando. Si un supuesto de la spec contradice esas respuestas, tratalo como una pregunta más y aplicá la respuesta. Si una pregunta no tiene respuesta en el texto, no la contestes vos: dejala como pendiente en el informe final.
---
# Respuestas del practicante para clarify (ILUSTRATIVO)

Escritas antes de correr /speckit-clarify, sin ver sus preguntas. Salen de la hoja de requisitos del caso (la historia del alta del tramo, el diccionario v1, el catálogo de superficie y la matriz de permisos). Los datos son inventados.

1. **Código del tramo.** Exactamente 10 caracteres: los 6 primeros son el código de su ruta y los 4 últimos, dígitos de orden. El código de ruta es `RN`, `RH` o `RI` seguido de cuatro dígitos. Antes de validar se quitan los espacios del principio y del final y se pasa a mayúsculas (`rn99990040` se acepta y se guarda `RN99990040`). Ejemplo válido: `RN99990040`; inválidos: `RX12`, `RN9999004` (9 caracteres).
2. **La ruta.** No se carga aparte: son los 6 primeros caracteres del código, y tiene que existir. Si no existe (por ejemplo, `RN12340010`), el alta se rechaza como una regla más, igual que el código repetido.
3. **Código repetido.** No se puede repetir en todo el sistema. Si ya existe, el alta se rechaza y el mensaje dice que el código ya existe.
4. **Superficie.** Un valor del catálogo: `Pavimentada` o `NoPavimentada`, con esa palabra exacta (sin pasarla a mayúsculas ni recortarla). Otro valor se rechaza sin guardar nada.
5. **Progresivas.** En kilómetros, con hasta tres decimales (resolución de un metro). La de origen no puede ser negativa; la de destino tiene que ser mayor que la de origen (igual o menor se rechaza). La longitud no se carga: es destino menos origen.
6. **Que se superpongan tramos de la misma ruta** no se controla en esta versión.
7. **Quién puede.** Sólo el usuario de carga. Uno de consulta recibe «sin permiso» (403) y uno sin identificar, «no identificado» (401). El panel pasa por la API, así que vale igual para los dos.
8. **Respuestas de la API.** Alta correcta: 201. Pedido mal formado o sin un dato obligatorio: 400. Una regla del alta que no se cumple (código repetido, ruta que no existe, progresivas): 422. En ningún rechazo se guarda nada.
9. **Fecha y autor.** Los pone el servidor al guardar: la fecha y hora, y el nombre de la cuenta que hizo el alta. Nunca salen del cuerpo del pedido.
10. **Qué se ve después del alta.** El tramo se puede consultar con su código, ruta, superficie, progresivas y longitud.
11. **Fuera de alcance.** Geometría, baja, modificación, bacheos y el alta desde QGIS.
12. **Pruebas.** Una o más pruebas por criterio de aceptación: unitarias para las reglas del tramo y del alta, y de integración contra PostgreSQL con PostGIS real para lo que se guarda (código único, ruta que existe). Cada prueba nombra el criterio que cubre.
---
```

## 2. La sesión

Salida del agente pasada a texto; resultados recortados a 300 caracteres; rutas relativas al repo.

```text
modelo informado: claude-opus-5-5; modelos usados: claude-opus-5-5; Claude Code 2.1.310; turnos 12; duración 141 s; permiso acceptEdits
[herramienta Bash] ls .specify; cat .specify/extensions.yml 2>/dev/null; .specify/scripts/bash/check-prerequisites.sh --json --paths-only
  [resultado] feature.json ⏎ init-options.json ⏎ integration.json ⏎ integrations ⏎ memory ⏎ scripts ⏎ templates ⏎ workflows ⏎ {"REPO_ROOT":".","BRANCH":"001-alta-tramo","FEATURE_DIR":"./…
[agente] No extensions.yml, so no hooks.
[herramienta Read] specs/001-alta-tramo/spec.md
  [resultado] 1	# Feature Specification: Alta de tramo de ruta ⏎ 2	 ⏎ 3	**Feature Branch**: `001-alta-tramo` ⏎ 4	 ⏎ 5	**Created**: 2026-12-09 ⏎ 6	 ⏎ 7	**Status**: Draft ⏎ 8	 ⏎ 9	**Input**: User description: "Como persona de carga, quiero dar de alta un tramo de una ruta con su código, su superficie y sus progresi…
[herramienta Read] .specify/memory/constitution.md
  [resultado] 1	<!-- ⏎ 2	Informe de impacto de sincronización (borrador para revisión; se quita antes del commit) ⏎ 3	- Versión: (plantilla sin completar) → 1.0.0 ⏎ 4	- Principios: los cinco marcadores de la plantilla se reemplazan por nueve principios: ⏎ 5	  I. Código abierto sin excepciones ⏎ 6	  II. C# sobre .…
[herramienta Bash] ls -R specs; cat specs/001-alta-tramo/checklists/requirements.md 2>/dev/null
  [resultado] specs: ⏎ 001-alta-tramo ⏎  ⏎ specs/001-alta-tramo: ⏎ checklists ⏎ spec.md ⏎  ⏎ specs/001-alta-tramo/checklists: ⏎ requirements.md ⏎ # Specification Quality Checklist: Alta de tramo de ruta ⏎  ⏎ **Purpose**: Validate specification completeness and quality before proceeding to planning ⏎ **Created**: …
[herramienta Write] specs/001-alta-tramo/spec.md
  [resultado] The file specs/001-alta-tramo/spec.md has been updated successfully. (file state is current in your context — no need to Read it back)
[herramienta Bash] cd specs/001-alta-tramo/checklists && sed -i \
 -e 's/^- \[x\] No implementation details (languages, frameworks, APIs)$/- [ ] No implementation details (languages, frameworks, APIs)/' \
 -e 's/^- \[x\] Requirements are testable and unambiguous$/- [ ] Requirements are testable and unambiguous/' \
 -e 's/^- \[x\] No implementation details leak into specification$/- [ ] No implementation details leak into specification/' requirements.md && git diff --stat && grep -c '\- \[x\]' requirements.md
  [resultado ERROR] This command changes directory before running a version-control command, which can pick up untrusted hooks or repository configuration from the target directory. Approve only if you trust it.
[herramienta Bash] F=specs/001-alta-tramo/checklists/requirements.md; sed -i \
 -e 's/^- \[x\] No implementation details (languages, frameworks, APIs)$/- [ ] No implementation details (languages, frameworks, APIs)/' \
 -e 's/^- \[x\] Requirements are testable and unambiguous$/- [ ] Requirements are testable and unambiguous/' \
 -e 's/^- \[x\] No implementation details leak into specification$/- [ ] No implementation details leak into specification/' "$F" && grep -c '^- \[x\]' "$F"; grep '^- \[ \]' "$F"
  [resultado ERROR] sed command requires approval (contains potentially dangerous operations)
[agente] Uso Edit en su lugar.
[herramienta Read] specs/001-alta-tramo/checklists/requirements.md
  [resultado] 1	# Specification Quality Checklist: Alta de tramo de ruta ⏎ 2	 ⏎ 3	**Purpose**: Validate specification completeness and quality before proceeding to planning ⏎ 4	**Created**: 2026-12-09 ⏎ 5	**Feature**: [spec.md](../spec.md) ⏎ 6	 ⏎ 7	## Content Quality ⏎ 8	 ⏎ 9	- [x] No implementation details (lang…
[herramienta Edit] specs/001-alta-tramo/checklists/requirements.md
  [resultado] The file specs/001-alta-tramo/checklists/requirements.md has been updated successfully.
[herramienta Edit] specs/001-alta-tramo/checklists/requirements.md
  [resultado] The file specs/001-alta-tramo/checklists/requirements.md has been updated successfully.
[herramienta Edit] specs/001-alta-tramo/checklists/requirements.md
  [resultado] The file specs/001-alta-tramo/checklists/requirements.md has been updated successfully.
[agente] Terminé la aclaración. Contesté 5 preguntas, que es el máximo del comando, todas con tus respuestas. Las respuestas 3, 9 y 12 ya coincidían con la spec, así que no hizo falta preguntarlas. Quedan pendientes tres preguntas que tus respuestas no contestan, una diferencia con tu respuesta 10 que no resolví y la respuesta 11 sin cargar. No hice commit.

**Spec actualizada:** `specs/001-alta-tramo/spec.md`

## Preguntas que apliqué
1. **Código y ruta** (respuestas 1 y 2): el código tiene ahora exactamente 10 caracteres, con el formato `RN|RH|RI` seguido de 8 dígitos. La ruta se saca de los 6 primeros caracteres y tiene que existir. Antes la spec admitía de 1 a 20 caracteres y la ruta se cargaba aparte, sin catálogo. Cambié los ejemplos a `RN99990040`, `RN9999` y `RN12340010`.
2. **Superficie** (respuesta 4): sólo `Pavimentada` o `NoPavimentada`, comparadas exactamente como están escritas. Reemplaza la lista de asfalto, hormigón, adoquín, ripio y tierra.
3. **Superposición** (respuesta 6): ya no se controla. Quité los dos escenarios de superposición y el requisito correspondiente, y ajusté la lista de reglas, las pruebas y los criterios de éxito.
4. **Permisos** (respuesta 7): agregué FR-017 y los escenarios CA-1.4 (403) y CA-1.5 (401).
5. **Respuestas de la API** (respuesta 8): agregué FR-018 (201, 400 y 422) y puse esos códigos en los escenarios donde tu respuesta los define.

Renumeré los escenarios de la historia 2 (ahora van de CA-2.1 a CA-2.11). Como todavía no hay plan ni tareas, no rompe ninguna referencia.

**Secciones que cambié:** Clarifications (nueva), las historias 1, 2 y 3, Edge Cases, Functional Requirements, Key Entities, Success Criteria y Assumptions.

## Pendientes: tus respuestas no los resuelven
- **El código de respuesta en dos rechazos.** No está definido si un código con formato inválido (`RX12`) o una superficie fuera del catálogo devuelve 400 o 422. La respuesta 8 sólo nombra la falta de un dato obligatorio (400) y el código repetido, la ruta inexistente y las progresivas (422). Lo dejé sin código en CA-2.2 y CA-2.3.
- **Un rechazo con motivos de las dos clases.** CA-2.7 pide informar todos los motivos juntos. Falta definir qué código se devuelve cuando un mismo pedido tiene un problema de 400 y otro de 422.
- **La consulta de tramos por ruta.** La historia 3 (CA-3.3 y CA-3.4) la incluye, pero tus respuestas no la confirman ni la sacan del alcance. La dejé como estaba.

## Diferencia con tu respuesta 10, sin resolver
- **Qué devuelve la consulta.** La respuesta 10 pide que la consulta muestre código, ruta, superficie, progresivas y longitud. CA-3.1 todavía devuelve fecha de alta y autor, que tu respuesta no nombra, y no incluye la longitud (destino menos origen, de la respuesta 5). No lo corregí: hay que decidir si la fecha y el autor siguen en la consulta y agregar la longitud.

## Respuesta que no cargué en la spec
- **Fuera de alcance** (respuesta 11): sólo figuran la geometría, la modificación y la baja. Faltan bacheos y el alta desde QGIS.

## Checklist de calidad de la spec: 16/16 → 13/16 ítems aprobados
Ningún ítem pasó de fallar a aprobado. Desmarqué tres:
- **«No implementation details (languages, frameworks, APIs)»** y **«No implementation details leak into specification»**: la spec ahora nombra los códigos 201, 400, 401, 403 y 422. Lo pediste vos, pero la nota de excepción del checklist sólo cubre PostGIS.
- **«Requirements are testable and unambiguous»**: por el código de respuesta sin definir en los dos rechazos de arriba.

## Cobertura
| Categoría | Estado |
|---|---|
| Alcance y comportamiento | Resuelto (falta cargar bacheos y QGIS como fuera de alcance) |
| Roles | Resuelto |
| Modelo de datos y unicidad | Resuelto (la longitud quedó afuera) |
| Flujos y estados de error | Parcial (los pendientes de 400 o 422) |
| Seguridad (autenticación y permisos) | Resuelto |
| Rendimiento, escala, observabilidad | Clara (impacto bajo; con lo que hay alcanza) |
| Integraciones y protocolo | Resuelto |
| Casos límite y concurrencia | Resuelto |
| Restricciones técnicas | Clara (las fija la constitución) |
| Terminología | Resuelto |
| Criterios de aceptación y terminado | Clara |
| Placeholders y TODO | Clara |

No hay `.specify/extensions.yml`, así que no corrió ningún hook.

**Siguiente paso:** te recomiendo correr `/speckit-clarify` otra vez con respuestas para los pendientes, la consulta y el fuera de alcance antes de `/speckit-plan`. Si no, el código 400 o 422 en el formato de código y la superficie queda para decidir durante el plan.
```

## 3. Lo que cambió

En el repositorio de trabajo, cada paso quedó en su commit. Las órdenes, desde la raíz del repo (los mensajes son ILUSTRATIVOS):

```bash
git add -A && git commit -m "SK-2: spec del alta de tramo"   # después de /speckit-specify (EJ-N8.6)
git add -A && git commit -m "SK-3: clarify"                   # después de /speckit-clarify (este ejemplo)
git diff --stat HEAD~1 HEAD
```

Comprobación del 2026-12-09, 20:33: en un repositorio nuevo, un commit con el árbol de EJ-N8.6 y otro con el de esta carpeta, los dos sin `README.md` ni `SALIDA.md` (y sin `version-mala/` ni `respuestas-clarify.md`), dan la misma salida:

```text
$ git diff --stat HEAD~1 HEAD
 specs/001-alta-tramo/checklists/requirements.md |   6 +-
 specs/001-alta-tramo/spec.md                    | 194 +++++++++++++-----------
 2 files changed, 108 insertions(+), 92 deletions(-)
```

La sección que agregó clarify, literal (`specs/001-alta-tramo/spec.md`):

```markdown
## Clarifications

### Session 2026-12-09

- Q: ¿Qué formato tiene el código del tramo y cómo se relaciona con la ruta a la que pertenece? → A: Exactamente 10 caracteres: los 6 primeros son el código de la ruta (`RN`, `RH` o `RI` seguido de cuatro dígitos) y los 4 últimos, dígitos de orden. Antes de validar se quitan los espacios del principio y del final y se pasa a mayúsculas. La ruta no se carga aparte: se toma del código y tiene que existir; si no existe, el alta se rechaza como una regla más, igual que el código repetido.
- Q: ¿Qué valores de superficie se admiten y cómo se comparan con lo que se carga? → A: Sólo `Pavimentada` o `NoPavimentada`, con esa palabra exacta (sin pasarla a mayúsculas ni recortarla); cualquier otro valor se rechaza sin guardar nada.
- Q: ¿Se controla que dos tramos de la misma ruta superpongan sus progresivas? → A: No, en esta versión no se controla.
- Q: ¿Quién puede dar de alta un tramo y qué recibe quien no puede? → A: Sólo el usuario de carga. Un usuario de consulta recibe «sin permiso» (403) y uno sin identificar, «no identificado» (401). El panel pasa por la API, así que vale igual para los dos.
- Q: ¿Qué respuesta devuelve la API según el resultado del alta? → A: Alta correcta: 201. Pedido mal formado o sin un dato obligatorio: 400. Una regla del alta que no se cumple (código repetido, ruta que no existe, progresivas): 422. En ningún rechazo se guarda nada.

```

**Lo que se ve:**
- Las cinco preguntas salen de los supuestos que el agente había completado en SK-2, más los permisos y las respuestas de la API.
- `[NEEDS CLARIFICATION]` sigue en 0, como antes: la spec no marcaba lo que había supuesto.
- La lista de control de la spec bajó de 16 a 13 ítems aprobados: aclarar no la mejora sola.
- Quedan abiertos, según el informe del agente: el código de respuesta (400 o 422) de un código mal formado y de una superficie fuera del catálogo; qué código va cuando un pedido tiene problemas de las dos clases; si la consulta por ruta entra en esta funcionalidad; qué devuelve la consulta (la respuesta 10 frente a CA-3.1); y la respuesta 11 (fuera de alcance), que no cargó entera.
