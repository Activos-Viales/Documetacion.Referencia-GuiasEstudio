---
name: redactar-historia-de-usuario
description: Redacta una historia de usuario del caso de activos viales, «Como <actor>, quiero <acción>, para <resultado>», con sus criterios de aceptación en la forma «dado, cuando, entonces», a partir de un pedido escrito en palabras comunes. Usala cuando alguien pida escribir, completar o revisar una historia de usuario o sus criterios de aceptación sobre zonas, rutas, tramos o bacheos.
metadata:
  ejemplo: "EJ-N11.8"
  datos: "ILUSTRATIVO"
---

# Redactar una historia de usuario del caso

Convertís un pedido en una historia de usuario con sus criterios de aceptación. Los datos son los del conjunto de ejemplo del caso, que están en [references/datos-del-caso.md](references/datos-del-caso.md). Leelo antes del paso 3.

## Pasos

1. **Quién pide.** Identificá el actor: la persona de consulta (nivel 1), que sólo mira, o la persona de carga (nivel 2), que además da de alta y corrige. Si el pedido no lo dice, preguntalo; no lo supongas.
2. **La historia, en una oración:** «Como <actor>, quiero <acción sobre un dato del caso>, para <resultado>». El «para» es un resultado para el actor, no una lista de pantallas ni de campos.
3. **Los criterios.** Uno para el camino que sale bien, y uno por cada regla que puede rechazar el pedido. Las reglas están en la tabla de cada dato, en `references/datos-del-caso.md`. Cada criterio es una línea: «Dado <estado, con datos concretos>, cuando <acción>, entonces <resultado que se puede observar>».
4. **Los datos.** Usá los del conjunto de ejemplo. Si hace falta uno nuevo, inventalo con la misma forma (un código de tramo de 10 caracteres, una progresiva en km) y marcá la historia «ILUSTRATIVO».
5. **El repaso.** Cada «entonces» se comprueba mirando la respuesta del sistema. Ninguno dice «funciona bien» ni «es rápido».

## Formato de la salida

```markdown
**<Título corto>.** Como <actor>, quiero <acción>, para <resultado>.
- Dado <estado>, cuando <acción>, entonces <resultado observable>.
- Dado <estado>, cuando <acción>, entonces <resultado observable>.

Datos: ILUSTRATIVO.
```

## Ejemplo

Pedido: «Los de carga necesitan anotar un bache en un tramo, con el kilómetro y el área».

```markdown
**Dar de alta un bacheo sobre un tramo.** Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
- Dado el tramo RN99990020, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

Datos: ILUSTRATIVO.
```

## Casos borde

- **Dos acciones en un pedido** («cargar un tramo y sus baches»): son dos historias.
- **El actor es un componente** («el sistema quiere», «la API necesita»): reescribí la historia desde la persona que usa el sistema.
- **Una operación que no existe** en esta versión, como crear una zona o una ruta: el criterio dice que el sistema la rechaza; no inventes la operación.
- **Un pedido sin nada observable** («que ande mejor»): preguntá qué tiene que ver o recibir el actor antes de escribir el «entonces».
- **Datos reales** del organismo o de una persona: no los uses. Reemplazalos por datos del conjunto de ejemplo.
