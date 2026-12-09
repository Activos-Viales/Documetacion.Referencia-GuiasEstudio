# EJ-N3.14 · Los secretos fuera del repositorio

**Qué demuestra.** Dónde viven la contraseña de la base y la clave del primer administrador para que no queden en el repositorio. En desarrollo, en Secret Manager (`dotnet user-secrets`), que las guarda en la carpeta del usuario, fuera del proyecto. En un contenedor o en el servidor, en variables de entorno. El código no sabe de dónde vienen: lee la configuración. Si la cadena de conexión no llegó por ningún lado, la API no arranca y dice dónde va. Una prueba revisa que ningún `appsettings*.json` de `src/` tenga un secreto: es lo que vería quien clona el repositorio en otra computadora.

**Temas.** T-N3.5.1 (qué es un secreto), T-N3.5.2 (variables de entorno y Secret Manager) y T-N3.5.3 (opciones tipadas, con la cadena de conexión), del capítulo de U-N3.5.

**Es EJ-N3.9 más los secretos fuera del repositorio.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.9 (el ingreso al panel) a la que se suma:

| Se suma | Dónde |
| --- | --- |
| el `UserSecretsId` de la API, que escribió `dotnet user-secrets init`: es el nombre de la carpeta donde Secret Manager guarda sus valores | `src/EJ-N3.14.Tramos.WebAPI/EJ-N3.14.Tramos.WebAPI.csproj` |
| la cadena de conexión como clase de opciones, con el mensaje que dice dónde va | `src/EJ-N3.14.Tramos.WebAPI/Configuracion/OpcionesDeLaBase.cs` |
| la validación al arrancar (`ValidateDataAnnotations` y `ValidateOnStart`) | `src/EJ-N3.14.Tramos.WebAPI/Program.cs` |
| las pruebas de los secretos: sin la cadena, la API no arranca; ningún `appsettings*.json` de `src/` tiene un secreto | `tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/` |
| la API de las pruebas que no abren la base, con una cadena que no apunta a ninguna (sin contraseña) | `tests/EJ-N3.14.Tramos.WebAPI.Tests/ApiSinBase.cs` |

Lo demás no cambia: el dominio, el alta, la lectura, las cuentas, la cookie y el panel son los de EJ-N3.9.

**Paquetes.** Ninguno nuevo: Secret Manager, las opciones y su validación vienen con el framework de ASP.NET Core.

**Qué es secreto y qué no.**

| Valor | ¿Secreto? | Dónde vive |
| --- | --- | --- |
| `ConnectionStrings:Tramos` (lleva la contraseña de la base) | sí | Secret Manager en desarrollo; `ConnectionStrings__Tramos` en el contenedor |
| `AdministradorInicial:Clave` | sí | Secret Manager en desarrollo; `AdministradorInicial__Clave` en el contenedor |
| el contenido del directorio de claves de la sesión (quien lo tiene puede fabricar una sesión) | sí | fuera del repositorio; su ruta, `Sesion__DirectorioDeClaves`, no es secreta |
| `AdministradorInicial:Usuario`, `Api:Direccion`, los niveles de registro | no | pueden ir en `appsettings.json` |

**Precondiciones.** Las de EJ-N3.9.

**Cómo se corre** (desde esta carpeta). La contraseña de la base se inventa una vez y se guarda fuera del repositorio:

```bash
CLAVE_BASE=$(openssl rand -base64 18)        # una por máquina; no se escribe en ningún archivo del repositorio

dotnet test EJ-N3.14-Secretos-Fuera-Del-Repo.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=$CLAVE_BASE"
dotnet test EJ-N3.14-Secretos-Fuera-Del-Repo.slnx                             # todo, con base
```

**En desarrollo, con Secret Manager:**

```bash
dotnet user-secrets set "ConnectionStrings:Tramos" "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" --project src/EJ-N3.14.Tramos.WebAPI
dotnet user-secrets set "AdministradorInicial:Usuario" admin --project src/EJ-N3.14.Tramos.WebAPI
dotnet user-secrets set "AdministradorInicial:Clave" '…' --project src/EJ-N3.14.Tramos.WebAPI   # mayúscula, minúscula, dígito y un signo
dotnet user-secrets list --project src/EJ-N3.14.Tramos.WebAPI

dotnet ef database update --context TramosDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI
dotnet ef database update --context CuentasDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI

Sesion__DirectorioDeClaves=~/claves-tramos dotnet run --project src/EJ-N3.14.Tramos.WebAPI --launch-profile http
```

Los valores quedan en `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json` (en Windows, `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`), sin cifrar. Secret Manager sirve sólo en desarrollo: fuera de `Development`, la API no lo lee.

**En un contenedor o en el servidor,** con variables de entorno (el doble guion bajo reemplaza a los dos puntos):

```bash
ConnectionStrings__Tramos="Host=…;Port=5432;Database=tramos;Username=…;Password=…" \
Sesion__DirectorioDeClaves=/ruta/de/las/claves \
  dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile
```

El paso a contenedores, con su `compose.yaml`, es de la guía del entorno.

**Resultado esperado.** Todo en verde. Con los valores en Secret Manager, la API arranca en desarrollo, ingresa `admin` y responde 200 con la cookie. Dos fallas provocadas: con una cadena de conexión en `appsettings.Development.json`, la prueba de la configuración versionada se pone en rojo y nombra la clave; la misma API fuera de desarrollo (o en otra computadora, sin Secret Manager) no arranca y dice dónde va la cadena. Todo, con la salida, en `SALIDA.md`.

**Lo que sigue.** Los niveles 1 y 2 como políticas (EJ-N3.11) parten de EJ-N3.9; el autor sin suplantación (EJ-N3.15), de EJ-N3.11.
