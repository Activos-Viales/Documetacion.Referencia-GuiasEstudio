# EJ-N4.22 · Interactive Server frente a WebAssembly: cómo llega cada uno a los datos

**Qué muestra.** El acceso a datos de un componente según dónde corre, contra PostgreSQL de verdad:

- **Una interfaz, dos implementaciones** (el patrón que Microsoft recomienda para Auto): `IConsultaDeTramos` (en `Contracts`) con `ConsultaDeTramosEnServidor`, que usa EF Core con `IDbContextFactory<TramosContext>` y crea un contexto corto por operación, y `ConsultaDeTramosEnCliente`, que usa `HttpClient` contra `GET /api/tramos?ruta=…`, un endpoint mínimo de la API que a su vez usa la versión del servidor. Una prueba comprueba que las dos devuelven la misma lista.
- **Por qué la fábrica:** dos operaciones a la vez sobre **un mismo** `DbContext` (lo que pasaría con un contexto *scoped*, compartido por todos los componentes del circuito de un usuario) fallan con el error de EF Core; las mismas dos operaciones, cada una con su contexto de la fábrica, pasan.

**Tema.** T-N4.1.3 (Interactive Server frente a WebAssembly: dónde corre el código y cómo llega a los datos), en U-N4.1, complementario. Pregunta del tema: «Si el panel pasara a WebAssembly, ¿cómo llegaría a la base?». Respuesta que muestra el ejemplo: por la API, con `ConsultaDeTramosEnCliente`; el componente no cambia, porque sólo conoce la interfaz. Por eso el panel del caso pasa por la API aunque sea Interactive Server (PdC-2): una sola puerta a las reglas, y cambiar el modo no cambia cómo llega a los datos.

**Qué hay en la carpeta.**

| Proyecto | Qué tiene | Dónde viviría en una Blazor Web App |
| --- | --- | --- |
| `src/EJ-N4.22.Tramos.Contracts` | `IConsultaDeTramos` y `TramoResumen` (un `record`), sin paquetes | un proyecto que referencian el servidor y el `.Client` |
| `src/EJ-N4.22.Tramos.Servidor` | `TramosContext`, `ConsultaDeTramosEnServidor`, `Program.cs` con `AddDbContextFactory` y la API mínima | el proyecto del servidor |
| `src/EJ-N4.22.Tramos.Cliente` | `ConsultaDeTramosEnCliente`, sin EF Core (`HttpClient` viene con .NET) | el proyecto `.Client`, el que se descarga al navegador |
| `tests/EJ-N4.22.Tramos.Tests` | las tres pruebas, con la API levantada en el proceso (`WebApplicationFactory`) | — |

**Lo que no muestra.**

- **La conexión directa desde el navegador no se prueba.** Microsoft lo dice así: «Blazor WebAssembly apps run in a WebAssembly sandbox that prevents most direct database connections» y «Running EF Core in Blazor WebAssembly is beyond the scope of this article» ([Blazor con EF Core](https://learn.microsoft.com/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-10.0)). En este ejemplo queda **SIN VERIFICAR**: no hay navegador ni WebAssembly en la corrida. Trabajar sin conexión, con EF Core y SQLite en el contenedor nativo, es la guía 7 (T-N13.6.1).
- **La página interactiva en un navegador tampoco se corre:** no hay componentes Razor ni circuito. El ejemplo prueba el acceso a datos, que es lo que el tema enseña; el componente sólo recibiría `IConsultaDeTramos` por inyección.
- No hay autenticación en la API ni migraciones: la base se crea con `EnsureCreated` en la preparación de las pruebas.

**Fuentes** (ASP.NET Core 10, consultadas el 2026-12-21):

- [Blazor con EF Core](https://learn.microsoft.com/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-10.0): «The recommended approach to create a new DbContext with dependencies is to use a factory»; «In server-side Blazor apps, scoped service registrations can be problematic because the instance is shared across components within the user's circuit. DbContext isn't thread safe and isn't designed for concurrent use.»
- [Llamar a una API web](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-10.0): «the recommended approach is to abstract that API call behind a service interface and implement client and server versions of the service». El ejemplo completo de Microsoft, con páginas, es `BlazorWebAppCallWebApi`.
- [Modos de renderizado](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0): Interactive Server corre en el servidor; Interactive WebAssembly, en el cliente; Interactive Auto, «Server, then client»; «Prerendering is enabled by default for interactive components».

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo (EF Core 10.0.12, Relational 10.0.12, Npgsql 10.0.3; para las pruebas, NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0 y Mvc.Testing 10.0.11). Ninguno nuevo. Una base PostgreSQL (la corrida usó `postgres:17.6-bookworm`) y una variable de entorno, nunca en el repositorio: `ConnectionStrings__Tramos`.

**Cómo se corre** (desde esta carpeta; la corrida completa con contenedores, en `SALIDA.md`):

```bash
export ConnectionStrings__Tramos="Host=<servidor>;Database=tramos;Username=postgres;Password=<clave>"
dotnet build EJ-N4.22-Server-Frente-A-WebAssembly.slnx -c Release
dotnet test EJ-N4.22-Server-Frente-A-WebAssembly.slnx -c Release --no-build --logger "console;verbosity=detailed"
```

**Resultado esperado.** Compila con 0 avisos. Tres pruebas, las tres en verde. La de las dos operaciones sobre un mismo contexto pasa **porque** EF Core lanza `InvalidOperationException: A second operation was started on this context instance before a previous operation completed. …`, y la imprime. La prueba borra y vuelve a crear la base `tramos`: usala sólo contra una base de prueba.

**Datos.** Rutas `RN9999` y `RN9998`; tramos `RN99990010`, `RN99990020` y `RN99980010`. ILUSTRATIVOS.
