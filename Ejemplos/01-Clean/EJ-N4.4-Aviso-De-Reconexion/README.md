# EJ-N4.4 · Un aviso propio para cuando se corta el circuito

**Qué demuestra.** Qué ve la persona cuando el circuito se corta, y cómo se lo cambia. El panel reemplaza el modal que trae la plantilla (`ReconnectModal`) por un aviso propio, `AvisoDeReconexion`: una banda abajo, que no tapa la pantalla y que se anuncia en una región activa. El framework encuentra el aviso por su id, `components-reconnect-modal`, y le avisa cada cambio de estado con el evento `components-reconnect-state-changed`; un módulo JS, al lado del componente, traduce ese estado a un atributo, y el CSS muestra el texto de cada estado. Ningún código C# llama a ese JS: es el contraste con el módulo JS que sí se usa desde C# (T-N4.6.1).

**Temas.** T-N4.1.1 (modo de render y circuito: qué pasa si se corta), del capítulo de U-N4.1; contraste de T-N4.6.1.

**De dónde sale.** De `src/MovilidadUrbana.Web/Components/Shared/ReconnectionNotice.razor` (con su `.razor.js` y su `.razor.css`) de Lab-E2E.WebBlazor (https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`): la misma idea, con nombres en castellano, sin el sistema de diseño de ese panel (los colores van en el CSS del componente) y con los textos del caso.

**Es EJ-N4.2 con el aviso propio.** Esta carpeta es la solución completa: una copia de EJ-N4.2 (con el prefijo de este ejemplo) en la que cambia:

| Cambia | Dónde |
| --- | --- |
| se quita el modal de la plantilla (`ReconnectModal.razor`, `.razor.js` y `.razor.css`) | `src/EJ-N4.4.Tramos.Panel/Components/Layout/` |
| se suma el aviso, con su módulo JS y su CSS | `src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor`, `.razor.js`, `.razor.css` |
| `App.razor` pone `<AvisoDeReconexion />` donde estaba `<ReconnectModal />` | `src/EJ-N4.4.Tramos.Panel/Components/App.razor` |

**Datos.** Los de EJ-N4.1. ILUSTRATIVOS.

**Precondiciones.** Docker, y un navegador para ver el aviso.

**Cómo se corre** (desde la raíz del repo):

```bash
docker run --rm -it -p 5084:5084 -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
dotnet build EJ-N4.4-Aviso-De-Reconexion.slnx
dotnet run --project src/EJ-N4.4.Tramos.Panel --no-build --urls http://0.0.0.0:5084
```

Después, en el navegador: http://localhost:5084/tramos. Para cortar el circuito, se detiene el servidor (Ctrl+C) con la página abierta, y se lo vuelve a arrancar.

**Salida.** `SALIDA.md`, con la corrida en un navegador (Chromium, Playwright) y sus capturas en `capturas/`: el aviso aparece al cortar el circuito; si vuelve al mismo circuito, la página sigue igual; si el servidor arrancó de nuevo, la página se recarga y lo que tenía se pierde.
