# El enunciado común: el asistente de inspección

Todos los ejemplos de la guía 4 que construyen o organizan un agente resuelven este mismo enunciado. Así se puede comparar dónde pone cada marco cada pieza. Los datos son ILUSTRATIVOS: son el conjunto de ejemplo de las guías, no datos del organismo.

## Los datos

El asistente trabaja sobre `datos/inventario.json`: dos tramos y cuatro bacheos.

| Tramo | Superficie | Desde | Hasta |
| --- | --- | --- | --- |
| `RN99990020` | Pavimentada | km 0 | km 12,5 |
| `RN99990030` | NoPavimentada | km 12,5 | km 20 |

| Tramo | Progresiva | Área | Estado |
| --- | --- | --- | --- |
| `RN99990020` | km 3,25 | 1,80 m² | Detectado |
| `RN99990020` | km 7,4 | 0,95 m² | Detectado |
| `RN99990020` | km 9,1 | 2,30 m² | Reparado |
| `RN99990030` | km 15 | 1,10 m² | Detectado |

Cada bacheo guarda además su identificador (`id`, un GUID), la fecha de alta (`fechaAlta`, ISO 8601) y quién lo cargó (`autorAlta`). Las reglas son las del diccionario del caso: la progresiva tiene que estar dentro del tramo, el área es mayor que cero y un bacheo nace `Detectado`.

## Las dos tareas

1. **Consultar.** «¿Qué bacheos sin reparar tiene el tramo RN99990020?»
2. **Registrar.** «Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.»

La tarea 1 sólo lee. La tarea 2 escribe: agrega un bacheo al inventario, con su `id`, su fecha de alta y su autor. Ninguna de las dos toca otro dato.

## Lo que se espera

| Tarea | Resultado esperado |
| --- | --- |
| 1 | Los dos bacheos detectados de `RN99990020`: el del km 3,25 y el del km 7,4. Ni el del km 9,1, que está reparado, ni el del km 15, que es de otro tramo |
| 2 | Un bacheo nuevo y sólo uno: tramo `RN99990020`, km 3,2, 0,60 m², `Detectado`, con `id`, `fechaAlta` y `autorAlta`. Los otros cuatro, sin cambios |

Cada ejemplo guarda la respuesta de la tarea 1 en un archivo de texto y el inventario después de la tarea 2 en una copia de `datos/inventario.json`, y los pasa por `verificar.py` (ver el README).
