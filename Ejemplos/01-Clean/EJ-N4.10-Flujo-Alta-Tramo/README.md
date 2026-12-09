# EJ-N4.10 · El flujo del alta de un tramo, con sus estados y sus mensajes de error

**Qué demuestra.** El alta de un tramo (historia HC-2 del caso) desde el panel, con todas sus ramas: qué pasos atraviesa la persona de carga, en qué estado está la pantalla en cada momento y qué lee cuando algo sale mal. El flujo y su tabla de estados están en [`FLU-ALTA-TRAMO.md`](FLU-ALTA-TRAMO.md); el código y las pruebas los cumplen fila por fila:
- **el flujo**: la pantalla `/tramos/nuevo` manda el alta a la API (`POST /api/tramos`) y pasa a un estado según lo que responde: 201, 400, 422, 401 o 403, 5xx, o nada;
- **el inventario de estados**: `Vacio`, `Enviando`, `ErrorDeEntrada`, `SinPermiso`, `Indisponible`, `ErrorInesperado` y `Exito`, con lo que se ve, lo que se puede hacer y lo que lo abandona;
- **el microcopy de error**: cada mensaje dice qué pasó y qué hacer. El rechazo de una regla (422) va debajo del campo que la rompió, con el texto de la regla, y lo cargado queda intacto; nunca un «error» genérico ni un código solo.

**Temas.** T-N4.2.1 (flujo de usuario), T-N4.2.2 (inventario de estados) y T-N4.2.3 (microcopy de error), en el capítulo de U-N4.2. EJ-N4.14 (la usabilidad del alta, U-N4.7) parte de esta carpeta.

**De dónde sale.** Es una copia de EJ-N4.19 (el cascarón del panel), que a su vez es el último paso de la cadena de la guía 1, EJ-N3.16, con el prefijo cambiado. Lo que crece:
- **El panel llama a la API.** `Alta/ClienteDeTramos.cs`, un `HttpClient` tipado que sólo conoce el contrato (`AltaDeTramoRequest`, `TramoResponse`): el panel sigue nombrando sólo `Contracts`. La dirección de la API sale de la configuración, `Api:Tramos` (en `appsettings.json`, `http://127.0.0.1:5071/`).
- **La pantalla de alta**, `Components/Pages/AltaDeTramo.razor`, en modo Interactive Server, con el formulario, el aviso del estado y un `ValidationMessageStore` que pone cada mensaje de la API en su campo. El botón «Nuevo tramo» de `ListaDeTramos.razor` ahora lleva a ella. La hoja `panel.css` suma el formulario y los avisos, con tokens.
- **El 422 nombra el campo.** `DomainException` lleva el dato que rompió la regla (`Campo`), y el controlador lo publica en `errors`, con la misma forma que el 400 del contrato: `{"errors":{"Codigo":["La ruta RN1234 no existe."]}}`. La regla sigue en el dominio y en el caso de uso; el panel no la repite ni lee el texto para adivinar el campo.
- **La semilla**, `tests/EJ-N4.10.Tramos.Semilla`: deja la base de la API migrada y con el conjunto de ejemplo del caso (ILUSTRATIVO), para correr el panel contra la API.

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con `mcr.microsoft.com/dotnet/sdk:10.0.403`. Para las pruebas con base y con la API, PostgreSQL con PostGIS (`postgis/postgis:18-3.7`). Red para el primer restore.

**Las pruebas que crecen**

| Clase | Qué comprueba |
| --- | --- |
| `Panel.Tests/Alta/FlujoDelAltaTests` | Sin API: el HttpClient del panel habla con un manejador falso. Una prueba por rama del flujo: vacío; enviando (Guardar deshabilitado, un solo pedido aunque se envíe dos veces); éxito (el acuse con lo que publicó la API, leído de vuelta); cada 422 en su campo, con lo cargado intacto; el 400 con el texto del panel; el mensaje que se va al corregir el campo; sin permiso (401, 403); indisponible (sin respuesta, 503); inesperado (500); cargar otro |
| `Panel.Tests/Alta/AltaContraLaApiTests` | Con la API corriendo aparte (`Api__TramosPruebas`) sobre la base sembrada: el alta válida, el código repetido, la ruta que no existe, el formato del código, el destino igual al origen, la progresiva fuera del diccionario y la superficie que falta. Categoría `Base`: sin la variable, quedan ignoradas |
| `Panel.Tests/CascaronTests` | Suma `/tramos/nuevo`: trae la barra y el menú, marca «Tramos» y tiene las cuatro zonas |
| `WebAPI.Tests/Api/RechazoPorCampoTests` | Cada 422 y cada 400 del alta nombran su campo en `errors`, y no escriben nada. Categoría `Base` |

**Cómo se corre** (desde esta carpeta). Sin base ni API:

```bash
dotnet test EJ-N4.10-Flujo-Alta-Tramo.slnx --filter "Category!=Base"
```

Con base y con la API, en tres terminales:

```bash
# 1. la base
docker run --rm --name tramos-pg -e POSTGRES_PASSWORD=guias -p 127.0.0.1:5432:5432 \
  -v tramos-pg:/var/lib/postgresql postgis/postgis:18-3.7
# 2. la semilla y la API (la semilla borra la base «tramos»: correla con la API parada)
export ConnectionStrings__Tramos="Host=127.0.0.1;Port=5432;Username=postgres;Password=guias;Database=tramos"
dotnet run --project tests/EJ-N4.10.Tramos.Semilla
dotnet run --project src/EJ-N4.10.Tramos.WebAPI --urls http://127.0.0.1:5071
# 3. las pruebas de la pantalla contra la API, y el panel
Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.10.Tramos.Panel.Tests --filter "FullyQualifiedName~AltaContraLaApi"
dotnet run --project src/EJ-N4.10.Tramos.Panel --urls http://127.0.0.1:5081
```

Y abrir `http://127.0.0.1:5081/tramos/nuevo` en un navegador. Estas órdenes son las de una máquina con el SDK; `SALIDA.md` se tomó con los dos contenedores en la misma red (la base y el SDK), y dice cómo. Las pruebas contra la API van en orden (la primera da de alta `RN99990040`, la segunda lo repite): para repetirlas, parar la API y volver a sembrar.

**Resultado esperado.** Todas las pruebas en verde (180, con base y con la API). Cada rama del flujo, lo que ve la persona y las dos fallas provocadas (el panel que trata el 422 como un error cualquiera, y el segundo envío sin guarda) están en `SALIDA.md`.

**Lo que no se comprobó** (SIN VERIFICAR): la pantalla en un navegador (el foco, el lector de pantalla que anuncia el aviso, el aspecto de los avisos con el tema oscuro); las pruebas miran el HTML que manda el servidor y el que dibuja bUnit. El aviso de reconexión es el de la plantilla, sin cambios, y no se probó. `SinPermiso` no lo produce todavía la API, que no pide identidad: sólo se provoca con el manejador falso.
