# EJ-N2.8 · La superficie del tramo como migración aditiva

**Qué demuestra.** Un cambio del modelo que llega a una base con datos: la superficie se suma al tramo con una segunda migración, `SuperficieDelTramo`, aplicada sobre una base que ya tiene la primera, `Inicial`, y dos tramos cargados. La herramienta avisa que el modelo cambió sin migración (la compuerta en rojo y en verde); la migración se lee antes de aplicarla; tal como sale de la herramienta, la base la rechaza (23514: los tramos que ya estaban quedan con superficie 0, fuera del catálogo), y se corrige editándola. Después se produce el script idempotente, se aplica con `psql` dos veces, y se arma el *bundle*.

**Temas.** T-N2.3.1 (migración, instantánea y actualización local; esencial) y T-N2.3.2 (historial, script idempotente y *bundle*; complementario), con la compuerta de cambios pendientes de T-N2.3.3. Capítulo de U-N2.3.

**De dónde sale.** Es una copia de EJ-N2.7 completo (las dos partes): mismo dominio, misma configuración y misma instantánea. Lo que cambia:

| Cambia | Dónde |
| --- | --- |
| las migraciones: `Inicial` sin la superficie, y `SuperficieDelTramo`, que la suma (editada a mano: dos `UPDATE` antes de la restricción) | `src/EJ-N2.8.Tramos.Infrastructure/Persistence/Migrations/` |
| las pruebas de las migraciones: son dos, en orden | `tests/EJ-N2.8.Tramos.Infrastructure.Tests/Migracion/MigracionSinBaseTests.cs` y `ConBase/BaseMigradaTests.cs` |
| la prueba nueva: la base con `Inicial` y dos tramos recibe la superficie sin perder filas | `tests/EJ-N2.8.Tramos.Infrastructure.Tests/ConBase/MigracionAditivaTests.cs` |

La `Inicial` de esta carpeta no es la de EJ-N2.7: para contar la superficie como un cambio que llega después, se generó sin ella. `SALIDA.md` muestra cómo, con el `diff` del cambio.

**Datos.** Los del conjunto de ejemplo del caso de estudio: zonas 1 y 2; rutas `RN9999`, `RN9998` y `RH0001`; tramos `RN99990020` (pavimentada, 0 a 12,5 km) y `RN99990030` (no pavimentada, 12,5 a 20 km). ILUSTRATIVOS. La superficie de los tramos que ya estaban, en la migración editada, sale de ese conjunto.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes, de `Directory.Packages.props`; la herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz. Una base `postgis/postgis:18-3.7`, y `psql` (el del contenedor de la base). Dos variables, nunca en el repositorio: `ConnectionStrings__Tramos` (aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (pruebas, que borran y crean su base).

**Cómo se corre** (desde esta carpeta; los contenedores, en `SALIDA.md`):

```bash
dotnet tool restore
P="--project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI"

dotnet ef migrations script Inicial SuperficieDelTramo $P   # leer antes de aplicar
dotnet ef database update Inicial $P                        # la base con la primera
# cargar zonas, rutas y tramos con psql (SALIDA.md, paso 9)
dotnet ef migrations list $P                                # SuperficieDelTramo (Pending)
dotnet ef database update $P                                # la segunda, sobre los datos
dotnet ef migrations has-pending-model-changes $P           # 0: nada sin migrar
dotnet ef migrations script --idempotent $P -o idempotente.sql
dotnet ef migrations bundle $P -o efbundle --force
dotnet test EJ-N2.8-Migracion-Aditiva.slnx
```

**Resultado esperado.** Con base, 68 pruebas en verde: 36 en `Domain`, 8 en `Application`, 22 en `Infrastructure` y 2 en `WebAPI`. Sin la variable de las pruebas, las de la categoría `Base` quedan ignoradas. Las órdenes, la falla 23514, el SQL de cada paso y la salida de cada prueba están en `SALIDA.md`.
