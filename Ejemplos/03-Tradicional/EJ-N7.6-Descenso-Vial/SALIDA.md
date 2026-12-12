# EJ-N7.6 · Salida

El descenso vial (`Descenso-Vial.md`) verificado contra su lista: los seis campos de cada paso, las quince preguntas, las historias del caso, las remisiones por id y las citas.

**No hay ejecución.** El ejemplo es un documento: no tiene código que compilar ni correr. Lo que sigue es la verificación del documento, con las órdenes que la muestran y su salida tal cual.

## Qué se verificó

- **Fecha:** 2026-12-09 (la hora exacta es la primera línea de la salida completa). Es la segunda verificación: la primera, a las 14:39, era de una versión anterior del documento; esta se rehízo después de corregir la sección del Plan que cita el paso 1 (§1) y la forma corta del paso 3.
- **Quién:** el autor del ejemplo, con asistencia de IA.
- **Documento verificado:** `Descenso-Vial.md`, con el `sha256` que imprime la primera orden. Si el archivo cambia, esta verificación deja de valer y se vuelve a hacer.
- **Dónde:** una copia del documento en una carpeta de trabajo, junto a `fuentes/`: copias locales del caso de estudio dado (versión 0.2.0), del marco de referencia, de la guía de estudio de Scrum de hdcm-dev/Lab-Documentos (revisión `82b2fe1`), del texto de la Scrum Guide (https://scrumguides.org/scrum-guide.html, bajada el 2026-12-09) y del Plan de Trabajo de la práctica profesional supervisada (PPS), que no está en este repositorio.
- **Herramientas:** `grep`, `awk`, `sed`, `sha256sum`, `wc` y Python 3, en Linux.

## La lista de verificación

| # | Qué pide la lista | Orden | Resultado |
| --- | --- | --- | --- |
| 1 | El documento tiene el índice, la forma de lectura, la tabla del recorrido, los quince pasos y las fuentes | `grep -n '^## '` | 15 secciones: los pasos 5 y 6 van juntos, y los pasos 9 a 12 van en una tabla |
| 2 | Cada paso en prosa trae los seis campos: pregunta, respuesta en el caso, qué no es, artefacto, tema y siguiente | `grep -c` por campo | 10 de cada uno: los pasos 1 a 4, 5 y 6, 7, 8, 13, 14 y 15 |
| 3 | Los pasos 9 a 12 traen los mismos campos en su tabla | `grep -n` de la cabecera; `grep -c` de las filas | La cabecera tiene pregunta, respuesta, qué no es, artefacto y tema; el siguiente va en la línea de abajo («9 → 10 → 11 → 12 → 13»). 8 filas que empiezan con 9 a 12: 4 de la tabla del recorrido y 4 de la del período |
| 4 | Cada una de las quince preguntas de la tabla del recorrido aparece también en su paso | `awk` y `grep -c -F` | Las 15 aparecen 2 veces: en la tabla y en su paso |
| 5 | Cada historia citada existe en el caso de estudio dado, con el mismo título | `grep -c -F` en el caso | HC-1 a HC-8: 1 de 1 cada una |
| 6 | Cada ejemplo citado existe | `grep` contra la lista de carpetas de `Ejemplos/` | EJ-N5.9, EJ-N7.5, EJ-N7.7, EJ-N7.8, EJ-N7.9 y EJ-N7.10 tienen carpeta. EJ-N7.2 no tiene carpeta porque es existente: está en hdcm-dev/Lab-Documentos, como dice «Fuentes» |
| 7 | Las remisiones a otras guías y capítulos van por id de tema o de unidad | `grep -o` de los ids | 16 temas y 5 unidades, todos por id |
| 8 | El documento no trae anclas ni rótulos de la bitácora de redacción | `grep -c -i -E` | 0 (el `rc=1` de `grep -c` significa «ninguna línea») |
| 9 | Cada texto entre comillas «…» que se presenta como cita está, literal, en su fuente | `python3 -I citas.py` | 26 de 36 encontradas. Las 10 restantes no son citas: son el rótulo «redacción de este ejemplo», los rótulos «malos» y «buenos», seis ejemplos malos o buenos (el problema como solución y su versión buena, la visión vaga, «Como API…», el reparto de capas y «Login, API, Base de datos») y el Sprint Goal del paso 10, que el documento rotula «redacción de este ejemplo» |

**Lo que queda SIN VERIFICAR:** que las anclas del índice abran su sección en el visor del repositorio. Se comprueba al publicar.

## El verificador de citas

`citas.py` busca cada texto entre «…» del documento en las fuentes, sin distinguir mayúsculas y con los espacios normalizados. Una cita con «…» se busca por partes.

```python
# Uso: python3 citas.py <documento> <fuente>... ; busca cada cita «…» del documento en las fuentes (espacios normalizados).
import re, sys
def norm(t): return re.sub(r'\s+', ' ', t.lower().replace('“','"').replace('”','"').replace('’',"'")).strip()
doc = open(sys.argv[1], encoding='utf-8').read()
fuentes = {f: norm(open(f, encoding='utf-8').read()) for f in sys.argv[2:]}
citas = re.findall(r'«([^»]+)»', doc)
ok = 0
for c in citas:
    partes = [norm(p).strip(' .') for p in c.split('…')]
    donde = [f for f, t in fuentes.items() if all(p in t for p in partes if p)]
    print(('ENCONTRADA en ' + ', '.join(donde)) if donde else 'NO ESTÁ en las fuentes', '|', c[:90])
    ok += bool(donde)
print(f'citas: {len(citas)}; encontradas: {ok}; no encontradas: {len(citas)-ok}')
```

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio.

````text
2026-12-09T20:29:27-03:00
$ sha256sum Descenso-Vial.md
9ba8b9d2010dde5e0dab4f90034784e1a90947be55092324e20a9045d5a7db21  Descenso-Vial.md
[rc=0]

$ grep -n '^## ' Descenso-Vial.md
9:## Índice
26:## Cómo se lee cada paso
39:## El recorrido en una tabla
59:## Paso 1 · Problema
74:## Paso 2 · Visión
92:## Paso 3 · Product Goal
117:## Paso 4 · Épicas
135:## Pasos 5 y 6 · Funcionalidades descubiertas e historias con criterios
156:## Paso 7 · Tareas por capa
165:## Paso 8 · Product Backlog
174:## Pasos 9 a 12 · El período
189:## Paso 13 · Casos y plan de pruebas
198:## Paso 14 · Incremento
218:## Paso 15 · Compromiso validado
227:## Fuentes
[rc=0]

$ for c in 'Preguntas\?' 'Respuesta en el caso' 'Qué no es' 'Artefactos\?' 'Temas\?' 'Siguiente'; do printf '%s: ' "$c"; grep -c "^- \*\*$c:" Descenso-Vial.md; done
Preguntas\?: 10
Respuesta en el caso: 10
Qué no es: 10
Artefactos\?: 10
Temas\?: 10
Siguiente: 10
[rc=0]

$ grep -n '^| # | Pregunta | Respuesta en el caso | Qué no es | Artefacto | Tema |' Descenso-Vial.md
178:| # | Pregunta | Respuesta en el caso | Qué no es | Artefacto | Tema |
[rc=0]

$ grep -c -E '^\| (9|10|11|12) \| ¿' Descenso-Vial.md
8
[rc=0]

$ awk -F' [|] ' '/^[|] [0-9]+ [|] ¿/ && n<15 {n++; print $2}' Descenso-Vial.md | while read -r q; do printf '%s veces: %s\n' "$(grep -c -F "$q" Descenso-Vial.md)" "$q"; done
2 veces: ¿Qué problema queremos resolver?
2 veces: ¿Qué producto imaginamos para resolverlo?
2 veces: ¿Cuál es el gran objetivo del producto en esta etapa?
2 veces: ¿Qué grandes capacidades necesita el producto?
2 veces: ¿Cómo sabemos qué necesita cada rol del sistema?
2 veces: ¿Qué puede hacer un usuario concreto?
2 veces: ¿Qué trabajo de implementación hace falta?
2 veces: ¿Qué trabajo conocido existe para hacer evolucionar el producto?
2 veces: ¿Qué subconjunto de ese trabajo vamos a completar ahora?
2 veces: ¿Qué valor concreto queremos entregar al finalizar este período (Sprint)?
2 veces: ¿Qué plan reúne el porqué, el qué y el cómo de este período (Sprint)?
2 veces: ¿Cómo vamos hacia el objetivo del período y qué hay que ajustar?
2 veces: ¿Cómo demuestro que la historia cumple sus criterios?
2 veces: ¿Qué versión demostrable sale de este período?
2 veces: ¿Qué resultado dio el período y qué se adapta?
[rc=0]

$ grep -o -E 'HC-[0-9] · [^|*;]+' Descenso-Vial.md | sed 's/ *$//' | sort -u | while read -r h; do printf '%s en el caso: %s\n' "$(grep -c -F "**$h**" fuentes/Caso-De-Estudio.md)" "$h"; done
1 en el caso: HC-1 · Consultar zonas y rutas
1 en el caso: HC-2 · Dar de alta un tramo con su superficie
1 en el caso: HC-3 · Consultar un tramo y los tramos de una ruta
1 en el caso: HC-4 · Modificar un tramo
1 en el caso: HC-5 · Dar de alta un bacheo sobre un tramo
1 en el caso: HC-6 · Modificar un bacheo
1 en el caso: HC-7 · Quien consulta ve todo y no modifica
1 en el caso: HC-8 · Fecha y autor sin suplantación
[rc=0]

$ grep -o -E 'EJ-N[0-9]+\.[0-9]+' Descenso-Vial.md | sort -u | while read -r e; do printf '%s -> %s\n' "$e" "$(grep -E "^$e-" ejemplos-del-repo.txt || echo 'carpeta no encontrada')"; done
EJ-N5.9 -> EJ-N5.9-Matriz-Y-Aceptacion
EJ-N7.10 -> EJ-N7.10-Gantt-Encuentros
EJ-N7.2 -> carpeta no encontrada
EJ-N7.5 -> EJ-N7.5-Idea-Y-Descubrimiento
EJ-N7.7 -> EJ-N7.7-Historias-Tramo-Bacheo
EJ-N7.8 -> EJ-N7.8-Backlog-Priorizado
EJ-N7.9 -> EJ-N7.9-Tareas-Por-Capa
[rc=0]

$ grep -o -E '\b[TU]-N[0-9]+\.[0-9]+(\.[0-9]+)?\b' Descenso-Vial.md | sort -u | tr '\n' ' '; echo
T-N5.6.3 T-N7.2.1 T-N7.2.2 T-N7.2.3 T-N7.3.1 T-N7.3.2 T-N7.3.3 T-N7.3.4 T-N7.5.1 T-N7.5.2 T-N7.5.3 T-N7.6.1 T-N7.6.2 T-N7.6.3 T-N7.6.4 T-N7.6.5 U-N5.6 U-N5.7 U-N7.4 U-N7.6 U-N7.7 
[rc=0]

$ grep -c -i -E 'fase [0-9]|turno|\bK[0-9]+\b|\bPP?-[0-9]+\b|PC:L|PA:L|\bART\b' Descenso-Vial.md
0
[rc=1]

$ python3 -I citas.py Descenso-Vial.md fuentes/Plan-De-Trabajo.md fuentes/scrum-guide.txt fuentes/Estudio-Guide.md fuentes/Caso-De-Estudio.md fuentes/Marco-De-Referencia.md
ENCONTRADA en fuentes/Marco-De-Referencia.md | del problema a las tareas del equipo
NO ESTÁ en las fuentes | redacción de este ejemplo
NO ESTÁ en las fuentes | malos
NO ESTÁ en las fuentes | buenos
ENCONTRADA en fuentes/Plan-De-Trabajo.md | El organismo necesita reemplazar su sistema vigente, el SAER, por un sistema web propio, d
NO ESTÁ en las fuentes | Necesitamos una pantalla de alta de tramos con un mapa.
NO ESTÁ en las fuentes | El organismo necesita registrar sus tramos y saber quién cargó cada uno.
ENCONTRADA en fuentes/Plan-De-Trabajo.md | sistema web propio, accesible desde cualquier máquina, de código abierto y documentado, qu
ENCONTRADA en fuentes/Estudio-Guide.md | Para [quién], que [necesita], el sistema [nombre del producto] es [qué tipo de sistema] qu
ENCONTRADA en fuentes/Estudio-Guide.md | si la visión se puede aplicar a cualquier producto, es demasiado vaga
NO ESTÁ en las fuentes | Un sistema moderno y eficiente para el organismo.
ENCONTRADA en fuentes/Plan-De-Trabajo.md | Iniciar … el desarrollo del módulo de red vial e inventario del Sistema de Gestión de la C
ENCONTRADA en fuentes/scrum-guide.txt | The Product Goal describes a future state of the product which can serve as a target for t
ENCONTRADA en fuentes/scrum-guide.txt | They must fulfill (or abandon) one objective before taking on the next.
ENCONTRADA en fuentes/Estudio-Guide.md, fuentes/Marco-De-Referencia.md | épica
ENCONTRADA en fuentes/Plan-De-Trabajo.md | al menos uno por perfil (carga de datos, técnico que usa QGIS, consulta)
ENCONTRADA en fuentes/Plan-De-Trabajo.md, fuentes/Caso-De-Estudio.md, fuentes/Marco-De-Referencia.md | dado, cuando, entonces
ENCONTRADA en fuentes/Estudio-Guide.md, fuentes/Caso-De-Estudio.md | Quiero…
NO ESTÁ en las fuentes | Como API, quiero una tabla de tramos
ENCONTRADA en fuentes/Plan-De-Trabajo.md | dominio, aplicación, infraestructura de datos, interfaz de programación y panel web
NO ESTÁ en las fuentes | uno hace la base, otro la API y otro el panel
ENCONTRADA en fuentes/Plan-De-Trabajo.md | lista priorizada de historias separada en compromiso, Bloques 1 a 3 del alcance de ampliac
ENCONTRADA en fuentes/scrum-guide.txt | an emergent, ordered list of what is needed to improve the product
ENCONTRADA en fuentes/Plan-De-Trabajo.md | Compromiso demostrado y validado contra su criterio de cierre (Anexo B)
ENCONTRADA en fuentes/Plan-De-Trabajo.md | fija sus hitos y puntos de encuentro en horas acumuladas y no en fechas
ENCONTRADA en fuentes/Plan-De-Trabajo.md, fuentes/Marco-De-Referencia.md | Horas acumuladas
NO ESTÁ en las fuentes | Quien carga da de alta un tramo con su superficie y un bacheo sobre él, y quien consulta l
NO ESTÁ en las fuentes | Login, API, Base de datos
ENCONTRADA en fuentes/Plan-De-Trabajo.md | hasta treinta minutos cada ocho horas trabajadas por el practicante
ENCONTRADA en fuentes/scrum-guide.txt | composed of the Sprint Goal (why), the set of Product Backlog items selected for the Sprin
ENCONTRADA en fuentes/Plan-De-Trabajo.md | tres incrementos —el primero, sin datos espaciales, es el del compromiso; el segundo y el 
ENCONTRADA en fuentes/scrum-guide.txt | Work cannot be considered part of an Increment unless it meets the Definition of Done.
ENCONTRADA en fuentes/scrum-guide.txt | The moment a Product Backlog item meets the Definition of Done, an Increment is born.
ENCONTRADA en fuentes/Plan-De-Trabajo.md | contra su criterio de cierre (Anexo B)
ENCONTRADA en fuentes/scrum-guide.txt | November 2020
ENCONTRADA en fuentes/Estudio-Guide.md | Paso 1 — Formalizar la Visión del producto
citas: 36; encontradas: 26; no encontradas: 10
[rc=0]

$ wc -m Descenso-Vial.md
20016 Descenso-Vial.md
[rc=0]
````
