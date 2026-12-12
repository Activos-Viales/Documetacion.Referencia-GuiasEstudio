# Lo acordado, el día en que llegan los tres pedidos

<!-- ILUSTRATIVO. Las historias y sus criterios son los del caso de estudio (su sección 3.2), copiados como están, sin sus enlaces.
     El estado del trabajo, las personas y los números de issue son inventados. -->

## Estado del trabajo

- `#12` · Alta y consulta de un tramo con su superficie (historias HC-2 y HC-3) · dueña: Ana · **entregado:** su PR se fusionó y el issue está cerrado.
- `#15` · Alta de un bacheo sobre un tramo que ya existe (historia HC-5) · dueño: Bruno · **en curso:** la spec está escrita y validada; el PR todavía no se abrió.
- En la lista aprobada, sin issue todavía: HC-6, modificar un bacheo.

## HC-2 · Dar de alta un tramo con su superficie (entregado, `#12`)

- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

## HC-5 · Dar de alta un bacheo sobre un tramo (en curso, `#15`)

- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

## Alcance

- El caso construye la red (zonas, rutas y tramos) y el inventario, que empieza por el bacheo, con dos niveles de usuario: consulta y carga.
- Priorizar queda como contexto de dominio, porque «el Plan acota el proyecto a la red vial y el inventario» (Marco de referencia, sección 2).
- El analista de priorización está previsto «sin funciones propias»; el compromiso no lo construye (Marco de referencia, sección 4).
