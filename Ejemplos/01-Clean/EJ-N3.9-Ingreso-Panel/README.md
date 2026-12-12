# EJ-N3.9 · El ingreso al panel, con la cookie de la plataforma

**Qué demuestra.** Cómo sabe el servidor quién llama, y cómo ingresa la persona al panel. Sin cookie, la API responde 401 y el panel manda a la página de ingreso. La persona escribe su usuario y su clave; la API la verifica con el sistema de identidad de la plataforma (ASP.NET Core Identity) y emite una cookie de sesión. El panel no ve la base de cuentas: le pasa la cookie al navegador, la lee con las mismas claves y, en cada pedido a la API, se la reenvía. Con la cookie, la misma consulta da 200.

**Temas.** T-N3.3.1 (autenticación frente a autorización: 401 y 403), T-N3.3.2 (la credencial que viaja: la cookie) y T-N3.3.3 (el sistema de identidad de la plataforma), del capítulo de U-N3.3.

**Es EJ-N3.16 con el panel de EJ-N4.19, más el ingreso.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N4.19 (que es EJ-N3.16 con el cascarón del panel) a la que se suma:

| Se suma | Dónde |
| --- | --- |
| las cuentas: `CuentasDbContext` (las tablas de Identity, en el esquema `identidad`, con su propio historial de migraciones) y su migración `Cuentas` | `src/EJ-N3.9.Tramos.Infrastructure/Persistence/Cuentas/` |
| el registro del contexto de cuentas y `AddAlmacenDeCuentas`, que le dice a Identity dónde guardar | `src/EJ-N3.9.Tramos.Infrastructure/DependencyInjection.cs` |
| lo que comparten panel y API: el nombre de la cookie y el de la aplicación para Data Protection; el pedido de ingreso y la respuesta de la sesión | `src/EJ-N3.9.Tramos.Contracts/Cuentas/` |
| Identity (`AddIdentityCore`, `AddSignInManager`), la cookie con el esquema `Identity.Application`, el anillo de claves en un directorio de la configuración, el 401 y el 403 sin redirección, y la política por omisión: todo pide sesión salvo lo marcado `AllowAnonymous` | `src/EJ-N3.9.Tramos.WebAPI/Program.cs` |
| el ingreso (`POST /api/cuentas/ingreso`), la sesión (`GET /api/cuentas/sesion`) y la salida (`POST /api/cuentas/salida`) | `src/EJ-N3.9.Tramos.WebAPI/Controllers/CuentasController.cs` |
| el primer arranque: si no hay cuentas, crea la que dice la configuración (`AdministradorInicial`) | `src/EJ-N3.9.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs` |
| el documento OpenAPI, sólo en desarrollo, con la cookie como esquema de seguridad (clave de API en una cookie) y, en cada operación que la pide, el requisito y el 401 | `src/EJ-N3.9.Tramos.WebAPI/OpenApi/` |
| el panel: la misma cookie con las mismas claves, la política por omisión, la página de ingreso pública y el cliente de la API con el reenvío de la cookie | `src/EJ-N3.9.Tramos.Panel/Program.cs` |
| el ingreso y la salida del panel, como endpoints | `src/EJ-N3.9.Tramos.Panel/Cuentas/EndpointsDeSesion.cs` |
| el reenvío de la cookie a la API (un `DelegatingHandler`) | `src/EJ-N3.9.Tramos.Panel/Cuentas/ReenvioDeLaSesion.cs` |
| la página de ingreso y su marco, sin barra; el usuario de la sesión y la salida por POST en el menú; en el inicio, a quién reconoce la API | `src/EJ-N3.9.Tramos.Panel/Components/` |
| las pruebas de la API: sin cookie y con cookie, el ingreso rechazado, la cookie alterada, la salida, el primer administrador y el documento | `tests/EJ-N3.9.Tramos.WebAPI.Tests/` |
| las pruebas del panel: sin sesión, la página de ingreso, una cookie de otras claves, el reenvío y el menú | `tests/EJ-N3.9.Tramos.Panel.Tests/` |

Lo demás no cambia: el dominio, el alta, la lectura y las migraciones del caso son los de EJ-N3.16, y las pantallas del panel, las de EJ-N4.19. Las pruebas con base de EJ-N3.16 son las mismas, y ahora ingresan antes.

**Paquetes** (versiones en el `Directory.Packages.props` de la raíz): `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12, la misma versión que EF Core, y `Microsoft.AspNetCore.OpenApi` 10.0.16. La cookie, Data Protection y `SignInManager` vienen con el framework.

**Las claves y la clave del primer administrador no están en el repositorio.** La API y el panel leen:

| Variable | Qué es | Quién |
| --- | --- | --- |
| `ConnectionStrings__Tramos` | la base | la API |
| `Sesion__DirectorioDeClaves` | el directorio del anillo de claves, el mismo para las dos | la API y el panel |
| `AdministradorInicial__Usuario`, `AdministradorInicial__Clave` | la primera cuenta; sólo se usa si no hay ninguna | la API |
| `Api__Direccion` | la dirección de la API (por omisión, `http://localhost:5071/`, en `appsettings.json`) | el panel |

Quien tiene el directorio de claves puede fabricar una sesión: va fuera del repositorio, como la cadena de conexión.

**Endpoints.** En la API: `POST /api/cuentas/ingreso` (público), `GET /api/cuentas/sesion`, `POST /api/cuentas/salida` y los de EJ-N3.16, todos con sesión; `GET /openapi/v1.json`, público y sólo en desarrollo. En el panel: `GET /ingreso` y `POST /cuenta/ingreso` (públicos), `POST /cuenta/salida` y todas las pantallas, con sesión.

**Datos.** Los del conjunto de ejemplo del caso de estudio. Las cuentas de las pruebas y su clave se inventan en cada corrida. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.3.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.9-Ingreso-Panel.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.9-Ingreso-Panel.slnx                             # todo, con base
```

**De punta a punta**, con la base de la aplicación migrada (los dos contextos) y en dos terminales:

```bash
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
dotnet ef database update --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI
dotnet ef database update --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI

# la API: el primer arranque crea «admin» con la clave que elijas (mayúscula, minúscula, dígito y un signo)
Sesion__DirectorioDeClaves=~/claves-tramos AdministradorInicial__Usuario=admin AdministradorInicial__Clave='…' \
  dotnet run --project src/EJ-N3.9.Tramos.WebAPI --launch-profile http

# el panel, con el mismo directorio de claves
Sesion__DirectorioDeClaves=~/claves-tramos dotnet run --project src/EJ-N3.9.Tramos.Panel --launch-profile http
```

Abrís `http://localhost:5256/`: el panel te manda a ingresar; con `admin` y su clave, el inicio dice a quién reconoce la API.

**Resultado esperado.** Todo en verde. Sin cookie, la API da 401 y el panel, 302 a `/ingreso`; con la cookie, 200. Dos fallas provocadas: sin la línea del 401, la API sigue dando 401 pero deja un `Location` hacia `/Account/Login`; con otro directorio de claves, el panel no lee la cookie y vuelve a mandar a ingresar. Todo, con la salida, en `SALIDA.md`.

**Lo que sigue.** El 403 llega con los niveles 1 y 2 como políticas (EJ-N3.11). La otra forma de la credencial, el token Bearer, está en EJ-N3.6.
