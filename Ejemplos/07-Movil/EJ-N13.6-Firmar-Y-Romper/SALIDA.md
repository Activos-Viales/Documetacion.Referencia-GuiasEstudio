# EJ-N13.6 · Firmar, verificar y romper la firma — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Hallazgos (para UICascaron)
6. Salida completa
7. Con la 0.2.0: sin `chmod` y con el canal del puente 2 (2026-12-18)
8. Corrida con UICascaron 0.5.0: los mismos rojos (2026-12-19)

## 1. Qué se corrió

El ejercicio 6 de la guía del framework (`Developer-Guide.md`, «Ejercicio 6 — Publicar, firmar y romper la firma», L350-L385, igual en `e63fe48` y en `v0.1.3`), adaptado a una app hecha con la plantilla: en lugar de una copia de la demo del repositorio, la app `guia-movil` recién generada. Se generan las claves, se publica y se firma el contenido v1, se verifica, se altera el índice sin volver a firmarlo, se verifica de nuevo y se vuelve a firmar. Además del ejercicio, se altera un byte del paquete con el índice intacto, para ver el rechazo por el hash.

- **UICascaron:** etiqueta `v0.1.3` (commit `c7b7ff4`) del repo público `UICascaron-Framework/UICascaron`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.3, armados con `Demo/scripts/paquetes.sh` en un feed local (ver §4). La herramienta que firma y verifica es `UICascaron.Tools` 0.1.3, como herramienta local de .NET de la app (`.config/dotnet-tools.json`).
- **Imagen de compilación:** `fc-demo-build:f327f6144f9b`, id `sha256:46289915b34c4cc100063ad91b528d0d3bb1b073f49d1c7b382994e80506704d`. La etiqueta es la huella de la receta: los primeros 12 caracteres del `sha256sum` de `Demo/contenedor/Dockerfile` en `v0.1.3` dan `f327f6144f9b` (`Demo/scripts/imagen.sh`, L12).
- **Dentro de la imagen:** SDK 10.0.400; OpenSSL 3.0.13.
- **App:** `guia-movil`, contenido 1.0.0, puente 1.4.0 (canal `dev`, carpeta `puente-1`). El `global.json` y el `Directory.Packages.props` de la raíz de este repositorio no aplican: la app la genera la plantilla, fuera de él.
- **Firma:** ECDSA P-256 con SHA-256 (ES256), `keyId` `demo-2026`. El índice vence a los 30 días de firmado.
- **Recursos del contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-09 (18:05 UTC). Las claves de esta corrida se generaron para ella y no se usan en ningún otro lado.

## 2. Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| 1. Las claves | `claves --forzar` | Par ECDSA P-256: `claves/privada-demo.pem` (241 B, permisos 600, «NO se versiona») y `claves/publica-demo.pem` (178 B, «se versiona»), `keyId` `demo-2026`. Una segunda llamada sin `--forzar` no regenera: «ya existe claves/privada-demo.pem; no se regenera» | 0 |
| 2. Publicar v1 | `publicar v1` | `dotnet publish` del contenido sin AOT y empaquetado: `contenido-1.0.0.zip`, 49 archivos, 3.804.926 B, `sha256: eaeb95af…54ee` | 0 |
| 3. Firmar | `firmar` | `indice.json` (521 B) con la versión, la ruta, el `size` y el `sha256` del paquete, `emitido` y `expires` a 30 días; al lado, `indice.json.sig` con `keyId`, `algoritmo: ES256` y la firma | 0 |
| 4. Verificar | `verificar` | «OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos» | 0 |
| 5. Romper la firma | `firma-invalida` | Cambia `expires` de 2027-01-08 a 2028-01-08 en `indice.json` y deja `indice.json.sig` como estaba (`cmp`: «la firma no cambió») | 0 |
| 6. Verificar | `verificar` | «RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json» | **1** |
| 7. Volver a firmar | `firmar` y `verificar` | Índice nuevo con `expires` a 30 días otra vez; «OK» | 0 |
| 8. Romper el paquete | un byte del zip invertido y `verificar` | El zip conserva el tamaño y cambia su hash (`e2b08717…0dc5`); el índice, firmado y sin tocar, sigue diciendo `eaeb95af…54ee`: «RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip» | **1** |
| 9. Reponer el paquete | copia del zip original y `verificar` | Vuelve el hash `eaeb95af…54ee`: «OK» | 0 |

