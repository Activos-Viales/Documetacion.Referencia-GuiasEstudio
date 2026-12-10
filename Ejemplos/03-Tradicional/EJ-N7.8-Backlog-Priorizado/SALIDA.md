# EJ-N7.8 · Salida

**No hay ejecución.** EJ-N7.8 es un documento: esta salida registra cómo se verificó `Backlog-Priorizado.md` contra la lista de verificación del `README.md`. Se revisaron la estructura, los campos de cada ítem, el orden, las dependencias, las remisiones por id y las citas, con las órdenes del `README.md`.

## Quién, cuándo y con qué

- **Fecha:** 2026-12-09, 20:34 (hora de Argentina), sobre `Backlog-Priorizado.md` con sha256 `119b3af208c06bfe1ea03e6a48424177bbbd680f732701ddbcd2249ac3cce624`. Rehecha después de tres cambios: la columna «Depende de» quedó sólo con números de fila; los ítems 18, 24 y 25 suman lo que el Plan demuestra en el 3.º incremento, y la fila del 3.º incremento lo dice entero. La anterior, de las 14:34, era de la versión previa.
- **Quién:** el redactor del ejemplo, asistido por IA. No lo revisó todavía un compañero humano: la revisión en pares queda para el lector (T-N7.5.1, metodología).
- **Herramientas:** GNU Awk 5.2.1, GNU grep 3.11 y GNU bash 5.2.37, en Linux. Las órdenes son POSIX. Con el `awk` de macOS no se probaron: SIN VERIFICAR.
- **Dónde:** desde esta carpeta, sobre el archivo tal como está en el repositorio. Las fallas provocadas se hicieron sobre copias, fuera del repositorio.

## Resultado de las cuatro órdenes

Las órdenes son las de «Cómo se verifica» del `README.md`, en el mismo orden. Salida completa:

```text
      8  Bloque 1 
      8  Bloque 2 
      7  Bloque 3 
      9  Compromiso 
      5  Horizonte 
orden: bien
      1 HC-1
      1 HC-2
      1 HC-3
      1 HC-4
      1 HC-5
      1 HC-6
      1 HC-7
      1 HC-8
      1 HC-9
dependencias: bien
```

Código de salida: 0. Son 37 ítems: 9 + 8 + 8 + 7 + 5.

## Dos fallas provocadas

**A. Un ítem del Bloque 3 arriba del Bloque 1.** En una copia, la fila 28 («Alta, modificación y baja de zonas y rutas desde el panel», Bloque 3) se movió arriba de la fila 10. La orden 2 da:

```text
fuera de orden:  10  Bloque 1
```

Código de salida: 1. La orden marca el primer ítem que queda debajo de uno de un lugar posterior.

**B. Una dependencia hacia abajo.** En otra copia, la fila 5 (HC-5) pasó a depender de «2, 9». La orden 4 da:

```text
depende de uno posterior: 5 -> 9
```

Código de salida: 1. Un ítem que depende de uno de más abajo no se puede hacer en el orden de la lista.

**C. Una dependencia escrita con palabras.** En otra copia, la fila 20 pasó a depender de «Bloque 3» en lugar de «13». Las cuatro órdenes dan la misma salida que el archivo sin tocar, con código 0: la orden 4 lee el 3 de «Bloque 3» como el ítem 3, que está arriba, y no avisa. Por eso la columna lleva sólo números de fila, y esta orden, que no está en el `README.md`, lo comprueba:

```bash
awk -F'|' '$2 ~ /^ [0-9]+ $/ && $7 !~ /^ (—|[0-9]+( a [0-9]+)?(, [0-9]+( a [0-9]+)?)*) $/ {print "no es sólo números:", $2, $7; m=1} END {exit m}' Backlog-Priorizado.md && echo "depende de: sólo números"
```

Sobre el archivo da `depende de: sólo números`, con código 0. Sobre la copia C da esto, con código 1:

```text
no es sólo números:  20   Bloque 3 
```

## La lista de verificación, punto por punto

| # | Punto | Cómo se comprobó | Resultado |
| --- | --- | --- | --- |
| 1 | Cada ítem tiene orden, lugar, incremento, refinamiento y dependencias | Las 37 filas tienen las seis columnas llenas (lectura de la tabla y orden 1) | Cumple |
| 2 | Cinco lugares, en orden | Órdenes 1 y 2 | Cumple; la falla A muestra que la orden lo detecta |
| 3 | Incremento según el lugar | `awk -F'\|' '$2 ~ /^ [0-9]+ $/ {print $4 "\|" $5}' Backlog-Priorizado.md \| sort \| uniq -c`: 9 Compromiso con 1.º, 8 Bloque 1 con 2.º, 8 Bloque 2 con 3.º, 7 Bloque 3 y 5 Horizonte con «—» | Cumple |
| 4 | HC-1 a HC-9 en el compromiso, con criterios; los Bloques 1 y 2, sólo listados, con su título | Orden 3; la columna «Refinamiento» dice «Con criterios en el caso» en las filas 1 a 9 y «Sólo listado» en las 10 a 25 | Cumple. El criterio principal que pide la tarea 2 falta en las filas 10 a 25: el documento lo dice, y es el ejercicio de T-N7.5.2 |
| 5 | «Depende de» sólo con números; ninguna dependencia hacia abajo | La orden de la falla C y la orden 4 | Cumple; la falla B muestra que la orden 4 detecta la dependencia hacia abajo, y la C, lo que la orden 4 sola no ve |
| 6 | Los tipos en el orden del organismo; el recorte, de abajo hacia arriba | Filas 13 y 20 a 23: señal horizontal, señal vertical, banquina, alcantarilla y defensa, el orden del catálogo del caso (sección 5.1). El recorte nombra las filas 23 y 22 | Cumple |
| 7 | Citas textuales | Cada texto entre comillas «» que es cita se buscó en su fuente, con los espacios normalizados: 9 del Plan de Trabajo, 9 encontradas; 1 de la Scrum Guide (en el `README.md`), encontrada en https://scrumguides.org/scrum-guide.html el 2026-12-09 | Cumple |

**Remisiones por id.** En `README.md` y `Backlog-Priorizado.md` aparecen T-N7.5.1, T-N7.5.2, T-N7.5.3, U-N7.3, U-N7.4 y HC-1 a HC-9. Todas son ids del temario o del caso de estudio. Los enlaces a la guía los arma la publicación.

**Lo que no se verifica aquí.** Que el orden propuesto dentro de los Bloques 1 y 2 sea el mejor: es una propuesta del ejemplo (lo dice el documento), y la decide quien arma su lista en pares. El documento no trae diagramas que haya que renderizar.
