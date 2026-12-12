# Respuestas del practicante para la 2.ª vuelta de clarify (ILUSTRATIVO)

Escritas después de leer el informe de la 1.ª vuelta y antes de correr la 2.ª. Corrigen la respuesta 10 de la 1.ª vuelta, que contradecía la constitución, y contestan lo que quedó pendiente. Los datos son inventados.

1. **Fecha y autor (corrige la respuesta 10).** Manda la constitución (principio VII): el bacheo guarda la fecha y hora del alta y de la última modificación, y el nombre de la cuenta que hizo cada una, como el tramo. Los pone el servidor al guardar; nunca salen del cuerpo del pedido, y un autor que venga en el cuerpo no cuenta. La consulta los muestra sólo a un usuario identificado (en esta API, todo usuario que consulta lo está). No se guardan los valores anteriores.
2. **Corregir el área de un bacheo reparado** (CA-4.5, FR-009). Se acepta, con la misma regla (mayor que cero). El estado no cambia.
3. **Fecha de la reparación en el campo.** No se informa: marcar reparado sólo cambia el estado, y la fecha que queda es la de la última modificación.
4. **SC-002** (tiempos de una persona en una pantalla). Se retira: en esta funcionalidad no hay pantalla.
5. **Máximo del área y decimales.** El área tiene hasta dos decimales; más decimales es un pedido mal formado (400). El máximo es el de la columna (9.999.999,99 m²).
