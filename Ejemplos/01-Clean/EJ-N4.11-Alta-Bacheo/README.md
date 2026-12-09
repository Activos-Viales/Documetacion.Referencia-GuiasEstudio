# EJ-N4.11 · El alta de un bacheo: el formulario anticipa, el centro decide

**Qué demuestra.** Que las reglas del bacheo viven en el centro (Domain y Application) y valen igual para el panel y para la API: el formulario del panel sólo anticipa que no falte nada, manda lo escrito a la API y muestra el rechazo que ella devuelve al lado del campo que lo causó, con lo escrito intacto. La pantalla avanza a la lista sólo cuando el servidor dijo que sí, y el acuse sale de la lista que el servidor devuelve, no de la pantalla del alta.

**Temas.** T-N4.3.1 (formularios y validaciones), T-N4.3.3 (dónde vive la regla) y, como apoyo, T-N4.3.5 (el acuse), del capítulo de U-N4.3. La historia es HC-5 del caso de estudio (dar de alta un bacheo sobre un tramo).

**Es EJ-N3.16 más el panel de EJ-N4.19 más el alta del bacheo.** Esta carpeta es la solución completa en este paso. Se suma:

| Se suma | Dónde |
| --- | --- |
| `DomainException.Dato`: el dato que rompió la regla, cuando la regla es de un dato | `src/EJ-N4.11.Tramos.Domain/DomainException.cs` |
| las precisiones del diccionario en el bacheo (progresiva 9,3; área 7,2) y el dato de cada rechazo; el dato del tramo y del código | `Bacheo.cs`, `Tramo.cs`, `CodigoDeTramo.cs` |
| el puerto `IBacheoRepository` y `ITramoRepository.GetByCodigoAsync` | `src/EJ-N4.11.Tramos.Domain/` |
| el caso de uso del alta (`AltaDeBacheoHandler`): el tramo tiene que existir | `src/EJ-N4.11.Tramos.Application/AltaDeBacheo/` |
| el modelo de lectura del bacheo y su consulta proyectada | `Application/Lectura/` e `Infrastructure/Persistence/Consultas/` |
| el contrato (`AltaDeBacheoRequest`, `BacheoResponse`) y el controlador | `src/EJ-N4.11.Tramos.Contracts/`, `src/EJ-N4.11.Tramos.WebAPI/Controllers/BacheosController.cs` |
| el cliente HTTP del panel y la lectura del rechazo (ProblemDetails) | `src/EJ-N4.11.Tramos.Panel/Api/` |
| la lista de bacheos desde la API, con el acuse, y la página del alta con su formulario interactivo | `Components/Pages/ListaDeBacheos.razor`, `AltaDeBacheo.razor`, `Components/Formularios/FormularioDeBacheo.razor` |
| los bloques del formulario y de los acuses en la hoja del panel | `wwwroot/css/panel.css` |
| el conjunto de ejemplo para la base de la aplicación | `sembrar.sql` |

Lo demás no cambia: las migraciones y el esquema son los de EJ-N3.3. El panel sigue referenciando sólo `Contracts`.

**Endpoints nuevos.** `POST /api/bacheos` (201 con la ubicación; 422 con `detail` y `dato` si el centro lo rechaza; 400 si falta un dato); `GET /api/bacheos/{id}` (200 o 404); `GET /api/bacheos` (todos, por tramo y progresiva). El cuerpo del alta: `{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.80}`. El estado no se manda: todo bacheo nace detectado.

**El rechazo con su dato.** Un 422 del centro trae, además del mensaje, el dato que rompió la regla con su nombre en el JSON del pedido: `"dato":"progresivaKm"`. El panel lo pone debajo de ese campo. Un 400 del contrato trae `errors` por campo, y el panel hace lo mismo.

**Datos.** Los del conjunto de ejemplo del caso de estudio (zonas, rutas, los tramos `RN99990020` y `RN99990030` y el bacheo del km 3,25), que siembran las pruebas con base y `sembrar.sql`. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.3: el SDK que fija `global.json` (10.0.403) y PostgreSQL con PostGIS (`postgis/postgis:18-3.7`), o los dos en contenedores. Para usar el panel a mano, la API tiene que estar corriendo en `http://127.0.0.1:5080/` (la dirección está en `appsettings.json` del panel, clave `Api:BaseUrl`).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.11-Alta-Bacheo.slnx --filter "Category!=Base&Category!=Api"   # sin base ni API

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N4.11-Alta-Bacheo.slnx --filter "Category=Base"                  # con base

# la base de la aplicación, migrada y sembrada, y la API por loopback
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
dotnet ef database update --project src/EJ-N4.11.Tramos.Infrastructure --startup-project src/EJ-N4.11.Tramos.WebAPI
docker exec -i ej-pg psql -U postgres -d tramos < sembrar.sql   # desde el equipo: la base es el contenedor de SALIDA.md
dotnet run --project src/EJ-N4.11.Tramos.WebAPI --urls http://127.0.0.1:5080 &
Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.11.Tramos.Panel.Tests --filter "Category=Api"
dotnet run --project src/EJ-N4.11.Tramos.Panel --urls http://127.0.0.1:5081      # http://127.0.0.1:5081/bacheos/nuevo
```

**Resultado esperado.** Todo en verde. Con la API: la progresiva fuera del tramo y el tramo que no existe quedan como mensajes de su campo, y el alta válida lleva a la lista con el acuse. Sin las reglas de precisión del área, la API acepta 1.234 (201) y responde 500 con 100000; con el rechazo mostrado como error general, el formulario ya no dice qué campo corregir. Todo, con la salida, en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **El formulario no repite las reglas del bacheo.** Sólo marca que no falte nada (`[Required]`). Que la progresiva caiga dentro del tramo no lo puede saber sin preguntar, y repetir el área mayor que cero sería una segunda copia de la regla que alguien va a olvidar cambiar.
2. **El rechazo nombra su dato.** `DomainException` lleva el nombre del dato y la API lo publica en el ProblemDetails (`dato`). Es la única forma de que un 422 llegue al campo sin que el panel adivine por el texto.
3. **El código del tramo se escribe.** El formulario no ofrece una lista de tramos: el ejemplo muestra el rechazo del tramo que no existe. Elegirlo de una lista es una mejora de la pantalla, no de la regla.
4. **La página es estática y el formulario es interactivo**, como el menú de EJ-N4.19: sólo lo que necesita el circuito lo usa.