El rojo del paso 6 sale de la firma: alcanza con cambiar una fecha del índice para que la firma no corresponda a sus bytes. El del paso 8 sale del hash: el paquete se compara con el `sha256` que fija el índice firmado, y quien cambia el paquete no puede cambiar el índice sin la clave privada. En `Demo/tools/UICascaron.Tools/Verificador.cs` (`v0.1.3`, L29-L49), la firma se comprueba sobre los bytes de `indice.json` antes de interpretar el índice («Sólo después de verificar la firma se interpreta el contenido del índice», L34), y el `size` y el `sha256` de cada paquete, al final.

## 3. Las órdenes

### Las órdenes, como las corre el lector

Hace falta .NET 10 en tu máquina (para `dotnet new`), Docker (para compilar y para la herramienta que firma) y Python 3 (sólo para el paso 5).

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La plantilla y la app
dotnet new install UICascaron.Templates::0.1.3
dotnet new uicascaron-app -n guia-movil
cd guia-movil
chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh   # la plantilla 0.1.3 los deja sin permiso de ejecución (§5, H1)

# 3. Claves, contenido v1 e índice firmado
scripts/guion.sh limpiar
scripts/guion.sh claves --forzar      # en una app nueva claves/ está vacía: --forzar no pisa nada
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh verificar            # OK

# 4. Romper la firma y arreglarla
scripts/guion.sh firma-invalida
scripts/guion.sh verificar            # RECHAZADO — FirmaInvalida (sale con 1)
scripts/guion.sh firmar
scripts/guion.sh verificar            # OK otra vez

