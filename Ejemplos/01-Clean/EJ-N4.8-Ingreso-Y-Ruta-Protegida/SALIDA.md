# EJ-N4.8 · Salida

El ingreso y la ruta protegida del repositorio público, tal como están: `AuthorizeRouteView` con `NotAuthorized`, la página de ingreso con `returnurl` y la vuelta después de ingresar.

## Qué se corrió

- **Fecha:** 2026-12-09, de 08:47:31 a 08:47:34 (hora de Argentina; 11:47:31 a 11:47:34 UTC, como la muestra el contenedor).
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), clonado limpio en `main`, `1f02f402054f8b256489e875e10879852dcfc16d`. El último cambio de `Routes.razor` y `Login.razor` es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: `10.0.403`). El laboratorio no trae `global.json`; el proyecto no tiene paquetes propios.
- **Contenedor:** el SDK con el clon montado, sin base. La aplicación corre en `localhost:5300`, en `Development`, desde lo compilado, y `curl` hace de navegador.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git && cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/le -w /le --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Lo tapado:** el valor de la cookie antifalsificación y el token del formulario. La credencial no se tapa: es pública y está en el repositorio (EJ-N3.8).
- **Las líneas `$`** muestran cada orden; cuando termina en `grep` o `sed`, la salida es lo que dejan pasar. El paso 3 saca las etiquetas del HTML para leer el mensaje.
- **No se corrió:** `tests/WebBlazor.Login.E2ETests` (Playwright pide un navegador que la imagen del SDK no trae). Sin navegador, el `NotAuthorized` del enrutador no se ve: SIN VERIFICAR.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | el enrutador, las páginas protegidas, la página de ingreso y la configuración | 0 | `AuthorizeRouteView` con `NotAuthorized` → `Redirect` a `/login?estado=sesion-requerida` y `Authorizing` («Verificando la sesión…»); `[Authorize]` en `HolaMundo.razor` y `Home.razor`; `Login.razor` sin `@rendermode`, con `returnurl` oculto; `LoginPath = IdentityEndpoints.SuperficieDeAcceso` (`/login`, como muestra la redirección del paso 3) y `ReturnUrlParameter = "returnurl"`; `DestinoSeguro` acepta sólo rutas relativas que empiezan con `/` y no con `//` |
| 2 | compilación | 0 | 0 avisos, 0 errores |
| 3 | sin sesión, `/HolaMundo` | 0 | **302 a `/login?returnurl=%2FHolaMundo`**, sin cuerpo: lo arma el servidor (`LoginPath` y `ReturnUrlParameter`), no el `NotAuthorized`, que mandaría a `?estado=sesion-requerida` |
| 3 | `/login?estado=sesion-requerida` | 0 | el mensaje «Ingresá para ver esa superficie.» (lo que vería quien llega por el `NotAuthorized`) |
| 3 | `/login?returnurl=%2FHolaMundo` | 0 | el formulario guarda `value="/HolaMundo"` |
| 4 | ingresar con `returnurl` `/HolaMundo`, `https://otro.sitio/` y `//otro.sitio/` | 0 | 302 a `/HolaMundo`, a `/` y a `/`: sólo se vuelve a una ruta local |
| 4 | `/HolaMundo` con la cookie | 0 | 200 |

## Lo que sirve a quien escribe

