# EJ-N4.3 · Salida

El inventario de estados del laboratorio, en su revisión pública: qué valores declara `SurfaceState`, cuáles usa el código y qué estado manda el servidor en la primera respuesta de `/localidades`.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 07:51 (hora de Argentina; 10:51 UTC, como la muestra el contenedor).
- **Código:** https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`, carpeta `src/MovilidadUrbana.Web` (sacada con `git archive`, sin cambios).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. El proyecto fija sus paquetes en su `.csproj`: no usa el `Directory.Packages.props` de este repo. La base es un archivo SQLite que crea la aplicación.
- **Cómo se corrió:** las órdenes de `README.md`, desde `src/MovilidadUrbana.Web`.

## Resultado

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | Los valores de `SurfaceState` | 10: `Cargando`, `Vacio`, `FiltradoSinResultados`, `ConDatos`, `Indisponible`, `Enviando`, `ErrorDeEntrada`, `ErrorDeOperacion`, `Exito`, `Reconectando` |
| 2 | Cuáles usa el código | 5: `Cargando` (7 veces), `Vacio` (5), `Indisponible` (4), `ConDatos` (3), `FiltradoSinResultados` (3). Los otros cinco están declarados y nadie los nombra |
| 3 | Quién usa el tipo | `Grid`, `Localidades` y `Resultados` |
| 4 | `dotnet build` | 0 avisos, 0 errores |
| 5 | `/localidades` | 200, y el anuncio para lectores de pantalla dice «Se muestran 2 localidades de 2.»: el estado `ConDatos` |

## Lo que sirve a quien escribe

- **Contra los seis mínimos de la guía de UX** (vacío, cargando, con datos, error recuperable, error no recuperable, sin permiso; línea 103 de la guía de UX de Lab-Documentos, en EJ-N4.9): vacío es `Vacio`, cargando es `Cargando`, con datos es `ConDatos`. Los dos errores no se corresponden uno a uno: `SurfaceState` los parte por la causa (`Indisponible`, el servicio no respondió; `ErrorDeEntrada`, los datos no cumplen; `ErrorDeOperacion`, un rechazo que no es de entrada), no por si se pueden recuperar. **«Sin permiso» no está.** El diagrama de estados de la guía de UX sí lo tiene (`SinPermiso`, en EJ-N4.9).
- **Dos vacíos que no son el mismo estado:** `Vacio` («No hay datos todavía. La acción que se ofrece es crear el primero.») y `FiltradoSinResultados` («La acción es limpiar el filtro.»), según los comentarios del tipo; `Localidades` les da textos distintos («Todavía no hay localidades.» y «Ninguna localidad coincide con el filtro.»).
- **El vocabulario se declara entero aunque no se use:** el comentario de `SurfaceState` dice que los estados que el producto no alcanza «quedan declarados igual, para que el inventario siga siendo el mismo en todas las superficies»; el paso 2 lo mide: cinco de diez no se nombran fuera del tipo.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio de la corrida (que empezó con EJ-N4.9), y la última, la de fin.

````text
2026-12-09T10:51:07+00:00
### EJ-N4.3. SurfaceState y los estados del laboratorio, en la revisión 1f02f40 de Lab-E2E.WebBlazor
$ grep -E '^    [A-Z][A-Za-z]*,?$' Components/Shared/SurfaceState.cs | tr -d ' ,'
Cargando
Vacio
FiltradoSinResultados
ConDatos
Indisponible
Enviando
ErrorDeEntrada
ErrorDeOperacion
Exito
Reconectando
[rc=0]

$ grep -rhoE 'SurfaceState\.[A-Za-z]+' --include=*.razor --include=*.cs . | sort | uniq -c
      7 SurfaceState.Cargando
      3 SurfaceState.ConDatos
      3 SurfaceState.FiltradoSinResultados
      4 SurfaceState.Indisponible
      5 SurfaceState.Vacio
[rc=0]

$ grep -rln 'SurfaceState' --include=*.razor --include=*.cs .
./Components/Shared/SurfaceState.cs
./Components/Shared/Grid.razor
./Components/Shared/Grid.razor.cs
./Components/Pages/Localidades.razor
./Components/Pages/Resultados.razor
./Components/Pages/Resultados.razor.cs
./Components/Pages/Localidades.razor.cs
[rc=0]

$ dotnet build 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.42
[rc=0]

$ curl -s -o /tmp/loc.html -w '%{http_code}\n' http://127.0.0.1:5090/localidades; grep -oE 'class="mq-(vacio|skel[a-z-]*|indisponible[a-z-]*)"|data-testid="[a-z-]*(vacio|estado|indisponible|skeleton|cargando)[a-z-]*"|aria-busy="[a-z]*"' /tmp/loc.html | sort | uniq -c
200
      1 data-testid="estado-app"
[rc=0]

$ grep -oE '<p class="mq-sr-only" role="status"[^>]*>[^<]*</p>' /tmp/loc.html
<p class="mq-sr-only" role="status" aria-live="polite">Se muestran 2 localidades de 2.</p>
[rc=0]

$ grep -oE 'data-testid="[^"]*"' /tmp/loc.html | sort | uniq -c
      1 data-testid="asistente-aviso"
      1 data-testid="asistente-cerrar"
      1 data-testid="asistente-conversacion"
      1 data-testid="asistente-enviar"
      1 data-testid="asistente-formulario"
      1 data-testid="asistente-pregunta"
      1 data-testid="boton-cancelar"
      4 data-testid="boton-editar"
      4 data-testid="boton-eliminar"
      1 data-testid="boton-guardar"
      1 data-testid="campo-buscar"
      1 data-testid="campo-codigo-postal"
      1 data-testid="campo-habitantes"
      1 data-testid="campo-nombre"
      1 data-testid="campo-provincia"
      2 data-testid="celda-codigo-postal"
      2 data-testid="celda-habitantes"
      2 data-testid="celda-nombre"
      2 data-testid="celda-provincia"
      1 data-testid="chip-contexto"
      1 data-testid="contador"
      1 data-testid="cuerpo-tabla"
      1 data-testid="estado-app"
      2 data-testid="fila"
      1 data-testid="filtro-provincia"
      1 data-testid="formulario"
      1 data-testid="marca"
      1 data-testid="nav-asistente"
      1 data-testid="nav-encuesta"
      1 data-testid="nav-inicio"
      1 data-testid="nav-localidades"
      1 data-testid="nav-resultados"
      1 data-testid="panel-asistente"
      1 data-testid="sello-version"
      3 data-testid="sugerencia-inicial"
      2 data-testid="tarjeta"
      1 data-testid="titulo"
      1 data-testid="titulo-formulario"
[rc=0]

2026-12-09T10:51:13+00:00
````
