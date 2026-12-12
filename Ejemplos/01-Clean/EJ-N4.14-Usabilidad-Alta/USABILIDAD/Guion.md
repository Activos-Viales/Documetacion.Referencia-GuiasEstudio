# Guion de la prueba de usabilidad · El alta de un tramo

Una prueba de **una tarea** con **un usuario de carga**: ¿completa el alta de un tramo sin ayuda? La conduce un practicante y la observa otro. El resultado va en [`Registro.md`](Registro.md), una planilla por sesión.

**Qué mide:** la tasa de éxito de la tarea, la proporción de participantes que la completan sin ayuda. Con un participante, es 0 o 1: dice si esta persona pudo, no cuántas podrían. **Qué no mide:** si la pantalla «gusta», ni lo que opina quien la construyó.

## 1. Antes de la sesión

- **El panel y la API corren** sobre la base sembrada con el conjunto de ejemplo del caso (ILUSTRATIVO), como dice `README.md`. Se abre `/tramos` en el navegador, no `/tramos/nuevo`: encontrar el alta es parte de la tarea.
- **Se prueba que la tarea se puede hacer** con el código de la consigna: si `RN99990040` ya está cargado por un ensayo anterior, se para la API, se vuelve a sembrar y se arranca de nuevo.
- **Roles.** Quien **conduce** lee la consigna, responde sólo lo que este guion permite y decide cuándo termina la tarea. Quien **observa** no habla: anota en el registro lo que la persona hace, dice y duda, con la hora.
- **El participante** es una persona de carga (o alguien que hace ese trabajo) que no vio esta pantalla. No se anota su nombre ni ningún dato personal: es «P1», «P2»…

## 2. Lo que se le dice al participante (leído, igual para todos)

> Gracias por venir. Vamos a probar una pantalla del panel, no a vos: si algo no sale, es un problema de la pantalla y es lo que queremos encontrar. Te voy a dar una tarea; hacela como lo harías en tu trabajo. Si podés, contá en voz alta lo que vas pensando. No te puedo ayudar mientras la hacés; si querés dejarla, decilo y está bien.

## 3. La tarea (leída y entregada en papel)

> Llegó el alta de un tramo nuevo de la ruta RN9999: el tramo RN99990040, pavimentado, que va del kilómetro 20 al 31,5. Cargalo en el panel. Avisá cuando creas que terminaste.

Los datos son los de la historia HC-2 del caso (ILUSTRATIVOS). La consigna no nombra botones ni menús.

## 4. Durante la tarea

- **Quien conduce no ayuda.** A una pregunta responde: «¿Qué harías si yo no estuviera?». Si la persona sigue trabada **dos minutos** sin avanzar, o pide ayuda dos veces (los dos umbrales son una decisión de este guion, no de una norma: se fijan antes y valen igual para todos), quien conduce ayuda con lo mínimo y se anota **«con ayuda»**, con lo que se dijo.
- **Quien observa anota,** con la hora: dónde busca el alta, qué campo duda, qué mensaje lee, qué hace después de un rechazo, cuándo dice que terminó.
- **Si aparece un rechazo** (por ejemplo, un dato mal tipeado), no se interviene: cómo se recupera es parte de lo que se observa.
- **El tiempo en tarea** se toma desde que termina de leerse la consigna hasta que la persona dice que terminó (opcional: sirve para comparar con otra versión, no para juzgar esta).

## 5. Qué cuenta como resultado

| Resultado | Cuándo |
| --- | --- |
| **Completó sin ayuda** | La pantalla muestra «Tramo RN99990040 guardado.» con los datos de la consigna, y nadie la ayudó |
| **Completó con ayuda** | Lo guardó, pero quien conduce intervino (§4) |
| **No completó** | Lo dejó, se agotó el tiempo (diez minutos), o dijo que terminó sin haberlo guardado, o guardó otros datos |

Sólo «completó sin ayuda» suma a la tasa de éxito. Que el tramo quede bien guardado se mira en la pantalla de éxito (los datos los publica la API) o en `/tramos`.

## 6. Al terminar

- Una sola pregunta abierta: «¿Hubo algo que te costó o te sorprendió?». Se anota tal cual.
- El cuestionario SUS es **opcional**: mide la satisfacción percibida y sirve para comparar mediciones, no da un valor absoluto. Si se usa, va aparte, con su fuente.
- Quien observa pasa los hallazgos a `Registro.md` el mismo día: qué pasó, en qué pantalla, y la heurística que toca (ver [`Revision-Heuristica.md`](Revision-Heuristica.md)), sin proponer todavía el arreglo.

## 7. Lo que esta prueba no es

No es la revisión heurística: ahí un especialista mira la pantalla contra una lista, sin participantes. No es una prueba automática: las pruebas de `tests/` dicen si la pantalla hace lo que el flujo pide; esta dice si una persona la puede usar.
