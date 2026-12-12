# EJ-N1.2 · Salida

## Qué se corrió

- **Qué:** `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI/` del repositorio público `hdcm-dev/Lab-Documentos`, en la revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (último commit que toca la carpeta: `203ebd7`, 2026-09-20). Sin cambios locales en esa carpeta.
- **Fecha:** 2026-12-09, de 06:23:46 a 06:23:57 (hora de Argentina; 09:23:46 a 09:23:57 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403. La carpeta no trae `global.json` y ninguna carpeta de arriba lo trae.
- **Cómo se abre el contenedor** (desde la raíz de un clon del repo, en esa revisión; el clon se monta en sólo lectura y la carpeta se copia a `/tmp` para compilar):

```bash
docker run --rm -it -v "$PWD":/lab:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de `Paso2` (`Microsoft.Extensions.DependencyInjection` 10.0.12, fijado en `Paso2.csproj`).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `Paso0`: la regla crea su detalle con `new` | 0 | `Mate;3500` |
| 2 | `Paso1`: `Program.cs` arma las piezas a mano (línea 1); la prueba en memoria (línea 4) no escribe en el archivo | 0 | `Mate;3500` |
| 3 | `Paso2`: `ServiceCollection`, `AddSingleton<IAlmacenDeProductos, ArchivoDeTexto>()` y `AddTransient<AltaDeProducto>()`; `GetRequiredService` hace los `new` | 0 | `Mate;3500` |
| 4 | **Falla provocada:** `Paso2` sin la línea 4 (el registro de la interfaz) | **134** | `Unhandled exception. System.InvalidOperationException: Unable to resolve service for type 'IAlmacenDeProductos' while attempting to activate 'AltaDeProducto'.` |

## Lo que sirve a quien escribe

- **Los tres pasos guardan y muestran lo mismo** (`Mate;3500`): lo que cambia es quién crea los objetos.
- **Sin host, el error es en tiempo de ejecución:** `BuildServiceProvider()` sin opciones no valida nada; la falla sale en `GetRequiredService`, cuando el programa pide el servicio. Con `WebApplication.CreateBuilder` en Development, el mismo error sale antes, en `builder.Build()` (EJ-N1.22, falla 1).
- **La frase del error** es la misma que la del host: «Unable to resolve service for type … while attempting to activate …».

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T09:23:46+00:00

### 0. Herramientas
$ dotnet --version
10.0.403
[rc=0]
$ cp -r /lab/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI /tmp/Conceptos-DI && ls /tmp/Conceptos-DI
Paso0
Paso1
Paso2
[rc=0]

### 1. Paso0
$ cat -n Paso0/Program.cs
     1	var alta = new AltaDeProducto();
     2	alta.Ejecutar("Mate", 3500m);
     3	Console.WriteLine(File.ReadAllText("productos.txt"));
     4	
     5	// Adentro: la regla del negocio.
     6	class AltaDeProducto
     7	{
     8	    public void Ejecutar(string nombre, decimal precio)
     9	    {
    10	        if (precio <= 0)
    11	            throw new InvalidOperationException("El precio debe ser mayor a cero.");
    12	
    13	        var archivo = new ArchivoDeTexto();   // la regla nombra un detalle de afuera
    14	        archivo.Guardar(nombre, precio);
    15	    }
    16	}
    17	
    18	// Afuera: un detalle técnico.
    19	class ArchivoDeTexto
    20	{
    21	    public void Guardar(string nombre, decimal precio) =>
    22	        File.AppendAllText("productos.txt", $"{nombre};{precio}\n");
    23	}
[rc=0]
$ cd Paso0 && dotnet run
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Mate;3500

[rc=0]

### 2. Paso1
$ cat -n Paso1/Program.cs
     1	var alta = new AltaDeProducto(new ArchivoDeTexto());   // composition root: el único que conoce las dos piezas
     2	alta.Ejecutar("Mate", 3500m);
     3	
     4	var prueba = new AltaDeProducto(new AlmacenEnMemoria()); // en una prueba: sin disco
     5	prueba.Ejecutar("Yerba", 4200m);
     6	Console.WriteLine(File.ReadAllText("productos.txt"));
     7	
     8	// Adentro: la regla y la interfaz que declara lo que la regla necesita.
     9	interface IAlmacenDeProductos
    10	{
    11	    void Guardar(string nombre, decimal precio);
    12	}
    13	
    14	class AltaDeProducto
    15	{
    16	    private readonly IAlmacenDeProductos _almacen;
    17	
    18	    public AltaDeProducto(IAlmacenDeProductos almacen) => _almacen = almacen;
    19	
    20	    public void Ejecutar(string nombre, decimal precio)
    21	    {
    22	        if (precio <= 0)
    23	            throw new InvalidOperationException("El precio debe ser mayor a cero.");
    24	
    25	        _almacen.Guardar(nombre, precio);   // llama hacia afuera sin nombrar nada de afuera
    26	    }
    27	}
    28	
    29	// Afuera: implementa la interfaz de adentro.
    30	class ArchivoDeTexto : IAlmacenDeProductos
    31	{
    32	    public void Guardar(string nombre, decimal precio) =>
    33	        File.AppendAllText("productos.txt", $"{nombre};{precio}\n");
    34	}
    35	
    36	class AlmacenEnMemoria : IAlmacenDeProductos
    37	{
    38	    public List<string> Guardados { get; } = new();
    39	    public void Guardar(string nombre, decimal precio) => Guardados.Add(nombre);
    40	}
[rc=0]
$ cd Paso1 && dotnet run
Mate;3500

[rc=0]

### 3. Paso2
$ cat -n Paso2/Program.cs
     1	using Microsoft.Extensions.DependencyInjection;
     2	
     3	var services = new ServiceCollection();
     4	services.AddSingleton<IAlmacenDeProductos, ArchivoDeTexto>();   // «cuando pidan la interfaz, entregá esto»
     5	services.AddTransient<AltaDeProducto>();
     6	
     7	using var provider = services.BuildServiceProvider();
     8	var alta = provider.GetRequiredService<AltaDeProducto>();       // el contenedor hace los new
     9	alta.Ejecutar("Mate", 3500m);
    10	Console.WriteLine(File.ReadAllText("productos.txt"));
    11	
    12	interface IAlmacenDeProductos
    13	{
    14	    void Guardar(string nombre, decimal precio);
    15	}
    16	
    17	class AltaDeProducto
    18	{
    19	    private readonly IAlmacenDeProductos _almacen;
    20	    public AltaDeProducto(IAlmacenDeProductos almacen) => _almacen = almacen;
    21	    public void Ejecutar(string nombre, decimal precio)
    22	    {
    23	        if (precio <= 0)
    24	            throw new InvalidOperationException("El precio debe ser mayor a cero.");
    25	        _almacen.Guardar(nombre, precio);
    26	    }
    27	}
    28	
    29	class ArchivoDeTexto : IAlmacenDeProductos
    30	{
    31	    public void Guardar(string nombre, decimal precio) =>
    32	        File.AppendAllText("productos.txt", $"{nombre};{precio}\n");
    33	}
[rc=0]
$ cd Paso2 && dotnet run
Mate;3500

[rc=0]

### 4. Paso2, falla provocada: se quita el registro de IAlmacenDeProductos (línea 4)
$ sed -i '4s|^|// |' Paso2/Program.cs && sed -n 3,6p Paso2/Program.cs
var services = new ServiceCollection();
// services.AddSingleton<IAlmacenDeProductos, ArchivoDeTexto>();   // «cuando pidan la interfaz, entregá esto»
services.AddTransient<AltaDeProducto>();

[rc=0]
$ cd Paso2 && rm -f productos.txt && dotnet run
Unhandled exception. System.InvalidOperationException: Unable to resolve service for type 'IAlmacenDeProductos' while attempting to activate 'AltaDeProducto'.
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateArgumentCallSites(ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain, ParameterInfo[] parameters, Boolean throwIfCallSiteNotFound)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateConstructorCallSite(ResultCache lifetime, ServiceIdentifier serviceIdentifier, Type implementationType, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceDescriptor descriptor, ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain, Int32 slot)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.TryCreateExact(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.CreateCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteFactory.GetCallSite(ServiceIdentifier serviceIdentifier, CallSiteChain callSiteChain)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.CreateServiceAccessor(ServiceIdentifier serviceIdentifier)
   at System.Collections.Concurrent.ConcurrentDictionary`2.GetOrAdd(TKey key, Func`2 valueFactory)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(ServiceIdentifier serviceIdentifier, ServiceProviderEngineScope serviceProviderEngineScope)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.GetService(Type serviceType)
   at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService(IServiceProvider provider, Type serviceType)
   at Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService[T](IServiceProvider provider)
   at Program.<Main>$(String[] args) in /tmp/Conceptos-DI/Paso2/Program.cs:line 8
[rc=134]

2026-12-09T09:23:57+00:00
```
