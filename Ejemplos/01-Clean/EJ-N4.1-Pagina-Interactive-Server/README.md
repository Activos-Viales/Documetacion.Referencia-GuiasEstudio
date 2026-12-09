# EJ-N4.1 · Una página Interactive Server: muestra los tramos y los actualiza

**Qué demuestra.** Una página con ruta (`/tramos`) cuyo C# corre en el servidor: muestra una lista de tramos y la cambia con un botón, sin recargar. La página declara `@rendermode InteractiveServer`; la de inicio (`/`) no lo declara y se pinta una sola vez. Un componente sin ruta, `FilaDeTramo`, recibe el tramo por parámetro y avisa por evento que la persona pidió quitarlo; la página, que lo contiene, es la que quita.

**Temas.** T-N4.1.1 (modo de render y circuito) y T-N4.1.2 (componentes Razor), del capítulo de U-N4.1.

**De dónde sale.** Del ejemplo `src/WebBlazor.HolaMundo/` de Lab-E2E.WebBlazor (https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`): la misma forma (`AddInteractiveServerComponents` y `AddInteractiveServerRenderMode` en `Program.cs`, `@rendermode InteractiveServer` en la página), con los datos del caso de estudio en lugar de una frase.

**Sobre la cadena.** El panel parte del paso EJ-N3.16 de la cadena de la guía 1: copia de sus proyectos `Panel` y `Contracts`, con el prefijo de este ejemplo. El panel referencia sólo `Contracts`, y la página usa `TramoResponse`, el contrato que publica la API. Todavía no le pide nada a la API: los tramos viven en memoria, en `TramosEnMemoria`, registrado como `Scoped`.

| Se suma a la copia | Dónde |
| --- | --- |
| los tramos en memoria | `src/EJ-N4.1.Tramos.Panel/Servicios/TramosEnMemoria.cs` y su registro en `Program.cs` |
| la página con ruta | `src/EJ-N4.1.Tramos.Panel/Components/Pages/ListaDeTramos.razor` |
| el componente sin ruta | `src/EJ-N4.1.Tramos.Panel/Components/Shared/FilaDeTramo.razor` |
| las pruebas de la página y de la fila (bUnit, sin navegador) | `tests/EJ-N4.1.Tramos.Panel.Tests/` |

**Datos.** Tres tramos de la ruta RN9999 con el formato del diccionario del caso; el botón suma tramos de 5 km a continuación del último. ILUSTRATIVOS.

**Precondiciones.** Docker. Nada más: el SDK viene en la imagen.

**Cómo se corre** (desde la raíz del repo):

```bash
docker run --rm -it -p 5081:5081 -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
dotnet build EJ-N4.1-Pagina-Interactive-Server.slnx
dotnet test EJ-N4.1-Pagina-Interactive-Server.slnx --no-build
dotnet run --project src/EJ-N4.1.Tramos.Panel --no-build --urls http://0.0.0.0:5081
```

Después, en el navegador: http://localhost:5081/tramos.

**Salida.** `SALIDA.md`, con las dos fallas provocadas: la página sin `@rendermode` y `Program.cs` sin `AddInteractiveServerRenderMode`.
