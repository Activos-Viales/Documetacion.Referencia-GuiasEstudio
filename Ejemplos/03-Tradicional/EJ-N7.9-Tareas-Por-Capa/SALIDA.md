# EJ-N7.9 · Salida

La verificación de `TAREAS-HC-2.md` contra su lista (V1 a V8) y contra el campo «Tareas por capa» de la plantilla de historia de usuario de la guía 3. **No hay ejecución:** el ejemplo es un documento. Lo que se corrió son órdenes de texto (`grep`, `cut`, `awk`) sobre el documento, el catálogo `Ejemplos/README.md` y las carpetas de este repositorio.

## Qué se verificó

- **Fecha:** 2026-12-09, a las 20:31 (hora de Argentina). Rehecha después de dar a las tres tareas de cierre su «Está hecha cuando», de darle a t8 su remisión por id y de poner cada tarea en su propia rama corta (t7). La anterior, de las 14:35, miraba V5 sólo en las tareas por capa.
- **Quién:** quien construyó el ejemplo (redacción asistida por IA). No es la revisión de un compañero: esa queda para quien use el ejemplo (paso 3 de `README.md`).
- **Entorno:** `bash` y las herramientas de texto de GNU, en la carpeta del ejemplo; sin contenedores, sin SDK.
- **Contra qué:** la lista de verificación del propio documento (sección 5), la pregunta del campo «Tareas por capa» de la plantilla de historia de usuario (capítulo 3 de la guía 3), el texto de HC-2 en el caso de estudio de las guías (versión 0.2.0, `CASO` en la salida) y las ids de unidad en el temario de las guías (`TEMARIO`).

## Resultado

| Comprobación | Paso de la salida | Resultado |
| --- | --- | --- |
| Estructura: historia, análisis, tareas, porción, lista y fuentes | 1 | las cinco secciones y «Fuentes» |
| V1 · cada tarea cuelga de HC-2; el trabajo sin historia, aparte | 2, 3 | 8 tareas `HC-2-t…`; TT-1 y TT-2 en su propia tabla |
| V2 · una tarea por lo menos en cada una de las cinco capas | 2 | Dominio, Aplicación, Infraestructura, API y Panel: 1 cada una |
| V3 · cada criterio servido por una tarea por lo menos | 4 | HC-2.1 a HC-2.6: de 3 a 4 tareas cada uno |
| V4 · el orden de terminado | 5 | t1 y t2, punto 2; t3 y t4, punto 3; t5 (la pantalla), punto 3, «Empieza cuando t4 está hecha» |
| V5 · cada tarea dice cuándo está hecha | 6 | 8 de 8: las 5 tareas por capa, con una prueba que pasa o un recorrido que funciona; las 3 de cierre, con una demostración o un estado que se puede mirar (se imprimen: la orden muestra que la columna está llena, no que alcance) |
| V6 · ninguna tarea es sólo una tecnología | 7, 7b | 8 de 8 nombran la operación de la historia o una de sus reglas; control: las 3 tareas del contraejemplo, 0 de 3 |
| V7 · una sola persona por porción | 8 | lo dice la sección 4 |
| V8 · remisiones por id | 9, 10b | las 8 tareas remiten por id; los 11 ejemplos citados existen en este repositorio, y su fila del catálogo nombra los temas que cita el documento; las 6 unidades sin ejemplo en el catálogo existen en el temario |
| La historia, sin cambios | 10 | el texto citado de HC-2 aparece igual en el caso (1 coincidencia) |
| El campo «Tareas por capa» de la plantilla | 11 | el documento nombra el campo y su pregunta |
| Nada de la organización interna del trabajo en el repo | 12 | 0 coincidencias en `TAREAS-HC-2.md` y `README.md` |

**Límites.** Las comprobaciones son de texto: dicen que cada tarea nombra su capa, su criterio y su prueba, no que la descomposición sea la mejor. V6 se probó contra un control (el contraejemplo no la pasa), pero sigue siendo una búsqueda de palabras: la lectura de un compañero es la que la confirma. Que el `mermaid` de la sección 4 se dibuje queda SIN VERIFICAR.

## Cómo se repite

Desde la raíz del repositorio, con `CASO` y `TEMARIO` apuntando al caso de estudio y al temario de las guías, guardá el guion como `verificar.sh` fuera del repo y corrélo:

````bash

