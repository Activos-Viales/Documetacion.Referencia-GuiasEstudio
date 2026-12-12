# EJ-N7.10 · Salida

El plan por horas de la porción B (`Plan-Por-Horas-Porcion-B.md`) y su contraejemplo (`Contraejemplo.md`), verificados como documento.

**No hay ejecución.** El ejemplo es un documento: no se compila ni se corre. Esta salida registra lo que se verificó del documento, con las órdenes y lo que imprimieron.

## Qué se verificó

- **Fecha:** 2026-12-09, a las 20:28 (hora de Argentina). La primera verificación, de las 14:36, tenía las verificaciones 1 a 9 y un programa que sólo sumaba las barras; esta la reemplaza entera.
- **Quién:** quien verificó el documento, con asistencia de IA.
- **Con qué:** `grep`, `sed`, `awk`, `date` y Python 3.13.5 (`python3 --version`, verificación 0) sobre los archivos de esta carpeta, sin contenedor. El programa de Python lee el primer `gantt` del documento y calcula la hora de inicio y de fin de cada barra y de cada hito, siguiendo el inicio explícito o el `after` y la duración en `s` (una hora por segundo, como el eje). Después compara la hora de cada hito con la que dice su rótulo («· NN h») y mira que el Encuentro 4 caiga a las 60. No es mermaid: reproduce la cuenta, no el dibujo.

## Resultado

| # | Qué se verificó | Plan de la porción B | Contraejemplo |
| --- | --- | --- | --- |
| 1 | Estructura: siete secciones e índice; diagramas mermaid | 7 secciones; 2 `gantt` (el plan y el seguimiento) | 1 `gantt` |
| 2 | La unidad del eje | `dateFormat X` y `axisFormat %s` en los dos `gantt`: horas acumuladas | `dateFormat YYYY-MM-DD`: un calendario (error 1, encontrado) |
| 3 | Hitos sin duración | Todos los `milestone` terminan en `0s` (la única línea que aparece es la del texto que lo explica) | 3 Encuentros de `1d` (error 2, encontrado) |
| 4 | Riesgos y dependencias como tarea | Ninguno | 1 barra «Riesgo» (error 3, encontrado) |
| 5 | Las horas del plan, y cada hito contra su rótulo | Encuentros a 16, 32, 51 y 60; contrastes a 32, 36 y 45; el bacheo de 39 a 45, después del hito del tramo de A (39); los siete hitos caen en la hora de su rótulo y `m4` a las 60; las barras de la porción B suman 60 horas | Falla provocada (5b), en una copia en memoria del plan con el bacheo `after t5b`: tres hitos fuera de su hora y `m4` a las 57, aunque la suma sigue dando 60 |
| 6 | El rótulo de cada Encuentro dice su hora | 16, 32, 51 y 60 h | — |
| 7 | Las identificadoras de la unidad, en el texto | «no es trabajo y no tiene duración», «horas acumuladas», «No tiene fechas», «se declaran al armar el plan y se vigilan» | — |
| 8 | Remisiones por id | T-N7.7.1 a T-N7.7.3, U-N7.7, U-N7.5, E1, E2 y E7 | — |
| 9 | Nada de la bitácora ni de fuentes privadas | 0 coincidencias en los tres archivos | 0 |
| 10 | Los contrastes con su hora en el rótulo | 32, 36 y 45 h | — |
| 11 | «Qué se comprueba» en cada hito (sección 4) | Los seis hitos de la tabla tienen la casilla llena | — |
| 12 | Cada `after` a otra porción con su fila D-, y cada riesgo con efecto, hito y mitigación | Un solo `after` a otra porción (`b1`, `after ma`), con su fila D-4 «Porción A, 39 h de A»; R-1 a R-5 con las tres casillas llenas | — |

**El dibujo de los `gantt`: SIN VERIFICAR.** No se capturó en un visor: se captura al publicar el repositorio. La forma `dateFormat X` con `axisFormat %s`, `tickInterval 10second` y los hitos de `0s` es la misma de la Figura 2 del Plan de Trabajo, que se dibuja con el eje de 0 a 60; que estos dos `gantt` se dibujen igual no se comprobó.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); `grep` devuelve `rc=1` cuando no encuentra nada, que en las verificaciones 4 y 9 es lo esperado. La primera y la última línea son la hora de inicio y de fin. La verificación 5 copia el programa de la sección siguiente a `simular.py`, lo corre con la misma orden que da el capítulo y, al final, lo borra. Las verificaciones 11 y 12 miran que cada casilla esté llena, no lo que dice.

