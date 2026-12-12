# EJ-N1.21 · El arranque del alta de un tramo, en tres versiones

**Qué demuestra.** La misma aplicación (el alta y la consulta de tramos, en memoria) arrancada de tres maneras, con la misma salida:

| Versión | Carpeta | Quién crea los objetos del alta |
| --- | --- | --- |
| 1 · a mano y sin contenedor | `src/EJ-N1.21.V1.AMano/` | `Program.cs`, con `new` |
| 2 · con registros sueltos | `src/EJ-N1.21.V2.RegistrosSueltos/` | el contenedor de servicios: `Program.cs` registra cada clase con `AddSingleton` o `AddScoped` |
| 3 · por capa | `src/EJ-N1.21.V3.Tramos.*/` | el contenedor; cada proyecto registra lo suyo (`AddApplication`, `AddInfrastructure`) y `Program.cs` sólo los compone |

Entre la versión 1 y la 2 sólo cambia `Program.cs`: `Tramos.cs` es el mismo archivo. La versión 3 reparte esas clases en cuatro proyectos (Domain, Application, Infrastructure y WebAPI) y el alta pide interfaces en vez de clases.

**Temas.** Versiones 1 y 2: T-N1.10.1, T-N1.10.2, T-N1.10.3, T-N1.10.5, T-N1.10.6 y T-N1.10.8 (capítulo 4, núcleo de U-N1.10). Versión 3: T-N1.10.4 (capítulo 7, cierre de U-N1.10).

**Datos.** Los de la historia HC-2 del caso de estudio: las rutas `RN9999`, `RN9998` y `RH0001` existen (vienen de `appsettings.json`); el alta de `RN99990040`, pavimentado, del km 20 al 31,5, se acepta; el mismo código otra vez, un tramo de la ruta `RN1234` y uno con la progresiva de destino igual a la de origen se rechazan con 422. Las reglas son una versión reducida de las del alta de la cadena (EJ-N1.13): acá importa el arranque, no el dominio. ILUSTRATIVOS.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, `curl` y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo (la versión 3 usa `Microsoft.Extensions.DependencyInjection.Abstractions`).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet build EJ-N1.21-Arranque-Tres-Versiones.slnx
cd src/EJ-N1.21.V1.AMano && dotnet run --no-build --urls http://localhost:5000
# en otra terminal, desde esta carpeta:
./pedidos.sh
```

Se baja con Ctrl+C y se repite con `src/EJ-N1.21.V2.RegistrosSueltos` y con `src/EJ-N1.21.V3.Tramos.WebAPI`.

**Resultado esperado.** Las tres versiones responden lo mismo a los seis pedidos de `pedidos.sh` (dos consultas y cuatro altas: 201 y tres 422). La salida capturada, la comparación con `diff` y la ruta sumada por una variable de entorno están en `SALIDA.md`.
