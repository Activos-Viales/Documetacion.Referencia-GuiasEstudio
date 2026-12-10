# ID-2C · id2c-i3, E2 por la spec: el bacheo sobre un tramo (spec 002) — salida

## Índice

1. [Qué es este incremento](#1-qué-es-este-incremento)
2. [Cómo se corrió el ciclo](#2-cómo-se-corrió-el-ciclo)
3. [Resultado, paso por paso](#3-resultado-paso-por-paso)
4. [La matriz criterio → prueba](#4-la-matriz-criterio--prueba)
5. [Las pruebas y el sistema levantado](#5-las-pruebas-y-el-sistema-levantado)
6. [Lo que esta salida no prueba](#6-lo-que-esta-salida-no-prueba)
7. [Cómo se reproduce](#7-cómo-se-reproduce)

## 1. Qué es este incremento

- **E2 entra por la spec.** Sobre `id2c-i2` (E1, la spec 001 convergida), una funcionalidad nueva, `specs/002-alta-bacheo/`, llevada por el ciclo entero de Spec Kit 1.4.9: specify, clarify, plan, checklist, tasks, analyze, implement y converge, hasta «Converged».
- **Qué cubre la spec 002:** cinco historias sobre el bacheo de un tramo que ya existe: el alta (P1), el rechazo de un bacheo inválido (P1), la consulta de un bacheo y del inventario del tramo (P2), la corrección del área (P2) y la marca de reparado (P2). Son 38 criterios de aceptación, de CA-1.1 a CA-5.6, cada uno con su clase de prueba, `[U]` o `[I]`.
- **Qué cambia respecto de `id2c-i2`:** 47 archivos nuevos y 11 cambiados; ninguno se borró. Lo nuevo es la spec 002 (con su contrato, su modelo de datos, sus checklists y sus tareas) y el código y las pruebas del bacheo en las seis capas. Los cambiados son de la 001: la configuración del tramo (el código pasa de índice único a restricción única con el mismo nombre, para que la clave foránea del bacheo lo referencie), el interceptor que registra fecha y autor (suma la modificación), el contexto y su instantánea de migraciones, el registro de dependencias de Infrastructure, los puntos del tramo en la API (`Rechazo` pasa a `internal`), `Program.cs`, la solución y tres archivos de pruebas. La spec 001 no cambió.
- **La migración nueva,** `Bacheos`, la generó `dotnet-ef` 10.0.12 sin retoques.
- **`sesiones/002-alta-bacheo/`** no es parte del repositorio de trabajo: el agente no la vio y no se compila. Está en esta carpeta como evidencia y entra con esta etiqueta. Guarda la frase de la spec, las respuestas del practicante para clarify (ILUSTRATIVO, escritas antes de correr), las consignas que recibió el agente y la transcripción de cada sesión. **La regla de la copia:** en las transcripciones, toda ruta local absoluta se cambió por el marcador «<archivo temporal del agente>», también la del repositorio de trabajo, y el lanzador de la sesión, por el suyo. No se cambió nada más. Por eso una búsqueda en estas copias no puede ver si el agente leyó B por una ruta absoluta: lo dice PdC-6, sección 4.

## 2. Cómo se corrió el ciclo

- **Fecha:** 2026-12-09, de 21:11 a 22:30 (hora de Argentina).
- **El agente:** Claude Code 2.1.310, modelo informado `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`, una sesión por comando de Spec Kit, con la consigna escrita antes en un archivo). El agente recibió sólo el repositorio de trabajo, el comando y la consigna.
- **Lo que el practicante escribió antes:** la frase de la spec (`sesiones/002-alta-bacheo/frase-specify.md`) y las respuestas para clarify, en tres archivos, uno por vuelta. La frase pide las pruebas: unitarias para las reglas del bacheo y de integración contra PostgreSQL con PostGIS real.
- **El repositorio de trabajo** es el mismo de `id2c-i1` e `id2c-i2`, con un commit por paso. Esta carpeta muestra el último commit sin `.git`.
- **Compilación y pruebas:** en contenedores, con `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`; el sistema levantado, con las imágenes que arma `compose.yaml` sobre `mcr.microsoft.com/dotnet/aspnet:10.0.14`.

## 3. Resultado, paso por paso

| Paso | Duración del agente | Qué dejó |
| --- | --- | --- |
| specify | 144 s | `spec.md` con las cinco historias y la petición de pruebas |
| clarify, 3 vueltas | 138 + 112 + 61 s | Las respuestas del practicante, integradas en la spec |
| plan | 494 s | `plan.md`, `research.md` (R-01 a R-24), `data-model.md`, `contracts/openapi.yaml`, `quickstart.md` |
| checklist ∥ tasks | 88 ∥ 328 s | `checklists/api.md` y `requirements.md`; `tasks.md` con 80 tareas |
| analyze | 147 s | 28 requisitos, 100 % con tarea; 1 problema crítico (D1: falta la tarea del registro de avance), 2 ambigüedades, 1 duplicación. **No se aplicaron,** y no hubo ronda de decisiones sobre el informe, como en E1 (EJ-N8.8, sección 6), aunque el informe pedía resolver D1 antes de implement |
| implement, 1.ª sesión | ~340 s, cortada | El dominio y la aplicación del bacheo, el interceptor y la restricción única; sin tareas marcadas |
| implement, 2.ª sesión | 2.074 s | Siguió desde los cambios de la 1.ª: 77 de 80 tareas, 246 pruebas en verde |
| converge | 89 s | «Converged», sin brechas; `tasks.md` sin cambios |

- **Vueltas de converge: 1.**
- **Estado: «Converged»; no terminada según su constitución.** La definición de terminado (`.specify/memory/constitution.md`, «Flujo de trabajo y definición de terminado») pide la revisión (condición 4) y la documentación y el registro de avance al día (condición 6): no hubo revisión, y D1 sigue abierto. Se deja así a propósito, porque es lo que pasó y muestra que «Converged» no cierra lo que encontró analyze. Cerrarla pediría otra corrida.
- **Lo que el agente informó por su cuenta** (implement, 2.ª sesión):
  - subió a 300 s el tiempo de espera de la conexión que borra y vuelve a crear la base de pruebas, en dos archivos de pruebas de la 001: con la base de pruebas de esta corrida, `DROP DATABASE` y `CREATE DATABASE` tardaron unos 20 y 16 s, y pasaban el límite de 30 s de Npgsql;
  - en el dominio y la aplicación no hubo prueba en rojo primero: el código ya estaba de la 1.ª sesión;
  - dos arreglos fuera de las tareas: la fecha que pone el interceptor se trunca a microsegundos (lo que guarda `timestamptz`), y una corrección que deja la misma área también se registra como modificación;
  - `checklists/api.md` quedó con sus 38 puntos sin marcar; `requirements.md`, 16 de 16;
  - su informe final salió en inglés, aunque las sesiones anteriores contestaron en castellano.
- **Lo que converge informó y no agregó como tarea:** un área mayor que el máximo de `decimal` de .NET la rechaza la lectura del cuerpo con 400, y FR-004 pide 422 para un área que pasa el máximo. El caso de la spec, 10.000.000,00 m², da 422.
- **Las tres tareas que quedaron sin marcar:**
  - T002, la línea base antes de tocar código: el árbol ya tenía cambios de la 1.ª sesión;
  - T079, el quickstart de punta a punta, y T080, el panel andando: piden levantar el sistema, y el agente no levanta contenedores. Se hicieron aparte, reducidos (sección 5).

## 4. La matriz criterio → prueba

Criterios de `spec.md` contra nombres de métodos de prueba (`CA_x_y_…`) en `tests/`:

```text
criterios en spec.md: 38 (CA-1.1 a CA-5.6)
criterios sin prueba:  0
métodos de prueba que nombran un criterio: 110
```

Converge revisó además la clase pedida (`[U]` o `[I]`) de cada criterio, y CA-5.4 (dos reparaciones a la vez) en dos niveles. La matriz se hizo por nombres: que un método nombre un criterio no prueba que lo cubra bien (sección 6).

## 5. Las pruebas y el sistema levantado

**La suite entera, desde un árbol limpio** (`git clean -xfd`), en Release, fuera de las sesiones del agente:

```text
$ dotnet tool restore && dotnet test ID-2C-Con-SDD.slnx -c Release
10.0.403
Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 101 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   108, Skipped:     0, Total:   108, Duration: 8 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    68, Skipped:     0, Total:    68, Duration: 88 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
```

246 pruebas, 0 fallas, 0 avisos de compilación. En EJ-N8.9, de donde se copió `id2c-i2`, eran 118; en `id2c-i2` no se volvieron a correr.

**El quickstart de la 002, reducido** (pasos 1, 3 y 4; 8 de sus 20 escenarios). Se levantó con `docker compose down -v && docker compose up -d --build`, y el esquema se leyó con `docker compose exec db psql -U tramos -d tramos -c '\d bacheos'`. **Lo que sigue no es la salida textual:** es un resumen de la corrida del 9/12, entre las 21:49 y las 22:29, reescrito a partir de ella, con lo que muestra cada escenario (el número es el del quickstart). La salida cruda no está en esta carpeta.

```text
Resumen (no es la salida textual)
 id uuid not null · tramo_codigo varchar(10) not null · progresiva numeric(9,3) not null
 area numeric(9,2) not null · estado varchar(20) not null · autor_alta varchar(200) not null
 autor_modificacion varchar(200) · fecha_alta timestamptz not null · fecha_modificacion timestamptz
 "pk_bacheos" PRIMARY KEY, btree (id)
 "ix_bacheos_tramo_progresiva" btree (tramo_codigo, progresiva)
 "fk_bacheos_tramos" FOREIGN KEY (tramo_codigo) REFERENCES tramos(codigo) ON DELETE RESTRICT
migraciones aplicadas: 20261209193259_Inicial, 20261210005512_Bacheos

1  POST /bacheos {"codigoTramo":"  rn99990020 ","progresiva":4.25,"area":3.75,"estado":"Reparado","autorAlta":"otro",...}
   HTTP/1.1 201 Created · Location: /bacheos/01a25d91-9a8a-7377-a685-11557bee372a
   {"codigoTramo":"RN99990020","progresiva":4.25,"area":3.75,"estado":"Detectado","autorAlta":"carga.demo","fechaModificacion":null,"autorModificacion":null,...}
2  GET /bacheos/{id} → 200 {...,"progresiva":4.250,"area":3.75,"estado":"Detectado",...}
7  progresiva 12.501, área -1 → 422 "El bacheo no cumple las reglas."
   progresiva: "La progresiva debe estar dentro del tramo RN99990020: entre 0,000 y 12,500 km."
   area: "El área debe ser mayor que cero."
8  progresiva 4.2501, área 3.755 → 400 "El pedido está mal formado." · area: "El área admite hasta dos decimales (0,01 m²)."
10 PUT /bacheos/{id}/area {"area":4.10,"autorModificacion":"otro"} → 200, area 4.10, autorModificacion "carga.demo2", autorAlta "carga.demo"
12 POST /bacheos/{id}/reparacion → 200, estado "Reparado"
13 POST /bacheos/{id}/reparacion otra vez → 422 · estado: "El bacheo ya está reparado."
17 GET /tramos/codigo/%20%20rn99990020%20/bacheos → 200 [ ...un bacheo, "estado":"Reparado"... ]
4  panel: GET / → 200
```

Al terminar: `docker compose down -v`.

## 6. Lo que esta salida no prueba

- **Los 12 escenarios del quickstart que no se corrieron** a mano (3 a 6, 9, 11, 14 a 16, 18 a 20), ni sus pedidos simultáneos (CA-5.4) ni su consulta directa a la base. Los cubren pruebas de integración en verde, pero no se vieron contra el sistema levantado.
- **Que las pruebas cubran bien cada criterio:** la matriz es por nombres. No se corrieron mutantes, como en EJ-N8.9.
- **Que el panel muestre los bacheos:** el panel responde 200 y no cambió; la spec 002 no le pide pantalla.
- **Los hallazgos de analyze** no se aplicaron, y converge, que lee spec, plan y tareas, no los vuelve a mirar: D1 (la tarea del registro de avance) sigue abierto.
- **Una diferencia que ninguna prueba mira:** el 201 devuelve `"progresiva":4.25` y la consulta, `4.250`. Es el mismo número; la representación cambia porque la consulta lee la columna `numeric(9,3)`.
- **La medida de tiempos** es la del agente en cada sesión, no la de un practicante.

## 7. Cómo se reproduce

Desde esta carpeta, con Docker y el SDK de .NET de `global.json`:

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"   # sólo desarrollo
dotnet tool restore
dotnet test ID-2C-Con-SDD.slnx
docker compose down -v && docker compose up -d --build   # y los escenarios de specs/002-alta-bacheo/quickstart.md
docker compose down -v
```

Para rehacer el ciclo con el agente, las consignas están en `sesiones/002-alta-bacheo/consignas/`, en el orden de la sección 3, sobre el estado de `id2c-i2`.
