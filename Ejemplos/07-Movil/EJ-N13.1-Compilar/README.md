# EJ-N13.1 · Compilar sin instalar nada: la app de la plantilla, en un contenedor

**Qué muestra.** Una app nueva hecha con la plantilla de UICascaron (`dotnet new uicascaron-app -n guia-movil`, etiqueta `v0.1.3`) tiene dos proyectos que se compilan por separado: el contenido (Blazor WebAssembly, `net10.0`), que es lo que después viaja por el canal, y el contenedor nativo (.NET MAUI, `net10.0-android`), que es lo que se instala por tienda. Los dos compilan dentro del contenedor de compilación del framework, sin instalar en la máquina ni el workload de Android ni el JDK: «Compilación correcta», 0 advertencias y 0 errores en cada uno. Es un ejemplo E\*: se adapta del ejercicio 1 de `Developer-Guide.md` del framework («Compilar sin instalar nada», que compila la demo del repositorio) a una app propia, y no copia su código.

**Qué hay en esta carpeta.**
- `SALIDA.md`: las órdenes, la salida completa, las versiones (imagen, SDK, workload, JDK, plantilla) y las diferencias entre la corrida y las órdenes del lector. Además, en §7, la comparación de `MauiProgram.cs` y `AndroidManifest.xml` de la app con los del framework y la línea `RunAOTCompilation`; en §8, la app instalada en un emulador de Android, pasando a segundo plano y volviendo; y en §10, con la 0.1.5 (etiqueta `v0.1.5`, commit `492255b`), la versión que instala el lector, el camino desde la máquina con `contenedor.sh`, sin los rodeos de §9.

No hay `src/` ni `tests/`: la app la genera la plantilla y en este ejemplo no se escribe código a mano.

**Cómo se corre.** Con la 0.1.5, `SALIDA.md` §10.3: hacen falta Docker, `git`, el clon del framework en `v0.1.5` y un token de GitHub con `read:packages` para bajar los paquetes de UICascaron, aunque sean públicos; .NET no hace falta en tu máquina. Las órdenes de §3 son las de la corrida con la 0.1.3. La primera vez, `scripts/contenedor.sh` construye la imagen de compilación desde `contenedor/Dockerfile` y tarda varios minutos.

**Fuentes.** UICascaron, repositorio público `UICascaron-Framework/UICascaron`, etiqueta `v0.1.3` (commit `c7b7ff4`), y `v0.1.5` (`492255b`) para §10: `Developer-Guide.md` (ejercicio 1), `Demo/README.md` («Plantilla de app: `uicascaron-app`»), `wiki/Instalar-los-paquetes.md`, `Demo/scripts/contenedor.sh`, `Demo/scripts/imagen.sh` y `Demo/scripts/paquetes.sh`, y el README de la app que genera la plantilla.
