# EJ-N4.5 · Salida

El ABM de localidades del laboratorio, en su revisión pública: dónde está el `EditForm` y qué hace `SaveAsync`, dónde se usa la grilla y cómo el filtro elige entre los dos vacíos; que compila, que sus pruebas de localidades pasan y qué formulario manda el servidor en la primera respuesta de `/localidades`.

## Qué se corrió

- **Fecha:** 2026-12-09, de 10:19:44 a 10:20:15 (hora de Argentina; 13:19:44 a 13:20:15 UTC, como la muestra el contenedor).
- **Código:** https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`, carpetas `src/MovilidadUrbana.Web` y `tests/MovilidadUrbana.UnitTests` (sacadas con `git archive`, sin cambios).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403). El proyecto fija sus paquetes en su `.csproj`: no usa el `Directory.Packages.props` de este repo. La base es un archivo SQLite que crea la aplicación.
- **Cómo se corrió:** las órdenes de `README.md`.

## Resultado

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | El formulario | `EditForm Model="_model" OnSubmit="SaveAsync"` en `Localidades.razor:L49`; ningún `OnValidSubmit` en la página |
| 2 | `SaveAsync` (`Localidades.razor.cs:L199`) | corta un segundo envío con `_busy`, llama a `Servicio.SaveAsync(_model)`, guarda los errores por campo (`result.Errors`) y muestra el mensaje del servicio; si el servicio dice que sí, vacía el modelo y vuelve a leer la lista |
| 3 | La grilla | `<Grid TItem="Localidad" Items="_visible" State="_state"` en `Localidades.razor:L157` |
| 4 | El filtro (`Localidades.razor.cs:L151-L169`) | filtra en memoria por provincia y por texto (nombre o código postal); `Vacio` si no hay ninguna localidad, `FiltradoSinResultados` si el filtro no dejó ninguna, `ConDatos` si no; cada estado con su anuncio |
| 5 | `dotnet build` | 0 avisos, 0 errores |
| 6 | Las pruebas de localidades (`FullyQualifiedName~Localidad`) | 48 en verde, 0 fallas |
| 7 | `/localidades` | 200; el formulario sale como `<form method="post" … action="/localidades">`, con sus cuatro campos (nombre, provincia, código postal, habitantes), «Guardar» y «Cancelar»; el anuncio dice «Se muestran 2 localidades de 2.» |

## Lo que sirve a quien escribe

- **`OnSubmit` le deja la validación al método** (pasos 1 y 2): `SaveAsync` no espera a que `EditForm` valide; la regla la decide el servicio de la aplicación y la pantalla muestra lo que respondió (`_errors` por campo y un aviso general). Es la misma división que EJ-N4.11 y EJ-N4.20 hacen con la API: la pantalla no decide.
- **Los dos vacíos se distinguen en el filtro** (paso 4): «Todavía no hay localidades.» y «Ninguna localidad coincide con el filtro.» son estados distintos del mismo tipo, y el anuncio para lectores de pantalla cambia con cada uno.
- **Lo que manda el servidor antes de cualquier clic** (paso 7): el formulario ya dibujado, vacío, y la lista con su anuncio. Lo que pasa al enviar no se ve con `curl`: queda SIN VERIFICAR (ver `README.md`).

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio, y la última, la de fin.

````text
2026-12-09T13:19:44+00:00
### EJ-N4.5. El ABM de localidades de Lab-E2E.WebBlazor, en la revisión 1f02f40
$ dotnet --version
10.0.403
[rc=0]

$ grep -n 'EditForm\|OnValidSubmit' Components/Pages/Localidades.razor
49:                <EditForm Model="_model" OnSubmit="SaveAsync" data-testid="formulario">
119:                </EditForm>
[rc=0]

$ grep -n 'private async Task SaveAsync' Components/Pages/Localidades.razor.cs
199:    private async Task SaveAsync()
[rc=0]

$ sed -n '199,230p' Components/Pages/Localidades.razor.cs
    private async Task SaveAsync()
    {
        // La bandera se setea antes del `await`: la ventana entre el click y la ida al servidor
        // alcanza para un segundo envío.
        if (_busy) return;
        _busy = true;

        try
        {
            var result = await Servicio.SaveAsync(_model);
            _errors = result.Errors;

            if (!result.IsSuccess)
            {
                _notice = (result.Message, BandTone.Error);
                _announcement = result.Message;
                return;
            }

            _notice = (result.Message, BandTone.Exito);
            _model = new LocalidadModel();
            _propuestaDeIa = false;
            await LoadAsync();
        }
        catch (Exception excepcion)
        {
            Registro.LogError(excepcion, "No se pudo guardar la localidad.");
            _notice = ("No pudimos guardar la localidad. Volvé a intentar en unos segundos.", BandTone.Error);
        }
        finally
        {
            _busy = false;
[rc=0]

$ grep -n '<Grid TItem' Components/Pages/Localidades.razor
157:            <Grid TItem="Localidad" Items="_visible" State="_state"
[rc=0]

$ sed -n '151,169p' Components/Pages/Localidades.razor.cs
    private void ApplyFilter()
    {
        _visible = _all
            .Where(localidad => _provincia.Length == 0 || localidad.Provincia == _provincia)
            .Where(localidad => _texto.Length == 0
                                || localidad.Nombre.Contains(_texto, StringComparison.OrdinalIgnoreCase)
                                || localidad.CodigoPostal.Contains(_texto, StringComparison.OrdinalIgnoreCase))
            .ToList();

        _state = _all.Count == 0 ? SurfaceState.Vacio
            : _visible.Count == 0 ? SurfaceState.FiltradoSinResultados
            : SurfaceState.ConDatos;

        _announcement = _state switch
        {
            SurfaceState.Vacio => "Todavía no hay localidades.",
            SurfaceState.FiltradoSinResultados => "Ninguna localidad coincide con el filtro.",
            _ => $"Se muestran {_visible.Count} localidades de {_all.Count}."
        };
[rc=0]

$ dotnet build 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.63
[rc=0]

$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter 'FullyQualifiedName~Localidad' 2>&1 | grep -E 'Passed|Failed|Total|error|Correctas|Superado|Con error' | tail -n 40
Passed!  - Failed:     0, Passed:    48, Skipped:     0, Total:    48, Duration: 3 s - MovilidadUrbana.UnitTests.dll (net10.0)
[rc=0]

$ curl -s -o /tmp/loc.html -w '%{http_code}\n' http://127.0.0.1:5090/localidades
200
[rc=0]

$ grep -oE '<form[^>]*>' /tmp/loc.html
<form method="post" data-testid="formulario" action="/localidades">
<form class="mq-asistente__fila" __internal_preventDefault_onsubmit data-testid="asistente-formulario" action="/localidades">
[rc=0]

$ grep -oE 'data-testid="(formulario|titulo-formulario|campo-[a-z-]*|boton-guardar|boton-cancelar|error-[a-z-]*)"' /tmp/loc.html | sort | uniq -c
      1 data-testid="boton-cancelar"
      1 data-testid="boton-guardar"
      1 data-testid="campo-buscar"
      1 data-testid="campo-codigo-postal"
      1 data-testid="campo-habitantes"
      1 data-testid="campo-nombre"
      1 data-testid="campo-provincia"
      1 data-testid="formulario"
      1 data-testid="titulo-formulario"
[rc=0]

$ grep -oE '<p class="mq-sr-only" role="status"[^>]*>[^<]*</p>' /tmp/loc.html
<p class="mq-sr-only" role="status" aria-live="polite">Se muestran 2 localidades de 2.</p>
[rc=0]

2026-12-09T13:20:15+00:00
````
