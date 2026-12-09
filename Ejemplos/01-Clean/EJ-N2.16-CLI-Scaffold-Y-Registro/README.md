# EJ-N2.16 · Las herramientas de EF Core: la CLI `dotnet ef`, el *scaffold* y el registro del SQL

**Qué demuestra.** Sobre la solución del paso de U-N2.3, sin cambiar el modelo:

- **La CLI local, con su versión en el repositorio:** `dotnet tool restore` instala `dotnet-ef` 10.0.12 desde el manifiesto `.config/dotnet-tools.json` de la raíz, y `dotnet ef --version` lo confirma.
- **El proyecto correcto:** la herramienta pide dos proyectos, el que tiene las migraciones (`--project`, Infrastructure) y el que arranca para leer el contexto configurado (`--startup-project`, la WebAPI, que lleva `Microsoft.EntityFrameworkCore.Design`). Dos fallas provocadas: sin decir el proyecto, y con Infrastructure como proyecto de inicio.
- **Una migración:** con el modelo sin cambios, `dotnet ef migrations add` genera una migración vacía (la migración es la diferencia contra la instantánea), y `dotnet ef migrations remove` la quita porque no se aplicó. Después, `dotnet ef database update` crea la base y le aplica `Inicial`.
- **El *scaffold*:** `dotnet ef dbcontext scaffold` lee la base migrada y escribe un contexto y una clase por tabla, para compararlos con el modelo del proyecto. Falla provocada: regenerar sobre una clase editada; sin `--force` no escribe, con `--force` borra la edición, y la otra parte de la clase parcial queda.
- **El registro del SQL:** la misma alta de un tramo, registrada con `LogTo` (el SQL sin los valores), con `EnableSensitiveDataLogging` (con los valores) y con el registro de la aplicación (`Microsoft.Extensions.Logging`, sin `LogTo`). Y sin base, un error de EF Core sin y con datos sensibles.

**Temas.** T-N2.8.1 (la CLI), T-N2.8.2 (el *scaffold*) y T-N2.8.3 (el registro del SQL), del capítulo de U-N2.8.

**Es EJ-N2.7 completo más las pruebas del registro.** Esta carpeta es una copia de EJ-N2.7 en el paso de U-N2.3 (el modelo de zona, ruta y tramo, el proveedor de PostgreSQL y la migración `Inicial`) con el prefijo `EJ-N2.16.` en los proyectos. Se suma sólo:

| Se suma | Dónde |
| --- | --- |
| las pruebas del registro del SQL del alta, con base (categoría `Base`) | `tests/EJ-N2.16.Tramos.Infrastructure.Tests/Registro/RegistroDelAltaTests.cs` |
| el mensaje de error sin y con datos sensibles, sin base | `tests/EJ-N2.16.Tramos.Infrastructure.Tests/Registro/MensajeDeErrorSinBaseTests.cs` |

La migración vacía y el *scaffold* no quedan en la carpeta: se generan, se leen y se quitan (la migración con `migrations remove`; el *scaffold* se escribe en `/tmp/leida`, fuera del repositorio). Lo que escribieron está en `SALIDA.md`.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo; la herramienta `dotnet-ef` 10.0.12, del manifiesto de la raíz. Una base PostgreSQL: `postgis/postgis:18-3.7`. Dos variables de entorno, nunca en el repositorio: `ConnectionStrings__Tramos`, la de la aplicación, de `dotnet ef` y del *scaffold* (que la lee por su nombre, `Name=ConnectionStrings:Tramos`, sin escribir la clave en la orden), y `ConnectionStrings__TramosPruebas`, la de las pruebas, que borran y vuelven a crear su base.

**Cómo se corre** (desde esta carpeta; los contenedores, en `SALIDA.md`):

```bash
dotnet tool restore
dotnet ef --version

# Infrastructure tiene las migraciones; la WebAPI es el proyecto de inicio
dotnet ef migrations add SinCambios --project src/EJ-N2.16.Tramos.Infrastructure \
  --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations remove --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI

# leer la base: un contexto y una clase por tabla, fuera del proyecto
dotnet ef dbcontext scaffold "Name=ConnectionStrings:Tramos" Npgsql.EntityFrameworkCore.PostgreSQL \
  --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI \
  --output-dir /tmp/leida/Entidades --context-dir /tmp/leida --context TramosLeidoContext \
  --namespace Leida --context-namespace Leida --no-onconfiguring

# el registro del SQL del alta
dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests --filter "FullyQualifiedName~Registro" \
  --logger "console;verbosity=detailed"
```

**Resultado esperado.** `dotnet ef --version` da 10.0.12. Sin base, 62 pruebas en verde: 36 en `Domain`, 8 en `Application`, 16 en `Infrastructure` y 2 en `WebAPI`. Con base, 72: las 10 de la categoría `Base` (las 7 de EJ-N2.7 y las 3 del registro) se suman a `Infrastructure`. Sin la variable de las pruebas, esas 10 quedan ignoradas, no fallan. Las órdenes, las fallas, el *scaffold* y el SQL de cada prueba están en `SALIDA.md`.

**Datos.** Los del conjunto de ejemplo del caso de estudio: zonas 1 «Zona Norte» y 2 «Zona Sur»; rutas `RN9999`, `RN9998` y `RH0001`; el tramo `RN99990030`. ILUSTRATIVOS. El usuario y la clave de la base son los del contenedor de prueba, ILUSTRATIVOS.
