# EJ-N4.8 · El ingreso y la ruta protegida del laboratorio público Lab-E2E.WebBlazor

**Qué demuestra.** Cómo protege una página una aplicación Blazor Web App con cookie: la página lleva `[Authorize]`, el enrutador es un `AuthorizeRouteView` con su `NotAuthorized` (que manda a `/login?estado=sesion-requerida`) y la página de ingreso guarda la dirección pedida para volver después. Sirve para dos preguntas de T-N4.5.1: ¿qué ve quien llega a una página protegida sin haber ingresado?, y ¿adónde vuelve después de ingresar?

**Tema.** T-N4.5.1 (ingreso y ruta protegida), en el capítulo de U-N4.5. EJ-N4.12 hace lo mismo en el panel del caso, con niveles.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`HEAD` de `main` el 2026-12-09). El último commit que tocó `Routes.razor` y `Login.razor` es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- Archivos, en `src/WebBlazor.Login/`: `Components/Routes.razor` (el enrutador), `Components/Pages/Account/Login.razor` (la página de ingreso), `Components/Pages/HolaMundo.razor` y `Home.razor` (las páginas con `[Authorize]`), `Program.cs` (`LoginPath`, `ReturnUrlParameter`) y `Endpoints/IdentityEndpoints.cs` (`DestinoSeguro`).

**Qué estilo tiene.** El del laboratorio (clases `mq-…`), no el sistema de diseño del panel. La credencial del laboratorio está escrita en el código: es el «malo» de EJ-N3.8, y aquí sólo se usa para ingresar.

**Lo que se midió.** Con `curl`, sin navegador: quien llega sin sesión a `/HolaMundo` recibe un 302 a `/login?returnurl=%2FHolaMundo`, que arma el servidor (`LoginPath` y `ReturnUrlParameter`), no el `NotAuthorized` del enrutador (que mandaría a `/login?estado=sesion-requerida`). La página de ingreso guarda `returnurl`, y después de ingresar se vuelve a esa dirección sólo si es una ruta local. Todo, con la salida, en `SALIDA.md`.

**No se corrió.** Las pruebas de punta a punta del laboratorio (`tests/WebBlazor.Login.E2ETests`, Playwright): la imagen del SDK no trae navegador. Sin navegador no se puede ver el `NotAuthorized` en el ruteo interactivo: SIN VERIFICAR.
