# EJ-N5.9 · Del criterio al caso: la matriz, la definición de terminado y el informe de aceptación

**Qué demuestra.** Que un criterio de aceptación se demuestra con un caso que verifica todo su «entonces», no con una prueba que pasa. La matriz toma cada criterio de dos historias del caso de estudio y le pone los casos que lo instrumentan, con su nivel. Al armarla aparecen criterios cubiertos a medias: las pruebas de la cadena pasaban, pero miraban sólo el código de respuesta. Este ejemplo escribe los casos que faltaban, corre todo, y arma el informe de aceptación desde los resultados, con cada prueba vinculada a su historia. Después recorre los seis puntos de la definición de terminado y muestra que una historia aceptada todavía no está terminada.

**Temas.** T-N5.6.1 (criterio y caso), T-N5.6.3 (definición de terminado) y T-N5.6.4 (aceptación del compromiso), del capítulo U-N5.6. T-N5.7.1 usa el informe como criterio de salida del plan de pruebas.

**Las historias.** HC-2 (dar de alta un tramo con su superficie) y HC-5 (dar de alta un bacheo sobre un tramo), con sus criterios «dado, cuando, entonces», tal como las da `Caso-De-Estudio.md` (sección 3.2). Aquí son un dato: escribirlas se aprende en la guía 3 (U-N7.3).

**Parte de EJ-N4.11** (`../../01-Clean/EJ-N4.11-Alta-Bacheo/`): la API con el alta del tramo y la del bacheo, su dominio y sus pruebas. No se copia nada. Las pruebas nuevas referencian su API por ruta relativa y enlazan su `ApiConBase.cs`, que arma la base del conjunto de ejemplo antes de cada prueba. La corrida usa las suites de EJ-N4.11 tal como están.

## Qué hay en la carpeta

| Archivo | Qué es | Quién lo escribe |
| --- | --- | --- |
| `criterios.psv` | Los diez criterios de HC-2 y HC-5, numerados por su orden en la historia (HC-2.3 es el tercero) | se copian de la historia; no se tocan para que algo pase |
| `matriz.psv` | Una fila por prueba: criterio, caso (`TC-`), qué verifica, nivel, si cubre todo el «entonces» o qué le falta, suite y prueba | quien prueba, a mano |
| `tests/EJ-N5.9.Aceptacion.Tests/` | Los casos que faltaban: TC-201, TC-203, TC-206, TC-207 y TC-502, contra la API y PostGIS, con su historia, su criterio y su caso como propiedades de NUnit | quien prueba, a mano |
| `src/EJ-N5.9.Informe/` | Lee los dos `.psv` y los `.trx` de la corrida, y escribe la matriz y el informe | herramienta de apoyo |
| `correr-aceptacion.sh` | Corre las cuatro suites (un `.trx` por suite) y después el informe | — |
| `compose.yaml`, `.env.example` | La base de las pruebas (PostGIS) y el SDK, juntos | — |
| `Matriz-Criterio-Caso.md` | La matriz, generada | `src/EJ-N5.9.Informe` |
| `Informe-De-Aceptacion.md` | El informe de la corrida de `SALIDA.md`, generado | `src/EJ-N5.9.Informe` |
| `Definicion-De-Terminado.md` | Los seis puntos de terminado aplicados a HC-2 y HC-5, con su evidencia | quien prueba, a mano |
| `SALIDA.md` | Las órdenes y la salida de la corrida, con las fallas provocadas | — |

**Dónde vive el enlace entre la prueba y su historia.** En las pruebas nuevas, en el código: `[Property("Historia", "HC-2")]`, `[Property("Criterio", "HC-2.3")]` y `[Property("Caso", "TC-203")]`, y se filtran con `dotnet test --filter "Historia=HC-2"`. En las de EJ-N4.11, que son un paso cerrado de la cadena y no se editan, el enlace vive en `matriz.psv`. En un proyecto propio conviene el primero: la matriz se genera desde el código y no se desincroniza.

**Cómo se juzga.** Un criterio **cumple** si al menos una prueba que cubre todo su «entonces» pasó y ninguna de sus pruebas falló. Si no, queda **parcial** (sólo hay pruebas que cubren una parte), **falla**, **no corrió** o **sin caso**. Una historia queda **aceptada** si cumplen todos sus criterios. El informe sale con 0 si todas quedan aceptadas, y con 1 si no.

## Cómo se corre

Precondiciones: Docker con Compose; las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`. Desde esta carpeta:

```bash
cp .env.example .env          # y poner una clave propia en POSTGRES_PASSWORD; UID_GID con `id -u`:`id -g`; VERSION_DEL_CODIGO con `git rev-parse --short HEAD`
docker compose up -d db
docker compose run --rm pruebas
docker compose down -v
```

`docker compose run --rm pruebas` corre `correr-aceptacion.sh`: las pruebas de Domain y de Application de EJ-N4.11, las de su API con base (`Category=Base`) y las de este ejemplo, cada una con su `.trx` en `resultados/`. Después escribe `Matriz-Criterio-Caso.md` e `Informe-De-Aceptacion.md` en esta carpeta.

Sólo la matriz, sin correr nada (no necesita base):

```bash
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz matriz.psv --salida .
```

**Las fallas provocadas** (las tres están en `SALIDA.md`, con su salida):
- **A. La matriz sin los casos nuevos:** `grep -v '| N5.9-Aceptacion |' matriz.psv > /tmp/matriz-cadena.psv`, `mkdir -p /tmp/A` (el informe no crea la carpeta de `--salida`) y el informe con `--matriz /tmp/matriz-cadena.psv --salida /tmp/A` sobre los mismos `.trx`. Todo lo que corrió pasó, y las dos historias quedan sin aceptar.
- **B. Un criterio sin caso:** `grep -v '^HC-5.4 ' matriz.psv > /tmp/matriz-sin-hc54.psv`, `mkdir -p /tmp/B` y el informe con esa matriz.
- **C. Una regla rota:** en una copia de EJ-N4.11, `Bacheo.Crear` sin la regla «el bacheo tiene que estar dentro del tramo», y la corrida entera.

## Lo que este ejemplo no hace

- **La demostración ante un compañero** (punto 1 de terminado) y **la validación del criterio de cierre** las hace una persona. El informe deja el lugar para su firma.
- **Fecha y autor** (HC-8) no están en EJ-N4.11: los suma EJ-N3.15, y la integración los junta en su incremento de identidad. Por eso `Definicion-De-Terminado.md` deja el punto 5 sin cumplir.
- **La usabilidad.** El informe del Plan de Trabajo es «de pruebas de aceptación y de usabilidad». El apartado de usabilidad es EJ-N5.10.

## Fuentes

- La plantilla y la matriz de trazabilidad (EJ-N5.6): `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md` y `Test-Plan.md`, del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `82b2fe1`. Este ejemplo toma de allí la anatomía del caso (`TC-`, traza, nivel, resultado esperado), la matriz con sus filas «sin cobertura» y «parcial», y la idea de que el criterio pertenece al requisito y el caso es su verificación instrumentada.
- La definición de terminado y la tarea de aceptación: el Plan de Trabajo de la PPS («Definición de terminado» y la tarea 8 del compromiso).
- NUnit, propiedades y filtros: `Property` y `dotnet test --filter`, con las versiones de `Directory.Packages.props` (NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0, Microsoft.AspNetCore.Mvc.Testing 10.0.11).