#!/usr/bin/env bash
# Verificación de EJ-N7.9 (documento, sin ejecución). Uso: bash verificar.sh "$PWD" "$CASO" "$TEMARIO"
R="$1"; export CASO="$2" TEMARIO="$3"
cd "$R/Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa" || exit 1
D=TAREAS-HC-2.md
run(){ echo "\$ $*"; bash -c "$*"; echo "[rc=$?]"; }
date -Iseconds
echo "### 1. Estructura"
run "grep -n '^## ' $D"
echo "### 2. Tareas de la historia y su capa (V1, V2)"
run "grep -c '^| HC-2-t[0-9]' $D"
run "grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f2,3"
run "for c in Dominio Aplicación Infraestructura API Panel; do printf '%s: ' \$c; grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f3 | grep -cw \"\$c\"; done"
echo "### 3. Trabajo técnico sin historia, aparte (V1)"
run "grep '^| TT-[0-9]' $D | cut -d'|' -f2,3"
echo "### 4. Cada criterio servido por al menos una tarea (V3)"
run "for k in 1 2 3 4 5 6; do printf 'HC-2.%s: ' \$k; grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f5 | grep -c -e \"HC-2.\$k\\b\" -e 'Los seis'; done"
echo "### 5. Orden y punto de terminado (V4)"
run "grep '^| HC-2-t[1-8] ' $D | awk -F'|' '{n=(NF>8)?7:5; gsub(/^ +| +\$/,\"\",\$2); gsub(/^ +| +\$/,\"\",\$n); print \$2\" -> punto \"\$n}'"
run "grep -o 'Empieza cuando t4 está hecha' $D"
echo "### 6. Cuándo está hecha (V5)"
run "grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f6 | grep -c -i -e 'pruebas\\? .*pasa' -e 'funciona'"
run "grep '^| HC-2-t[6-8] ' $D | cut -d'|' -f2,4"
echo "### 7. Ninguna tarea es sólo una tecnología: cada una nombra la operación de la historia o una de sus reglas (V6)"
run "grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f2,4 | cut -c1-100; grep '^| HC-2-t[6-8] ' $D | cut -d'|' -f2,3 | cut -c1-100"
run "{ grep '^| HC-2-t[1-5] ' $D | cut -d'|' -f4; grep '^| HC-2-t[6-8] ' $D | cut -d'|' -f3; } | grep -c -i -E 'regla|alta|código|progresiva|rechaz|criterio|ruta existe'"
echo "### 7b. Control: las tareas del contraejemplo (repartir capas entre personas) no pasan la misma prueba"
run "grep -E '^\\| [123] \\|' $D | cut -d'|' -f3"
run "grep -E '^\\| [123] \\|' $D | cut -d'|' -f3 | grep -c -i -E 'regla|alta|código|progresiva|rechaz|criterio|ruta existe'"
echo "### 8. Una persona por porción (V7)"
run "grep -o 'una sola persona' $D"
echo "### 9. Remisiones por id (V8): cada ejemplo citado existe y su fila del catálogo nombra el tema"
for e in EJ-N1.11 EJ-N1.12 EJ-N1.13 EJ-N2.7 EJ-N3.3 EJ-N3.16 EJ-N4.10 EJ-N5.7 EJ-N5.8 EJ-N5.9 EJ-N7.10; do
  grep -q "$e" "$D" || { echo "$e: no citado"; continue; }
  dir=$(ls -d "$R"/Ejemplos/0[123]-*/"$e"-* 2>/dev/null | head -1)
  temas=$(grep "^| $e |" "$R/Ejemplos/README.md" | cut -d'|' -f4 | sed 's/^ *//;s/ *$//')
  echo "$e -> ${dir#$R/} · temas del catálogo: $temas"
done
echo "### 10. La historia, igual que en el caso (CASO = el caso de estudio de las guías, versión 0.2.0)"
run 'grep -cF "$(grep "^> \*\*HC-2" TAREAS-HC-2.md | sed "s/^> //")" "$CASO"'
echo "### 10b. Unidades remitidas que no tienen ejemplo en el catálogo, en el temario de las guías (TEMARIO)"
run 'for u in U-N1.2 U-N1.5 U-N6.1 U-N6.2 U-N6.5 U-N7.7; do printf "%s: " $u; grep -c "^| $u " "$TEMARIO"; done'
echo "### 11. Campo «Tareas por capa» de la plantilla: su pregunta"
run "grep -n 'capa por capa' $D"
echo "### 12. Nada de lo que no va en el repo"
run "grep -c -E 'PC:L|PA:L|ART|fase [0-9]|turno|K[0-9]+|PP-[0-9]' $D README.md"
date -Iseconds
````

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); `grep -c` termina con `rc=1` cuando cuenta 0, que en los pasos 7b y 12 es lo esperado.

