# EJ-N4.7 · Tokens CSS que ya existen: `Tokens.css` del laboratorio Lab-E2E.WebBlazor

**Qué demuestra.** Un archivo de variables CSS (tokens) como fuente única de los valores visuales: colores, tipografía, espaciado, radios y movimiento. Su encabezado fija la regla: «ningún `.razor`, `.razor.css` ni `.cs` escribe un color, una tipografía o un espaciado». La salida mide si la regla se cumple, qué tokens usa el resto de la aplicación, y el contraste de cada token de texto contra su fondo.

**Temas.** T-N4.4.3 (sistema de diseño) y T-N4.4.4 (CSS aislado, variables, adaptable), en el capítulo de U-N4.4.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`HEAD` de `main` el 2026-12-09). El último commit que tocó el archivo es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- Archivos: `src/MovilidadUrbana.Web/wwwroot/css/Tokens.css` (113 líneas) y `Componentes.css`, que los usa.

**Qué estilo tiene.** El del laboratorio, no el sistema de diseño del panel: se usa como ejemplo del concepto. La hoja de la biblioteca del panel está en EJ-N4.13 (`componentes.css`).

**Lo propio de esta carpeta.** `contraste.cs`, un programa de un solo archivo (.NET 10) que calcula la relación de contraste de WCAG 2.2 entre pares de tokens de una hoja:

```bash
dotnet run contraste.cs -- <hoja.css> <selector> <texto>:<fondo> [...]
# por ejemplo:
dotnet run contraste.cs -- Tokens.css :root --color-text-tertiary:--color-background-primary
```

Sale con 1 si algún par queda por debajo de 4,5:1, así que sirve de compuerta. La fórmula es la de WCAG 2.2 (https://www.w3.org/TR/WCAG22/, glosario, «relative luminance» y «contrast ratio», consultado el 2026-12-09); el piso de 4,5:1 es el del criterio 1.4.3. EJ-N4.13 la usa también para su hoja.

**Cómo se corre:** `SALIDA.md` tiene las órdenes y la salida completa.
