# EJ-N1.17 · El alta de un tramo en el esquema clásico (contraste)

**Qué demuestra.** El alta de un tramo escrita como se escribe en el esquema que muchos ya conocen: pantalla, servicio y acceso a datos, en un solo proyecto repartido en carpetas (`Pages/`, `Services/`, `Data/` y `Models/`). La misma clase, `Models/Tramo.cs`, es la tabla, el formulario y la respuesta: va de punta a punta. El ejemplo no es un error: con una aplicación y pocas reglas es una arquitectura legítima. Está para leerlo y anotarlo, y para comparar su salida con la de EJ-N1.13, que prueba las mismas reglas sin base.

**Temas.** T-N1.9.1 y T-N1.9.2 (apertura del capítulo de U-N1.9, guía 1): se lee y se anota, no se escribe. El cierre (T-N1.9.3 y T-N1.9.4) traduce sus clases a las piezas de Clean con la tabla de `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` (EJ-N1.18). La comparación de las dos salidas es también de T-N5.1.4 (guía 2).

**Qué mirar en el código.**

| Archivo | Qué hace | Qué anotar |
| --- | --- | --- |
| `Models/Tramo.cs` | Una propiedad por columna. Algunas reglas van como atributos (`[Required]`, `[StringLength]`, `[Range]`) | Esas reglas sólo las comprueba la página. ¿Qué pasa si se llama al servicio sin pasar por ella? |
| `Data/TramosContext.cs` | El contexto de EF Core con las clases de `Models/` | Es lo que el servicio recibe |
| `Services/TramoService.cs` | `Guardar`: corta el código, pregunta a la base si la ruta existe y si el código está repetido, y guarda | ¿Qué línea obliga a levantar la base para comprobar una regla? |
| `Pages/Tramos/Alta.cshtml.cs` | El formulario llega directo a `Models.Tramo` | La página depende de la tabla |
| `Pages/Tramos/Index.cshtml.cs` | `GET /Tramos?handler=Lista` devuelve la lista en JSON | ¿Qué columna de la tabla llega al cliente sin que nadie lo haya decidido? |

**Las pruebas** (`tests/EJ-N1.17.AltaDeTramo.Tests/`):
- `ReglasDelAltaConBaseTests`: las mismas siete reglas del alta que EJ-N1.13 prueba con dobles en memoria. Aquí no hay dónde poner un doble: el servicio recibe el `TramosContext`, y las siete piden PostgreSQL.
- `PantallaConBaseTests`: pide el listado en JSON y comprueba que trae `cargadoPor` y `fechaDeCarga`, columnas que la pantalla nunca eligió mostrar.
- Llevan la categoría `Base` y leen la conexión de la variable `ConnectionStrings__TramosPruebas`, que es sólo de las pruebas. Cada clase usa su propia base, con un sufijo (`_reglas`, `_pantalla`), y la borra y la vuelve a crear en cada prueba. Sin la variable, quedan ignoradas: no fallan.

**Datos.** Los del conjunto de ejemplo del caso de estudio: las rutas `RN9999`, `RN9998` y `RH0001`, y el tramo `RN99990020`, pavimentado, de 0 a 12,5 km. El alta de `RN99990040`, del km 20 al 31,5. La cuenta `carga.norte`. ILUSTRATIVOS, como los nombres de las clases.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Para las pruebas, una base PostgreSQL: la imagen `postgis/postgis:18-3.7`. Paquetes: los de `Directory.Packages.props`, en la raíz del repo.

**Cómo se corre** (desde la raíz del repo; las órdenes completas, con la base, están en `SALIDA.md`):

```bash
# la base, con los datos en memoria: se borran al pararla
docker run -d --rm --name ej-n1-17-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# esperar a que la base acepte conexiones: puede tardar (150 s en una corrida, 2 s en otra)
until docker exec ej-n1-17-pg pg_isready -h localhost -U postgres -q; do sleep 2; done

# el SDK, en la misma red que la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n1-17-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx

docker stop ej-n1-17-pg
```

**Resultado esperado.** Lo que dio cada prueba, la falla con la base apagada y la columna nueva que llega sola al JSON están en `SALIDA.md`.
