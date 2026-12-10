# Guion de la prueba de usabilidad breve · El alta de un tramo y de un bacheo

Una prueba de **una tarea** con **un usuario de carga**: ¿puede dar de alta un tramo y un bacheo sin ayuda? La tarea y el participante son los que fija el plan de la porción. Este guion sigue al de EJ-N4.14 ([`../../01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Guion.md`](../../01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Guion.md)), que evalúa sólo el alta del tramo: los roles, lo que se le dice al participante, la regla de la ayuda y lo que cuenta como resultado son los mismos, y no se repiten aquí. Lo que cambia es la tarea, que tiene dos partes, y dónde queda lo observado: en `sesiones.psv` y en el registro de defectos (`defectos.psv`).

## 1. Antes de la sesión

- **Los datos:** la base sembrada con el conjunto de ejemplo del caso (ILUSTRATIVO). El tramo `RN99990040` no tiene que existir.
- **La pantalla:** el panel abierto en su inicio, no en el alta: encontrar dónde se da de alta es parte de la tarea.
- **Hoy, dos paneles.** El alta del tramo está en el panel de EJ-N4.14 (`/tramos/nuevo`) y la del bacheo en el de EJ-N4.11 (`/bacheos/nuevo`): ningún paso de la cadena tiene las dos pantallas todavía. Hasta que la integración las junte, la sesión se hace en dos partes, cada una en su panel y sobre su base, y se anota así en `sesiones.psv`. En la segunda parte, el bacheo va en un tramo que ya existe en esa base (`RN99990020`, de 0 a 12,5 km).
- **Quién:** uno conduce, otro observa, y el participante es una persona de carga que no vio estas pantallas. Se anota como P1, nunca con su nombre.

## 2. La tarea (leída y entregada en papel)

> Llegó el alta de un tramo nuevo de la ruta RN9999: el tramo RN99990040, pavimentado, que va del kilómetro 20 al 31,5. Cargalo en el panel. Después, cargá un bacheo de 2,4 m² en el kilómetro 25 de ese tramo. Avisá cuando creas que terminaste.

Con dos paneles, la segunda frase dice «en el kilómetro 3,25 del tramo RN99990020», y se lee cuando termina la primera parte. Los datos son ILUSTRATIVOS, de las historias HC-2 y HC-5 del caso. La consigna no nombra botones ni menús.

## 3. Qué cuenta como resultado

Cada parte se anota con uno de los tres resultados del guion de EJ-N4.14: **sin ayuda**, **con ayuda** o **no completó**. La parte del bacheo se completa cuando la lista de bacheos muestra «Bacheo guardado en el tramo…» con los datos de la consigna.

**La tarea cuenta como completada sin ayuda sólo si sus dos partes lo fueron.** Un participante que carga el tramo solo y necesita ayuda con el bacheo no completó la tarea sin ayuda. La tasa se informa como «k de n», con el número de participantes al lado.

## 4. Durante y después

- Quien observa anota con la hora lo que la persona hace, dice y duda, como en EJ-N4.14 (su planilla `Registro.md` sirve para las notas de la sesión).
- **El mismo día,** cada tropiezo pasa a `defectos.psv` como una fila: qué se vio (no la solución), en qué pantalla, con qué pasos se vuelve a ver, su severidad y su traza. La traza es el criterio de aceptación que no se cumple, o, si no rompe ninguno, la heurística que toca (la numeración es la de la revisión heurística de EJ-N4.14).
- **No todo tropiezo es un defecto del producto.** Si el criterio se cumple y lo que falta es una ayuda nueva (por ejemplo, decir el rango antes de guardar), el defecto se rechaza con su motivo, y la mejora va a la pila del producto como una historia.
- Después se corre `src/EJ-N5.10.Registro`, que revisa el registro y arma el registro legible y el informe de usabilidad (ver `README.md`).

## 5. Lo que esta prueba no es

No es un guion automático: una prueba de punta a punta dice si el flujo hace lo que pide el criterio, y esta, si una persona lo puede usar. No es la prueba exploratoria del Plan de Trabajo, un programa mínimo en una rama que no se integra, para reducir un riesgo. Y con un participante no da una tasa de la población: dice lo que le pasó a esa persona.
