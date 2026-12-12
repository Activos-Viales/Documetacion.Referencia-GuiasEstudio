# EJ-N4.19 · El cascarón del panel con su hoja mínima

**Qué demuestra.** Lo que queda a la vista en todas las pantallas del panel y cómo se llega a cada sección, sin que una pantalla escriba CSS:
- una **barra superior** con la marca, un menú horizontal que abre con su botón (clic, toque, Enter o espacio), nunca por foco ni al pasar el mouse, y cierra con Escape y cuando el foco sale de la lista y el menú de usuario, con un usuario de ejemplo, el conmutador de tema y el lugar del cierre de sesión;
- un **menú lateral** de dos niveles (grupo y sección), anclado desde 992 px de ancho y cajón debajo, con el ítem activo calculado por la ruta: en `/tramos/12` queda marcado «Tramos»;
- el **patrón de página**: cuatro zonas dentro de `<main class="wrap">`, en orden (miga, cabecera con título y acciones, rótulo de sección y contenido);
- una **hoja mínima propia**: los colores sólo en dos archivos de tokens (`css/tokens.css` y `css/marca.css`), el tema oscuro como un atributo `data-theme="dark"` en `<html>`, nombres BEM y estados `is-*` (`css/panel.css`); todo se sirve desde el panel, sin CDN.

**Temas.** T-N4.9.1, T-N4.9.2 y T-N4.9.3 (capítulo U-N4.9). U-N4.4 lo cita por la hoja mínima.

**De dónde sale.** Es una copia del último paso de la cadena de la guía 1, EJ-N3.16, con el prefijo cambiado: las seis capas y sus pruebas vienen iguales, y sólo crece el panel (`src/EJ-N4.19.Tramos.Panel`), más su proyecto de pruebas (`tests/EJ-N4.19.Tramos.Panel.Tests`). El panel sigue nombrando sólo `Contracts`, y todavía no llama a la API: sus datos son los del conjunto de ejemplo del caso de estudio, escritos a mano (ILUSTRATIVOS), y los tramos ya tienen la forma de `TramoResponse`.

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. No pide base; pide red para el primer restore.

**Los archivos del panel**

| Archivo | Qué es |
| --- | --- |
| `Components/App.razor` | El documento: `tema.js` en el `<head>` antes de las hojas, y las hojas en orden: tokens, marca y bloques |
| `Components/Layout/MainLayout.razor` | El cascarón: la navegación y `<main class="wrap">` con la página adentro |
| `Components/Layout/Navegacion.razor` | La barra superior y el menú lateral. Es el único componente interactivo (abre y cierra menús, cambia el tema); el layout lo declara con `@rendermode="InteractiveServer"` |
| `Components/Layout/MapaDeNavegacion.cs` | El mapa de navegación: grupos, secciones y rótulos, en un solo lugar. Lo leen los dos menús y la página de inicio |
| `Components/Pages/*.razor` | `Home` (inicio), `ListaDeZonas`, `ListaDeRutas`, `ListaDeTramos`, `TramoDetalle` y `ListaDeBacheos`: cada una compone las cuatro zonas con clases de la hoja. Ninguna se llama `Tramos`: un componente con el nombre de la raíz del espacio de nombres (`Tramos.Panel`) la tapa y el panel no compila (CS0426, medido) |
| `Datos/DatosDeEjemplo.cs`, `Datos/Formato.cs` | Los datos ILUSTRATIVOS y los números con coma decimal |
| `wwwroot/css/tokens.css`, `wwwroot/css/marca.css` | Los únicos archivos con colores: los tokens neutros y la marca. El tema oscuro sólo redefine tokens |
| `wwwroot/css/panel.css` | Los bloques del cascarón y de la página. Sólo usa `var(--…)` |
| `wwwroot/js/tema.js` | Aplica el tema guardado antes de pintar, lo alterna y lo vuelve a aplicar después de cada navegación mejorada |
| `Components/Layout/AvisoDeReconexion.razor`, `.razor.js` y `.razor.css` | El aviso de reconexión de EJ-N4.4, en lugar del modal de la plantilla (`ReconnectModal`, que se borró). La hoja aislada usa los tokens (`--warning`, `--warning-tint`, `--ink`) y muestra los textos en línea |

`Program.cs` y `Routes.razor` son los de la plantilla (`dotnet new blazor --empty --interactivity Server`), sin cambios.

**Las pruebas del panel**

| Clase | Qué comprueba |
| --- | --- |
| `CascaronTests` | El panel corre dentro de la prueba y se le piden las páginas: cada sección trae barra, menú y página; el ítem activo sale de la ruta (también `/tramos/12`) y lleva `aria-current="page"`; el grupo del ítem activo llega abierto; la página tiene sus cuatro zonas en orden; `tema.js` va antes que las hojas, nada viene de otro sitio y el servidor manda el tema claro |
| `NavegacionTests` | La barra y el menú dibujados con bUnit, sin navegador: el cajón abre y cierra; al navegar se cierra y se abre el grupo de la sección; los grupos son un acordeón; el menú horizontal abre por clic y no por foco, cierra con Escape y cuando el foco sale de la lista; el menú de usuario abre y cierra; el botón de tema llama a `tema.alternar` y cambia su rótulo; el cierre de sesión está deshabilitado |
| `HojaTests` | Sobre los archivos: ningún componente escribe `<style>` ni `style=`; no hay colores literales fuera de los tokens (hexadecimal, `rgb`/`hsl` o con nombre, también en las hojas aisladas `*.razor.css`, como la del aviso de reconexión); cada clase que usa un componente está en una hoja; el foco visible está en la hoja y ninguna regla lo anula con `outline: none` u `outline: 0` |

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.19-Cascaron-Panel.slnx --filter "Category!=Base"
dotnet run --project src/EJ-N4.19.Tramos.Panel --urls http://127.0.0.1:5081
# en otra terminal:
curl -s http://127.0.0.1:5081/tramos/12 | grep sidebar__link
```

Y abrir `http://127.0.0.1:5081/` en un navegador.

**Resultado esperado.** Las pruebas en verde (las de base quedan ignoradas sin su variable, como en EJ-N3.16), y en `/tramos/12` un solo enlace del menú con `is-active`: «Tramos». Las fallas provocadas, con su salida, están en `SALIDA.md`.

**En un navegador** (Chromium, Playwright; `SALIDA.md`, «En un navegador», y `capturas/`): el anclado a 992 px y el cajón a 991 px; el menú horizontal oculto a 1024 px; el tema guardado, que sobrevive a recargar y a la navegación mejorada; el menú horizontal con el teclado; el foco visible. La corrida del 2026-12-09 mostró que el botón del cajón se veía también con el menú anclado (a 1280 y a 992 px), porque la regla `.icon-btn` de `panel.css` anulaba a `.topbar__menu { display: none; }`; la del 2026-12-10, con esa regla después de `.icon-btn`, lo muestra oculto a 1280 y a 992 px y visible a 991 px, y suma el aviso de reconexión con el servidor congelado (`SALIDA.md`, «Corrida del 2026-12-10»). El parpadeo del tema no se filmó.
