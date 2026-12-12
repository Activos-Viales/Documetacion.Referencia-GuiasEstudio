# EJ-N4.12 · La vista por nivel y el estado «sin permiso» en el panel

**Qué demuestra.** Cómo refleja el panel lo que la API ya permite a cada nivel, y por qué esconder un botón no protege nada. Una cuenta de nivel 1 (Consulta) ve la lista de tramos sin el botón «Nuevo tramo», con la marca «sólo consulta»; si escribe la dirección del alta, el servidor del panel la manda a la página «sin permiso». Una de nivel 2 (Carga) ve el botón, abre el formulario y da de alta: el panel le pasa a la API lo escrito con la cookie de la persona, y muestra lo que la API responde. Si la API dice 403, el panel muestra «sin permiso», aunque haya dibujado el formulario. Quien protege los datos es la API: con la pantalla intacta y la política del alta borrada en la API, el nivel 1 escribe igual llamando a la API.

**Temas.** T-N4.5.1 (ingreso y ruta protegida) y T-N4.5.2 (vista por nivel y estado «sin permiso»), del capítulo de U-N4.5. La historia es HC-7 del caso de estudio: quien consulta ve todo y no modifica, ni desde el panel ni llamando a la API.

**Es EJ-N3.11 más la vista por nivel.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.11 (los niveles como políticas en la API) a la que se suma, sólo en el panel:

| Se suma | Dónde |
| --- | --- |
| las dos políticas de la API, con los mismos roles, y `AccessDeniedPath` = `/sin-permiso` | `src/EJ-N4.12.Tramos.Panel/Program.cs` |
| `AuthorizeRouteView` con su `NotAuthorized`: sin sesión, a ingresar; con sesión y sin el nivel, «sin permiso» | `src/EJ-N4.12.Tramos.Panel/Components/Routes.razor`, `Components/Estados/IrAlIngreso.razor` |
| el estado «sin permiso» (qué puede hacer la cuenta y a quién pedir más) y la página adonde manda el servidor | `Components/Estados/SinPermiso.razor`, `Components/Pages/SinPermisoPagina.razor` |
| el botón «Nuevo tramo» dentro de `AuthorizeView` con la política del alta; «sólo consulta» para los demás | `Components/Pages/ListaDeTramos.razor` |
| el alta desde el panel, `/tramos/nuevo`, con `[Authorize(Policy = Politicas.AltaYModificacion)]`: manda lo escrito a `POST /api/tramos` y muestra el acuse (201), «sin permiso» (403) o el motivo del rechazo (422 y 400) | `Components/Pages/AltaDeTramo.razor` |
| el nivel de la cuenta en el menú de usuario | `Cuentas/NivelDeLaSesion.cs`, `Components/Layout/Navegacion.razor` |
| el ingreso con la API detenida: vuelve a la página de ingreso con un aviso (`/ingreso?estado=sin-api`), en vez de responder 500 (`SALIDA.md`, pasos 16 y 17: con el cambio, 302 y el aviso; sin él, 500) | `Cuentas/EndpointsDeSesion.cs`, `Components/Pages/Ingreso.razor` |
| las pruebas: qué dibuja y qué abre el panel a cada nivel, el alta contra una API falsa (201, 403 y 422), lo que dibuja el enrutador y el nivel en el menú | `tests/EJ-N4.12.Tramos.Panel.Tests/VistaPorNivelTests.cs`, `AltaDesdeElPanelTests.cs`, `RutaProtegidaTests.cs`, `NavegacionTests.cs` |
| el conjunto de ejemplo del caso, para dar de alta a mano | `sembrar.sql` |

Lo demás no cambia: el dominio, el alta, la lectura, las migraciones y la API son los de EJ-N3.11. La lista y el detalle de tramos del panel siguen mostrando los datos de ejemplo escritos en el panel (`Datos/DatosDeEjemplo.cs`), no los de la API: el tramo que se da de alta se ve en la API, no en la lista.

**La pantalla refleja; la API decide.** El panel usa las mismas políticas que la API, con los mismos roles (`Contracts/Cuentas/Niveles.cs`), para decidir qué dibuja y qué página abre. Eso evita que alguien vea una acción que va a ser rechazada. No protege los datos: la dirección se puede escribir y la API se puede llamar sin el panel. La API vuelve a decidir en cada pedido.

**En el SSR estático responde el servidor, no `NotAuthorized`.** Las páginas del panel se dibujan en el servidor. Cuando una página pide una política, el pipeline de ASP.NET Core responde antes que el enrutador: sin sesión, `LoginPath` (`/ingreso`); con sesión y sin el nivel, `AccessDeniedPath` (`/sin-permiso`). El contenido de `NotAuthorized` de `AuthorizeRouteView` actúa en el ruteo interactivo; aquí se lo ve con bUnit, sin pipeline.

**Endpoints.** Los de EJ-N3.11, sin cambios. El panel suma dos páginas: `/tramos/nuevo` (pide `AltaYModificacion`) y `/sin-permiso` (pide sesión, como todo el panel).

**Datos.** Los del conjunto de ejemplo del caso de estudio, en `sembrar.sql`. Las cuentas de las pruebas y sus claves se inventan en cada corrida. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.11.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.12-Consulta-Sin-Permiso.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N4.12-Consulta-Sin-Permiso.slnx                             # todo, con base
```

**De punta a punta**, con la base de la aplicación migrada (los dos contextos, como en EJ-N3.9) y sembrada:

```bash
# desde esta carpeta, en el equipo: la base es el contenedor ej-n4-12-pg de SALIDA.md
docker run --rm --network container:ej-n4-12-pg -e PGPASSWORD=guias -v "$PWD/sembrar.sql":/sembrar.sql:ro \
  postgis/postgis:18-3.7 psql -h localhost -U postgres -d tramos -v ON_ERROR_STOP=1 -f /sembrar.sql

export Sesion__DirectorioDeClaves=~/claves-tramos               # el mismo directorio para la API y el panel
AdministradorInicial__Usuario=admin AdministradorInicial__Clave='…' CuentasDeEjemplo__Clave='…' \
  dotnet run --project src/EJ-N4.12.Tramos.WebAPI --launch-profile http
Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N4.12.Tramos.Panel --launch-profile http
```

En el navegador, ingresás al panel como `consulta` y como `carga`, y mirás la lista de tramos, el menú de usuario y `/tramos/nuevo`.

**Resultado esperado.** Todo en verde. Tres fallas provocadas: sin la política de la página del alta, el nivel 1 abre el formulario, pero al enviarlo la API responde 403 y el panel muestra «sin permiso»; sin la vista por nivel, el nivel 1 ve el botón y la página lo sigue mandando a «sin permiso»; y, la que importa, con el panel intacto y el alta de la API sin su política, el nivel 1 no ve nada en la pantalla y da de alta igual llamando a la API (201). Todo, con la salida, en `SALIDA.md`.

**Lo que sigue.** El autor del alta tomado de la identidad, en EJ-N3.15. La guía de usuario por nivel (H-1) usa esta vista.
