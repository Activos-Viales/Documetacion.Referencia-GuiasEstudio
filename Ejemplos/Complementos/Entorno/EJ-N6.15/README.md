# EJ-N6.15 · La integración continua de las pruebas con base: `ci.yml` y `ci.sh`

Ejemplo del complemento de Entorno, capítulo U-N6.6 (T-N6.6.1 y T-N6.6.2). Estado: A CONSTRUIR, construido y corrido en el equipo el 2026-12-09: un verde y un rojo provocado. La corrida en GitHub se captura con la publicación del repositorio.

## Qué demuestra

- Que la CI no es una herramienta aparte: es un guion con pasos fijos (restaurar, compilar, probar) que una máquina corre sola en cada cambio, y cuyo código de salida decide verde o rojo.
- Que esos pasos son los mismos en tu equipo y en GitHub: `ci.yml` no repite nada, llama a `ci.sh`.
- Que las pruebas que corre son las de la guía 2, U-N5.4 (EJ-N5.8): contra PostgreSQL con PostGIS de verdad, levantado en un contenedor nuevo en cada corrida y borrado al terminar.
- Falla provocada: un cambio que parece inocente en el interceptor del autor deja la CI en rojo, con el nombre de la prueba que lo detectó.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `ci.sh` | Los pasos: versiones, base nueva, `dotnet restore`, `dotnet build --no-restore`, `dotnet test --no-build`, y abajo todo con `down -v` |
| `ci.yml` | El workflow de GitHub Actions: cuándo corre (`on`: en todo PR, y al integrar en `main` con filtro de ruta), dónde (`runs-on: ubuntu-latest`) y qué pasos (`steps`) |
| `SALIDA.md` | La salida de las dos corridas, con las imágenes y sus digests |

`ci.yml` está en esta carpeta para leerlo. GitHub Actions sólo corre los workflows de `.github/workflows/`, en la raíz del repositorio; para activarlo, se copia allí como `ci.yml`.

## De dónde sale cada pieza

| Pieza | De dónde |
| --- | --- |
| la base, las cuentas, el esquema y los datos | el `compose.yaml` de `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`, usado por su ruta, sin copiarlo |
| las pruebas | el proyecto de pruebas de EJ-N5.8, que usa el código de `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/` |
| el SDK y la imagen de la base | `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`, las del `compose.yaml` de EJ-N5.8 |
| la acción que trae el código | `actions/checkout@v7`, la misma versión mayor que usan los workflows de Lab-E2E.WebBlazor y de Lab-Documentos (EJ-N6.13 y EJ-N6.14) |

## Precondiciones

- Docker con Compose. No hace falta .NET en el equipo: compila y prueba el contenedor del SDK.
- Acceso a Docker Hub, a mcr.microsoft.com y a nuget.org la primera vez.
- Unos 4 GB de memoria libres.

## Cómo se corre

En tu equipo, desde la raíz del repositorio:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?     # 0: verde; otro número: rojo
```

El guion genera claves de un solo uso para la base en un archivo temporal fuera del repositorio y lo borra al terminar. La base no se publica en el equipo. Al final no queda ningún contenedor ni volumen del proyecto `guias-ci`.

En GitHub: con `ci.yml` copiado a `.github/workflows/`, cada PR corre el workflow, y el PR muestra el resultado; al integrar en `main`, corre sólo si el cambio toca las carpetas del filtro. Sin corrida en GitHub hasta la publicación del repositorio.

## La falla provocada

Desde la raíz del repositorio, en una rama de prueba:

```bash
git switch -c prueba/rojo
```

En `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs`, comentá la línea que anota el autor del alta (la 42), como haría alguien convencido de que «el alta ya la firma la base»; el cambio exacto está en `SALIDA.md` §2. Corré `ci.sh`: termina en rojo, en el paso 4. Para volver al verde y dejar la rama de prueba:

```bash
git restore Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
git switch main
git branch -d prueba/rojo
```

## Resultado esperado

- Sin cambios: `CI: VERDE` y código 0.
- Con la falla provocada: `CI: ROJO en el paso 4 (pruebas)` y un código distinto de 0.

La salida real de las dos, en `SALIDA.md`.

## Lo que queda para después

- La corrida en GitHub (la pestaña Actions y el PR en rojo y en verde) se captura con la publicación del repositorio.
- Qué suites corren y cómo se separan lo decide la guía 2 (U-N5.8), sobre este mismo `ci.sh`.
