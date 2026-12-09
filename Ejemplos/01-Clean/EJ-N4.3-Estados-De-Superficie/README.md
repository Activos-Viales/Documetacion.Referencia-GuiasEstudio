# EJ-N4.3 · Un inventario de estados que ya existe: `SurfaceState` del laboratorio Lab-E2E.WebBlazor

**Qué demuestra.** Una superficie (una pantalla o un componente) declara sus estados en un solo tipo, y cada estado tiene su bloque: `SurfaceState` es un `enum` con diez valores, y las páginas del laboratorio los usan con un `@if` por estado y con componentes propios para algunos (`EmptyState`, `Skeleton`, `UnavailableState`). Sirve para contrastarlo con los seis estados mínimos de la guía de UX: `SurfaceState` no tiene «sin permiso», y distingue dos vacíos (no hay datos; el filtro no encontró nada).

**Tema.** T-N4.2.2 (inventario de estados), en el capítulo de U-N4.2. EJ-N4.10 arma el inventario propio del alta de un tramo.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`HEAD` de `main` el 2026-12-09). El último commit que tocó los cuatro archivos es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- Archivos, en `src/MovilidadUrbana.Web/Components/Shared/`: `SurfaceState.cs` (el tipo), `EmptyState.razor`, `Skeleton.razor` y `UnavailableState.razor` (los bloques). El uso, en `Components/Pages/Localidades.razor` y `.razor.cs` (`ApplyFilter` elige entre `Vacio`, `FiltradoSinResultados` y `ConDatos`; `LoadAsync`, `Indisponible` si el servicio falla).

**Qué estilo tiene.** El del laboratorio (clases `mq-…`), no el sistema de diseño del panel.

**Cómo se corre** (`SALIDA.md` tiene las órdenes y la salida completa):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
grep -E '^    [A-Z][A-Za-z]*,?$' Components/Shared/SurfaceState.cs | tr -d ' ,'
dotnet build
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://127.0.0.1:5090 &
curl -s http://127.0.0.1:5090/localidades | grep -o '<p class="mq-sr-only" role="status"[^>]*>[^<]*</p>'
```

**Lo que no se comprobó** (SIN VERIFICAR): los estados que pide el circuito (el filtro, el reintento, el envío) se ven con clics en un navegador; las pruebas de punta a punta del laboratorio los recorren (`tests/MovilidadUrbana.E2ETests/`), y este ejemplo no las corre.
