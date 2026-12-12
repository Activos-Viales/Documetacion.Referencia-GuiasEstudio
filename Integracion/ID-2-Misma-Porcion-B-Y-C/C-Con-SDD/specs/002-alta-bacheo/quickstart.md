# Quickstart: validar el bacheo

**Feature**: `002-alta-bacheo` | Contrato: [contracts/openapi.yaml](contracts/openapi.yaml) |
Modelo: [data-model.md](data-model.md)

Guía para comprobar de punta a punta que la funcionalidad anda. Los datos son ILUSTRATIVOS. Los
comandos se corren desde la raíz del repositorio. Requisitos y arranque, iguales a los de
[../001-alta-tramo/quickstart.md](../001-alta-tramo/quickstart.md): Docker Engine con Compose
v2, el SDK de `global.json` y `curl`.

## 1. Levantar el sistema desde cero (constitución IX)

```bash
docker compose down -v
docker compose up -d --build
```

**Esperado**: `api` aplica las dos migraciones (`Inicial` y `Bacheos`); en la base quedan
`rutas`, `tramos` y `bacheos`:

```bash
docker compose exec db psql -U tramos -d tramos -c '\d bacheos'
```

muestra `fk_bacheos_tramos` → `tramos(codigo)`, `ix_bacheos_tramo_progresiva` y las columnas
`fecha_modificacion` y `autor_modificacion` sin `NOT NULL`.

## 2. Correr todas las pruebas con un único comando (FR-020, SC-001)

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
dotnet test EJ-N1.11-Esqueleto.slnx
```

**Esperado**: todas en verde: las de esta funcionalidad, las de `001-alta-tramo` (FR-023) y las
de referencias del esqueleto. Para ver sólo las de un criterio o de una clase:

```bash
dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_5_4"               # pedidos simultáneos
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=Unitaria"      # reglas, sin base
dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=Integracion"   # contra PostGIS
```

**Trazabilidad**: cada `CA-x.y` de la spec aparece en al menos un nombre de prueba (`CA_x_y_...`);
la tabla de cobertura está en [plan.md](plan.md#cobertura-de-criterios). Comprobación rápida de
que no falta ninguno:

```bash
for ca in 1_{1..8} 2_{1..10} 3_{1..7} 4_{1..7} 5_{1..6}; do
  grep -rqE "CA_${ca}_" tests/ || echo "Falta CA_${ca}"
done
```

**Esperado**: no imprime nada.

**Comprobación negativa**: sin `TRAMOS_PRUEBAS_DB`, las de integración **fallan** (no se
saltean) y `dotnet test` termina con error (FR-023).

## 3. Demostración por API (criterios ante un compañero)

### Preparar la ruta, el tramo y los tokens

```bash
docker compose exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"

token() { curl -s -X POST localhost:8080/desarrollo/tokens -H 'Content-Type: application/json' \
  -d "{\"usuario\":\"$1\",\"rol\":\"$2\"}" | sed -E 's/.*"token":"([^"]+)".*/\1/'; }
CARGA=$(token carga.demo carga)
CARGA2=$(token carga.demo2 carga)
CONSULTA=$(token consulta.demo consulta)

