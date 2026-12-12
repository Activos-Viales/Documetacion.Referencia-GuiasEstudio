# Quickstart: correr la batería de punta a punta de «Nuevo tramo»

**Feature**: `002-pruebas-e2e-nuevo-tramo` | Entorno: [contracts/entorno.md](contracts/entorno.md) |
Pantallas: [contracts/pantallas.md](contracts/pantallas.md) | Piezas: [data-model.md](data-model.md)

Guía para comprobar que la batería corre, se ignora y falla cuando corresponde. Los comandos se
corren desde la raíz del repositorio. Los datos son ILUSTRATIVOS.

## Requisitos

- Lo del quickstart de la 001: Docker Engine con Compose v2, SDK de `global.json`, `curl`.
- Acceso a la red desde el contenedor del navegador la primera vez (`npx` baja `playwright@1.62.0`).

## 1. Levantar el sistema y cargar la ruta

Igual que la 001, secciones 1 y 3 («Preparar una ruta»):

```bash
docker compose down -v
docker compose up -d --build
docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
```

La ruta se carga una vez por base; si ya está, el `INSERT` falla por clave repetida y no hace
falta repetirlo.

## 2. Levantar el navegador en la red del sistema

El navegador no forma parte de `compose.yaml` (FR-009); se levanta aparte, en la misma red, para
que vea el panel como `panel:8080`:

```bash
RED=$(docker inspect -f '{{range $k, $v := .NetworkSettings.Networks}}{{$k}}{{end}}' "$(docker compose ps -q panel)")
docker run -d --rm --init --name e2e-navegador --network "$RED" -p 3000:3000 \
  mcr.microsoft.com/playwright:v1.62.1-noble \
  npx -y playwright@1.62.0 run-server --port 3000 --host 0.0.0.0
```

**Esperado**: `docker logs e2e-navegador` muestra que el servidor escucha en el puerto 3000.

## 3. Correr todas las pruebas con el comando único (FR-010, E2E-6.2)

```bash
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
export E2E__Panel="http://panel:8080/"
export E2E__Navegador="ws://localhost:3000/"
export E2E__Api="http://localhost:8080/"
dotnet test EJ-N1.11-Esqueleto.slnx
```

**Esperado**: las pruebas de la categoría `E2E` se **ejecutan** (ninguna ignorada) y pasan si el
panel cumple la 001; la batería termina en menos de 5 minutos (SC-003). Si un caso falla, el
informe nombra el criterio (`E2E_x_y_…`), lo esperado y lo leído, y deja la captura en
`tests/EJ-N1.11.Tramos.E2E/bin/…/capturas/` (FR-011); `dotnet test` termina con error.

Filtros útiles:

```bash
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=E2E"
dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~E2E_4_1"
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=E2E" --logger "console;verbosity=detailed"   # motivos de ignorado
```

**Repetición (SC-004)**: correr el mismo comando otra vez, sin `down -v`. **Esperado**: el mismo
resultado; los códigos de tramo son otros (se eligen libres en cada corrida).

## 4. Demostrar que sin sistema la batería queda ignorada (E2E-6.1, FR-002)

Se deja arriba sólo la base, que necesitan las pruebas de integración de la 001:

```bash
docker stop e2e-navegador
docker compose stop api panel
```

a) **Sin variables**:

```bash
unset E2E__Panel E2E__Navegador E2E__Api
dotnet test EJ-N1.11-Esqueleto.slnx --logger "console;verbosity=detailed"
```

**Esperado**: cada caso `E2E` figura como **omitido** (*skipped*) con el motivo «Faltan
E2E__Panel / E2E__Navegador…»; el resto en verde; `dotnet test` termina sin error (`echo $?` → `0`).

b) **Con variables, sistema apagado**: exportar las tres variables del paso 3 y repetir.
**Esperado**: los casos `E2E` omitidos con «La API no responde en http://localhost:8080/»; la
batería agrega menos de 30 s (SC-003).

## 5. Demostrar los casos a medias (edge cases)

| Preparación | Esperado en los casos `E2E` |
|-------------|------------------------------|
| `docker compose start api` (panel apagado), navegador arriba, variables del paso 3 | omitidos: «El panel no responde en http://panel:8080/ (visto desde el navegador)» |
| `docker compose start api panel`, navegador **apagado**, variables del paso 3 | **fallidos**: «El sistema está levantado pero el navegador no responde en ws://localhost:3000/»; `dotnet test` con error |

Registrar las salidas de los pasos 3, 4 y 5 como la demostración de E2E-6.1 y E2E-6.2 (FR-002).

## 6. Limpiar

```bash
docker stop e2e-navegador
docker compose down -v
```