````text
2026-12-09T20:28:58-03:00
### 0. El intérprete
$ python3 --version
Python 3.13.5
[rc=0]
### 1. Estructura del documento
$ grep -n '^## ' Plan-Por-Horas-Porcion-B.md
7:## Índice
17:## 1. La unidad del plan: horas acumuladas
23:## 2. Las horas del compromiso
40:## 3. El gantt de la porción B
81:## 4. Los hitos
96:## 5. Las dependencias y los riesgos
121:## 6. El seguimiento a las 41 horas (ILUSTRATIVO)
157:## 7. Cómo se arma el de otra porción
[rc=0]
$ grep -c '^```mermaid' Plan-Por-Horas-Porcion-B.md Contraejemplo.md
Plan-Por-Horas-Porcion-B.md:2
Contraejemplo.md:1
[rc=0]
### 2. La unidad: horas, no fechas
$ grep -n 'dateFormat\|axisFormat' Plan-Por-Horas-Porcion-B.md Contraejemplo.md
Plan-Por-Horas-Porcion-B.md:46:    dateFormat X
Plan-Por-Horas-Porcion-B.md:47:    axisFormat %s
Plan-Por-Horas-Porcion-B.md:76:- `dateFormat X` y `axisFormat %s`: mermaid no tiene una unidad «hora acumulada», así que cada hora se escribe como un segundo contado desde 0 y el eje muestra ese número. Es la misma forma que usa la Figura 2 del Plan. Una duración `8s` se lee «8 horas».
Plan-Por-Horas-Porcion-B.md:129:    dateFormat X
Plan-Por-Horas-Porcion-B.md:130:    axisFormat %s
Contraejemplo.md:7:    dateFormat YYYY-MM-DD
Contraejemplo.md:8:    axisFormat %d/%m
Contraejemplo.md:21:| 1 | Un calendario por fechas | `dateFormat YYYY-MM-DD` y días (`4d`) | El Plan fija hitos y Encuentros en horas acumuladas de cada practicante, no en fechas: la fecha queda en el registro de avance |
[rc=0]
### 3. Los hitos sin duración (líneas milestone que NO terminan en 0s)
$ grep -n 'milestone' Plan-Por-Horas-Porcion-B.md | grep -v ', 0s$'
77:- Cada hito lleva `milestone` y dura `0s`: es un instante, no un tramo de trabajo.
[rc=0]
$ grep -n 'milestone' Contraejemplo.md | grep -v ', 0s$'
11:    Encuentro 1                                   :milestone, m1, after f1, 1d
13:    Encuentro 2                                   :milestone, m2, after f2, 1d
16:    Encuentro 3                                   :milestone, m3, after b1, 1d
[rc=0]
### 4. Riesgos o dependencias dibujados como tarea
$ grep -nE '^ +(Riesgo|Dependencia)[^:]*:' Plan-Por-Horas-Porcion-B.md
[rc=1]
$ grep -nE '^ +(Riesgo|Dependencia)[^:]*:' Contraejemplo.md
14:    Riesgo · el tramo de A llega tarde            :r1, after m2, 2d
[rc=0]
### 5. Las horas de cada barra y cada hito del primer gantt, y cada hito contra su rótulo (simulación de start/after/duración)
$ sed -n '/^```python$/,/^```$/p' SALIDA.md | sed '1d;$d' > simular.py
[rc=0]
$ python3 -I - Plan-Por-Horas-Porcion-B.md < simular.py
  0-16  barra f1   Tareas 1 y 2 · relevamiento, modelado y catálogo
 16-16  hito  m1   Encuentro 1 · catálogo validado · 16 h
 16-24  barra t5a  Tarea 5 · entorno y armado del esqueleto
 24-32  barra f2   Tareas 3 y 4 · arquitectura, informe preliminar y plan
 32-32  hito  m2   Encuentro 2 · diseño aprobado · primer contraste · 32 h
 32-36  barra t5b  Tarea 5 · presentaciones y primer cambio en pares
 36-36  hito  m25  Primera integración aprobada · segundo contraste · 36 h
 36-39  barra b0   Patrón común contra la entidad de ejemplo
 39-39  hito  ma   A integra el tramo · 39 h de A
 39-45  barra b1   Bacheo por capas · tareas 6 y 7
 45-45  hito  mb   B integra el bacheo · tercer contraste · 45 h
 45-49  barra b2   Aceptación y usabilidad breve · tarea 8
 49-51  barra rs   Reserva
 51-51  hito  m3   Encuentro 3 · compromiso demostrado · 51 h
 51-57  barra t9   Tarea 9 · documentación, estudio y traspaso
 57-60  barra t10  Tarea 10 · demostración, exposición y defensa
 60-60  hito  m4   Encuentro 4 · cierre del compromiso · 60 h
