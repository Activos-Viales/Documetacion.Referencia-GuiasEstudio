# EJ-N8.17 · La E2E desde la spec (alta de tramo, E1)

**Temas:** el bloque de la guía 2 en U-N8.4 («Las pruebas de la guía 2, pedidas desde la spec»). Remite a U-N5.5 (EJ-N5.11), que da la forma del caso. Guía 5, «SDD (Spec Kit)».

**Estado:** corrido el 2026-12-09, partes a y b, contra el sistema de EJ-N8.9 levantado desde cero con su `compose.yaml`.

**Qué muestra.**
- **Parte a.** Spec Kit no tiene un paso propio de E2E. El escenario de la historia P1 de la spec («Dar de alta un tramo válido», CA-1.1) se toma tal cual, y el caso se escribe a mano con la forma de U-N5.5: llegar, actuar y verificar, en un navegador. Se ve en verde y, con la API apagada, en rojo.
- **Parte b.** Una spec cuya funcionalidad es la batería E2E de una pantalla que ya existe («Nuevo tramo»): el ciclo entero de Spec Kit (specify, clarify, plan, tasks e implement), sin cambiar el sistema. La batería sale con 10 casos, que pasan contra el sistema. En la 1.ª corrida, la API terminó al arrancar con el código 139 (la causa no se buscó: SIN VERIFICAR) y, con la API caída, la batería terminó en verde con todo omitido: está en `SALIDA.md`, sección 3.6.

**Qué hay en la carpeta.**

| Ruta | Qué es |
| --- | --- |
| `compose.e2e.yaml` | Se suma al `compose.yaml` del sistema: quita los puertos publicados, agrega el navegador (servidor de Playwright 1.62.0) y el contenedor que corre las pruebas |
| `a/` | La parte a: `tests/EJ-N8.17.Tramos.E2E/` (el caso de CA-1.1 y su base), con `global.json` y `Directory.Packages.props` |
| `b/` | La parte b: el repositorio de EJ-N8.9 después del ciclo de la spec 002, sin `.git`. La spec, en `specs/002-pruebas-e2e-nuevo-tramo/`, y la batería, en `tests/EJ-N1.11.Tramos.E2E/` |
| `sesiones/` | Las cinco sesiones con el agente de la parte b, pasadas a texto |
| `SALIDA.md` | Las órdenes y la salida de las corridas, las consignas y los informes del agente, y lo que queda |

**Precondiciones.** Docker con Compose. Red para bajar las imágenes, los paquetes de NuGet y el servidor de Playwright (`npx`). Unos 8 GB de memoria libres. No hace falta .NET en el equipo.

**Cómo se corre** (desde `b/`):

```bash
DC="docker compose -p guias-sdd-e1 -f compose.yaml -f ../compose.e2e.yaml"
export E2E_USUARIO="$(id -u):$(id -g)"
$DC up -d --build --wait db api panel navegador
$DC exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
E2E_FUENTE=../a $DC run --rm pruebas dotnet test tests/EJ-N8.17.Tramos.E2E --logger "console;verbosity=normal"   # parte a
$DC run --rm pruebas dotnet test tests/EJ-N1.11.Tramos.E2E --logger "console;verbosity=normal"                   # parte b
$DC --profile pruebas down -v
```

Para la parte a en rojo: `$DC stop api` antes de correrla, y `$DC start api` después.

**Resultado esperado.** Parte a: 1 caso en verde; con la API apagada, en rojo, con `Name or service not known (api:8080)`. Parte b: 10 casos en verde. La salida real está en `SALIDA.md`. Los valores de la base, de la clave de firma y de los tokens son de desarrollo e ILUSTRATIVOS.
