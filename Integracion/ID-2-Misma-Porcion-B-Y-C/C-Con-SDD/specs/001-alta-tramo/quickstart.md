# Quickstart: validar el alta de tramo

**Feature**: `001-alta-tramo` | Contrato: [contracts/openapi.yaml](contracts/openapi.yaml) |
Modelo: [data-model.md](data-model.md)

Guía para comprobar de punta a punta que la funcionalidad anda. Los datos son ILUSTRATIVOS.
Los comandos se corren desde la raíz del repositorio.

## Requisitos

- Docker Engine con Compose v2.
- SDK de .NET de `global.json` (`10.0.403`, o un parche posterior de esa línea).
- `curl` para la demostración por API.

## 1. Levantar el sistema desde cero (constitución IX)

```bash
docker compose down -v          # sin base previa ni estado local
docker compose up -d --build    # db (PostGIS), api y panel
```

**Esperado**: los tres servicios quedan en marcha; `api` arranca recién cuando `db` está sana y
aplica las migraciones (tablas `rutas` y `tramos`, extensión `postgis`). Las aplica porque
`compose.yaml` le pasa `BaseDeDatos__AplicarMigraciones=true`; ningún `appsettings*.json` lo
activa, así que la API corrida fuera de `compose.yaml` no migra al arrancar (R-17).

| Servicio | URL                           | Nota                                         |
|----------|-------------------------------|----------------------------------------------|
| api      | http://localhost:8080         | `/openapi/v1.json` y `/scalar` (Development) |
| panel    | http://localhost:8081         |                                              |
| db       | `localhost:5432`              | usuario `tramos`, clave `tramos` (desarrollo) |

## 2. Correr todas las pruebas con un único comando (FR-013, SC-001)

Las pruebas de integración usan la base ya levantada; no la levantan ellas (R-01).

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
dotnet test EJ-N1.11-Esqueleto.slnx
```

**Esperado**: todas las pruebas en verde, incluidas las de referencias del esqueleto. Cada
proyecto de integración crea su propia base (`tramos_pruebas_infrastructure`,
`tramos_pruebas_webapi`) desde cero (R-02).

Filtros útiles:

```bash
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=Unitaria"      # sin base
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=Integracion"   # contra PostGIS
dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_2_10"               # un criterio
```

**Comprobación negativa**: sin `TRAMOS_PRUEBAS_DB` (`unset TRAMOS_PRUEBAS_DB`), las pruebas de
integración **fallan** con un mensaje que nombra la variable; no quedan ignoradas. Las unitarias
y las de referencias del esqueleto siguen en verde, y `dotnet test` termina con error: así
bloquea la integración una prueba roja (FR-016).

## 3. Demostración por API (criterios ante un compañero)

### Preparar una ruta y dos tokens

La funcionalidad no da de alta rutas (R-08):

```bash
docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"

CARGA=$(curl -s -X POST localhost:8080/desarrollo/tokens -H 'Content-Type: application/json' \
  -d '{"usuario":"ana.carga","rol":"carga"}' | sed -E 's/.*"token":"([^"]+)".*/\1/')
CONSULTA=$(curl -s -X POST localhost:8080/desarrollo/tokens -H 'Content-Type: application/json' \
  -d '{"usuario":"beto.consulta","rol":"consulta"}' | sed -E 's/.*"token":"([^"]+)".*/\1/')
```

### Escenarios

| # | Pedido | Esperado | CA |
|---|--------|----------|----|
| 1 | `POST /tramos` con `CARGA` y `{"codigo":"  rn99990040 ","superficie":"Pavimentada","progresivaInicial":12.350,"progresivaFinal":18.900,"autor":"otro"}` | 201, `Location: /tramos/{id}`, cuerpo con `codigo` = `RN99990040` y sin fecha ni autor | CA-1.1, CA-1.3 |
| 2 | `SELECT codigo, ruta_codigo, fecha_alta, autor_alta FROM tramos;` en `psql` | `RN99990040`, `RN9999`, la hora del alta, `ana.carga` (no `otro`) | CA-1.2 |
| 3 | El mismo `POST` otra vez | 422, `errors.codigo`: ya existe | CA-2.8 |
| 4 | `POST /tramos` con `CONSULTA` | 403 | CA-1.4 |
| 5 | `POST /tramos` sin `Authorization` | 401 | CA-1.5 |
| 6 | `{"superficie":"Asfalto","progresivaInicial":-1,"progresivaFinal":2}` con `CARGA` | 400 con `codigo` y `superficie`; nada de progresivas | CA-2.12 |
| 7 | `{"codigo":"RN99990050","superficie":"Pavimentada","progresivaInicial":-1,"progresivaFinal":-2.0001}` | 422 con los motivos de negativas, final no mayor y decimales, juntos | CA-2.7 |
| 8 | `{"codigo":"RN12340010",...}` válido en lo demás | 422, la ruta no existe | CA-2.9 |
| 9 | `GET /tramos/{id}` con `CONSULTA` | 200 con `id`, `codigo`, `superficie`, `progresivaInicial`, `progresivaFinal` y nada más | CA-3.1, CA-3.5 |
| 10 | `GET /tramos/{un guid nuevo}` | 404 | CA-3.2 |
| 11 | `GET /rutas/RN9999/tramos` tras cargar dos tramos más en desorden | 200, tres tramos por `progresivaInicial` ascendente | CA-3.3 |
| 12 | `GET /rutas/RN9999/tramos` sin `Authorization` | 401 | CA-3.6 |
| 13 | `GET /tramos/codigo/RN99990040` con `CONSULTA`, y otra vez con `%20%20rn99990040%20` | 200 en los dos, con los mismos cinco datos que el escenario 9 | CA-3.7, CA-3.9 |
| 14 | `GET /tramos/codigo/RN99990099` y `GET /tramos/codigo/RX12` con `CONSULTA` | 404 en los dos | CA-3.8 |
| 15 | `GET /tramos/codigo/RN99990040` sin `Authorization` | 401 | CA-3.10 |

Ejemplo de llamada:

```bash
curl -i -X POST localhost:8080/tramos -H "Authorization: Bearer $CARGA" \
  -H 'Content-Type: application/json' \
  -d '{"codigo":"  rn99990040 ","superficie":"Pavimentada","progresivaInicial":12.350,"progresivaFinal":18.900}'
```

El contrato completo (respuestas y formato de errores) está en
[contracts/openapi.yaml](contracts/openapi.yaml); el documento que genera la API se ve en
`http://localhost:8080/scalar`.

## 4. Demostración por el panel

1. Abrir http://localhost:8081, ir a **Ingresar** y pegar el token `CARGA` (`echo $CARGA`).
2. **Nuevo tramo**: cargar `RN99990060`, `NoPavimentada`, progresivas `20` y `25.5`, y guardar.
   **Esperado**: el panel muestra el tramo creado en menos de un minuto (SC-002).
3. Repetir con el mismo código. **Esperado**: el panel muestra junto al campo código el motivo
   que devolvió la API (422).
4. **Tramos de una ruta**: `RN9999`. **Esperado**: la lista por progresiva de origen, con el
   tramo recién cargado (SC-003).
5. Ingresar con el token `CONSULTA` e intentar un alta. **Esperado**: el panel muestra «sin
   permiso» (403 de la API); la consulta sigue funcionando.

## 5. Limpiar

```bash
docker compose down -v
```