curl -s -X POST localhost:8080/tramos -H "Authorization: Bearer $CARGA" -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990020","superficie":"Pavimentada","progresivaInicial":0,"progresivaFinal":12.5}'
```

### Escenarios

`{id}` es el `id` que devuelve el escenario 1.

| # | Pedido | Esperado | CA |
|---|--------|----------|----|
| 1 | `POST /bacheos` con `CARGA` y `{"codigoTramo":"  rn99990020 ","progresiva":4.25,"area":3.75,"estado":"Reparado","autorAlta":"otro","fechaAlta":"2000-01-01T00:00:00Z"}` | 201, `Location: /bacheos/{id}`; `codigoTramo` `RN99990020`, `estado` `Detectado`, `autorAlta` `carga.demo` (no `otro`), `fechaAlta` de hoy, `fechaModificacion` y `autorModificacion` `null` | CA-1.1 a CA-1.4 |
| 2 | `GET /bacheos/{id}` con `CONSULTA` | 200 con exactamente los nueve datos del contrato | CA-3.1, CA-3.6 |
| 3 | `POST /bacheos` con progresiva `0` y otro con `12.5` | 201 en los dos | CA-1.5 |
| 4 | `POST /bacheos` otra vez en la progresiva `4.25` | 201; el tramo tiene dos bacheos en 4,250 | CA-1.6 |
| 5 | `POST /bacheos` con `CONSULTA`, y sin `Authorization` | 403 y 401; nada nuevo en el inventario | CA-1.7, CA-1.8 |
| 6 | `{"codigoTramo":"RN99990099","progresiva":1,"area":1}` y con `"RX12"` | 422 en los dos, `errors.codigoTramo`: «El tramo … no existe.» | CA-2.2 |
| 7 | `{"codigoTramo":"RN99990020","progresiva":12.501,"area":-1}` | 422 con `progresiva` (entre 0,000 y 12,500 km) **y** `area` juntos | CA-2.3, CA-2.5, CA-2.8 |
| 8 | `{"codigoTramo":"RN99990020","progresiva":4.2501,"area":3.755}` | 400 sólo con `area` (dos decimales); la progresiva no se evalúa | CA-2.6, CA-2.9 |
| 9 | `{"progresiva":99,"area":1}` | 400 con `codigoTramo` | CA-2.1, CA-2.9 |
| 10 | `PUT /bacheos/{id}/area` con `CARGA2` y `{"area":4.10,"autorModificacion":"otro"}` | 200; `area` 4,10; mismo tramo, progresiva y estado; `autorModificacion` `carga.demo2`; `autorAlta` sigue `carga.demo` | CA-4.1, CA-4.2 |
| 11 | `PUT /bacheos/{id}/area` con `{"area":0}`, `{"area":10000000}`, `{"area":3.755}`, `{}` | 422, 422, 400, 400; el bacheo no cambia | CA-4.3, CA-4.4 |
| 12 | `POST /bacheos/{id}/reparacion` con `CARGA2` | 200, `estado` `Reparado`; el inventario lo muestra `Reparado` | CA-5.1, CA-5.2 |
| 13 | El mismo `POST` otra vez | 422, `errors.estado`: «El bacheo ya está reparado.» | CA-5.3 |
| 14 | `PUT /bacheos/{id}/area` con `{"area":5}` sobre el reparado | 200; sigue `Reparado` | CA-4.5 |
| 15 | `GET`, `PUT .../area` y `POST .../reparacion` con un guid nuevo | 404 en los tres | CA-3.2, CA-4.6, CA-5.5 |
| 16 | `PUT .../area` y `POST .../reparacion` con `CONSULTA`; y sin `Authorization` | 403; 401 | CA-4.7, CA-5.6 |
| 17 | `GET /tramos/codigo/RN99990020/bacheos` con `CONSULTA`, y con `%20%20rn99990020%20` | 200, bacheos por progresiva ascendente (y por orden de alta en 4,250), cada uno con su estado | CA-3.3, CA-3.5, CA-3.6 |
| 18 | `GET /tramos/codigo/RN99990099/bacheos` y `.../RX12/bacheos` | 404 | CA-3.5 |
| 19 | Inventario de un tramo nuevo sin bacheos | 200, `[]` | CA-3.4 |
| 20 | Escenarios 2 y 17 sin `Authorization` | 401 | CA-3.7 |

Pedidos simultáneos (CA-5.4), sobre un bacheo `Detectado` recién dado de alta (`{id2}`):

```bash
for t in "$CARGA" "$CARGA2"; do
  curl -s -o /dev/null -w '%{http_code}\n' -X POST "localhost:8080/bacheos/{id2}/reparacion" \
    -H "Authorization: Bearer $t" &
done; wait
```

**Esperado**: un `200` y un `422`, en cualquier orden.

Lo guardado, directo en la base (CA-1.2, CA-4.2, CA-5.2, CA-2.10):

```bash
docker compose exec db psql -U tramos -d tramos -c \
  "SELECT tramo_codigo, progresiva, area, estado, fecha_alta, autor_alta, fecha_modificacion, autor_modificacion FROM bacheos ORDER BY progresiva, fecha_alta;"
```

**Esperado**: ninguna fila de los pedidos rechazados; los autores son los de los tokens.

## 4. Panel

Sin cambios: en esta versión el bacheo se opera sólo por la API (FR-013). La demostración del
panel de la 001 sigue valiendo.

## 5. Limpiar

```bash
docker compose down -v
```
