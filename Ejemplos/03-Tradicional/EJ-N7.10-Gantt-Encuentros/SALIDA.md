# EJ-N7.10 · Salida

El plan por horas de la porción B (`Plan-Por-Horas-Porcion-B.md`) y su contraejemplo (`Contraejemplo.md`), verificados como documento.

**No hay ejecución.** El ejemplo es un documento: no se compila ni se corre. Esta salida registra lo que se verificó del documento, con las órdenes y lo que imprimieron.

## Qué se verificó

- **Fecha:** 2026-12-09, a las 14:36 (hora de Argentina).
- **Quién:** el ejecutor del capítulo U-N7.7, al construir el ejemplo.
- **Con qué:** `grep`, `date` y `python3` sobre los archivos de esta carpeta, sin contenedor. El programa de Python lee el primer `gantt` del documento y calcula la hora de inicio y de fin de cada barra y de cada hito, siguiendo el inicio explícito o el `after` y la duración en `s` (una hora por segundo, como el eje). No es mermaid: reproduce la cuenta, no el dibujo.

## Resultado

| # | Qué se verificó | Plan de la porción B | Contraejemplo |
| --- | --- | --- | --- |
| 1 | Estructura: siete secciones e índice; diagramas mermaid | 7 secciones; 2 `gantt` (el plan y el seguimiento) | 1 `gantt` |
| 2 | La unidad del eje | `dateFormat X` y `axisFormat %s` en los dos `gantt`: horas acumuladas | `dateFormat YYYY-MM-DD`: un calendario (error 1, encontrado) |
| 3 | Hitos sin duración | Todos los `milestone` terminan en `0s` (la única línea que aparece es la del texto que lo explica) | 3 Encuentros de `1d` (error 2, encontrado) |
| 4 | Riesgos y dependencias como tarea | Ninguno | 1 barra «Riesgo» (error 3, encontrado) |
| 5 | Las horas del plan | Encuentros a 16, 32, 51 y 60; contrastes a 32, 36 y 45; el bacheo de 39 a 45, después del hito del tramo de A (39); las barras suman 60 horas | — |
| 6 | El rótulo de cada Encuentro dice su hora | 16, 32, 51 y 60 h | — |
| 7 | Las identificadoras de la unidad, en el texto | «no es trabajo y no tiene duración», «horas acumuladas», «No tiene fechas», «se declaran al armar el plan y se vigilan» | — |
| 8 | Remisiones por id | T-N7.7.1 a T-N7.7.3, U-N7.7, U-N7.5, E1, E2 y E7 | — |
| 9 | Nada de la bitácora ni de fuentes privadas | 0 coincidencias en los tres archivos | 0 |

**El dibujo de los `gantt`: SIN VERIFICAR.** No se capturó en un visor: se captura al publicar el repositorio. La forma `dateFormat X` con `axisFormat %s`, `tickInterval 10second` y los hitos de `0s` es la misma de la Figura 2 del Plan de Trabajo, que se dibuja con el eje de 0 a 60; que estos dos `gantt` se dibujen igual no se comprobó.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); `grep` devuelve `rc=1` cuando no encuentra nada, que en las verificaciones 4 y 9 es lo esperado. La primera y la última línea son la hora de inicio y de fin. La orden 5 corre el programa de la sección siguiente.

````text
2026-12-09T14:36:08-03:00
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
### 5. Las horas de cada barra y cada hito del primer gantt (simulación de start/after/duración)
$ python3 -I - Plan-Por-Horas-Porcion-B.md  # (programa en SALIDA.md)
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
2026-12-09T14:36:08-03:00
````

## El programa de la verificación 5

Se corre desde esta carpeta con `python3 -I - Plan-Por-Horas-Porcion-B.md`, pegando el programa en la entrada estándar.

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
print('suma de las barras que no son de otra porción ni se solapan (f1,t5a,f2,t5b,b0,b1,b2,rs,t9,t10):', sum(fin[k]-[x for x in rows if x[2]==k][0][0] for k in ['f1','t5a','f2','t5b','b0','b1','b2','rs','t9','t10']))
```
