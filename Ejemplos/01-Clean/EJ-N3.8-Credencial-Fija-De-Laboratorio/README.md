# EJ-N3.8 · El ingreso de laboratorio, con la credencial escrita en el código (ejemplo existente, «malo»)

**Qué demuestra.** Un ingreso por cookie en Blazor Server que funciona de punta a punta, pero con una sola credencial fija escrita como constante en el código. Sirve para ver dónde se configura la cookie del panel y, a la vez, qué no se hace: quien lee el repositorio ingresa. El sistema de identidad de la plataforma, que guarda el hash de la clave de cada cuenta, está en EJ-N3.9.

**Temas.** T-N3.3.2 (la credencial que viaja: la cookie), del capítulo de U-N3.3; y el «malo» de los criterios de calidad de U-N3.5 (ningún secreto en el código).

**No es código de este repositorio.** El ingreso vive en el laboratorio público [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), y aquí no se copia: esta carpeta sólo trae su salida capturada.

| Qué | Dónde (en el laboratorio) |
| --- | --- |
| La credencial fija | `src/WebBlazor.Login/Services/IdentityService.cs`, líneas 18 y 19: `IdentificadorAdmitido = "admin"` y `SecretoAdmitido = "admin"` |
| La cookie | `src/WebBlazor.Login/Program.cs`, líneas 21 y 22: `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)` y `AddCookie`, con la cookie `auth_token`, `HttpOnly` y `SameSite=Strict` |
| El ingreso y la salida | `src/WebBlazor.Login/Endpoints/IdentityEndpoints.cs`: `POST /identidad/ingreso` y `POST /identidad/salida` |
| Las pruebas de punta a punta | `tests/WebBlazor.Login.E2ETests/LoginE2ETests.cs` (Playwright, con navegador; no se corrieron aquí) |
| Revisión | `main` en `1f02f402054f8b256489e875e10879852dcfc16d` (2026-11-22); el último cambio de `src/WebBlazor.Login` es `e9dea2a` (2026-09-18) |

**Precondiciones.** Docker, o el SDK de .NET 10 (el laboratorio no fija el SDK con `global.json`; la salida se obtuvo con `mcr.microsoft.com/dotnet/sdk:10.0.403`), y `curl`.

**Cómo se corre** (en una carpeta vacía):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
dotnet run --project src/WebBlazor.Login --urls http://localhost:5300
```

y, en otra terminal, el recorrido de `SALIDA.md` con `curl`: la página sin cookie, el formulario con su token, un ingreso rechazado y el ingreso con `admin`/`admin`.

**Resultado esperado.** Sin cookie, 302 a `/login`. Con la credencial que está en el código, 302 a `/` y la cookie `auth_token`; con la cookie, la página de inicio. Todo, con la salida, en `SALIDA.md`.