cada hito contra la hora de su rótulo («· NN h»):
  m1   cae a las 16, el rótulo dice 16: bien
  m2   cae a las 32, el rótulo dice 32: bien
  m25  cae a las 36, el rótulo dice 36: bien
  ma   cae a las 39, el rótulo dice 39: bien
  mb   cae a las 45, el rótulo dice 45: bien
  m3   cae a las 51, el rótulo dice 51: bien
  m4   cae a las 60, el rótulo dice 60: bien
hitos fuera de su hora: 0; m4 a las 60: sí
suma de las barras que no son de otra porción ni se solapan (f1,t5a,f2,t5b,b0,b1,b2,rs,t9,t10): 60
[rc=0]
#### 5b. Falla provocada: el bacheo empieza after t5b (barras solapadas), en una copia en memoria
$ python3 -I - <(sed 's/:crit, b1, after ma, 6s/:crit, b1, after t5b, 6s/' Plan-Por-Horas-Porcion-B.md) < simular.py | tail -n 10
cada hito contra la hora de su rótulo («· NN h»):
  m1   cae a las 16, el rótulo dice 16: bien
  m2   cae a las 32, el rótulo dice 32: bien
  m25  cae a las 36, el rótulo dice 36: bien
  ma   cae a las 39, el rótulo dice 39: bien
  mb   cae a las 42, el rótulo dice 45: MAL
  m3   cae a las 48, el rótulo dice 51: MAL
  m4   cae a las 57, el rótulo dice 60: MAL
hitos fuera de su hora: 3; m4 a las 60: NO
suma de las barras que no son de otra porción ni se solapan (f1,t5a,f2,t5b,b0,b1,b2,rs,t9,t10): 60
[rc=0]
### 6. Hitos con su hora en el rótulo
$ grep -noE 'Encuentro [1-4][^:]*· (16|32|51|60) h' Plan-Por-Horas-Porcion-B.md
52:Encuentro 1 · catálogo validado · 16 h
55:Encuentro 2 · diseño aprobado · primer contraste · 32 h
68:Encuentro 3 · compromiso demostrado · 51 h
72:Encuentro 4 · cierre del compromiso · 60 h
144:Encuentro 3 · 51 h
[rc=0]
### 7. Las identificadoras de la unidad
$ grep -noE 'no es trabajo y no tiene duración|horas acumuladas|se declaran al armar el plan y se vigilan|No tiene fechas' Plan-Por-Horas-Porcion-B.md
9:horas acumuladas
17:horas acumuladas
19:horas acumuladas
19:No tiene fechas
83:no es trabajo y no tiene duración
98:se declaran al armar el plan y se vigilan
[rc=0]
### 8. Remisiones por id
$ grep -oE 'U-N7\.[0-9]|T-N7\.7\.[1-3]|\bE[127]\b' README.md Plan-Por-Horas-Porcion-B.md | sort | uniq -c
      1 Plan-Por-Horas-Porcion-B.md:E1
      2 Plan-Por-Horas-Porcion-B.md:E2
      1 Plan-Por-Horas-Porcion-B.md:T-N7.7.1
      1 Plan-Por-Horas-Porcion-B.md:T-N7.7.2
      1 Plan-Por-Horas-Porcion-B.md:T-N7.7.3
      1 README.md:E1
      2 README.md:E2
      2 README.md:E7
      1 README.md:T-N7.7.1
      1 README.md:T-N7.7.2
      1 README.md:T-N7.7.3
      1 README.md:U-N7.5
      1 README.md:U-N7.7
[rc=0]
### 9. Nada de la bitácora ni de fuentes privadas
$ grep -nE 'PC:|PA:|PG:|\bART\b|\bK[0-9]+\b|\bPP?-[0-9]|con turno|[Ff]ase 1[0-9]{3}|SAER|IDEA|github\.com|SIGMAVIAL' README.md Plan-Por-Horas-Porcion-B.md Contraejemplo.md
[rc=1]
### 10. Los contrastes con su hora en el rótulo
$ grep -noE '(primer|segundo|tercer) contraste · (32|36|45) h' Plan-Por-Horas-Porcion-B.md
55:primer contraste · 32 h
59:segundo contraste · 36 h
65:tercer contraste · 45 h
[rc=0]
### 11. «Qué se comprueba» en cada hito (tabla de la sección 4)
$ sed -n '/^## 4\./,/^## 5\./p' Plan-Por-Horas-Porcion-B.md | awk -F'|' '/^\| / && !/^\| (Hito|---)/ {q=$4; gsub(/ /,"",q); print $2 "|" $3 "| qué se comprueba: " (q!="" ? "sí" : "NO")}'
 Encuentro 1 | 16 | qué se comprueba: sí
 Encuentro 2 · primer contraste | 32 | qué se comprueba: sí
 Primera integración aprobada · segundo contraste | 36 | qué se comprueba: sí
 B integra el bacheo · tercer contraste | 45 | qué se comprueba: sí
 Encuentro 3 | 51 | qué se comprueba: sí
 Encuentro 4 | 60 | qué se comprueba: sí