````text
2026-12-09T20:31:23-03:00
### 1. Estructura
$ grep -n '^## ' TAREAS-HC-2.md
5:## Índice
13:## 1. La historia
32:## 2. El análisis que corre en paralelo
58:## 3. Las tareas por capa
84:## 4. La porción vertical
114:## 5. Lista de verificación
129:## Fuentes
[rc=0]
### 2. Tareas de la historia y su capa (V1, V2)
$ grep -c '^| HC-2-t[0-9]' TAREAS-HC-2.md
8
[rc=0]
$ grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f2,3
 HC-2-t1 | Dominio 
 HC-2-t2 | Aplicación 
 HC-2-t3 | Infraestructura 
 HC-2-t4 | API 
 HC-2-t5 | Panel 
[rc=0]
$ for c in Dominio Aplicación Infraestructura API Panel; do printf '%s: ' $c; grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f3 | grep -cw "$c"; done
Dominio: 1
Aplicación: 1
Infraestructura: 1
API: 1
Panel: 1
[rc=0]
### 3. Trabajo técnico sin historia, aparte (V1)
$ grep '^| TT-[0-9]' TAREAS-HC-2.md | cut -d'|' -f2,3
 TT-1 | El esqueleto: un proyecto por capa, sus proyectos de prueba y la regla de dependencia 
 TT-2 | La base PostgreSQL con PostGIS en contenedor, con su preparación versionada 
[rc=0]
### 4. Cada criterio servido por al menos una tarea (V3)
$ for k in 1 2 3 4 5 6; do printf 'HC-2.%s: ' $k; grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f5 | grep -c -e "HC-2.$k\b" -e 'Los seis'; done
HC-2.1: 4
HC-2.2: 4
HC-2.3: 3
HC-2.4: 3
HC-2.5: 4
HC-2.6: 4
[rc=0]
### 5. Orden y punto de terminado (V4)
$ grep '^| HC-2-t[1-8] ' TAREAS-HC-2.md | awk -F'|' '{n=(NF>8)?7:5; gsub(/^ +| +$/,"",$2); gsub(/^ +| +$/,"",$n); print $2" -> punto "$n}'
HC-2-t1 -> punto 2
HC-2-t2 -> punto 2
HC-2-t3 -> punto 3
HC-2-t4 -> punto 3
HC-2-t5 -> punto 3 (el «recién entonces»)
HC-2-t6 -> punto 1
HC-2-t7 -> punto 4
HC-2-t8 -> punto 6
[rc=0]
$ grep -o 'Empieza cuando t4 está hecha' TAREAS-HC-2.md
Empieza cuando t4 está hecha
[rc=0]
### 6. Cuándo está hecha (V5)
$ grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f6 | grep -c -i -e 'pruebas\? .*pasa' -e 'funciona'
5
[rc=0]
$ grep '^| HC-2-t[6-8] ' TAREAS-HC-2.md | cut -d'|' -f2,4
 HC-2-t6 | El compañero vio la demostración de los seis criterios, y cada uno tiene en la matriz un caso que pasa 
 HC-2-t7 | Las cinco tareas están en la rama principal con su revisión aprobada, y el sistema levanta desde cero con el alta adentro 
 HC-2-t8 | El `README.md` y la documentación dicen cómo se da de alta un tramo, y el registro de avance anota HC-2 
[rc=0]
### 7. Ninguna tarea es sólo una tecnología: cada una nombra la operación de la historia o una de sus reglas (V6)
$ grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f2,4 | cut -c1-100; grep '^| HC-2-t[6-8] ' TAREAS-HC-2.md | cut -d'|' -f2,3 | cut -c1-100
 HC-2-t1 | Escribir las reglas del tramo: el formato del código, la superficie del catálogo, las p
 HC-2-t2 | Escribir el caso de uso del alta: rechaza el código repetido y la ruta que no existe ant
 HC-2-t3 | Guardar el tramo y responder si la ruta existe en PostgreSQL con PostGIS: el mapeo, la mi
 HC-2-t4 | Publicar el alta y la consulta por id: el contrato de entrada, 201 al alta válida, 400 a
 HC-2-t5 | Construir la pantalla del alta: llama a la API sólo con el contrato, muestra cada rechaz
 HC-2-t6 | Demostrar los seis criterios ante un compañero, con la matriz criterio → caso 
 HC-2-t7 | Comprobar que el sistema levanta desde cero con el alta integrada. Cada tarea de t1 a t5 
 HC-2-t8 | Dejar al día el `README.md`, la documentación del alta y el registro de avance 
