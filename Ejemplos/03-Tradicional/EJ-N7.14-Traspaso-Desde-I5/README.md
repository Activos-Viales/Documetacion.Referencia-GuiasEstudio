# EJ-N7.14 · El traspaso de ID-1 desde la etiqueta `id1-i5`

Ejemplo de la guía 3, capítulo U-N7.8 «El traspaso: entregar y recibir un sistema», en sus tres temas: T-N7.8.1 (qué lleva el informe de traspaso y cómo se llena), T-N7.8.2 (recibir: levantar desde la etiqueta y verificar antes de cambiar) y T-N7.8.3 (lo pendiente del caso como lista de trabajo heredada). Toca también T-N1.7.4 de la guía 1: leer un ADR heredado y aceptarlo o reemplazarlo.

**Qué demuestra.** El `TRASPASO.md` que dejaría el grupo que llegó a I5 del caso para el grupo que lo continúa, lleno con la [plantilla de traspaso](../../../Guias/03-Desarrollo-Tradicional/Plantilla-Traspaso.md) de la guía 3, en sus siete partes: el estado de cada incremento con su etiqueta y sus pruebas, las decisiones con su ADR, lo que queda por construir, cómo se levanta desde cero, los issues con dueño saliente y entrante, los perfiles y los dueños del repositorio, y dónde están las claves sin escribirlas. Al final, la firma de recibido con lo que el que llega comprobó.

**Los defectos van declarados, no escondidos.** Un traspaso honesto dice lo que dio la última corrida, no lo que debería dar. Este declara tres:

- **D1:** en I5, la aceptación de HC-9 falló en las primeras corridas porque la prueba leía el id del cuerpo del 201 y la API lo manda en `Location`; la prueba se corrigió después, y HC-9 sigue «no aceptada» porque HC-9.1 es parcial en la matriz.
- **D2:** en las etiquetas `id1-i3` e `id1-i4`, el `README.md` de la integración describe I2.
- **D3:** el `README.md` de `id1-i5` sí describe I5, pero conserva dos frases viejas (que HC-9 falla y que esa etiqueta describe I2). Lo encontró el que llegó al verificar, que es para lo que sirve verificar antes de cambiar.

**Es un documento, no código.** No tiene `src/` ni `tests/` y no entra en `Ejemplos.sln`. En un proyecto real, `TRASPASO.md` va en la raíz del repositorio y dentro de la etiqueta que se entrega; acá vive en la carpeta del ejemplo para no mover la etiqueta `id1-i5`.

**Probado en PdC-9.** Un grupo que no construyó el sistema lo recibió sólo con este traspaso, lo levantó desde un clon limpio y sumó una pieza de I6: veredicto **pasa con fallas**; los cinco datos que faltaban o estaban mal ya están corregidos acá ([PdC-9](../../../Integracion/Pruebas-De-Concepto/PdC-9-Continuar-Sin-Los-Autores/README.md)).

## Archivos

| Archivo | Qué tiene |
| --- | --- |
| `TRASPASO.md` | El traspaso lleno: encabezado, las siete partes, los defectos D1 a D3 y la firma de recibido |

## Cómo se usa

**Para escribir el propio** (la pregunta «¿qué le dejo al grupo que sigue?»): se copia la plantilla, se pone al lado de este ejemplo y se llena parte por parte, con la salida de la última corrida abierta. Cada renglón sale de un archivo con su ruta y su etiqueta; lo que no funciona se declara como defecto y pasa a «lo que queda por construir» y a un issue.

**Para recibir uno ajeno** (la pregunta «¿cómo empiezo con un sistema que no hice yo?»): se lee el traspaso entero sin tocar código; se levanta el sistema desde la etiqueta con las órdenes de la parte 4; se comprueba cada dato de la parte 1 con `git show <etiqueta>:<ruta>` y con la corrida propia; se leen los ADR de la parte 2 y se decide, por cada uno, seguirlo o reemplazarlo con uno nuevo; y recién entonces se elige qué pendiente de la parte 3 se toma primero. La firma va al final de todo eso, no al leerlo.

**Ejercicio.** Sobre un clon del repositorio, comprobar los tres defectos y la parte 1 con las órdenes de abajo, y escribir qué cambiaría en el traspaso si alguna no diera lo mismo.

## Cómo se comprueba

Desde la raíz del repositorio, sin cambiar de rama:

```bash
D=Integracion/ID-1-Compromiso-Desde-Cero
git show id1-i5:$D/SALIDA-I5.md | sed -n '1,4p'          # el estado de I5: 96 de 96, 309 en verde, los cuatro criterios
git show id1-i5:$D/SALIDA-I5.md | grep -n 'Por qué falla'  # D1: la causa, el id en Location
git show id1-i3:$D/README.md | grep -n 'Estado:' | head -1  # D2: «I0, I1 e I2»
git show id1-i5:$D/README.md | grep -n 'describe I2'       # D3: la frase vieja
git ls-tree -r --name-only id1-i5 | grep -i '/adr/'        # parte 2: los ADR que hay
```

## Precondiciones

- Haber leído U-N7.5 (el incremento y el terminado) y U-N7.8.
- La integración ID-1 y sus etiquetas `id1-i1` a `id1-i5`; la tabla de incrementos y los actores del marco de referencia (secciones 4 y 5).

## Fuente de los datos

Todo sale del repositorio, con su ruta y su etiqueta: las `SALIDA` de cada incremento (`SALIDA.md` en `id1-i1`; `SALIDA-I2.md` a `SALIDA-I5.md`), el `README.md` y el `INSTALACION.md` de la integración, el `.env.example` (sólo los nombres de las variables), el `README.md` de PdC-1, los ADR de EJ-N1.15 y EJ-N12.24, el `README.md` del sistema de ID-3 y el marco de referencia. Lo ILUSTRATIVO: las fechas del traspaso, de la revisión y del recibido, los roles que entregan y reciben, los issues (sin número) y la firma.
