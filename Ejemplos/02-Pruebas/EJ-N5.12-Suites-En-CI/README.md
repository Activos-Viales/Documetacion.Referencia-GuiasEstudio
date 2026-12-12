# EJ-N5.12 · Qué suites corre la CI y cómo se separan

Ejemplo de la guía 2, capítulo U-N5.8 (T-N5.8.1 y T-N5.8.2). Estado: A CONSTRUIR, construido y corrido en el equipo el 2026-12-09 en su parte de CI: un verde, un rojo provocado y una corrida de sólo unitarias; las tres, otra vez el 2026-12-10, con EJ-N5.7 de dos pruebas, más el filtro con la suite E2E sumada. La corrida en GitHub se captura con la publicación del repositorio. La parte de la matriz (criterio de la spec → prueba) está corrida en la guía 5, el 2026-12-09, sobre el alta de tramo: ver «La matriz criterio → prueba», abajo.

## Qué demuestra

- Que la CI corre, en cada cambio, más de una suite: las unitarias (sin base) y las que piden PostgreSQL con PostGIS, juntas en un solo paso de pruebas.
- Que las suites se separan por **categoría** de NUnit: las unitarias no llevan categoría; las que piden base llevan `[Category("Base")]` y leen su propia variable, `ConnectionStrings__TramosPruebas`; las de navegador llevarían `[Category("E2E")]` y no corren en este paso; la variante que levanta su propia base desde la prueba lleva `[Category("Testcontainers")]` y tampoco corre aquí.
- Que esta guía decide **qué corre**, sin escribir un pipeline propio: los pasos son los de `ci.sh` (EJ-N6.15, complemento de Entorno, U-N6.6), y este ejemplo sólo le suma un archivo de Compose.
- Falla provocada: con la regla del tramo rota a propósito, una unitaria queda en rojo y el paso de pruebas, y con él la CI, queda en rojo. Las de base siguen en verde: la falla dice qué suite la encontró. Es la misma prueba que se vio fallar en EJ-N5.7: una prueba que nunca se vio en rojo no se sabe si protege algo (T-N5.8.2).

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `EJ-N5.12-Suites-En-CI.slnx` | La solución de las suites: el proyecto de pruebas de EJ-N5.7 (unitarias) y el de EJ-N5.8 (con base), por ruta relativa. No hay código aquí |
| `compose.suites.yaml` | El archivo de Compose que se suma al de EJ-N5.8: pone la solución de las suites donde `ci.sh` la busca y fija el filtro de categorías |
| `SALIDA.md` | La salida de las corridas, con las imágenes y sus digests |

## De dónde sale cada pieza

| Pieza | De dónde |
| --- | --- |
| los pasos de la CI (base nueva, restaurar, compilar, probar, bajar todo) | `Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh`, usado tal cual |
| la base, las cuentas, el esquema y los datos | el `compose.yaml` de `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/` |
| las unitarias | `Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/` (sobre el `Domain` de EJ-N3.16) |
| las de base | `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/` (sobre el código de EJ-N3.15) |
| el SDK y la imagen de la base | `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7` |

## Cómo funciona

`ci.sh` acepta la variable `COMPOSE_FILE`: los archivos de Compose que usa, separados por «:», relativos a la carpeta de EJ-N5.8. Este ejemplo le pasa dos: el de EJ-N5.8 y `compose.suites.yaml`. El segundo cambia sólo el servicio `pruebas`:

1. **Qué proyectos.** `ci.sh` prueba la solución de EJ-N5.8 por su nombre. Dentro del contenedor, y sólo ahí, en ese lugar se monta `EJ-N5.12-Suites-En-CI.slnx`. En el disco no cambia nada.
2. **Qué categorías no corren.** La variable `VSTestTestCaseFilter` es la propiedad de MSBuild que usa el paso de pruebas de `dotnet test` para su filtro, el mismo de `--filter`; MSBuild lee las variables de entorno como propiedades. El filtro es `Category!=E2E&Category!=Testcontainers`.

## Precondiciones

- Docker con Compose. No hace falta .NET en el equipo.
- Acceso a Docker Hub, a mcr.microsoft.com y a nuget.org la primera vez.
- Unos 4 GB de memoria libres.

## Cómo se corre

Desde la raíz del repositorio:

```bash
COMPOSE_FILE=compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml \
  bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?     # 0: verde; otro número: rojo
```

Sólo las unitarias, sin base ni Docker para la base (con el SDK de `global.json` instalado, o dentro del contenedor del SDK), desde esta carpeta:

```bash
dotnet test EJ-N5.12-Suites-En-CI.slnx --filter "Category!=Base&Category!=E2E&Category!=Testcontainers"
```

## La falla provocada

En el árbol de trabajo, sin commit, en `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs`, cambiá `public bool EstaIncompleto => Codigo is null;` por `public bool EstaIncompleto => false;`. Corré la misma orden de arriba: termina en rojo, en el paso 4. Después, `git restore` sobre el archivo.

## Resultado esperado

- Sin cambios: 10 pruebas con base y 2 unitarias en verde, `CI: VERDE` y código 0.
- Con la falla provocada: falla `Un_tramo_sin_codigo_esta_incompleto` y pasa la otra unitaria, `CI: ROJO en el paso 4 (pruebas)` y código 4.
- Sólo unitarias: 2 en verde; en el proyecto con base, ninguna prueba coincide con el filtro.

La salida real, en `SALIDA.md`.

## La matriz criterio → prueba

Es la parte de verificación de la spec (T-N5.8.1: «¿qué criterio de la spec no tiene prueba?»; T-N5.8.2: «¿esta prueba se vio en rojo?»). Se construyó en la guía 5, con el alta de tramo hecha con Spec Kit, y vive allí: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/` (U-N8.4). La tabla entera está en su `SALIDA.md`, sección 10.

- **Las filas** son los 28 criterios de aceptación de la spec (`CA-1.1` a `CA-3.10`), cada uno con la clase de prueba que pide: unitaria, de integración o las dos.
- **Las pruebas** salen de la corrida de `dotnet test` (sus archivos `.trx`): cada prueba lleva en el nombre el criterio que cubre (`CA_2_4_…`).
- **Resultado:** ninguna fila vacía, y cada criterio tiene las clases de prueba que pide. 118 pruebas, 118 en verde.
- **Vista en rojo:** una prueba con el nombre correcto llena la fila aunque no proteja nada. Por eso, 18 cambios de una línea en el código rompen un criterio cada uno, y se mira qué prueba queda en rojo. 21 de los 28 criterios se vieron en rojo así. Uno de los cambios (la consulta del código repetido en el caso de uso) no lo encontró ninguna prueba de su criterio: lo encontró otra.

Las órdenes, los 18 cambios y lo que dio cada uno, en `EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md` y en su carpeta `matriz/`.

## Lo que queda para después

- **La suite E2E.** Cuando el repositorio tenga pruebas de navegador con `[Category("E2E")]` (EJ-N5.11, U-N5.5), su proyecto se suma a la solución de las suites y el filtro de este paso la deja afuera. Hoy la solución no tiene ninguna prueba E2E. Con el proyecto de EJ-N5.11 sumado, el filtro la deja afuera: `No test matches the given testcase filter` en `Tramos.E2E.dll`, sin navegador (`SALIDA.md` §6).
- **En GitHub.** El `ci.yml` de EJ-N6.15 corre `ci.sh` sin variables. Para que corra estas suites, su paso tiene que pasarle la misma variable (`env:` con `COMPOSE_FILE: compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml`). SIN VERIFICAR: no se corrió en GitHub; se captura con la publicación del repositorio.
