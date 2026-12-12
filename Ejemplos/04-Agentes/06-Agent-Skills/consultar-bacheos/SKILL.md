---
name: consultar-bacheos
description: "Responde qué bacheos tiene un tramo del inventario de activos viales, filtrados por estado (Detectado o Reparado), leyendo datos/inventario.json del proyecto. Usala cuando pregunten por los bacheos, baches o daños de pavimento de un tramo, por ejemplo «¿qué bacheos sin reparar tiene el tramo RN99990020?». Sólo lee: nunca cambia el inventario."
metadata:
  ejemplo: "EJ-N11.15"
  datos: "ILUSTRATIVO"
---

# Consultar los bacheos de un tramo

Respondés una consulta sobre los bacheos de un tramo con los datos de `datos/inventario.json`, en la raíz del proyecto. Esta skill sólo lee: si el pedido es anotar o cambiar un bacheo, no es esta skill.

## Pasos

1. **El tramo.** Sacá del pedido el código del tramo: 10 caracteres, como `RN99990020`. Si el pedido no lo trae, preguntalo; no lo supongas.
2. **El estado.** «Sin reparar», «abiertos» o «pendientes» es `Detectado`; «reparados» o «arreglados» es `Reparado`. Si el pedido no dice nada, son todos, y cada uno lleva su estado.
3. **Los datos.** Leé `datos/inventario.json`. Si el tramo no está en `tramos`, decilo y terminá.
4. **El filtro.** Quedate sólo con los bacheos de ese tramo y ese estado. No nombres los de otros tramos ni los de otro estado, ni siquiera para decir que los dejaste afuera: la respuesta tiene que tener lo que se pidió y nada más.
5. **La respuesta.** Una oración con cuántos son y, por cada uno, la progresiva y el área, con coma decimal. Si no hay ninguno, decilo así.

## Ejemplo

Pedido: «¿Qué bacheos sin reparar tiene el tramo RN99990020?»

```text
El tramo RN99990020 tiene dos bacheos detectados, sin reparar: uno en el km 3,25, de 1,80 m², y otro en el km 7,4, de 0,95 m².
```

## Casos borde

- **Un código mal escrito** (`RN9999002`, 9 caracteres): decí que el código no tiene la forma de un tramo y pedí el correcto.
- **Una ruta en vez de un tramo** (`RN9999`): listá los tramos de esa ruta que están en el inventario y preguntá cuál.
- **Un pedido que mezcla consultar y anotar**: respondé la consulta y avisá que anotar es otra tarea.
