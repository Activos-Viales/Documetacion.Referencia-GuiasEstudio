# EJ-N4.2 · El modo Interactive Server declarado una vez, para toda la aplicación

**Qué demuestra.** Dónde se declara el modo para toda la aplicación: en `App.razor`, con `@rendermode="InteractiveServer"` en `Routes` (el componente que contiene todas las páginas) y en `HeadOutlet`. Ninguna página lo declara, y todas son interactivas. Las fallas provocadas responden tres preguntas: qué pasa si `Routes` no lo lleva, qué pasa si una página lo declara otra vez, y qué pasa si `Program.cs` no registra los servicios interactivos.

**Temas.** T-N4.1.1 (modo de render y circuito), del capítulo de U-N4.1: «¿dónde se declara el modo para toda la aplicación?».

**De dónde sale.** De `src/MovilidadUrbana.Web/Components/App.razor` de Lab-E2E.WebBlazor (https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`), líneas 15 y 23: `<HeadOutlet @rendermode="InteractiveServer" />` y `<Routes @rendermode="InteractiveServer" … />`.

**Es EJ-N4.1 con el modo en `App.razor`.** Esta carpeta es la solución completa: una copia de EJ-N4.1 (con el prefijo de este ejemplo) en la que cambia:

| Cambia | Dónde |
| --- | --- |
| `Routes` y `HeadOutlet` llevan `@rendermode="InteractiveServer"` | `src/EJ-N4.2.Tramos.Panel/Components/App.razor` |
| la página de los tramos ya no declara `@rendermode` | `src/EJ-N4.2.Tramos.Panel/Components/Pages/ListaDeTramos.razor` |

Lo demás es igual a EJ-N4.1, también las pruebas.

**Datos.** Los de EJ-N4.1. ILUSTRATIVOS.

**Precondiciones.** Docker.

**Cómo se corre** (desde la raíz del repo):

```bash
docker run --rm -it -p 5082:5082 -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
dotnet build EJ-N4.2-Modo-Para-Toda-La-App.slnx
dotnet test EJ-N4.2-Modo-Para-Toda-La-App.slnx --no-build
dotnet run --project src/EJ-N4.2.Tramos.Panel --no-build --urls http://0.0.0.0:5082
```

Después, en el navegador: http://localhost:5082/tramos.

**Salida.** `SALIDA.md`, con las tres fallas provocadas.