[rc=0]
$ { grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f4; grep '^| HC-2-t[6-8] ' TAREAS-HC-2.md | cut -d'|' -f3; } | grep -c -i -E 'regla|alta|código|progresiva|rechaz|criterio|ruta existe'
8
[rc=0]
### 7b. Control: las tareas del contraejemplo (repartir capas entre personas) no pasan la misma prueba
$ grep -E '^\| [123] \|' TAREAS-HC-2.md | cut -d'|' -f3
 «Crear las tablas» de tramos, bacheos y rutas 
 «Hacer la API» de todo 
 «Hacer las pantallas» de todo 
[rc=0]
$ grep -E '^\| [123] \|' TAREAS-HC-2.md | cut -d'|' -f3 | grep -c -i -E 'regla|alta|código|progresiva|rechaz|criterio|ruta existe'
0
[rc=1]
### 8. Una persona por porción (V7)
$ grep -o 'una sola persona' TAREAS-HC-2.md
una sola persona
[rc=0]
### 9. Remisiones por id (V8): cada ejemplo citado existe y su fila del catálogo nombra el tema
EJ-N1.11 -> Ejemplos/01-Clean/EJ-N1.11-Esqueleto · temas del catálogo: T-N1.2.1, T-N1.6.1
EJ-N1.12 -> Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo · temas del catálogo: T-N1.4.1 a T-N1.4.4
EJ-N1.13 -> Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo · temas del catálogo: T-N1.5.1 a T-N1.5.3
EJ-N2.7 -> Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario · temas del catálogo: T-N2.1.1 a T-N2.1.5; T-N2.2.1; T-N2.3.1 (segunda parte)
EJ-N3.3 -> Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo · temas del catálogo: T-N3.1.2, T-N3.1.3
EJ-N3.16 -> Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo · temas del catálogo: T-N3.1.5
EJ-N4.10 -> Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo · temas del catálogo: T-N4.2.1 a T-N4.2.3
EJ-N5.7 -> Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto · temas del catálogo: T-N5.2.1; T-N5.1.1 lo anuncia
EJ-N5.8 -> Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App · temas del catálogo: T-N5.4.1 a T-N5.4.3
EJ-N5.9 -> Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion · temas del catálogo: T-N5.6.1, T-N5.6.3, T-N5.6.4; T-N5.7.1 (criterio de salida)
EJ-N7.10 -> Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros · temas del catálogo: T-N7.7.1 a T-N7.7.3
### 10. La historia, igual que en el caso (CASO = el caso de estudio de las guías, versión 0.2.0)
$ grep -cF "$(grep "^> \*\*HC-2" TAREAS-HC-2.md | sed "s/^> //")" "$CASO"
1
[rc=0]
### 10b. Unidades remitidas que no tienen ejemplo en el catálogo, en el temario de las guías (TEMARIO)
$ for u in U-N1.2 U-N1.5 U-N6.1 U-N6.2 U-N6.5 U-N7.7; do printf "%s: " $u; grep -c "^| $u " "$TEMARIO"; done
U-N1.2: 1
U-N1.5: 1
U-N6.1: 1
U-N6.2: 1
U-N6.5: 1
U-N7.7: 1
[rc=0]
### 11. Campo «Tareas por capa» de la plantilla: su pregunta
$ grep -n 'capa por capa' TAREAS-HC-2.md
64:En la plantilla de historia de usuario de la guía 3, esta tabla llena el campo «Tareas por capa», que responde a la pregunta «¿Qué trabajo de implementación pide, capa por capa?».
[rc=0]
### 12. Nada de lo que no va en el repo
$ grep -c -E 'PC:L|PA:L|ART|fase [0-9]|turno|K[0-9]+|PP-[0-9]' TAREAS-HC-2.md README.md
TAREAS-HC-2.md:0
README.md:0
[rc=1]
2026-12-09T20:31:23-03:00
````
