# Alta de un bacheo sobre un tramo que ya existe

<!-- El pedido, escrito con los campos de requerimiento.yml: un apartado por campo, con su rótulo.
     Los datos son ILUSTRATIVOS: el conjunto de ejemplo del caso de estudio. Las personas son inventadas. -->

### Problema

La persona de carga tiene que registrar en el inventario los bacheos (daños de pavimento) de cada tramo. Hoy el sistema guarda los tramos, pero no tiene dónde anotar un bacheo: no queda registrado en qué tramo está, en qué progresiva ni qué área tiene. Quien consulta tampoco puede saber qué bacheos tiene un tramo.

### Casos de uso

1. La persona de carga registra un bacheo sobre un tramo que ya existe, con su progresiva (en km) y su área (en m²).
2. La persona de carga intenta registrar un bacheo con una progresiva que cae fuera del tramo, y el sistema lo rechaza.
3. La persona de carga intenta registrar un bacheo con un área de cero o negativa, y el sistema lo rechaza.
4. La persona de carga intenta registrar un bacheo sobre un tramo que no existe, y el sistema lo rechaza.

### Criterios de aceptación

- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

### Clase de pedido (propuesta)

Cambio de intención: algo nuevo, o un cambio de lo acordado

### De dónde sale

Lo necesita la persona de carga de planeamiento. Lo relevó Carla, del equipo, en la reunión de relevamiento con planeamiento. Es la historia HC-5 del caso de estudio.

### Contexto

Depende del alta de tramo (`#12`): el bacheo se cuelga de un tramo que ya existe. Queda afuera de este pedido corregir el área de un bacheo y marcarlo reparado: es otro pedido (la historia HC-6).
