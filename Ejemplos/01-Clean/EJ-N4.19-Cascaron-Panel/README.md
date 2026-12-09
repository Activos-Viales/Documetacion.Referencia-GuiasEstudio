# EJ-N4.19 · El cascarón del panel con su hoja mínima

**Qué demuestra.** Lo que queda a la vista en todas las pantallas del panel y cómo se llega a cada sección, sin que una pantalla escriba CSS:
- una **barra superior** con la marca, un menú horizontal que abre por clic y por foco (nunca sólo al pasar el mouse) y el menú de usuario, con un usuario de ejemplo, el conmutador de tema y el lugar del cierre de sesión;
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

`ReconnectModal.razor` y su CSS, `Program.cs` y `Routes.razor` son los de la plantilla (`dotnet new blazor --empty --interactivity Server`), sin cambios.

**Las pruebas del panel**

| Clase | Qué comprueba |
| --- | --- |
| `CascaronTests` | El panel corre dentro de la prueba y se le piden las páginas: cada sección trae barra, menú y página; el ítem activo sale de la ruta (también `/tramos/12`) y lleva `aria-current="page"`; el grupo del ítem activo llega abierto; la página tiene sus cuatro zonas en orden; `tema.js` va antes que las hojas, nada viene de otro sitio y el servidor manda el tema claro |
| `NavegacionTests` | La barra y el menú dibujados con bUnit, sin navegador: el cajón abre y cierra; al navegar se cierra y se abre el grupo de la sección; los grupos son un acordeón; el menú horizontal abre por foco y por clic y cierra con Escape; el menú de usuario abre y cierra; el botón de tema llama a `tema.alternar` y cambia su rótulo; el cierre de sesión está deshabilitado |
| `HojaTests` | Sobre los archivos: ningún componente escribe `<style>` ni `style=`; no hay colores literales fuera de los tokens; cada clase que usa un componente está en una hoja |

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.19-Cascaron-Panel.slnx --filter "Category!=Base"
dotnet run --project src/EJ-N4.19.Tramos.Panel --urls http://127.0.0.1:5081
# en otra terminal:
curl -s http://127.0.0.1:5081/tramos/12 | grep sidebar__link
```

Y abrir `http://127.0.0.1:5081/` en un navegador.

**Resultado esperado.** Las pruebas en verde (las de base quedan ignoradas sin su variable, como en EJ-N3.16), y en `/tramos/12` un solo enlace del menú con `is-active`: «Tramos». Las fallas provocadas, con su salida, están en `SALIDA.md`.

**Lo que no se comprobó en un navegador** (SIN VERIFICAR): el cambio a cajón a 991 px y el anclado a 992 px (son reglas de `panel.css`, no se midieron en pantalla); que el tema elegido sobreviva a recargar y a la navegación mejorada (`tema.js`); el foco visible al recorrer con Tab. Las pruebas miran el HTML que manda el servidor y el que dibuja bUnit, y comprueban que se llama al JavaScript del tema, pero no lo corren.
