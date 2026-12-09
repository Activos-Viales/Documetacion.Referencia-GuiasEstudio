# EJ-N4.20 · El ABM de tramos en el sistema de diseño del panel

**Qué demuestra.** La lista, el alta, la modificación y la baja de tramos en el panel, sobre la API por loopback:
- el orden, el filtro, la página y su tamaño viven en la dirección (`page`, `size`, `q` y `orden`), se convierten a mano y sobreviven a F5; cambiar el orden, el filtro o el tamaño vuelve a la página 1; el paginador son enlaces;
- la página la corta la base (la API devuelve sólo esos tramos y el total): la pantalla nunca filtra lo que recibió;
- los dos vacíos no son el mismo estado: «todavía no hay tramos» y «ningún tramo coincide con el filtro»;
- el acuse sale del resultado («Tramo RN99990040 guardado.», con el código que guardó el servidor) y la lista se vuelve a leer; si el servidor no dijo que sí, no hay acuse;
- el rechazo del servidor queda en el modal, debajo del campo que nombra, con lo escrito intacto;
- la fila lleva «ver» y «editar» como íconos, y la baja aparte, en el menú «⋮», con una guarda que nombra el tramo.

**Temas.** T-N4.3.1 a T-N4.3.5, del capítulo de U-N4.3; como apoyo, T-N4.4.1, T-N4.4.2 y T-N4.4.6 (el asistente, el diálogo y las acciones de la fila). Las historias son HC-2 (alta), HC-3 (consulta) y HC-4 (modificación) del caso de estudio.

**Es EJ-N3.16 más el panel de EJ-N4.19 más el ABM.** Esta carpeta es la solución completa en este paso. Se suma:

| Se suma | Dónde |
| --- | --- |
| `DomainException.Dato` y el dato de cada regla del tramo y del código | `src/EJ-N4.20.Tramos.Domain/` |
| `Tramo.Modificar` (las mismas reglas que al crear, revisadas antes de cambiar nada) | `Tramo.cs` |
| la modificación y la baja (un tramo con bacheos no se da de baja) | `src/EJ-N4.20.Tramos.Application/ModificacionDeTramo/`, `BajaDeTramo/` |
| la página de la lista (filtro, orden y corte en la base) | `Application/Lectura/ListaDeTramos.cs`, `Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs` |
| el contrato (`ModificacionDeTramoRequest`, `PaginaDeTramosResponse`) y las acciones nuevas | `src/EJ-N4.20.Tramos.Contracts/`, `WebAPI/Controllers/TramosController.cs` |
| la biblioteca de componentes de EJ-N4.13 (`Dialog` y `Wizard`), sin cambios | `src/EJ-N4.20.Componentes/` |
| el cliente HTTP del panel, el estado de la lista y el catálogo de superficie | `src/EJ-N4.20.Tramos.Panel/Api/`, `Datos/` |
| el ABM (interactivo) y la página que le pasa la dirección; el detalle desde la API | `Components/Abm/AbmDeTramos.razor`, `Components/Pages/ListaDeTramos.razor`, `TramoDetalle.razor` |
| los bloques de la barra, el paginador, el menú de la fila, los modales y los acuses | `wwwroot/css/panel.css` |
| el conjunto de ejemplo y 21 tramos más de RN9998, para tener tres páginas | `sembrar.sql` |

Las migraciones y el esquema son los de EJ-N3.3. El panel referencia `Contracts` y la biblioteca, nada más.

**Endpoints nuevos.**
- `GET /api/tramos/pagina?q=&orden=&page=&size=`: una página, con `tramos`, `total`, `pagina` y `tamano`. `orden` es `codigo` (por omisión), `-codigo`, `origen` o `-origen`; `page` desde 1; `size` 10, 25 o 50. Otro valor: 400. `q` busca dentro del código, sin espacios y en mayúsculas.
- `PUT /api/tramos/{id}`: la modificación (superficie y progresivas). 204, 404, 422 con `dato`, o 400.
- `DELETE /api/tramos/{id}`: la baja. 204, 404, o 422 si el tramo tiene bacheos.
- El alta (`POST /api/tramos`) suma `dato` a su 422.

**Datos.** Los del conjunto de ejemplo del caso de estudio y, en `sembrar.sql` y en las pruebas de la página, 21 tramos de `RN9998` (`RN99980010` a `RN99980210`, de 5 en 5 km). ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.3: el SDK que fija `global.json` (10.0.403) y PostgreSQL con PostGIS (`postgis/postgis:18-3.7`), o los dos en contenedores. El panel busca la API en `http://127.0.0.1:5080/` (`Api:BaseUrl` en su `appsettings.json`).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.20-ABM-Tramos.slnx --filter "Category!=Base&Category!=Api"   # sin base ni API

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N4.20-ABM-Tramos.slnx --filter "Category=Base"                  # con base

export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
dotnet ef database update --project src/EJ-N4.20.Tramos.Infrastructure --startup-project src/EJ-N4.20.Tramos.WebAPI
docker exec -i ej-pg psql -U postgres -d tramos < sembrar.sql   # desde el equipo: la base es el contenedor de SALIDA.md
dotnet run --project src/EJ-N4.20.Tramos.WebAPI --urls http://127.0.0.1:5080 &
Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests --filter "Category=Api"
dotnet run --project src/EJ-N4.20.Tramos.Panel --urls http://127.0.0.1:5081   # http://127.0.0.1:5081/tramos?page=3&size=10&orden=codigo
```

**Resultado esperado** y fallas provocadas, con la salida: en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **La baja borra la fila.** El caso prevé una baja lógica (el tramo queda en la base y sale de las consultas), que llega con la fecha y el autor; aquí la baja es física, con la regla del diccionario: un tramo con bacheos no se da de baja.
2. **La modificación responde 204**, sin cuerpo; la lista se vuelve a leer para mostrar el cambio.
3. **El filtro se escribe en SQL.** El código es un objeto de valor con conversión, y la búsqueda dentro de él va como una condición SQL con el texto como parámetro (`FromSql`); el resto de la consulta sigue en LINQ.
4. **El alta va en dos pasos** con el `Wizard` de la biblioteca (código y superficie; progresivas). Sin código no se avanza: es lo único que anticipa la pantalla. Si el servidor rechaza un dato, el asistente vuelve al paso de ese dato.
5. **La hoja de la biblioteca va antes que la del panel**, para que los tokens del panel ganen donde las dos nombran el mismo.
6. **El detalle de un tramo va por su Id** (`/tramos/{id}`), que es lo que publica la API.
