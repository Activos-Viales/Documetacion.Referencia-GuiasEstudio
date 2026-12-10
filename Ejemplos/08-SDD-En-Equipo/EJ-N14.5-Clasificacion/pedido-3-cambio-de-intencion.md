# Falta poder corregir un bacheo y marcarlo reparado

<!-- Issue #33. ILUSTRATIVO: el pedido es inventado. Sus criterios son los de la historia HC-6 del caso de estudio. -->

### Problema

Al leer la spec del alta de bacheo para validarla, la persona de carga preguntó cómo corrige un área que cargó mal y cómo anota que un bacheo ya se reparó. La spec no lo dice: con lo que está escrito, un bacheo queda para siempre como se cargó, y en el inventario todos figuran como detectados.

### Casos de uso

1. La persona de carga corrige el área de un bacheo ya cargado.
2. La persona de carga marca reparado un bacheo detectado.
3. La persona de carga intenta marcar reparado un bacheo que ya lo está, y el sistema lo rechaza.

### Criterios de aceptación

- Dado el bacheo del conjunto de ejemplo, cuando corrijo su área a 2,10 m², entonces la consulta muestra el área nueva.
- Dado un bacheo detectado, cuando lo marco reparado, entonces su estado pasa a reparado.
- Dado un bacheo ya reparado, cuando intento marcarlo reparado otra vez, entonces el sistema lo rechaza.

### Clase de pedido (propuesta)

Defecto: el sistema no hace lo que se acordó

### De dónde sale

Lo necesita la persona de carga de planeamiento, que lo ve como una falla: «si cargo mal el área, no la puedo corregir». Lo relevó Carla, del equipo, en la reunión donde se validó la spec del alta de bacheo. Es la historia HC-6 del caso de estudio.

### Contexto

El alta de bacheo (`#15`) está en curso: su spec está validada y su PR no se abrió. Este pedido usa el bacheo que esa spec crea.
