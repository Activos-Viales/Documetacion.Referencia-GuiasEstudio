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
