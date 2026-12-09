# EJ-N3.15 · El autor sin suplantación: el autor de cada alta sale de la sesión, nunca del cuerpo

**Qué demuestra.** Quién escribió cada tramo, sin que nadie pueda firmar por otro (historia HC-8 del caso de estudio). Cuando una persona da de alta un tramo, la base guarda su nombre de cuenta como autor del alta y de la última modificación, con la fecha del servidor. El nombre sale de la sesión: del `ClaimsPrincipal` que arma la autenticación al leer la cookie, que la API cifró al ingresar. Un pedido de alta que trae en el cuerpo otro autor se guarda igual con el de la sesión: el contrato no tiene campo de autor y lo que sobra en el JSON no cuenta. Si en el pedido no hay una persona autenticada, no hay autor, y la escritura falla en vez de inventar uno.

**Temas.** T-N3.6.1 (el autor desde `ClaimsPrincipal`), del capítulo de U-N3.6. Toma de T-N3.6.2 una sola cosa, que la prueba imprime: la cuenta con que la aplicación se conecta a la base no es el autor.

**Es EJ-N3.11 más el autor.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.11 (el ingreso con la cookie y los niveles como políticas) a la que se suman las columnas de fecha y autor del tramo de EJ-N2.11 y el autor de la sesión:

| Se suma | Dónde |
| --- | --- |
| el puerto `IAutorActual` (de EJ-N2.11): quién escribe, sin saber de HTTP | `src/EJ-N3.15.Tramos.Application/IAutorActual.cs` |
| las cuatro columnas de la trazabilidad del tramo, en la sombra; el interceptor que anota el autor en cada alta o modificación; `SinAutor`, si nadie registró la identidad (de EJ-N2.11, sin la baja lógica) | `…/Persistence/Configurations/TramoConfiguration.cs`, `…/Persistence/Trazabilidad/`, `DependencyInjection.cs` |
| la migración `Trazabilidad`: las columnas (generadas con `dotnet ef`) y, escritos a mano, los roles de las dos vías, sus permisos sin `DELETE` y el disparador de la fecha y del autor | `…/Persistence/Migrations/` |
| `AutorDeLaSesion`, el adaptador del puerto en la API: el nombre de la persona autenticada en el pedido en curso | `src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs` |
| el registro del autor de la sesión, antes de `AddInfrastructure` | `src/EJ-N3.15.Tramos.WebAPI/Program.cs` |
| las pruebas del autor: con base, un alta con un autor falso en el cuerpo y dos cuentas de carga que firman cada una con su nombre; sin base, el adaptador con una identidad autenticada, con un nombre sin autenticar y sin pedido, y el contrato sin campo de autor | `tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs`, `tests/EJ-N3.15.Tramos.WebAPI.Tests/AutorDeLaSesionTests.cs` |
| la siembra de las pruebas de la API firma con su propio autor: la preparación escribe sin pedido ni sesión | `tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/ApiConBase.cs` |
| las pruebas con base de Infrastructure escriben con un autor fijo, y cuentan tres migraciones | `tests/EJ-N3.15.Tramos.Infrastructure.Tests/` |

Lo demás no cambia: el dominio, el alta, la lectura, las cuentas, los niveles y el panel son los de EJ-N3.11. La API no publica el autor: `TramoResponse` no cambia.

**El recorrido del autor, en una línea por paso.**
- Al ingresar, la API emite la cookie con el nombre de cuenta adentro, cifrada con su anillo de claves.
- En cada pedido, la autenticación lee la cookie y arma `HttpContext.User`, con `IsAuthenticated` verdadero.
- En el alta, el controlador traduce el contrato al Command: cuatro datos del tramo, ninguno del autor.
- Al guardar, el interceptor de EF Core le pide el autor a `IAutorActual`; en la API responde `AutorDeLaSesion`, con `User.Identity.Name`.
- En la base, el disparador pone la fecha del servidor y, como la cuenta de la aplicación es de `tramos_aplicacion`, deja el autor que mandó la aplicación.

**Un límite.** El autor sólo es tan bueno como la identidad: si la cuenta de una persona la usa otra, la base guarda el nombre de la cuenta, no el de quien estaba frente a la pantalla.

**Las claves no están en el repositorio.** Las variables son las de EJ-N3.11 (`ConnectionStrings__Tramos`, `Sesion__DirectorioDeClaves`, `AdministradorInicial__Usuario`, `AdministradorInicial__Clave`, `CuentasDeEjemplo__Clave`, `Api__Direccion`). No se suma ninguna.

**Datos.** Los del conjunto de ejemplo del caso de estudio. Las cuentas de las pruebas, sus claves y el autor de la siembra (`siembra.de.prueba`) se inventan en cada corrida. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.11: el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; la herramienta `dotnet-ef` del manifiesto de la raíz; una base `postgis/postgis:18-3.7`. La cuenta de las pruebas tiene que poder crear bases y roles: la del contenedor de prueba.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx                             # todo, con base

dotnet tool restore
dotnet ef migrations script Bacheos Trazabilidad --context TramosDbContext \
  --project src/EJ-N3.15.Tramos.Infrastructure --startup-project src/EJ-N3.15.Tramos.WebAPI   # el SQL de la migración
```

**Resultado esperado.** Todo en verde: sin base, 130 pruebas (67 ignoradas, las de base); con base, 197. Dos fallas provocadas: si la API acepta un autor del cuerpo, el alta de una cuenta de carga queda firmada por otra persona, aun por una que no puede dar de alta, con un 201 y sin ningún aviso, y sólo las pruebas del autor lo detectan; si la API no registra de dónde sale el autor, el alta responde 500 y no escribe. Todo, con la salida, en `SALIDA.md`.

**Lo que queda para después.** La prueba de autor de EJ-N2.11, con el autor de la identidad, se suma a ese ejemplo. Ver con sesión la fecha y el autor de la última modificación pide una operación de modificación del tramo, y el autor del bacheo, el endpoint del bacheo: esta cadena todavía no los tiene.
