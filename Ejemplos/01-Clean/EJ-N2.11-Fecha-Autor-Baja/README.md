# EJ-N2.11 · Fecha, autor y baja lógica del tramo, con una prueba por vía

Esta carpeta es la solución completa en el paso de U-N2.5: una copia de EJ-N2.7 (las dos partes: el modelo, el proveedor de PostgreSQL y la migración `Inicial`) a la que se suman la trazabilidad y la baja lógica del tramo.

**Qué demuestra.** Quién dio de alta un tramo y quién lo modificó por última vez, y cuándo, por las dos vías que escriben en la base: la aplicación y QGIS. La fecha la pone la base, con su reloj, a cualquiera que escriba. El autor que manda la aplicación sale de la identidad (el puerto `IAutorActual`), nunca del tramo ni del pedido; una cuenta que no es la de la aplicación, como la de quien edita desde QGIS, firma con su propio nombre aunque la fila traiga otro. El alta no se reescribe: la aplicación no pisa a QGIS ni QGIS a la aplicación. No se guardan los valores anteriores: es la última modificación, no un historial. La baja lógica retira el tramo de las consultas de EF Core con un filtro global (`HasQueryFilter`) y lo deja en la base, donde QGIS lo sigue leyendo, porque el filtro no existe fuera de EF Core.

**Temas.** T-N2.5.1 (fecha y autor) y T-N2.5.2 (baja lógica), capítulo de U-N2.5. Usa lo de U-N2.2 (el proveedor) y de U-N2.3 (las migraciones).

**Se suma a EJ-N2.7:**

| Se suma | Dónde |
| --- | --- |
| `DadoDeBaja`, `DarDeBaja` y `Corregir` (la corrección de la historia HC-4) en el tramo, con sus pruebas | `src/EJ-N2.11.Tramos.Domain/Tramo.cs`, `tests/EJ-N2.11.Tramos.Domain.Tests/CorreccionYBajaTests.cs` |
| el puerto `IAutorActual`: quién escribe | `src/EJ-N2.11.Tramos.Application/IAutorActual.cs` |
| las cuatro columnas de la trazabilidad, en la sombra; las fechas, generadas por la base; la baja con valor por defecto y el filtro global | `…/Persistence/Configurations/TramoConfiguration.cs`, `…/Persistence/Trazabilidad/ColumnasDeTrazabilidad.cs` |
| `AutorInterceptor`: antes de cada `SaveChanges`, anota el autor en los tramos que se dan de alta o se modifican | `…/Persistence/Trazabilidad/AutorInterceptor.cs` |
| `SinAutor`: si nadie registró la identidad, escribir un tramo falla en vez de inventar un autor | `…/Persistence/Trazabilidad/SinAutor.cs`, `DependencyInjection.cs` |
| el alta pregunta por el código también entre los dados de baja (`IgnoreQueryFilters`) | `…/Persistence/Repositories/TramoRepository.cs` |
| la migración `Trazabilidad`: las columnas (generadas con `dotnet ef`) y, escritos a mano, los roles de las dos vías, sus permisos (ninguna borra) y el disparador | `…/Persistence/Migrations/` |
| las pruebas de la trazabilidad, con base | `tests/EJ-N2.11.Tramos.Infrastructure.Tests/ConBase/TrazabilidadTests.cs` y `AutorFijo.cs` |

**El mecanismo, en una línea por regla.**
- La fecha: `now()` del servidor de la base, en un disparador `BEFORE INSERT OR UPDATE`. EF Core no manda las fechas y las lee de vuelta.
- El alta no se reescribe: en un `UPDATE`, el disparador repone la fecha y el autor del alta.
- El autor: si la cuenta de la sesión pertenece al rol `tramos_aplicacion`, la base guarda el autor que mandó la aplicación; si no, guarda el nombre de la cuenta (`session_user`).
- Sin autor no se escribe: la columna no admite nulos, y la aplicación sin identidad falla antes de mandar el SQL. La migración generada les da a los autores el valor por defecto `''`, para las filas que ya existían; el SQL escrito a mano lo quita, porque si no, una fila sin autor entra con autor vacío.
- La baja: `HasQueryFilter(t => !t.DadoDeBaja)`; `IgnoreQueryFilters()` la apaga en una consulta. La pregunta del alta por el código la apaga: un tramo dado de baja sigue ocupando su código.
- Ninguna de las dos vías borra: los roles no tienen `DELETE` (la cuenta de la aplicación recibe 42501).

**Un límite.** La base no valida el formato del código del tramo. Si QGIS guarda uno mal formado, el conversor de `Codigo` lo vuelve a validar al leer y la consulta de la aplicación falla entera (lo muestra la prueba `Limite_un_codigo_mal_formado…`). Otro: `ExecuteUpdate` no pasa por el interceptor, así que una corrección hecha así queda firmada por el autor anterior, sin error (`Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior`, `SALIDA.md`, paso 13).

**Lo que queda para después.** El autor que da la identidad del usuario autenticado, y la prueba de que un autor que llega en el cuerpo del pedido no cuenta, son de U-N3.6 (EJ-N3.15): esa prueba de autor se suma a este ejemplo cuando exista la identidad. Las cuentas con contraseña las crea quien administra la base; aquí las crea la preparación de las pruebas, con nombres y clave ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N2.7: el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; la herramienta `dotnet-ef` del manifiesto de la raíz; una base `postgis/postgis:18-3.7`. Dos variables, nunca en el repositorio: `ConnectionStrings__Tramos` (la aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (las pruebas). La cuenta de las pruebas tiene que poder crear bases y roles: la del contenedor de prueba.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx --filter "Category!=Base"

dotnet tool restore
dotnet ef migrations script Inicial Trazabilidad --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI
dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx
```

**Resultado esperado.** Sin base, 65 pruebas en verde: 40 en `Domain`, 8 en `Application`, 15 en `Infrastructure` y 2 en `WebAPI`. Con base, 85: se suman las 20 de la categoría `Base` (7 heredadas de EJ-N2.7 y 13 de la trazabilidad). Sin la variable de las pruebas, esas 20 quedan ignoradas, no fallan. Las órdenes, el SQL de la migración y la salida de cada prueba están en `SALIDA.md`.
