# El alta acepta un tramo que termina donde empieza

<!-- Issue #31. ILUSTRATIVO: el pedido es inventado, para tener un defecto que clasificar.
     No describe el comportamiento de ningún ejemplo de las guías: nadie corrió esta carga. -->

### Problema

Al dar de alta un tramo, el sistema aceptó uno con la progresiva de destino igual a la de origen. El tramo quedó registrado con 0 km de largo y aparece en la lista de tramos de su ruta. La persona de carga se había equivocado al escribir el destino, y esperaba que el sistema se lo rechazara.

### Casos de uso

1. La persona de carga da de alta el tramo `RN99990040`, pavimentado, de 20 a 20 km. Hoy queda registrado. Tendría que rechazarse.

### Criterios de aceptación

- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.

### Clase de pedido (propuesta)

Defecto: el sistema no hace lo que se acordó

### De dónde sale

Lo encontró la persona de carga de planeamiento, al probar el alta de tramo ya entregada. Lo anotó Carla, del equipo, con los datos que ella le dio.

### Contexto

El criterio es el cuarto de la historia HC-2 del caso de estudio, la del alta de tramo (`#12`, entregado). Para reproducirlo: entrar con un usuario de carga y dar de alta el tramo `RN99990040`, con superficie pavimentada, origen 20 y destino 20.
