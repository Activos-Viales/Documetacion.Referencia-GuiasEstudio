# Datos del caso para las historias

Todo lo de este archivo es ILUSTRATIVO: es el conjunto de ejemplo de las guías, no datos del organismo.

## Los actores

| Actor | Nivel | Qué puede hacer |
| --- | --- | --- |
| Persona de consulta | 1 | Consultar zonas, rutas, tramos y bacheos |
| Persona de carga | 2 | Lo del nivel 1, y dar de alta y modificar tramos y bacheos |

Crear, cambiar o borrar una zona o una ruta no existe en esta versión, para ningún nivel.

## El conjunto de ejemplo

| Dato | Valores |
| --- | --- |
| Zonas | 1 «Zona Norte»; 2 «Zona Sur» |
| Rutas | `RN9999` «Ruta de ejemplo», zona 1; `RN9998` «Ruta del puerto», zona 1; `RH0001` «Ruta del sur», zona 2 |
| Tramos | `RN99990020`, pavimentada, de 0 a 12,5 km; `RN99990030`, no pavimentada, de 12,5 a 20 km |
| Bacheo | Sobre `RN99990020`, en el km 3,25, de 1,80 m², detectado |

## Las reglas que pueden rechazar un pedido

**Ruta.** Código de 6 caracteres: `RN`, `RH` o `RI` y cuatro dígitos (`RN9999` sí; `RP9999` y `RN999`, no).

**Tramo.**
- Código de 10 caracteres: los 6 primeros son el código de su ruta, que tiene que existir, y los 4 últimos, dígitos de orden (`RN99990020` sí; `RX12`, no). No se repite.
- Superficie: `Pavimentada` o `NoPavimentada`.
- Progresiva de origen: no negativa. Progresiva de destino: mayor que la de origen. En km.

**Bacheo.**
- El tramo tiene que existir.
- Progresiva: entre la de origen y la de destino del tramo, las dos incluidas.
- Área: mayor que cero, en m².
- Estado: nace `Detectado`; después puede pasar a `Reparado`, una sola vez.