# 5. Romper el paquete, no el índice
Z=salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
cp "$Z" contenido-original.zip
python3 - "$Z" <<'PY'
import sys
p=sys.argv[1]; b=bytearray(open(p,'rb').read()); i=len(b)//2; b[i]^=0xFF; open(p,'wb').write(b)
print(f"byte {i} de {len(b)} invertido")
PY
scripts/guion.sh verificar            # RECHAZADO — HashDistinto (sale con 1)
cp contenido-original.zip "$Z"
scripts/guion.sh verificar            # OK
```

Para mirar lo que firmaste: `cat salida/canal/dev/puente-1/indice.json`, `cat salida/canal/dev/puente-1/indice.json.sig` y `sha256sum "$Z"`. La primera vez, `scripts/guion.sh` construye la imagen `fc-demo-build:<huella>` desde `contenedor/Dockerfile` (unos minutos), como en EJ-N13.1.

### Las órdenes de la corrida

Todo corrió dentro de `fc-demo-build:f327f6144f9b`, con los mismos argumentos que pone `scripts/contenedor.sh` (usuario de quien llama, `HOME=/tmp/home`, `DOTNET_CLI_HOME=/tmp/home`, `NUGET_PACKAGES=/nuget/packages`, sin telemetría). Dentro del contenedor, `/work` es la carpeta `Demo/` del framework en `v0.1.3` y `/app` es una carpeta de trabajo. Como ya estaba dentro de la imagen, `scripts/guion.sh` corrió con `FC_CONTENEDOR=env`, que el propio guion prevé para eso (L3-L6):

```bash
cd /work && bash scripts/paquetes.sh salida/feed                  # feed local con los cuatro paquetes 0.1.3
dotnet new install salida/feed/UICascaron.Templates.0.1.3.nupkg
cd /app && dotnet new uicascaron-app -n guia-movil && cd guia-movil
mkdir -p feed-local && cp /work/salida/feed/*.nupkg feed-local/   # y el nuget.config, como en §4
export FC_CONTENEDOR=env
scripts/guion.sh limpiar                                          # Permission denied (§5, H1)
chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh
# y después los pasos 3 a 5 del lector, con estas órdenes de más:
scripts/guion.sh claves                                           # después de «claves --forzar»: no regenera
scripts/guion.sh definicion v1                                    # después de «publicar v1» (§5, H2)
```

## 4. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** la corrida no usó GitHub Packages ni token. Armó un feed local con `Demo/scripts/paquetes.sh` desde `v0.1.3`, instaló la plantilla desde ese `.nupkg` y, en el `nuget.config` de la app, habilitó las dos líneas comentadas del feed `local` y quitó la fuente `uicascaron` y sus credenciales, que es lo que el propio archivo indica para probar sin publicar (el archivo resultante está en §6). Antes de correr se borraron las carpetas `uicascaron.*/0.1.3` de la caché de NuGet usada. El paso 1 y el `dotnet new install` del paso 2, tal como los escribe el lector, con token, quedan **SIN VERIFICAR** en esta corrida.
- **Dónde corre .NET:** en la corrida, `dotnet new` y `scripts/guion.sh` corrieron dentro de la imagen, con `FC_CONTENEDOR=env`. El lector corre `dotnet new` con el .NET de su máquina y `scripts/guion.sh` sin esa variable: el guion abre el contenedor con `scripts/contenedor.sh`. Ese camino, que monta la app en `/work`, no se corrió acá: los mensajes muestran `/app/guia-movil/…` en lugar de `/work/…`.
- **La imagen:** ya estaba construida con la misma huella; su construcción la primera vez no se corrió: SIN VERIFICAR en esta corrida.
- **`definicion v1`:** el ejercicio del framework la corre entre `publicar v1` y `firmar`. La app de la plantilla no trae definiciones (`definiciones/` sólo tiene `.gitkeep`), así que la orden falla (§5, H2) y el lector no la corre. Por eso el índice dice `"definiciones": []` y `verificar`, «0 definición(es)», donde la corrida del framework daba 1.
- **El paso 5:** no está en el ejercicio del framework. Python corrió dentro de la imagen; en la máquina del lector hace falta Python 3. La copia del zip original quedó en una carpeta de registros, no en la de la app.
- **Las órdenes de más:** la corrida llamó a `claves` una segunda vez, sin `--forzar`, para ver que no regenera, y a `definicion v1`. El lector no las necesita.

## 5. Hallazgos (para UICascaron)

- **H1. La app de la plantilla 0.1.3 trae sus guiones sin permiso de ejecución.** Recién creada, `ls -l scripts` da `-rw-r--r--` para `contenedor.sh`, `guion.sh` e `imagen.sh`, y la primera orden del README de la app, `scripts/guion.sh …`, responde `Permission denied` (salida 126). El permiso ya falta en el paquete: dentro de `UICascaron.Templates.0.1.3.nupkg` armado con `paquetes.sh`, las tres entradas `content/uicascaron-app/scripts/*.sh` tienen modo `100644`, aunque `Demo/scripts/plantilla.sh` hace `chmod +x` antes de empaquetar (L65). Arreglo del lector: `chmod +x` de los tres, o `bash scripts/guion.sh …`. Que el paquete publicado en GitHub Packages tenga el mismo modo no se midió: SIN VERIFICAR.
- **H2. `definicion v1` en la app de la plantilla termina con una excepción.** Sin `definiciones/formulario/v1.json`, `UICascaron.Tools` corta con `Unhandled exception. System.IO.DirectoryNotFoundException` y su traza (salida 134), en lugar de un mensaje del guion. El ejercicio 6 de la guía del framework incluye esa orden; en una app propia no aplica hasta que la app tenga su definición.
- **H3. La app generada no trae `.gitignore`.** `ls -A` de la carpeta no lo muestra, y `claves` dice que la privada «NO se versiona». Si el lector hace `git init` y `git add .`, nada lo impide: no se probó, es una lectura de la carpeta.

## 6. Salida completa

La salida del guion de la corrida, entera y sin recortes, salvo el paso de los paquetes, que muestra sólo los cuatro `.nupkg` que deja. Cada orden va con su código de salida (`[rc=…]`), y cada bloque cierra con una línea `#####` que marca el paso. Las horas son UTC. La firma y la clave pública son de esta corrida; la privada no se muestra.

```text
$ date -u
2026-12-09 18:05:23 UTC
$ dotnet --version
10.0.400
$ openssl version
OpenSSL 3.0.13 30 Jan 2024 (Library: OpenSSL 3.0.13 30 Jan 2024)

##### VERSIONES: leídas
$ scripts/paquetes.sh salida/feed
UICascaron.Content.Kit.0.1.3.nupkg
UICascaron.Core.0.1.3.nupkg
UICascaron.Templates.0.1.3.nupkg
UICascaron.Tools.0.1.3.nupkg

##### PAQUETES: feed local armado desde v0.1.3
$ dotnet new install UICascaron.Templates.0.1.3.nupkg
UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

##### PLANTILLA: instalada
$ dotnet new uicascaron-app -n guia-movil
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.


--- nuget.config (feed local, sin GitHub Packages)
<configuration>
  <packageSources>
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="local" value="feed-local" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
    <packageSource key="local"><package pattern="UICascaron.*" /></packageSource>
  </packageSourceMapping>
</configuration>
$ cat versionado/contenido.json versionado/puente.json
{
  "version": "1.0.0",
  "nota": "P7: SemVer 2.0.0 del paquete de contenido, sin pre-release en ningún canal. El empaquetador le agrega +<commit>. La madurez la da el canal, no un sufijo."
}
{
  "version": "1.4.0",
  "nota": "P7: SemVer 2.0.0 del puente. El mayor es la identidad del contrato (tabla de métodos + catálogo + transporte). Debe coincidir con ContratoDelPuente.Version y con src/UICascaron.Core/Contracts/contrato.json; la instantánea de la compuerta lo comprueba (P3)."
}
$ ls definiciones claves
claves:
.gitkeep

definiciones:
.gitkeep

##### NUEVA: app guia-movil creada con dotnet new uicascaron-app (0.1.3), feed local
$ ls -l scripts
total 52
-rw-r--r-- 1 ubuntu ubuntu  2509 dic  9 18:05 contenedor.sh
-rw-r--r-- 1 ubuntu ubuntu 41813 dic  9 18:05 guion.sh
-rw-r--r-- 1 ubuntu ubuntu   853 dic  9 18:05 imagen.sh
$ scripts/guion.sh limpiar
/dentro.sh: line 5: scripts/guion.sh: Permission denied
[rc=126]

##### PERMISOS: los guiones de la app llegan sin permiso de ejecución
$ chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh
[rc=0]
$ ls -l scripts
total 52
-rwxr-xr-x 1 ubuntu ubuntu  2509 dic  9 18:05 contenedor.sh
-rwxr-xr-x 1 ubuntu ubuntu 41813 dic  9 18:05 guion.sh
-rwxr-xr-x 1 ubuntu ubuntu   853 dic  9 18:05 imagen.sh
$ scripts/guion.sh limpiar
[rc=0]

##### LIMPIAR: salida/, bin/ y obj/ borrados
$ scripts/guion.sh claves --forzar
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEiCV2tOgO+s2vBtdRQW8Dnrq4MfSamGp3YunnVpX6D0hU2lt8OWIQoG1+91oSmCabED2f7zDirlTg8mV9n6skUQ==
  huella sha256 del SPKI:   49ad1896cbcf4c43d43a5d1ac71570acd49c1ec24082a8b15a5f62aeffeb4041
[rc=0]
$ ls -l claves
total 8
-rw------- 1 ubuntu ubuntu 241 dic  9 18:05 privada-demo.pem
-rw-r--r-- 1 ubuntu ubuntu 178 dic  9 18:05 publica-demo.pem
$ cat claves/publica-demo.pem
-----BEGIN PUBLIC KEY-----
MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEiCV2tOgO+s2vBtdRQW8Dnrq4MfSa
mGp3YunnVpX6D0hU2lt8OWIQoG1+91oSmCabED2f7zDirlTg8mV9n6skUQ==
-----END PUBLIC KEY-----
$ openssl pkey -pubin -in claves/publica-demo.pem -noout -text | head -2
Public-Key: (256 bit)
pub:
$ grep -n privada .gitignore
grep: .gitignore: No such file or directory

##### CLAVES: par ECDSA P-256 generado
$ scripts/guion.sh claves
claves: ya existe claves/privada-demo.pem; no se regenera (usá --forzar y recompilá el cascarón).
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEiCV2tOgO+s2vBtdRQW8Dnrq4MfSamGp3YunnVpX6D0hU2lt8OWIQoG1+91oSmCabED2f7zDirlTg8mV9n6skUQ==
  huella sha256 del SPKI:   49ad1896cbcf4c43d43a5d1ac71570acd49c1ec24082a8b15a5f62aeffeb4041
[rc=0]

##### CLAVES2: segunda vez, sin --forzar
$ scripts/guion.sh publicar v1

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /app/guia-movil/src/guia-movil.Content/guia-movil.Content.csproj (en 918 ms).
  guia-movil.Content -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/guia-movil.Content.dll
  guia-movil.Content (Blazor output) -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  guia-movil.Content -> /app/guia-movil/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 49 (9844801 B sin comprimir), zip: 3804926 B
  sha256: eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
[rc=0]

##### PUBLICAR: contenido v1 empaquetado
$ scripts/guion.sh definicion v1

== definicion v1: formulario (P13)
Unhandled exception. System.IO.DirectoryNotFoundException: Could not find a part of the path '/app/guia-movil/definiciones/formulario/v1.json'.
   at Interop.ThrowExceptionForIoErrno(ErrorInfo errorInfo, String path, Boolean isDirError)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String path, OpenFlags flags, Int32 mode, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String fullPath, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize, UnixFileMode openPermissions, Int64& fileLength, UnixFileMode& filePermissions, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at System.IO.File.OpenHandle(String path, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize)
   at System.IO.File.ReadAllBytes(String path)
   at UICascaron.Tools.PublicadorDeDefiniciones.Publicar(Argumentos a) in /work/tools/UICascaron.Tools/PublicadorDeDefiniciones.cs:line 32
   at Program.<Main>$(String[] args) in /work/tools/UICascaron.Tools/Program.cs:line 15
[rc=134]

##### DEFINICION: intento con la app de la plantilla
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-09 18:05Z · expires 2027-01-08 18:05Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
[rc=0]
$ ls -l salida/canal/dev/puente-1 salida/canal/dev/puente-1/paquetes
salida/canal/dev/puente-1:
total 20
-rw-r--r-- 1 ubuntu ubuntu  488 dic  9 18:05 bitacora.jsonl
-rw-r--r-- 1 ubuntu ubuntu   75 dic  9 18:05 estado-de-publicacion.json
-rw-r--r-- 1 ubuntu ubuntu  521 dic  9 18:05 indice.json
-rw-r--r-- 1 ubuntu ubuntu  154 dic  9 18:05 indice.json.sig
drwxr-xr-x 2 ubuntu ubuntu 4096 dic  9 18:05 paquetes

salida/canal/dev/puente-1/paquetes:
total 3716
-rw-r--r-- 1 ubuntu ubuntu 3804926 dic  9 18:05 contenido-1.0.0.zip
$ cat salida/canal/dev/puente-1/indice.json
{
  "formato": 1,
  "canal": "dev",
  "puenteMayor": 1,
  "keyId": "demo-2026",
  "emitido": "2026-12-09T18:05:46+00:00",
  "expires": "2027-01-08T18:05:46+00:00",
  "entradas": {
    "contenido": [
      {
        "version": "1.0.0+local",
        "ruta": "paquetes/contenido-1.0.0.zip",
        "size": 3804926,
        "sha256": "eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee",
        "mandatory": false
      }
    ],
    "definiciones": []
  },
  "retiradas": [],
  "definicionesRetiradas": []
}

$ cat salida/canal/dev/puente-1/indice.json.sig
{
  "keyId": "demo-2026",
  "algoritmo": "ES256",
  "firma": "WXekLjKRaPxc4GIMhit3fIBUS/ZfVqfbv4gJQwxmX4C198QR/08qo+9/HmFm15bkZeYYq67OaNiaHSj4lPOomg=="
}

$ sha256sum salida/canal/dev/puente-1/paquetes/*.zip
eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee  salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
$ stat -c '%s %n' salida/canal/dev/puente-1/paquetes/*.zip
3804926 salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip

##### FIRMAR: índice firmado
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
[rc=0]

##### VERIFICAR1: verde
$ scripts/guion.sh firma-invalida
firma-invalida: salida/canal/dev/puente-1/indice.json alterado (expires + 1 año) y la firma de al lado quedó como estaba.
  El teléfono tiene que rechazarlo (FirmaInvalida) y seguir con lo instalado. Para volver: «firmar».
[rc=0]
$ diff indice.json (antes) indice.json (después)
7c7
<   "expires": "2027-01-08T18:05:46+00:00",
---
>   "expires": "2028-01-08T18:05:46+00:00",
$ cmp indice.json.sig (antes) indice.json.sig (después)
la firma no cambió

##### FIRMA_INVALIDA: índice alterado sin volver a firmar
$ scripts/guion.sh verificar
verificar: RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json
[rc=1]

##### VERIFICAR2: rojo esperado
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-09 18:05Z · expires 2027-01-08 18:05Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
[rc=0]
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
[rc=0]

##### VERIFICAR3: verde otra vez
$ python3: invierte el byte del medio de salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip (mismo tamaño)
byte 1902463 de 3804926 invertido
$ sha256sum salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
e2b087172c01bae78a15f5218d8eace16ee420575f718043dcc386f0e2980dc5  salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
$ scripts/guion.sh verificar
verificar: RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip
[rc=1]

##### VERIFICAR4: rojo esperado (paquete alterado)
$ (se repone el zip original)
eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee  salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
[rc=0]

##### FIN: salida 0
```

## 7. Con la 0.2.0: sin `chmod` y con el canal del puente 2

### 7.1 Qué se corrió

Los pasos 2 a 5 de §3 en una app nueva, `guia-movil`, hecha con la plantilla 0.2.0 de UICascaron (etiqueta `v0.2.0`, `252f9ca`), sin el `chmod` del paso 2 y con `scripts/guion.sh` llamado desde la máquina, que abre el contenedor con `scripts/contenedor.sh` (en §6 corrió dentro de la imagen, con `FC_CONTENEDOR=env`).

- **Paquetes:** los cinco 0.2.0 en un feed local armado con `Demo/scripts/paquetes.sh`, sin token (como §4). La herramienta que firma y verifica es `UICascaron.Tools` 0.2.0.
- **Imagen:** `fc-demo-build:f327f6144f9b`, la de §1: la receta de `v0.2.0` da la misma huella. Dentro, SDK 10.0.400.
- **App:** contenido 1.0.0, puente 2.0.0: el canal pasa de `dev/puente-1` a `dev/puente-2`.
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-18, de 16:04:26 a 16:04:45 UTC. Las claves se generaron para esta corrida.

### 7.2 Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| La app | `dotnet new uicascaron-app -n guia-movil`; `ls -l scripts/` | Los tres guiones con `-rwxr-xr-x` | 0 |
| 1. Las claves | `limpiar`, `claves --forzar` | Par ECDSA P-256, `keyId` `demo-2026` | 0 |
| 2. Publicar v1 | `publicar v1` | `salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip`, 53 archivos, 3.863.930 B, `sha256: 7041220d…9c8c` | 0 |
| 3 y 4. Firmar y verificar | `firmar`, `verificar` | «OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-17…» | 0 |
| 5 y 6. Romper la firma | `firma-invalida`, `verificar` | «RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json» | **1** |
| 7. Volver a firmar | `firmar`, `verificar` | «OK» | 0 |
| 8. Romper el paquete | un byte invertido y `verificar` | El hash pasa de `7041220d…` a `2246f288…`: «RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip» | **1** |
| 9. Reponer el paquete | copia del zip y `verificar` | «OK» | 0 |

Los dos rojos son los de §2, con el mismo texto. Cambia la carpeta del canal, que sigue al MAYOR del puente.

### 7.3 Las órdenes, como las corre el lector

Las de §3 con tres cambios: `UICascaron.Templates::0.2.0` en el paso 2, sin la línea del `chmod`, y la carpeta del canal en el paso 5:

```bash
dotnet new install UICascaron.Templates::0.2.0
dotnet new uicascaron-app -n guia-movil
cd guia-movil
ls -l scripts/                        # los tres con x: dotnet new ya dio el permiso
# pasos 3 y 4 de §3, sin cambios
Z=salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
# paso 5 de §3, sin cambios
```

Sin `dotnet` en la máquina, las dos primeras órdenes van por el `contenedor.sh` del framework, como en EJ-N13.1, §11.3.

### 7.4 El rodeo que la 0.2.0 quita

| Rodeo de §3 | Evidencia con la 0.2.0 |
| --- | --- |
| `chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh` (H1) | `ls -l scripts/` de la app recién creada da `-rwxr-xr-x` en los tres, y `scripts/guion.sh limpiar`, la primera llamada, sale con 0 (§7.6) |

### 7.5 Diferencias entre la corrida y las órdenes del lector

- **Los paquetes y el `nuget.config`,** como en §4: feed local, sin token. `dotnet new install` y `dotnet new` corrieron por `contenedor.sh` del framework, con la app montada en `/app`.
- **`guion.sh` corrió desde la máquina:** los mensajes muestran `/work/…`, que es la app montada por `contenedor.sh`.
- **De `claves --forzar`** no se copia la línea del SPKI; **de `publicar v1`**, sólo las líneas del guion y las rutas de salida, no las de `dotnet publish`. `firmar` después de `firma-invalida` corrió con la salida descartada.
- **La copia del zip original** quedó fuera de la app, y Python corrió en la máquina.

### 7.6 Salida completa

```text
##### nueva: dotnet new uicascaron-app -n guia-movil · 2026-12-18T16:04:26Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### ls -l scripts/ · 2026-12-18T16:04:28Z
total 60
-rwxr-xr-x contenedor.sh
-rwxr-xr-x guion.sh
-rwxr-xr-x imagen.sh
##### 3. limpiar · 2026-12-18T16:04:28Z
rc=0
##### 3. claves --forzar · 2026-12-18T16:04:28Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
rc=0
##### 3. publicar v1 · 2026-12-18T16:04:29Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  guia-movil.Content -> /work/src/guia-movil.Content/bin/Release/net10.0/guia-movil.Content.dll
  guia-movil.Content (Blazor output) -> /work/src/guia-movil.Content/bin/Release/net10.0/wwwroot
  guia-movil.Content -> /work/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 53 (9979084 B sin comprimir), zip: 3863930 B
  sha256: 7041220df2b6339c8a925b3a0cf0258f2d85ddbc3f6b8107e3906b2c39509c8c
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
rc=0
##### 3. firmar · 2026-12-18T16:04:37Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-18 16:04Z · expires 2027-01-17 16:04Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 3. verificar · 2026-12-18T16:04:38Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-17, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 4. firma-invalida · 2026-12-18T16:04:39Z
firma-invalida: salida/canal/dev/puente-2/indice.json alterado (expires + 1 año) y la firma de al lado quedó como estaba.
  El teléfono tiene que rechazarlo (FirmaInvalida) y seguir con lo instalado. Para volver: «firmar».
rc=0
##### 4. verificar (rojo esperado) · 2026-12-18T16:04:40Z
verificar: RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json
rc=1
##### 4. firmar · 2026-12-18T16:04:41Z
rc=0
##### 4. verificar · 2026-12-18T16:04:42Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-17, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 5. romper el paquete · 2026-12-18T16:04:43Z
7041220df2b6339c
byte 1931965 de 3863930 invertido
2246f2885599562d
##### 5. verificar (rojo esperado) · 2026-12-18T16:04:43Z
verificar: RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip
rc=1
##### 5. verificar · 2026-12-18T16:04:44Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-17, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### fin · 2026-12-18T16:04:45Z
```

## 8. Corrida con UICascaron 0.5.0: los mismos rojos (2026-12-19)

### 8.1 Qué se corrió

Las órdenes de §7.3 en una app nueva, `guia-movil`, hecha con la plantilla 0.5.0 (etiqueta `v0.5.0`, `e91bd96`), con `scripts/guion.sh` desde la máquina.

- **Paquetes:** los cinco 0.5.0 en un feed local armado con `Demo/scripts/paquetes.sh`, sin token. Firma y verifica `UICascaron.Tools` 0.5.0.
- **Imagen:** `fc-demo-build:f327f6144f9b`: la receta de `v0.5.0` da la misma huella. Dentro, SDK 10.0.400.
- **App:** contenido 1.0.0, puente 2.2.0: el canal sigue en `dev/puente-2`. **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 12:21:15 a 12:22:41 UTC. Las claves se generaron para esta corrida.

### 8.2 Resultado, paso por paso

| Paso | Qué pasa | Salida |
| --- | --- | --- |
| La app y `ls -l scripts/` | Los tres guiones con `-rwxr-xr-x` | 0 |
| 1 a 4. Claves, publicar, firmar y verificar | 54 archivos (53 con la 0.2.0), zip de 3.891.516 B, `sha256: 3aeaa7e4…03cf`; sin el aviso P12; «OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18…» | 0 |
| 5 y 6. Romper la firma | «RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json» | **1** |
| 7. Volver a firmar | «OK» | 0 |
| 8. Romper el paquete | `3aeaa7e4…` → `54306aef…`: «RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip» | **1** |
| 9. Reponer el paquete | «OK» | 0 |

Los dos rojos dan el mismo texto que en §7. Cambian el tamaño del paquete y el número de archivos (uno más), y ya no sale el aviso P12 de `camera.capture`. Casi todas las llamadas a `guion.sh` tardaron de 4 a 8 s (con la 0.2.0, de 1 a 2 s); la causa no se midió.

### 8.3 Las órdenes, como las corre el lector

Las de §7.3, con `UICascaron.Templates@0.5.0` en la primera línea. La carpeta del canal sigue siendo `dev/puente-2`.

### 8.4 Diferencias entre la corrida y las órdenes del lector

Las de §7.5, sin cambios. De `claves --forzar` no se copia la línea del SPKI; de `publicar v1`, sólo las líneas del guion y las rutas de salida.

### 8.5 Salida completa

```text
##### nueva: dotnet new uicascaron-app -n guia-movil · 2026-12-19T12:21:15Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### ls -l scripts/ · 2026-12-19T12:21:32Z
total 64
-rwxr-xr-x contenedor.sh
-rwxr-xr-x guion.sh
-rwxr-xr-x imagen.sh
##### 3. limpiar · 2026-12-19T12:21:32Z
rc=0
##### 3. claves --forzar · 2026-12-19T12:21:32Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  huella sha256 del SPKI:   d6736a657f151203462447582cbc55ac9fe97b8b9c823366f13987c63c7d5055
rc=0
##### 3. publicar v1 · 2026-12-19T12:21:40Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 54 (10053890 B sin comprimir), zip: 3891516 B
  sha256: 3aeaa7e492ec5cd8379ecf481e29d626cca2f50ec5d84e075d7423040ce203cf
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
rc=0
##### 3. firmar · 2026-12-19T12:21:57Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-19 12:22Z · expires 2027-01-18 12:22Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 3. verificar · 2026-12-19T12:22:02Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 4. firma-invalida · 2026-12-19T12:22:10Z
firma-invalida: salida/canal/dev/puente-2/indice.json alterado (expires + 1 año) y la firma de al lado quedó como estaba.
  El teléfono tiene que rechazarlo (FirmaInvalida) y seguir con lo instalado. Para volver: «firmar».
rc=0
##### 4. verificar (rojo esperado) · 2026-12-19T12:22:17Z
verificar: RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json
rc=1
##### 4. firmar · 2026-12-19T12:22:22Z
rc=0
##### 4. verificar · 2026-12-19T12:22:27Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 5. romper el paquete · 2026-12-19T12:22:32Z
3aeaa7e492ec5cd8
byte 1945758 de 3891516 invertido
54306aefbabfa325
##### 5. verificar (rojo esperado) · 2026-12-19T12:22:32Z
verificar: RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip
rc=1
##### 5. verificar · 2026-12-19T12:22:36Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### fin · 2026-12-19T12:22:41Z
```
