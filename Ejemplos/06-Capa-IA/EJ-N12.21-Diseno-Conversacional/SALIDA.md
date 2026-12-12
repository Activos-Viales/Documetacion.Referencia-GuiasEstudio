# EJ-N12.21 · Salida

La verificación de `Mapa-Conversacional-Asistente-Vial.md` contra los criterios de terminado de `Plantilla-Mapa-Conversacional.md` y contra las páginas del panel de EJ-N4.20. **No hay ejecución de código:** el ejemplo es un documento. Lo que se corrió es `verificar.sh`, y su salida se pega entera.

## Índice

- [Qué se verificó](#qué-se-verificó)
- [La orden](#la-orden)
- [La salida](#la-salida)
- [Las fallas provocadas](#las-fallas-provocadas)
- [La revisión de un compañero](#la-revisión-de-un-compañero)
- [Lo que mostró la verificación](#lo-que-mostró-la-verificación)
- [Lo que no se verificó](#lo-que-no-se-verificó)

## Qué se verificó

- **Fecha:** 2026-12-09, 21:13 (hora de Argentina), sobre el mapa corregido después de la revisión de un compañero (su sección, más abajo). La primera verificación, del mismo día a las 15:3x, daba lo mismo salvo el control 2: T-13 y T-14 figuraban *no se hará*.
- **Quién:** la verificación se corrió con asistencia de IA; la revisión, la de un compañero que no escribió el mapa.
- **Sin contenedor, sin SDK y sin modelo:** la verificación es un script de `bash` que lee archivos de texto.
- **Documentos verificados** (sha256):
  - `Mapa-Conversacional-Asistente-Vial.md`: `3a3b61e43793cb4eab0b8b8a087c1feda08048029ca4edb7535e1c9b94eca02e`;
  - `Plantilla-Mapa-Conversacional.md`: `f89317546b4ae66618fdcb4e4038b2be19a5e78b3de2fda85fd0a2d2e6b69ac5`;
  - `verificar.sh`: `fea71abcb57abe5311eecc7ae6a38ef19231d631fe0c450bda24cb4c2dba0f2a`.
- **Contra qué:** los criterios de terminado de la plantilla y las páginas `@page` de `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages/`, sin cambios desde el commit `73a6603` de este repositorio.
- **Herramientas:** GNU bash 5.2.37, GNU Awk 5.2.1, GNU sed 4.9 y GNU grep 3.11, en Linux. En macOS, SIN VERIFICAR.
- **Los ocho controles de `verificar.sh`:**
  1. cuántas filas tiene cada tabla;
  2. toda tarea que no está marcada *no se hará* tiene al menos una intención;
  3. toda intención del anillo 1 tiene un destino o una herramienta;
  4. todo id que se usa (`D-nn`, `H-nn`, `I-nn`) existe en su tabla;
  5. ningún destino *pendiente* aparece en una intención ni en la batería;
  6. cada pregunta de la batería apunta a una sola fila, su rol está entre los de esa fila y su destino esperado es uno de los que la fila ofrece; menos del 20 % sin fila única; hay preguntas de «no sé» y de «afuera»;
  7. cada sinónimo tiene clase y fuente, y cada falso amigo tiene su pregunta de aclaración;
  8. cada pantalla *publicada* del catálogo es una página del panel.

## La orden

Desde la carpeta del ejemplo:

```bash
bash verificar.sh Mapa-Conversacional-Asistente-Vial.md ../../01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages
echo "código de salida: $?"
```

## La salida

```text
== 1. Estructura
filas T: 14
filas I: 21
filas G: 14
filas D: 12
filas H: 4
filas B: 24
== 2. Toda tarea que se hace tiene al menos una intención
T-01: 1 intención(es)
T-02: 2 intención(es)
T-03: 3 intención(es)
T-04: 1 intención(es)
T-05: 2 intención(es)
T-06: 1 intención(es)
T-07: 2 intención(es)
T-08: 1 intención(es)
T-09: 1 intención(es)
T-10: 1 intención(es)
T-11: 1 intención(es)
T-12: no se hará (va a no promesas)
T-13: 1 intención(es)
T-14: 1 intención(es)
== 3. Toda intención del anillo 1 tiene destino o herramienta
I-01: H-01, D-01
I-02: H-02, D-02
I-03: H-03, D-03
I-04: H-04, D-04
I-05: D-05
I-06: H-03, D-02
I-07: D-04
I-08: D-04
I-09: D-02
== 4. Referencias que existen
catálogo: 16 ids; intenciones: 21 ids
== 5. Ningún destino pendiente en una respuesta
destinos pendientes: D-06 D-07 D-08
== 6. Batería: una sola fila por pregunta, y la fila tiene su destino
preguntas: 24; sin fila única: 0 (0 %; el criterio pide menos del 20 %)
clase: 3 afuera
clase: 4 deriva
clase: 2 no sé
clase: 15 respondible
anillos que cubre la batería:
  13 1
  4 2
  4 3
  3 afuera
== 7. Glosario: clase y fuente de cada sinónimo; aclaración de los falsos amigos
sinónimos: 21; con fuente «diseño, a confirmar»: 15 (no cumplen todavía el terminado)
== 8. Las pantallas publicadas existen en el panel
páginas del panel: / /bacheos /Error /not-found /rutas /tramos /tramos/{} /zonas
D-01: /rutas existe
D-02: /tramos existe
D-03: /tramos/{} existe
D-04: /bacheos existe
D-05: /tramos existe
D-09: derivación, sin pantalla
D-10: derivación, sin pantalla
D-11: derivación, sin pantalla
D-12: derivación, sin pantalla
== Resultado
sin fallas
código de salida: 0
```

## Las fallas provocadas

Cada falla cambia una sola fila en una copia del mapa, fuera del repo, y corre la misma verificación sobre la copia. Se muestra el `diff` de la copia y las líneas de la salida que cambian.

```bash
D=$(mktemp -d)
PANEL=../../01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Components/Pages
# A: una pregunta espera un destino pendiente
sed -E '/^\| B-09 /s/\| D-04 \|$/| D-07 |/' Mapa-Conversacional-Asistente-Vial.md > "$D/falla-a.md"
# B: una pregunta cae en dos filas
sed -E '/^\| B-05 /s/\| I-04 \|/| I-04, I-12 |/' Mapa-Conversacional-Asistente-Vial.md > "$D/falla-b.md"
# C: un destino publicado nombra una pantalla que el panel no tiene
sed -E '/^\| D-04 /s#`/bacheos`#`/baches`#' Mapa-Conversacional-Asistente-Vial.md > "$D/falla-c.md"
for f in a b c; do
  echo "##### falla $f"
  diff Mapa-Conversacional-Asistente-Vial.md "$D/falla-$f.md"
  bash verificar.sh "$D/falla-$f.md" "$PANEL" | grep -E 'FALLA|== Resultado|falla\(s\)|sin fallas|sin fila única'
  echo "código de salida: ${PIPESTATUS[0]}"
done
rm -r "$D"
```

```text
##### falla a
143c143
< | B-09 | «quiero anotar un bache en el km 3,2 del RN99990020» | carga | respondible | I-07 | D-04 |
---
> | B-09 | «quiero anotar un bache en el km 3,2 del RN99990020» | carga | respondible | I-07 | D-07 |
FALLA: B-09 espera D-07, que está pendiente
FALLA: B-09 espera D-07, que I-07 no ofrece (D-04)
preguntas: 24; sin fila única: 0 (0 %; el criterio pide menos del 20 %)
== Resultado
2 falla(s)
código de salida: 1
##### falla b
139c139
< | B-05 | «cuantos pozos sin arreglar tiene el RN99990020» | consulta | respondible | I-04 | H-04 |
---
> | B-05 | «cuantos pozos sin arreglar tiene el RN99990020» | consulta | respondible | I-04, I-12 | H-04 |
FALLA: B-05 apunta a 2 filas (I-04, I-12)
preguntas: 24; sin fila única: 1 (4 %; el criterio pide menos del 20 %)
== Resultado
1 falla(s)
código de salida: 1
##### falla c
113c113
< | D-04 | I-04, I-07, I-08, I-12 | `/bacheos` | ninguno: la lista todavía no filtra por tramo | consulta | — | — | publicado |
---
> | D-04 | I-04, I-07, I-08, I-12 | `/baches` | ninguno: la lista todavía no filtra por tramo | consulta | — | — | publicado |
preguntas: 24; sin fila única: 0 (0 %; el criterio pide menos del 20 %)
FALLA: D-04: /baches no es una página del panel
== Resultado
1 falla(s)
código de salida: 1
```

- **A.** El control 5 marca la pregunta que espera un destino *pendiente*, y el 6 marca, además, que la fila I-07 no ofrece ese destino. Es el error que hace que un asistente lleve a una pantalla que no existe.
- **B.** El control 6 marca la pregunta con dos filas. La batería sigue por debajo del 20 % sin fila única (1 de 24), pero cada pregunta con dos filas es una falla: el criterio del 20 % es el de la plantilla para dar el mapa por terminado, y la falla dice dónde está el hueco.
- **C.** El control 8 marca el destino que nombra una pantalla inexistente, comparando con las páginas del panel y no con el propio mapa.

## La revisión de un compañero

- **Fecha:** 2026-12-09. **Quién:** un compañero que no escribió el mapa, con asistencia de IA.
- **Contra qué:** los criterios de terminado de las tablas de `Plantilla-Mapa-Conversacional.md`, el caso de estudio (las historias, el diccionario v1, las etapas y la matriz nivel × operación) y el panel de EJ-N4.20.
- **La orden, repetida** sobre el mapa de entonces: los mismos sha256, `sin fallas` y código de salida 0.

Lo que encontró, y cómo quedó el mapa:
1. **T-13 y T-14 estaban marcadas *no se hará*, y el caso les pone fecha.** Ver los tramos en un mapa llega con el Bloque 1 (etapas del caso, I6), y la matriz (sección 6) deja que el nivel 2 corrija la ruta y el código de un tramo en los Bloques 1 y 2. Las dos pasaron a *con fecha*, con esa fuente. T-13 se suma a I-02, que dice que el panel todavía no tiene el mapa, y T-14 ya estaba en I-15. Por eso el control 2 cambia: las dos tienen ahora una intención.
2. **«Superficie del bache» no es un falso amigo.** El diccionario pone la superficie en el tramo y el área en el bacheo, pero con «del bache» el sentido es uno solo, y el propio panel describe el área como «Superficie del daño, en metros cuadrados» (`Bacheo.cs`, en EJ-N4.20). Quedó como sinónimo cercano en G-10, que se contesta con el área y dice la diferencia; el falso amigo es «superficie» suelta, sin decir de qué (G-06). B-06 la pone a prueba.
3. **Dos filas discutibles.** I-20 no prometía «cualquier dato de quien cargó», pero saber quién cargó un tramo y cuándo es una tarea *con fecha* (T-10, historia HC-8): ahora la fila dice «otro dato de contacto». I-21 (priorizar) va afuera por el paso 0 de la prueba de anillo, aunque la matriz prevé el nivel 3, de priorización: ese nivel no tiene funciones en esta versión, y no hay destino al que derivar.

Lo que la revisión no cambia: las tablas siguen sin cumplir su terminado en lo que dice «Lo que mostró la verificación», y la lista de no promesas sigue sin la aprobación de quien decide sobre el producto.

## Lo que mostró la verificación

- El mapa cumple los controles 1 a 8: 14 tareas (cinco *con fecha* y una *no se hará*), 21 intenciones, 14 términos, 12 destinos, 4 herramientas y 24 preguntas, todas con una sola fila.
- La batería cubre los cuatro anillos (13 preguntas del 1, 4 del 2, 4 del 3 y 3 de afuera) y tiene dos preguntas de «no sé» (B-23 y B-24).
- Los tres destinos *pendientes* (D-06 a D-08) no aparecen en ninguna respuesta.
- **Lo que todavía no está terminado,** y la verificación lo deja a la vista sin marcarlo como falla: 15 de los 21 sinónimos tienen fuente «diseño, a confirmar», y el criterio de la plantilla pide una fuente real; las cuatro herramientas están *pendientes*, porque el asistente no existe todavía; la frecuencia del inventario es una estimación.

## Lo que no se verificó

- **Que el anillo de cada intención sea el correcto.** El script comprueba que cada pregunta caiga en una sola fila, no que la fila sea la que corresponde: eso lo decide una persona con la prueba de anillo, en la revisión.
- **Que las respuestas con modelo respeten el mapa.** Lo mide la batería de aceptación, con el asistente construido (EJ-N12.23).
- **Que los permisos se cumplan al abrir cada destino.** El script compara roles de texto; el permiso real se prueba en la aceptación.
- **Las rutas con parámetros de consulta.** El control 8 compara la ruta sin `?q=…`; que el panel lea `q` lo muestra EJ-N4.20 en su propia salida.
