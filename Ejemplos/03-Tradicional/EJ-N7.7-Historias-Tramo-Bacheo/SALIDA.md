# EJ-N7.7 · Salida

La verificación de `Historias-Tramo-Bacheo.md` contra la plantilla de historia de usuario de la guía 3 y contra el caso de estudio. **No hay ejecución:** el ejemplo es un documento, sin código. Lo que se corrió es la revisión del documento con `bash`, `awk`, `sed`, `grep` y `diff`, y su salida se pega entera.

## Índice

- [Qué se verificó](#qué-se-verificó)
- [La orden](#la-orden)
- [La salida](#la-salida)
- [Falla provocada A: una palabra cambiada en un criterio](#falla-provocada-a-una-palabra-cambiada-en-un-criterio)
- [Falla provocada B: una historia mal escrita](#falla-provocada-b-una-historia-mal-escrita)
- [Una historia vaga: la orden marca, pero no juzga](#una-historia-vaga-la-orden-marca-pero-no-juzga)
- [Lo que mostró la verificación](#lo-que-mostró-la-verificación)
- [Lo que no se verificó](#lo-que-no-se-verificó)

## Qué se verificó

- **Fecha:** 2026-12-09, 14:3x (hora de Argentina). Segunda corrida, el mismo día a las 20:2x: el paso 8 de las fallas A y B, y la historia vaga. Mismo documento (mismo sha256), mismo caso y mismas herramientas.
- **Quién:** quien construyó el ejemplo, con asistencia de IA. La revisión de un compañero, con la misma orden, queda para quien use el ejemplo.
- **Contra qué:**
  - la plantilla de historia de usuario de la guía 3: los doce campos de la ficha (los del capítulo 3 completos; los de los capítulos 4, 5 y 8, con «se completa en el capítulo n»);
  - `Caso-De-Estudio.md`, versión 0.2.0 (borrador del 2026-12-09), sección 3.2: el texto de HC-1 a HC-9.
- **Documento verificado:** `Historias-Tramo-Bacheo.md`, sha256 `57f234bd643ba283c33a9e8e08819cce056c2c8103cecd262daa115c8be72b1d`.
- **Herramientas:** GNU bash 5.2.37, GNU Awk 5.2.1, GNU sed 4.9, GNU grep 3.11 y GNU diffutils 3.10, en Linux. En macOS, `grep` y `sed` son los de BSD: `\b` y `sed -E` pueden comportarse distinto (SIN VERIFICAR en macOS).
- **Las cuatro reglas de lectura de la verificación:**
  - un bloque de historia empieza en la línea `**HC-n · …**` y termina en la primera línea en blanco;
  - los enlaces internos del caso (`[formato](#…)`) se comparan por su texto, sin el enlace;
  - un criterio es una línea que empieza con `- ` dentro del bloque, y su número es su orden (HC-2.3 es el tercero de HC-2);
  - la lista de palabras técnicas de los pasos 6 y 7 es corta y a propósito: API, endpoint, HTTP, JSON, PostgreSQL, PostGIS, tabla, pantalla, panel, contenedor(es) y README. Marca, no juzga.

## La orden

Se guarda como `verificar.sh` fuera del repo (por ejemplo, en una carpeta temporal) y se corre desde la raíz del repo:

```bash
bash verificar.sh <ruta>/Caso-De-Estudio.md Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md
```

```bash
#!/usr/bin/env bash
# Uso: verificar.sh <Caso-De-Estudio.md> <Historias-Tramo-Bacheo.md>
CASO="$1"; DOC="$2"
bloques() { awk '/^\*\*HC-[0-9]/{on=1} on&&/^$/{on=0} on' "$1" | sed -E 's/\[([^]]+)\]\(#[^)]+\)/\1/g'; }
echo "== 1. Estructura"
echo "secciones HC: $(grep -c '^## HC-[0-9] · ' "$DOC")"
echo "fichas: $(grep -c '^| Campo de la plantilla | HC-' "$DOC")"
for c in 'Id y título' 'Épica' 'Escenario, contexto y etapa' 'Rol' 'Acción («quiero…»)' 'Beneficio («para…»)' 'Criterios «dado, cuando, entonces»' 'Tareas por capa' 'Lugar en el backlog' 'Refinamiento' 'Casos que demuestran cada criterio' 'Estado frente al terminado'; do
  printf '%s: %s\n' "$c" "$(awk '/^\| Campo de la plantilla \| HC-/{on=1} on&&/^$/{on=0} on' "$DOC" | grep -cF "| $c |")"; done
echo "== 2. Copia palabra por palabra (diff vacío = igual)"
diff <(bloques "$CASO") <(bloques "$DOC") && echo "diff: sin diferencias ($(bloques "$DOC" | wc -l) líneas)"
echo "== 3. Criterios por historia (texto | ficha)"
for n in 1 2 3 4 5 6 7 8 9; do
  t=$(awk -v h="**HC-$n ·" 'index($0,h)==1{on=1;next} on&&/^$/{exit} on&&/^- /{c++} END{print c+0}' "$DOC")
  f=$(grep -F "| Criterios «dado, cuando, entonces» | HC-$n.1" "$DOC" | grep -o '([0-9]* criterios)')
  echo "HC-$n: $t | $f"; done
echo "total de criterios: $(bloques "$DOC" | grep -c '^- Dad')"
echo "== 4. Forma «Como…, quiero…, para…» (las que no tienen «, para»)"
grep -o '^\*\*HC-[0-9][^*]*\*\* ([^)]*)\. Como .*' "$DOC" | grep -v ', para ' | cut -d'*' -f3 || true
echo "== 5. Rol de cada historia"
grep -o '^\*\*HC-[0-9] ·[^*]*\*\* ([^)]*)\. Como [^,]*' "$DOC" | sed -E 's/^\*\*(HC-[0-9]).*Como /\1: /'
TEC='API|endpoint|HTTP|JSON|PostgreSQL|PostGIS|tabla|pantalla|panel|contenedor(es)?|README'
echo "== 6. Tecnología en la línea de la historia (rol, acción, beneficio)"
bloques "$DOC" | awk '/^\*\*HC-/{print substr($1,3)": "$0}' | while IFS= read -r l; do h=${l%%:*}; m=$(printf '%s' "${l#*: }" | grep -oE "\b($TEC)\b" | paste -sd, -); [ -n "$m" ] && echo "$h: $m"; done
echo "== 7. Tecnología en los criterios"
bloques "$DOC" | awk '/^\*\*HC-/{h=substr($1,3);k=0;next} /^- /{k++;print h"."k": "$0}' | while IFS= read -r l; do h=${l%%:*}; m=$(printf '%s' "${l#*: }" | grep -oE "\b($TEC)\b" | paste -sd, -); [ -n "$m" ] && echo "$h: $m"; done
echo "== 8. Remisiones por id"
for id in $(grep -oE 'EJ-N[0-9]+\.[0-9]+' "$DOC" | sort -u); do echo "$id: $(ls -d "$(dirname "$DOC")"/../../*/"$id"-* 2>/dev/null | wc -l) carpeta(s)"; done
grep -oE 'T-N7\.3\.[0-9]' "$DOC" | sort | uniq -c
```

## La salida

```text
== 1. Estructura
secciones HC: 9
fichas: 9
Id y título: 9
Épica: 9
Escenario, contexto y etapa: 9
Rol: 9
Acción («quiero…»): 9
Beneficio («para…»): 9
Criterios «dado, cuando, entonces»: 9
Tareas por capa: 9
Lugar en el backlog: 9
Refinamiento: 9
Casos que demuestran cada criterio: 9
Estado frente al terminado: 9
== 2. Copia palabra por palabra (diff vacío = igual)
diff: sin diferencias (40 líneas)
== 3. Criterios por historia (texto | ficha)
HC-1: 2 | (2 criterios)
HC-2: 6 | (6 criterios)
HC-3: 3 | (3 criterios)
HC-4: 2 | (2 criterios)
HC-5: 4 | (4 criterios)
HC-6: 3 | (3 criterios)
HC-7: 4 | (4 criterios)
HC-8: 4 | (4 criterios)
HC-9: 3 | (3 criterios)
total de criterios: 31
== 4. Forma «Como…, quiero…, para…» (las que no tienen «, para»)
HC-8 · Fecha y autor sin suplantación
== 5. Rol de cada historia
HC-1: persona de consulta
HC-2: persona de carga
HC-3: persona de consulta
HC-4: persona de carga
HC-5: persona de carga
HC-6: persona de carga
HC-7: organismo
HC-8: organismo
HC-9: tutor
== 6. Tecnología en la línea de la historia (rol, acción, beneficio)
HC-7: panel,API
HC-9: contenedores
== 7. Tecnología en los criterios
HC-1.2: API
HC-7.2: API
HC-7.3: panel,panel,API
HC-9.1: contenedores,README
HC-9.3: PostgreSQL,PostGIS
== 8. Remisiones por id
EJ-N5.9: 1 carpeta(s)
EJ-N7.7: 1 carpeta(s)
      1 T-N7.3.3
      1 T-N7.3.4
```

## Falla provocada A: una palabra cambiada en un criterio

Sobre una copia del documento, fuera del repo (la corrida usó una carpeta temporal distinta de `/tmp`; las órdenes son las mismas), se cambió el criterio HC-2.4: «igual o menor» pasó a «menor». Es el error que más cuesta ver, porque la historia sigue pareciendo correcta, pero deja de pedir que se rechace el tramo de largo cero.

```bash
cp Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md /tmp/criterio-tocado.md
sed -i 's/^- Dada una progresiva de destino igual o menor que la de origen,/- Dada una progresiva de destino menor que la de origen,/' /tmp/criterio-tocado.md
bash verificar.sh <ruta>/Caso-De-Estudio.md /tmp/criterio-tocado.md
```

Lo que mostró, en el paso 2 (no hay línea «diff: sin diferencias»):

```text
== 2. Copia palabra por palabra (diff vacío = igual)
8c8
< - Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
---
> - Dada una progresiva de destino menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
```

El paso 8 también cambia, por el lugar de la copia y no por el defecto: ver el final de la falla B.

## Falla provocada B: una historia mal escrita

Sobre otra copia, la línea de HC-2 se reemplazó por una historia escrita desde el sistema: «Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL.» Tiene los tres defectos que enseña T-N7.3.3: el rol es un componente, la acción es una tecnología y no dice para qué.

```bash
cp Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md /tmp/historia-mal-escrita.md
sed -i 's/^\*\*HC-2 · Dar de alta un tramo con su superficie\*\* (E1, C4; etapa I2)\. Como persona de carga, .*/**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL./' /tmp/historia-mal-escrita.md
bash verificar.sh <ruta>/Caso-De-Estudio.md /tmp/historia-mal-escrita.md
```

Lo que mostró en los pasos 2, 4 a 6 y 8 (los pasos 1, 3 y 7 no cambian):

```text
== 2. Copia palabra por palabra (diff vacío = igual)
4c4
< **HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
---
> **HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL.
== 4. Forma «Como…, quiero…, para…» (las que no tienen «, para»)
HC-2 · Dar de alta un tramo con su superficie
HC-8 · Fecha y autor sin suplantación
== 5. Rol de cada historia
HC-1: persona de consulta
HC-2: sistema
HC-3: persona de consulta
HC-4: persona de carga
HC-5: persona de carga
HC-6: persona de carga
HC-7: organismo
HC-8: organismo
HC-9: tutor
== 6. Tecnología en la línea de la historia (rol, acción, beneficio)
HC-2: endpoint,PostgreSQL
HC-7: panel,API
HC-9: contenedores
== 8. Remisiones por id
EJ-N5.9: 0 carpeta(s)
EJ-N7.7: 0 carpeta(s)
      1 T-N7.3.3
      1 T-N7.3.4
```

El `diff` marca que el texto ya no es el del caso; el paso 4 suma HC-2 a las historias sin «para…»; el paso 5 muestra «sistema» como rol, y el paso 6, «endpoint» y «PostgreSQL» en la línea de la historia. El paso 8 da «0 carpeta(s)» para cada id porque busca las carpetas de los ejemplos junto al documento, y la copia está fuera del repo: no es un defecto de la historia, y pasa igual en la falla A.

## Una historia vaga: la orden marca, pero no juzga

Sobre otra copia, la línea de HC-2 se reemplazó por una historia vaga que tiene rol, «quiero» y «para»: «Como usuario, quiero gestionar tramos, para gestionar tramos.»

```bash
cp Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md /tmp/historia-vaga.md
sed -i 's/^\*\*HC-2 · Dar de alta un tramo con su superficie\*\* (E1, C4; etapa I2)\. Como persona de carga, .*/**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como usuario, quiero gestionar tramos, para gestionar tramos./' /tmp/historia-vaga.md
bash verificar.sh <ruta>/Caso-De-Estudio.md /tmp/historia-vaga.md
```

Lo que mostró en los pasos 2, 4 a 6 y 8 (los pasos 1, 3 y 7 no cambian):

```text
== 2. Copia palabra por palabra (diff vacío = igual)
4c4
< **HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
---
> **HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como usuario, quiero gestionar tramos, para gestionar tramos.
== 4. Forma «Como…, quiero…, para…» (las que no tienen «, para»)
HC-8 · Fecha y autor sin suplantación
== 5. Rol de cada historia
HC-1: persona de consulta
HC-2: usuario
HC-3: persona de consulta
HC-4: persona de carga
HC-5: persona de carga
HC-6: persona de carga
HC-7: organismo
HC-8: organismo
HC-9: tutor
== 6. Tecnología en la línea de la historia (rol, acción, beneficio)
HC-7: panel,API
HC-9: contenedores
== 8. Remisiones por id
EJ-N5.9: 0 carpeta(s)
EJ-N7.7: 0 carpeta(s)
      1 T-N7.3.3
      1 T-N7.3.4
```

Sólo el `diff` contra el caso la marca. El paso 4 no la suma a las historias sin «para…», el paso 6 no encuentra tecnología, y el paso 5 muestra «usuario» como rol sin decir si es un rol del caso. Con una historia propia del lector, que no está en el caso, el `diff` tampoco tiene contra qué comparar. Un paso limpio no hace buena la historia: eso lo decide la revisión de un compañero.

## Lo que mostró la verificación

| Paso | Resultado | Qué se hace |
| --- | --- | --- |
| 1. Estructura | 9 historias, 9 fichas, 12 campos en cada una | Nada |
| 2. Copia | `diff` vacío: 40 líneas (9 historias y 31 criterios) iguales al caso | Nada |
| 3. Criterios | La ficha cuenta lo mismo que el texto en las nueve; 31 en total | Nada |
| 4. Forma | HC-8 no tiene «para…»: lo que sigue a «quiero…» es una condición («sin que nadie pueda registrar a nombre de otro»), no un beneficio | Se deja como en el caso; la ficha lo dice y la nota de HC-8 lo propone como ejercicio |
| 5. Rol | Persona de consulta (HC-1, HC-3), persona de carga (HC-2, HC-4 a HC-6), organismo (HC-7, HC-8) y tutor (HC-9). Ninguno es un componente | Nada. «Organismo» es quien pide, no quien usa: pregunta para el capítulo 3 |
| 6. Técnica en la historia | HC-7: «panel», «API»; HC-9: «contenedores» | Se deja: en HC-7 decir «ni desde el panel ni llamando a la API» es la necesidad (que no haya una puerta trasera), y en HC-9 «sólo con contenedores» es la condición del tutor |
| 7. Técnica en los criterios | HC-1.2 y HC-7.2: «API»; HC-7.3: «panel», «API»; HC-9.1: «contenedores», «README»; HC-9.3: «PostgreSQL», «PostGIS» | Se deja: un criterio puede nombrar dónde se demuestra. Es una pregunta para T-N7.3.4 |
| 8. Remisiones | EJ-N5.9 existe (`../../02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/`); T-N7.3.3 y T-N7.3.4, una vez cada uno | Nada |

## Lo que no se verificó

- **El diagrama `mermaid` de las épicas** no se vio dibujado: SIN VERIFICAR hasta que se publique y se capture.
- **La plantilla de historia de usuario** se tomó con sus campos y sus capítulos; si la plantilla publicada cambia un nombre de campo, el paso 1 lo va a mostrar con un 0.
- **La revisión de un compañero:** esta verificación la hizo quien armó el documento. La de otro, con la misma orden, queda para la revisión del capítulo.
