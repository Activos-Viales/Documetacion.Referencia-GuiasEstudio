# EJ-N4.5 · Un ABM que ya existe: las localidades del laboratorio Lab-E2E.WebBlazor

**Qué demuestra.** Un formulario de alta y edición con `EditForm` en otro dominio (localidades) y con otro estilo, y una grilla con un bloque por estado. El formulario usa `OnSubmit`, no `OnValidSubmit`: el método `SaveAsync` toma el control del envío, le pide al servicio de la aplicación que guarde y muestra su respuesta. La grilla (`Grid`) recibe el estado de la superficie, y el filtro en memoria distingue dos vacíos: no hay localidades, o el filtro no encontró ninguna.

**Temas.** T-N4.3.1 (el formulario) y T-N4.3.2 (la grilla y el filtro), en el capítulo de U-N4.3. EJ-N4.11 y EJ-N4.20 son el mismo trabajo, rehecho para el tramo en el sistema de diseño del panel.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`HEAD` de `main` el 2026-12-09, commit del 2026-11-22). El último commit que tocó los archivos de abajo es `5d6c9430ffd73e359543ec9b43c00e5031d31975` (2026-11-11).
- Archivos, en `src/MovilidadUrbana.Web/Components/`: `Pages/Localidades.razor` (el `EditForm`, L49; la grilla, L157) y `Pages/Localidades.razor.cs` (el filtro, `ApplyFilter`, L151-L167; `SaveAsync`, L199), y `Shared/Grid.razor` (un bloque por estado).
- Las pruebas que se corren: las de `tests/MovilidadUrbana.UnitTests` cuyo nombre contiene `Localidad` (las reglas de la localidad y el enlace profundo de la página, con bUnit).

**Qué estilo tiene.** El del laboratorio (clases `mq-…`), no el sistema de diseño del panel.

**Cómo se corre** (`SALIDA.md` tiene las órdenes y la salida completa):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/lab -w /lab \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
cd src/MovilidadUrbana.Web
grep -n 'EditForm\|OnValidSubmit' Components/Pages/Localidades.razor
sed -n '151,169p;199,230p' Components/Pages/Localidades.razor.cs
dotnet build
cd ../..
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter 'FullyQualifiedName~Localidad'
cd src/MovilidadUrbana.Web
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://127.0.0.1:5090 &
curl -s http://127.0.0.1:5090/localidades | grep -oE 'data-testid="(formulario|campo-[a-z-]*|boton-guardar)"'
```

**Lo que no se comprobó** (SIN VERIFICAR): el envío del formulario con clics en un navegador, el mensaje de cada campo después de guardar y el filtro escrito por una persona. Las pruebas de punta a punta del laboratorio los recorren (`tests/MovilidadUrbana.E2ETests/`), y este ejemplo no las corre.
