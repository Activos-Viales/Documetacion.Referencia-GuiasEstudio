# EJ-N7.5 · Salida

La idea inicial (`Idea-Inicial.md`) verificada contra su lista: las secciones, la tabla de preguntas del equipo, los pedidos y su destino, y las historias del caso.

**No hay ejecución.** El ejemplo es un documento: no tiene código que compilar ni correr. Lo que sigue es la verificación del documento, con las órdenes que la muestran y su salida tal cual.

## Qué se verificó

- **Fecha:** 2026-12-09 (la hora exacta es la primera línea de la salida completa).
- **Quién:** el autor del ejemplo, con asistencia de IA.
- **Documento verificado:** `Idea-Inicial.md`, con el `sha256` que imprime la primera orden. Si el archivo cambia, esta verificación deja de valer y se vuelve a hacer.
- **Dónde:** una copia del documento en una carpeta de trabajo, junto a `fuentes/`, con una copia local del caso de estudio dado (versión 0.2.0).
- **Herramientas:** `grep`, `sed`, `sha256sum` y `wc`, en Linux.

## La lista de verificación

| # | Qué pide la lista | Orden | Resultado |
| --- | --- | --- | --- |
| 1 | La idea responde las cinco preguntas del equipo, una sección por pregunta, y suma la sección «De los pedidos a las historias» | `grep -n '^## '` | 6 secciones, de «1. El problema» a «6. De los pedidos a las historias» |
| 2 | La tabla de preguntas del equipo remite a su sección | `grep -o` de los enlaces | 5 enlaces, uno por pregunta, a las secciones 1 a 5 |
| 3 | El problema no nombra pantallas ni tecnología | lectura de la sección 1 | Cumple: habla de registrar la red, de quién consulta y quién carga, y de saber quién cargó cada dato |
| 4 | Cada pedido «Quiero…» de la sección 4 tiene su fila en la sección 6 | `grep -c` de los pedidos y de las filas | 12 pedidos y 12 filas |
| 5 | Cada historia a la que llega un pedido existe en el caso de estudio dado, con el mismo título | `grep -c -F` en el caso | HC-1 a HC-9: 1 de 1 cada una |
| 6 | Los pedidos que no llegan a una historia dicen por qué | lectura de la sección 6 | 3: la baja y el mapa son de los Bloques; «que el sistema sea rápido» es una métrica de calidad |
| 7 | El documento no trae anclas ni rótulos de la bitácora de redacción | `grep -c -i -E` | 0 (el `rc=1` de `grep -c` significa «ninguna línea») |

Los puntos 3 y 6 son lectura: no tienen orden que los muestre.

**Lo que queda SIN VERIFICAR:** que las anclas de la tabla de preguntas abran su sección en el visor del repositorio. Se comprueba al publicar.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio.

````text
2026-12-09T14:38:19-03:00
$ sha256sum Idea-Inicial.md
cbfc0f9e913e41dab2a8e927c1bfea5b5d5cd8678aa7f0b9c4ca149139d47c04  Idea-Inicial.md
[rc=0]

$ grep -n '^## ' Idea-Inicial.md
15:## 1. El problema
21:## 2. Quiénes participan
30:## 3. El producto que imaginamos
34:## 4. Lo que pide cada usuario
58:## 5. Lo que la idea no dice
68:## 6. De los pedidos a las historias
[rc=0]

$ grep -o -E '\]\(#[^)]+\)' Idea-Inicial.md
](#1-el-problema)
](#2-quiénes-participan)
](#3-el-producto-que-imaginamos)
](#4-lo-que-pide-cada-usuario)
](#5-lo-que-la-idea-no-dice)
[rc=0]

$ grep -c '^- Quiero' Idea-Inicial.md
12
[rc=0]

$ sed -n '/^## 6\./,$p' Idea-Inicial.md | grep -c -E '^\| [^P-][^|]+ \| '
12
[rc=0]

$ grep -o -E 'HC-[0-9] · [^|]+' Idea-Inicial.md | sed 's/ *$//' | sort -u | while read -r h; do printf '%s en el caso: %s\n' "$(grep -c -F "**$h**" fuentes/Caso-De-Estudio.md)" "$h"; done
1 en el caso: HC-1 · Consultar zonas y rutas
1 en el caso: HC-2 · Dar de alta un tramo con su superficie
1 en el caso: HC-3 · Consultar un tramo y los tramos de una ruta
1 en el caso: HC-4 · Modificar un tramo
1 en el caso: HC-5 · Dar de alta un bacheo sobre un tramo
1 en el caso: HC-6 · Modificar un bacheo
1 en el caso: HC-7 · Quien consulta ve todo y no modifica
1 en el caso: HC-8 · Fecha y autor sin suplantación
1 en el caso: HC-9 · Levantar el sistema desde cero en otra computadora
[rc=0]

$ grep -c -i -E 'fase [0-9]|turno|\bK[0-9]+\b|\bPP?-[0-9]+\b|PC:L|PA:L|\bART\b' Idea-Inicial.md
0
[rc=1]

$ wc -m Idea-Inicial.md
5629 Idea-Inicial.md
[rc=0]
````
