# EJ-N2.19 · De una base existente a migraciones: las tres estrategias y la línea base

**Qué demuestra.** Una base que se hereda, la de quien viene de procedimientos almacenados (`sql/base-existente.sql`: `rutas` y `tramos` en minúsculas, un `CHECK`, un índice único, una vista, la función `km_de_ruta`, el procedimiento `registrar_tramo` y tres tramos), pasa por las tres estrategias de cambio de esquema:

- **La base primero:** `dotnet ef dbcontext scaffold` escribe el contexto y las entidades dentro del proyecto (`Datos/`), con `--no-onconfiguring` y la cadena fuera del código. La base cambia dos veces: la primera se regenera con `--force` (y `Tramo.Propio.cs`, la otra parte de la clase parcial, sobrevive); la segunda, con la propiedad a mano.
- **El cambio de estrategia:** `migrations add LineaBase` describe el modelo leído. Aplicarla a la base existente falla (falla provocada: 42P07). **La línea base**, en la forma que deja entera la primera migración: la base existente recibe sólo la tabla del historial y la fila de `LineaBase`.
- **La clase primero:** una propiedad, su migración y `database update` sobre la base heredada.
- **La compuerta de los dos caminos:** una base vacía con `database update`, `pg_dump -s` de las dos y `diff`. La línea base sin reponer deja afuera la función, el procedimiento, el `CHECK` y la vista (falla provocada 2), que el *scaffold* no trajo; repuestos en `LineaBase` con `migrationBuilder.Sql`, el `diff` queda vacío.

**Temas.** T-N2.8.4 (las tres estrategias) y T-N2.8.5 (de una base existente a migraciones: la línea base), del capítulo de U-N2.8.

**Qué hay en la carpeta.** El estado final de los ocho pasos de `SALIDA.md`, sin `bin/` ni `obj/`:

| Archivo | Quién lo escribe |
| --- | --- |
| `sql/base-existente.sql`, `sql/cambio-en-la-base-1.sql`, `sql/cambio-en-la-base-2.sql` | a mano: la base heredada y sus dos cambios |
| `src/EJ-N2.19.LineaBase/Datos/TramosContext.cs` y `Datos/Entidades/Ruta.cs`, `Tramo.cs`, `TramosPorRutum.cs` | el *scaffold* (pasos 2 y 3a); en `Tramo.cs`, `Observaciones` (paso 3b) y `FechaRelevamiento` (paso 7) son a mano |
| `Datos/Entidades/Tramo.Propio.cs` | a mano: la parte propia de la clase, que el *scaffold* no toca |
| `FabricaDeDiseno.cs` | a mano: `dotnet ef` crea el contexto con la cadena de la variable de entorno |
| `Program.cs` | a mano: lista los tramos; con `sql <archivo>`, manda un archivo `.sql` a la base |
| `Migrations/…_LineaBase.cs` | `migrations add` (paso 4), con la reposición del paso 8 a mano al final de `Up` y al principio de `Down` |
| `Migrations/…_SumaFechaDeRelevamiento.cs` y la instantánea | `migrations add` (paso 7) |

Para repetir los pasos desde el principio se trabaja sobre una copia de la carpeta que tenga sólo el `.slnx`, el `.csproj`, `sql/` y un `Program.cs` de una línea (el *scaffold* compila el proyecto antes de leer la base, y el `Program.cs` final usa el contexto que todavía no existe).

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo; la herramienta `dotnet-ef` 10.0.12, del manifiesto de la raíz. Una base PostgreSQL: `postgis/postgis:18-3.7`, con `psql` y `pg_dump` adentro. Una variable de entorno, nunca en el repositorio: `ConnectionStrings__Tramos`, la del programa, de `dotnet ef` y del *scaffold*.

**Cómo se corre** (desde esta carpeta; los contenedores, en `SALIDA.md`; `docker exec`, desde afuera del SDK):

```bash
# 1. la base existente
docker exec ej-n2-19-pg psql -U postgres -c 'CREATE DATABASE tramos'
docker exec -i ej-n2-19-pg psql -U postgres -d tramos -v ON_ERROR_STOP=1 -q < sql/base-existente.sql

# 2. la base primero: el scaffold dentro del proyecto (la cadena la expande el shell; no queda en el código)
dotnet tool restore
dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx
dotnet ef dbcontext scaffold "$ConnectionStrings__Tramos" Npgsql.EntityFrameworkCore.PostgreSQL \
  --project src/EJ-N2.19.LineaBase --output-dir Datos/Entidades --context-dir Datos --context TramosContext \
  --namespace LineaBase.Datos --context-namespace LineaBase.Datos --no-onconfiguring

# 3. la base cambia: regenerar (con --force) o la propiedad a mano
dotnet run --project src/EJ-N2.19.LineaBase -- sql sql/cambio-en-la-base-1.sql
#    … la misma orden de scaffold, con --force

# 4 y 5. la primera migración; contra la base existente, falla (42P07)
dotnet ef migrations add LineaBase --project src/EJ-N2.19.LineaBase --output-dir Migrations
dotnet ef database update --project src/EJ-N2.19.LineaBase

# 6. la línea base: del script, sólo la tabla del historial y el INSERT de LineaBase
dotnet ef migrations script --project src/EJ-N2.19.LineaBase --output /tmp/linea-base-completa.sql
#    … se recortan y se aplican con «dotnet run -- sql» (SALIDA.md, paso 6)
dotnet ef migrations list --project src/EJ-N2.19.LineaBase

# 7. la clase primero
dotnet ef migrations add SumaFechaDeRelevamiento --project src/EJ-N2.19.LineaBase --output-dir Migrations
dotnet ef database update --project src/EJ-N2.19.LineaBase

# 8. los dos caminos: una base vacía y el diff de los esquemas
dotnet ef database update --project src/EJ-N2.19.LineaBase \
  --connection "${ConnectionStrings__Tramos/Database=tramos;/Database=tramos_nueva;}"   # la misma cadena, otra base
docker exec ej-n2-19-pg pg_dump -U postgres -s -d tramos | grep -v '^\\\(un\)\?restrict ' > tramos.sql
docker exec ej-n2-19-pg pg_dump -U postgres -s -d tramos_nueva | grep -v '^\\\(un\)\?restrict ' > tramos_nueva.sql
diff -u tramos.sql tramos_nueva.sql
```

**Resultado esperado.** `dotnet ef --version` da 10.0.12. El proyecto compila con 0 avisos y lista tres tramos después de cada paso. Dos fallas provocadas: el paso 5 (`42P07: relation "rutas" already exists`) y el paso 8 sin reponer (el `diff` muestra la función, el procedimiento, el `CHECK` y la vista). Con la carpeta tal como está (la reposición ya escrita en `LineaBase`), el `diff` del paso 8 queda vacío. Las órdenes, las fallas y lo que escribió cada herramienta están en `SALIDA.md`.

**Datos.** Rutas `RN9999` y `RN9998`; tramos `RN99990010`, `RN99990020` y `RN99980010`. ILUSTRATIVOS. El usuario y la clave de la base son los del contenedor de prueba, ILUSTRATIVOS.
