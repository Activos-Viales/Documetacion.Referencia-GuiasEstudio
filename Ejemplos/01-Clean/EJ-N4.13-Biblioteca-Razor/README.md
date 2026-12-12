# EJ-N4.13 · Una biblioteca de clases Razor: el mismo `Dialog` y el mismo `Wizard` en dos aplicaciones

**Qué demuestra.** Dos aplicaciones Blazor Interactive Server, el panel de tramos y la captura de bacheos, usan el mismo diálogo de confirmación y el mismo asistente de pasos sin copiarlos: los dos componentes viven en una biblioteca de clases Razor (RCL), y cada aplicación la referencia. La biblioteca trae también su hoja (tokens, tema oscuro y botones) y su estilo aislado; la captura usa el tema oscuro sin tocar los componentes.

**Temas.** T-N4.4.5 (biblioteca de clases Razor), y como apoyo T-N4.4.1 (asistente), T-N4.4.2 (diálogo), T-N4.4.4 (CSS aislado y tokens, con la escala de capas) y T-N4.4.6 (el botón en curso), en el capítulo de U-N4.4.

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. Sin base y sin API: los datos son ILUSTRATIVOS. Pide red para el primer restore.

**Los proyectos y sus referencias:**

| Proyecto | Qué es | Referencia a |
| --- | --- | --- |
| `Componentes` | la biblioteca: `Dialog` (con `ConfirmAsync`), `Wizard` y `WizardStep`, la página `/componentes` (el catálogo) y `wwwroot/componentes.css` | nada |
| `Tramos.Contracts` | el contrato de la cadena (copia del paso EJ-N1.11) | nada |
| `Tramos.Panel` | el panel de la cadena (copia del paso EJ-N1.11) con dos páginas: `/tramos/nuevo` (alta en pasos) y `/tramos` (baja confirmada) | `Contracts`, `Componentes` |
| `Tramos.Captura` | otra aplicación: la captura de un bacheo en pasos, con «Descartar» confirmado; tema oscuro | `Componentes` |
| `Componentes.Tests` | las pruebas de la biblioteca, con bUnit y NUnit, sin navegador | `Componentes` |

**El criterio de admisión de la biblioteca**, comprobable: cero `ProjectReference` y ninguna palabra del dominio (tramo, bacheo, ruta, zona, progresiva) en sus fuentes. El compilador no lo ve; lo vigila `AdmisionTests`.

**Lo que suma cada aplicación para usar la biblioteca:** la referencia al proyecto, `@using Componentes` en `_Imports.razor` y el enlace a `_content/Componentes/componentes.css` en `App.razor`. Para mostrar también las páginas de la biblioteca (`/componentes`), dos líneas más: `AdditionalAssemblies` en `Routes.razor` y `AddAdditionalAssemblies` en `Program.cs`. El panel las suma; la captura no.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N4.13-Biblioteca-Razor.slnx
dotnet run --project src/EJ-N4.13.Tramos.Panel --urls http://127.0.0.1:5081
# en otra terminal:
dotnet run --project src/EJ-N4.13.Tramos.Captura --urls http://127.0.0.1:5082
# en el navegador: http://127.0.0.1:5081/tramos/nuevo, http://127.0.0.1:5081/tramos y http://127.0.0.1:5082/
```

`SALIDA.md` tiene las órdenes, la salida completa y las cuatro fallas provocadas.