- **¿Qué ve quien llega a una página protegida sin haber ingresado?** La página de ingreso, por un 302 del servidor. En esta aplicación las páginas se dibujan en el servidor, y el pipeline responde antes que el enrutador: `NotAuthorized` no llegó a actuar en ninguno de los pedidos. Microsoft Learn dice que en el SSR estático no actúa ([ASP.NET Core Blazor authentication and authorization](https://learn.microsoft.com/aspnet/core/blazor/security/), consultada el 2026-12-09).
- **Dos capas que mandan a lugares distintos:** el servidor manda a `/login?returnurl=…` y vuelve a la página pedida; el `NotAuthorized` manda a `/login?estado=sesion-requerida`, con el mensaje y sin `returnurl`. Si el `NotAuthorized` actuara, la persona no volvería a la página que pidió: su `Redirect` no lleva `returnurl` (`Routes.razor:L8`, leído en el paso 1; no corrido).
- **¿Adónde vuelve después de ingresar?** A `returnurl`, si es una ruta local; si no, a `/` (paso 4). EJ-N3.9 y EJ-N4.12 hacen lo mismo con `DestinoLocal`.
- El ruido que no es del ejemplo: «An issue was encountered verifying workloads» del SDK y los avisos de Data Protection, del puerto https y de `HTTP_PORTS`.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T11:47:31+00:00
$ git log -1 --format='%H %ci'
1f02f402054f8b256489e875e10879852dcfc16d 2026-11-22 09:57:40 -0300
[rc=0]
$ git log -1 --format='%H %ci' -- src/WebBlazor.Login/Components/Routes.razor src/WebBlazor.Login/Components/Pages/Account/Login.razor
946d0232b69766109ea5ab3b5888d243a64377c3 2026-09-18 09:22:22 -0300
[rc=0]
$ dotnet --version
10.0.403
[rc=0]

### 1. La ruta protegida y la página de ingreso, en el código
$ cat -n src/WebBlazor.Login/Components/Routes.razor
     1	<Router AppAssembly="typeof(Program).Assembly" NotFoundPage="typeof(Pages.NotFound)">
     2	    <Found Context="routeData">
     3	        <AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)">
     4	            <NotAuthorized>
     5	                @* Primera capa del guard: la del ruteo. Redirige a la superficie de
     6	                   acceso sin decir por qué, y reemplaza la entrada del historial
     7	                   para que el retroceso no devuelva a un limbo. *@
     8	                <Redirect NavTarget="@($"/login?estado={SignInResults.SesionRequerida}")" />
     9	            </NotAuthorized>
    10	            <Authorizing>
    11	                <p class="mq-caption">Verificando la sesión…</p>
    12	            </Authorizing>
    13	        </AuthorizeRouteView>
    14	        <FocusOnNavigate RouteData="routeData" Selector="#mq-main" />
    15	    </Found>
    16	</Router>
[rc=0]
$ grep -n '@attribute' src/WebBlazor.Login/Components/Pages/*.razor
src/WebBlazor.Login/Components/Pages/HolaMundo.razor:2:@attribute [Authorize]
src/WebBlazor.Login/Components/Pages/HolaMundo.razor:4:@attribute [StreamRendering]
src/WebBlazor.Login/Components/Pages/Home.razor:3:@attribute [Authorize]
src/WebBlazor.Login/Components/Pages/Home.razor:5:@attribute [StreamRendering]
[rc=0]
$ sed -n '1,25p;49,58p' src/WebBlazor.Login/Components/Pages/Account/Login.razor | cat -n
     1	@page "/login"
     2	@layout AuthLayout
     3	
     4	@* SIN @rendermode: SSR estático. El formulario se envía por POST a un endpoint,
     5	   porque la credencial de sesión se emite en el ciclo de request; con el circuito
     6	   ya establecido la respuesta HTTP ya se envió y no hay dónde escribir la cabecera
     7	   que crea la cookie. Los campos son nativos, con `autocomplete` declarado y con
     8	   token antifalsificación, y la navegación mejorada no intercepta el envío. *@
     9	
    10	<PageTitle>Ingresar</PageTitle>
    11	
    12	<h1>Ingresar</h1>
    13	
    14	@if (!string.IsNullOrEmpty(Code))
    15	{
    16	    @* El texto sale del catálogo de códigos: nunca el código crudo ni la traza. *@
    17	    <Band Tone="SignInResults.TonoDe(Code)" data-testid="mensaje-resultado">
    18	        @SignInResults.TextoDe(Code)
    19	    </Band>
    20	}
    21	
    22	<form method="post" action="/identidad/ingreso" data-enhance="false" class="mq-pila">
    23	    <AntiforgeryToken />
    24	    <input type="hidden" name="returnurl" value="@ReturnUrl" />
    25	
    26	
    27	@code {
    28	    /// <summary>Código de resultado con el que llegó la persona a esta superficie.</summary>
    29	    [SupplyParameterFromQuery(Name = "estado")]
    30	    public string? Code { get; set; }
    31	
    32	    /// <summary>Superficie a la que volver una vez que el ingreso se acepta.</summary>
    33	    [SupplyParameterFromQuery(Name = "returnurl")]
    34	    public string? ReturnUrl { get; set; }
    35	}
[rc=0]
$ grep -n 'SesionRequerida\|CredencialesRechazadas' src/WebBlazor.Login/Services/SignInResults.cs | head -6
18:    public const string CredencialesRechazadas = "credenciales-rechazadas";
24:    public const string SesionRequerida = "sesion-requerida";
31:        [CredencialesRechazadas] = new("No pudimos validar el ingreso. Revisá el identificador y el secreto.", Tone.Peligro),
33:        [SesionRequerida] = new("Ingresá para ver esa superficie.", Tone.Info),
[rc=0]
$ grep -n 'LoginPath\|ReturnUrlParameter\|AccessDeniedPath' src/WebBlazor.Login/Program.cs
25:        options.LoginPath = IdentityEndpoints.SuperficieDeAcceso;
26:        options.AccessDeniedPath = "/Error";
27:        options.ReturnUrlParameter = "returnurl";
[rc=0]
$ sed -n '55,62p' src/WebBlazor.Login/Endpoints/IdentityEndpoints.cs
    private static string DestinoSeguro(string? returnurl) =>
        !string.IsNullOrEmpty(returnurl)
        && Uri.IsWellFormedUriString(returnurl, UriKind.Relative)
        && returnurl.StartsWith('/')
        && !returnurl.StartsWith("//")
            ? returnurl
            : "/";
}
[rc=0]

### 2. Compilación
$ dotnet build src/WebBlazor.Login/WebBlazor.Login.csproj -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)|error'
    0 Warning(s)
    0 Error(s)
[rc=0]

### 3. Quién responde a quien llega sin sesión
$ (cd src/WebBlazor.Login && ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/WebBlazor.Login.dll --urls http://localhost:5300) &
$ curl -s -i http://localhost:5300/HolaMundo | grep -E '^(HTTP|Location|Content-Length)'
HTTP/1.1 302 Found
Content-Length: 0
Location: http://localhost:5300/login?returnurl=%2FHolaMundo
[rc=0]
$ curl -s http://localhost:5300/login?estado=sesion-requerida | tr -s ' \n' ' ' | grep -oE 'data-testid="mensaje-resultado".{0,1500}' | sed -E 's/<[^>]+>//g' | cut -c1-160
data-testid="mensaje-resultado"> Ingres&#xE1; para ver esa superficie.  Identificador  Secreto  <path d="M3 12
[rc=0]
$ curl -s 'http://localhost:5300/login?returnurl=%2FHolaMundo' | grep -oE 'name="returnurl" value="[^"]*"'
name="returnurl" value="/HolaMundo"
[rc=0]

### 4. Adónde vuelve después de ingresar
$ curl -s -i -b j.txt -c j.txt --data-urlencode __RequestVerificationToken=<token> -d identificador=admin -d secreto=admin --data-urlencode returnurl=/HolaMundo http://localhost:5300/identidad/ingreso | grep -E '^(HTTP|Location)'
HTTP/1.1 302 Found
Location: /HolaMundo
[rc=0]
$ curl -s -i -b j.txt -c j.txt --data-urlencode __RequestVerificationToken=<token> -d identificador=admin -d secreto=admin --data-urlencode returnurl=https://otro.sitio/ http://localhost:5300/identidad/ingreso | grep -E '^(HTTP|Location)'
HTTP/1.1 302 Found
Location: /
[rc=0]
$ curl -s -i -b j.txt -c j.txt --data-urlencode __RequestVerificationToken=<token> -d identificador=admin -d secreto=admin --data-urlencode returnurl=//otro.sitio/ http://localhost:5300/identidad/ingreso | grep -E '^(HTTP|Location)'
HTTP/1.1 302 Found
Location: /
[rc=0]
$ curl -s -i -b j.txt http://localhost:5300/HolaMundo | grep -E '^HTTP'
HTTP/1.1 200 OK
[rc=0]
$ grep -E '^(warn|fail)' -A1 /tmp/le.log | grep -v -- '^--' | head -8
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {22c34549-ca6d-4663-adc6-70fc9e5d9fbe} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5300'.
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
[rc=0]
2026-12-09T11:47:34+00:00
```