[rc=0]
### 12. Cada after a otra porción con su fila D-, y cada riesgo con efecto, hito y mitigación
$ grep -n 'section Otra porción' -A1 Plan-Por-Horas-Porcion-B.md | head -n 2
60:    section Otra porción
61-    A integra el tramo · 39 h de A                            :milestone, ma, 39, 0s
[rc=0]
$ grep -nE ', after ma,' Plan-Por-Horas-Porcion-B.md
64:    Bacheo por capas · tareas 6 y 7                           :crit, b1, after ma, 6s
[rc=0]
$ awk -F'|' '/^\| D-[0-9]/ {print $2 "| de quién:" $4 "| hora:" $5}' Plan-Por-Horas-Porcion-B.md
 D-1 | de quién: Los tres, con el tutor de la entidad | hora: Encuentro 1, 16 h 
 D-2 | de quién: Los tres | hora: Encuentro 2, 32 h 
 D-3 | de quién: Los tres, cada uno su parte | hora: 36 h 
 D-4 | de quién: Porción A | hora: 39 h de A 
[rc=0]
$ awk -F'|' '/^\| R-[0-9]/ {e=$4; m=$6; gsub(/ /,"",e); gsub(/ /,"",m); print $2 "| efecto: " (e!="" ? "sí" : "NO") " | se mira en:" $5 "| mitigación: " (m!="" ? "sí" : "NO")}' Plan-Por-Horas-Porcion-B.md
 R-1 | efecto: sí | se mira en: 39 h (D-4) | mitigación: sí
 R-2 | efecto: sí | se mira en: 32, 36 y 45 h | mitigación: sí
 R-3 | efecto: sí | se mira en: 45 h | mitigación: sí
 R-4 | efecto: sí | se mira en: 45 h | mitigación: sí
 R-5 | efecto: sí | se mira en: 51 h | mitigación: sí
[rc=0]
$ rm simular.py
[rc=0]
2026-12-09T20:28:58-03:00
````

## El programa de la verificación 5

Se copia a un archivo, `simular.py`, y se corre desde esta carpeta con `python3 -I - Plan-Por-Horas-Porcion-B.md < simular.py`. Las líneas de los hitos y la de `hitos fuera de su hora` sirven para el plan de cualquier porción; la suma, sólo para los nombres de la porción B (`f1` … `t10`): con otros nombres, el programa lo dice y no la calcula.

```python
import re,sys
t=open(sys.argv[1],encoding='utf-8').read()
g=re.findall(r'```mermaid\n(.*?)```',t,re.S)[0]
fin={};rows=[]
lines=[l for l in g.splitlines() if ':' in l and not l.strip().startswith(('dateFormat','axisFormat','tickInterval','todayMarker','section'))]
pend=lines[:]
while pend:
    resto=[]
    for l in pend:
        nombre,attr=l.rsplit(':',1)
        a=[x.strip() for x in attr.split(',')]
        tags=[x for x in a if x in('milestone','crit','done','active')]
        a=[x for x in a if x not in tags]
        id_,ini,dur=a
        if ini.startswith('after'):
            dep=ini.split()[1]
            if dep not in fin: resto.append(l); continue
            ini=fin[dep]
        else: ini=int(ini)
        d=int(dur.rstrip('s')); fin[id_]=ini+d
        rows.append((ini,ini+d,id_,'hito' if 'milestone' in tags else 'barra',nombre.strip()))
    if len(resto)==len(pend): print('sin resolver:',resto); break
    pend=resto
for r in sorted(rows): print(f'{r[0]:>3}-{r[1]:<3} {r[3]:<5} {r[2]:<4} {r[4]}')
print('cada hito contra la hora de su rótulo («· NN h»):')
mal=0
for r in sorted(rows):
    if r[3]!='hito': continue
    h=re.search(r'· (\d+) h',r[4]); h=int(h.group(1)) if h else None
    ok=h==r[0]; mal+=not ok
    print(f'  {r[2]:<4} cae a las {r[0]:>2}, el rótulo dice {h if h is not None else "nada":>2}: {"bien" if ok else "MAL"}')
print(f'hitos fuera de su hora: {mal}; m4 a las 60: {"sí" if fin.get("m4")==60 else "NO"}')
ids=['f1','t5a','f2','t5b','b0','b1','b2','rs','t9','t10']
if all(k in fin for k in ids): print('suma de las barras que no son de otra porción ni se solapan (f1,t5a,f2,t5b,b0,b1,b2,rs,t9,t10):', sum(fin[k]-[x for x in rows if x[2]==k][0][0] for k in ids))
else: print('suma: no se calcula, los nombres no son los de la porción B (f1 … t10)')
```
