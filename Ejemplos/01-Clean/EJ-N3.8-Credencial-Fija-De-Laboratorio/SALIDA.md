# EJ-N3.8 · Salida

El ingreso de laboratorio del repositorio público, tal como está: la cookie de Blazor Server y la credencial fija del código.

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:46:22 a 07:46:31 (hora de Argentina; 10:46:22 a 10:46:31 UTC, como la muestra el contenedor).
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), clonado limpio en `main`, `1f02f402054f8b256489e875e10879852dcfc16d`. El último cambio de `src/WebBlazor.Login` es `e9dea2a265520ec7571b77b564ff216469712925` (2026-09-18).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: `10.0.403`). El laboratorio no trae `global.json`; el proyecto no tiene paquetes propios.
- **Contenedor:** el SDK con el clon montado, sin base. La aplicación corre en `localhost:5300`, en `Development`, con `--no-launch-profile`, y `curl` hace de navegador.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git && cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/le -w /le --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Lo tapado:** el valor de la cookie `auth_token` y el de la cookie antifalsificación. La credencial no se tapa: es pública, está en el repositorio, y es justamente lo que el ejemplo muestra.
- **No se corrió:** `tests/WebBlazor.Login.E2ETests` (Playwright pide un navegador que la imagen del SDK no trae).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | dónde está la credencial y dónde se configura la cookie | 0 | `IdentificadorAdmitido = "admin"` y `SecretoAdmitido = "admin"` (líneas 18 y 19); `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(…)` con `auth_token`, `HttpOnly` y `SameSite=Strict` (líneas 21 a 34) |
| 2 | compilación | 0 | 0 avisos, 0 errores |
| 3 | sin cookie | 0 | 302 a `/login?returnurl=%2F` |
| 3 | ingreso con otra clave | 0 | 302 a `/login?estado=credenciales-rechazadas`, sin cookie |
| 3 | ingreso con `admin`/`admin`, leídos del código | 0 | 302 a `/` y `Set-Cookie: auth_token=…; path=/; samesite=strict; httponly` |
| 3 | con la cookie | 0 | 200 y `<h1>Inicio</h1>` |

## Lo que sirve a quien escribe

- **Dónde se configura la cookie del panel** (pregunta guía de T-N3.3.2): `Program.cs:L21-L22`, medido en este clon (el paso 1 muestra las líneas 20 a 35).
- **Por qué es el «malo»:** el ingreso funciona, y la credencial que lo abre está en el repositorio público. No hay hash ni cuentas: la comparación es con una constante. EJ-N3.9 muestra la forma que se usa: el sistema de identidad guarda el hash de la clave de cada cuenta, y la primera cuenta sale de la configuración.
- **Lo que sí se toma:** el ingreso es un endpoint (`POST`) y no código de un componente, el rechazo no dice qué campo falló, el destino de vuelta sólo puede ser una ruta local, y la cookie es `HttpOnly`. EJ-N3.9 hace lo mismo.
- La diferencia de `SameSite`: aquí `Strict`; en EJ-N3.9, `Lax`.
- Ruido que no es del ejemplo: «An issue was encountered verifying workloads», que imprime el SDK de la imagen.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T10:46:22+00:00
$ git log -1 --format=%H %ci
1f02f402054f8b256489e875e10879852dcfc16d 2026-11-22 09:57:40 -0300
[rc=0]
$ git log -1 --format=%H %ci -- src/WebBlazor.Login
e9dea2a265520ec7571b77b564ff216469712925 2026-09-18 09:26:55 -0300
[rc=0]
$ dotnet --version
10.0.403
[rc=0]

### 1. Dónde está la credencial y dónde se configura la cookie
$ grep -n Admitido src/WebBlazor.Login/Services/IdentityService.cs
18:    private const string IdentificadorAdmitido = "admin";
19:    private const string SecretoAdmitido = "admin";
30:        if (!string.Equals(identificador, IdentificadorAdmitido, StringComparison.Ordinal)
31:            || !string.Equals(secreto, SecretoAdmitido, StringComparison.Ordinal))
[rc=0]
$ sed -n 20,35p src/WebBlazor.Login/Program.cs
#region Autentificación - login - esquema basado en cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token"; //default Cookie
        options.LoginPath = IdentityEndpoints.SuperficieDeAcceso;
        options.AccessDeniedPath = "/Error";
        options.ReturnUrlParameter = "returnurl";
        //
        options.Cookie.IsEssential = true;//algunos navegadores bloquean las cookies que no son esenciales
        options.Cookie.MaxAge = null;// TimeSpan.FromMinutes(30);
        //                             //options.IdleTimeout = TimeSpan.FromDays(30); //tiempo de inactividad
        options.Cookie.HttpOnly = true; //evita acceso de javascript
        options.Cookie.SameSite = SameSiteMode.Strict;// Lax para casos como OAuth, OpenID Connect, etc.
    });
builder.Services.AddAuthorization();
[rc=0]

### 2. Compilación
$ dotnet build src/WebBlazor.Login/WebBlazor.Login.csproj -v q -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.69
[rc=0]

### 3. El ingreso, con lo que dice el código
$ dotnet run --project src/WebBlazor.Login --urls http://localhost:5300 &
$ curl -s -i http://localhost:5300/
HTTP/1.1 302 Found
Location: http://localhost:5300/login?returnurl=%2F
[rc=0]
token del formulario: 155 caracteres
$ curl -s -i -b j.txt -c j.txt -d "__RequestVerificationToken=<token>&identificador=admin&secreto=otra&returnurl=/" http://localhost:5300/identidad/ingreso
HTTP/1.1 302 Found
Location: /login?estado=credenciales-rechazadas
[rc=0]
$ curl -s -i -b j.txt -c j.txt -d "__RequestVerificationToken=<token>&identificador=admin&secreto=admin&returnurl=/" http://localhost:5300/identidad/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: auth_token=<tapado>; path=/; samesite=strict; httponly
[rc=0]
$ curl -s -i -b j.txt http://localhost:5300/
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
<h1>Inicio</h1>
[rc=0]
2026-12-09T10:46:31+00:00
```
