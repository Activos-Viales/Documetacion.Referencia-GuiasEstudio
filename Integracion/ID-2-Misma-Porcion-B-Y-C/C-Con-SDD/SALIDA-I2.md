# ID-2C · id2c-i2, E1 con la spec 001 convergida: el estado de EJ-N8.9 — salida

## Índice

1. [Qué es este incremento](#1-qué-es-este-incremento)
2. [Qué se hizo](#2-qué-se-hizo)
3. [Resultado, paso por paso](#3-resultado-paso-por-paso)
4. [Lo que esta salida no prueba](#4-lo-que-esta-salida-no-prueba)
5. [Salida de los cotejos](#5-salida-de-los-cotejos)
6. [Cómo se reproduce](#6-cómo-se-reproduce)
7. [Corrida propia](#7-corrida-propia)

## 1. Qué es este incremento

- **Una copia declarada, no una corrida nueva de Spec Kit.** `id2c-i2` es el estado en que EJ-N8.9 dejó el repositorio: la funcionalidad E1, el alta del tramo, con su spec `specs/001-alta-tramo/` llevada de punta a punta (specify, clarify, plan, tasks, analyze, implement y converge hasta «Converged»), más el cambio de E2 que entró por la spec (la consulta de un tramo por su código) y su vuelta de converge. E1 no se volvió a correr en ID-2C.
- **De dónde sale:** `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/`, en la revisión `a9d26fc` de este repositorio, tomado con `git archive`. Las sesiones con el agente, los informes de implement, analyze y converge, las corridas de las pruebas, la matriz criterio → prueba y los mutantes están en el `SALIDA.md` de EJ-N8.9 (secciones 1 a 11) y en sus carpetas `sesiones/` y `matriz/`; acá no se repiten.
- **Qué no se copió:** el `README.md`, el `SALIDA.md`, `sesiones/` y `matriz/` de EJ-N8.9, que documentan ese ejemplo y no son parte del repositorio de trabajo.
- **Qué cambia respecto de `id2c-i1`:** 77 archivos nuevos y 11 cambiados (el código del dominio, del caso de uso, de la persistencia, de la API y del panel; las pruebas; la spec 001; `compose.yaml`, `.dockerignore` y `.config/dotnet-tools.json`). Ninguno se borró.
- **Qué se sumó:** en `ID-2C-Con-SDD.slnx`, una carpeta de solución con los nueve archivos de la spec 001. Los diez proyectos son los mismos de `id2c-i1` y de `EJ-N1.11-Esqueleto.slnx`.
- **El resto de I2 no entra en C:** la spec 001 deja fuera la modificación del tramo y el alta de rutas. La comparación con B se hace sobre lo que tienen los dos lados (HC-2 y HC-3).

## 2. Qué se hizo

- **Fecha:** 2026-12-09, de 20:45 a 21:10 (hora de Argentina).
- **La copia:** el árbol de EJ-N8.9 en `a9d26fc` reemplazó al de `id2c-i1` en el repositorio de trabajo, que es el mismo de `id2c-i1` (un commit por incremento). La carpeta `C-Con-SDD/` muestra ese commit sin `.git`.
- **Los cotejos, sin contenedores** (salida en la sección 5):
  - la copia contra el origen, con `diff -rq`;
  - los proyectos de la solución propia contra los de `EJ-N1.11-Esqueleto.slnx`;
  - que los archivos que nombra la solución existan;
  - los criterios de aceptación de `spec.md` contra los nombres de los métodos de prueba (`CA_x_y_…`), con la clase pedida en la spec (`[U]` en Domain y Application, `[I]` en Infrastructure y WebAPI).
- **La corrida de comprobación en esta carpeta no se hizo.** Se pidió el cómputo para compilar `ID-2C-Con-SDD.slnx` y correr sus pruebas contra la base PostGIS (`postgis/postgis:18-3.7`, con `mcr.microsoft.com/dotnet/sdk:10.0.403`), y el equipo estuvo ocupado los 20 minutos de espera admitidos: no se levantó ningún contenedor. Las corridas que valen para este código son las de EJ-N8.9, sobre los mismos archivos (sección 4).

## 3. Resultado, paso por paso

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | La copia es el estado de EJ-N8.9 | `diff -rq` contra `git archive a9d26fc`: igual, salvo lo no copiado y `ID-2C-Con-SDD.slnx` |
| 2 | La copia es la de la carpeta de EJ-N8.9 de hoy | `diff -rq --strip-trailing-cr`: igual, salvo lo mismo |
| 3 | La solución propia trae los mismos proyectos | los 10 `Project Path` de `ID-2C-Con-SDD.slnx` y de `EJ-N1.11-Esqueleto.slnx` coinciden |
| 4 | Los archivos de la solución existen | los 12 (la constitución, los 2 de Spec Kit y los 9 de la spec) |
| 5 | La matriz no tiene filas vacías | 28 criterios (CA-1.1 a CA-3.10); los 28 con al menos un método de prueba nombrado y con la clase pedida; 42 métodos |
| 6 | La spec está convergida | EJ-N8.9, `SALIDA.md` §7 y §8.4: converge 2 y 3 dan «Converged» |
| 7 | El código pasa sus pruebas | EJ-N8.9, `SALIDA.md` §9: 118 de 118 en verde (Domain 26, Application 34, Infrastructure 10, WebAPI 48), con la base de pruebas levantada |
| 8 | Spec Kit sigue fijado | `.specify/integration.json`: `"version": "1.4.9"` |

Los pasos 1 a 5 son de esta salida; los 6 y 7 se toman de EJ-N8.9.

## 4. Lo que esta salida no prueba

- **Que `ID-2C-Con-SDD.slnx` compile y pase las pruebas en esta carpeta.** No se corrió en este incremento (sección 2). Se corrió después, el 2026-12-10, sobre `git archive id2c-i2`: 118 en verde y ninguna falla (sección 7).
- **Que cada prueba proteja su criterio.** El paso 5 mira nombres, como el `grep` de EJ-N8.9 §9: una prueba sin `Assert` también llena la fila. Lo que dice si una prueba se ve en rojo con el criterio roto es la columna de los mutantes de EJ-N8.9 §10: 21 criterios vistos en rojo, 7 sin mutante (CA-1.1, CA-1.5, CA-2.12, CA-3.1, CA-3.2, CA-3.4 y CA-3.6).
- **El sistema levantado.** No se construyeron las imágenes de la API y del panel ni se subió `compose.yaml`. Eso lo hizo EJ-N8.17 con este código, y lo hace la prueba de concepto PdC-6 con esta carpeta.
- **Lo que EJ-N8.9 dejó abierto sigue abierto:** T066, T080 y T091 sin marcar en `tasks.md`; los hallazgos de analyze sobre el cambio de E2, sin aplicar (`tasks.md` todavía dice «24 criterios»); las listas de `checklists/`, como quedaron. `tasks.md` y la spec son del agente: no se tocaron.

## 5. Salida de los cotejos

```text
$ git archive a9d26fc:Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1 | tar -x -C <origen>
$ diff -rq -x .git <origen> <repo de trabajo>
Sólo en <repo de trabajo>: ID-2C-Con-SDD.slnx
Sólo en <origen>: matriz
Sólo en <origen>: README.md
Sólo en <origen>: SALIDA.md
Sólo en <origen>: sesiones
$ diff <(grep -o 'Project Path="[^"]*"' ID-2C-Con-SDD.slnx | sort) <(grep -o 'Project Path="[^"]*"' EJ-N1.11-Esqueleto.slnx | sort) && echo proyectos-iguales
proyectos-iguales
$ for f in $(grep -o 'File Path="[^"]*"' ID-2C-Con-SDD.slnx | cut -d'"' -f2); do [ -f "$f" ] || echo "FALTA $f"; done
$ python3 matriz-por-nombre.py
criterios 28 vacías 0 [] sin la clase pedida []
métodos 42
$ grep -rhoE 'CA_[0-9]_[0-9]+' tests | sort -u | wc -l
28
$ grep -o '"version": "[^"]*"' .specify/integration.json
"version": "1.4.9"
```

`matriz-por-nombre.py` es el guion de la sección 6: lee los criterios de `spec.md` igual que `matriz.py` de EJ-N8.9 y busca los métodos `CA_x_y_…` en `tests/`, sin correr nada.

## 6. Cómo se reproduce

Las pruebas, desde la raíz de esta carpeta, con Docker (son las órdenes de `specs/001-alta-tramo/quickstart.md`, con la solución propia):

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
dotnet test ID-2C-Con-SDD.slnx
docker compose down -v
```

La matriz por nombres (`matriz-por-nombre.py`):

```python
import re, glob, collections
spec = open('specs/001-alta-tramo/spec.md', encoding='utf-8').read()
crit = re.findall(r'\*\*(CA-\d+\.\d+)\*\* ((?:\[[UI]\])+)', spec)
por = collections.defaultdict(set)
for f in glob.glob('tests/**/*.cs', recursive=True):
    capa = 'U' if ('Domain.Tests' in f or 'Application.Tests' in f) else 'I'
    for m in re.finditer(r'(?:void|Task)\s+(CA_(\d+)_(\d+)_\w*)\s*\(', open(f, encoding='utf-8').read()):
        por['CA-%s.%s' % (m.group(2), m.group(3))].add((capa, m.group(1)))
vac = [c for c, _ in crit if not por[c]]
falta = [c for c, t in crit if not all(any(k == x for k, _ in por[c]) for x in re.findall(r'\[([UI])\]', t))]
print('criterios', len(crit), 'vacías', len(vac), vac, 'sin la clase pedida', falta)
print('métodos', sum(len(v) for v in por.values()))
```

Para rehacer la copia desde el repositorio de guías, sobre el repositorio de `id2c-i1`:

```bash
git ls-files | grep -v '^ID-2C-Con-SDD.slnx$' | xargs -d '\n' git rm -q --
git -C <repo de guías> archive a9d26fc:Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1 | tar -x
rm -rf README.md SALIDA.md sesiones matriz && git add -A
```

y tomar `ID-2C-Con-SDD.slnx` de esta carpeta. Los datos del caso son ILUSTRATIVOS. Los valores de la base y la clave de firma de `compose.yaml` y de `appsettings.Development.json` son de desarrollo, rotulados así, e ILUSTRATIVOS. Los archivos de `.specify/` y `.claude/skills/` son de Spec Kit (GitHub, licencia MIT, «Copyright GitHub, Inc.»), en la etiqueta `v1.4.9`.

## 7. Corrida propia

La suite de `id2c-i2`, corrida fuera de las sesiones del agente y fuera del repositorio de guías.

- **Fecha:** 2026-12-10, de 01:17:44 a 01:25:16 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1.
- **Código:** `git archive id2c-i2` (`af27cb3`) de esta carpeta, extraído en un directorio de trabajo fuera del repositorio. Nada se compiló antes: el archivo no trae `bin/` ni `obj/`.
- **Imágenes:** las de `SALIDA-I3.md`, sección 2: `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb7462…`) para compilar y probar, con el usuario del equipo, y `postgis/postgis:18-3.7` (`sha256:d15ce4957381…`) como base de pruebas, en la misma red, con las credenciales de desarrollo de `compose.yaml` (`tramos`/`tramos`, ILUSTRATIVAS).
- **La orden**, dentro del contenedor del SDK, en la carpeta extraída, con `TRAMOS_PRUEBAS_DB=Host=db;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos`:

```text
$ dotnet --version && dotnet tool restore && dotnet test ID-2C-Con-SDD.slnx -c Release
10.0.403
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
(tool restore: rc 0)
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 89 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 191 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 13 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    48, Skipped:     0, Total:    48, Duration: 53 s - Tramos.WebAPI.Tests.dll (net10.0)
rc test=0
```

La salida de `dotnet test` va filtrada a las líneas de resumen de cada suite, a los errores y a los avisos de compilación: no hubo ni errores ni avisos `CS`. **Resultado: 118 en verde, 0 fallas, 0 ignoradas**, las mismas 118 de EJ-N8.9. Las pruebas de Infrastructure y de WebAPI corrieron contra PostgreSQL con PostGIS real. Al terminar se bajaron la base y la red, y no quedó ningún contenedor.
