# EJ-N4.21 · Salida

La costura del mapa: un proyecto TypeScript (`mapa-tramo/`) que emite el bundle con Leaflet (`dist/mapa.js`) y la capa de interop (`dist/main.js`); una biblioteca Razor (`Tramos.Mapa`) que es su único generador y los sirve en `_content/Tramos.Mapa/`; el componente `MapaTramo`, y los dos anfitriones: el HTML, con un doble de la referencia .NET, y el panel Blazor. Todo lo de abajo salió de una corrida. El apartado 11 es una segunda corrida: el fixture con un tramo sin código y el viaje en un navegador. Lo que no se pudo correr está en el apartado 10, SIN VERIFICAR.

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:40:02 a 07:48:31 (hora de Argentina; 10:40:02 a 10:48:31 UTC, como la muestran los contenedores).
- **Dos imágenes, porque ninguna trae Node y el SDK juntos:**
  - `node:22-alpine`, fijada por digest: `node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` (creada el 2026-11-11T18:43:17Z). Trae Node v22.23.5 y npm 10.9.9.
  - `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` da 10.0.403. No trae Node.
- **Paquetes npm** (versión exacta en `package.json`, todo fijado en `package-lock.json`): `leaflet` 1.9.4; `esbuild` 0.28.2 (publicada el 2026-08-08), `typescript` 7.0.2 (2026-07-08), `bootstrap` 5.3.9 (2026-11-11), `@types/node` 22.20.7 (2026-11-25, la última de la línea 22) y `@types/leaflet` 1.9.23 (2026-11-25). Las fechas son las del registro de npm (`npm view <paquete> time`), consultado el 2026-12-09.
- **Paquetes .NET,** de `Directory.Packages.props`, sólo en las pruebas: `bunit` 2.15.2, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0. La biblioteca y el panel usan sólo el framework de ASP.NET Core.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de cada apartado se escriben adentro):

```bash
# Node: los apartados 1 a 3 y las fallas F1 (primera mitad) y F4
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh

# .NET: los apartados 4 a 7 y las fallas F1 (segunda mitad), F2 y F3
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **El orden importa:** primero Node (deja `dist/` y `build/llamada-hacia-dotnet.json`), después .NET. Con Node y el SDK en la misma máquina, `dotnet build` corre también `npm ci` y `npm run build` (apartado 5); esa forma de un solo comando no se corrió (último apartado).
- **Red:** sólo para `npm ci` y el restore de NuGet. **Volúmenes:** ninguno. **Base:** ninguna. Las rutas de la salida empiezan en `/repo` porque el repo se montó ahí.
- **Los servidores en segundo plano** (el anfitrión HTML, el panel y la app publicada) se pararon con `SIGTERM`.
- **Las fallas provocadas** cambian un archivo: el `diff` muestra el cambio, y se deshizo copiando el original de vuelta. El archivo de bloqueo lo generó una vez `npm install`, antes de todo; desde ahí, sólo `npm ci`.

## 1. El bundle: `npm ci` y `npm run build`

`npm run build` hace tres cosas: comprueba los tipos (`tsc --noEmit`), empaqueta `src/mapa.ts` con Leaflet adentro y transpila `src/main.ts` **sin** empaquetar, para que siga importando `./mapa.js`. Después, cuatro comprobaciones sobre la salida: `main.js` importa `./mapa.js` una sola vez; el código propio no usa red ni almacenamiento; el bundle no trae ninguna URL de teselas (el 18 son líneas del código de la clase `TileLayer` de Leaflet, que el mapa no usa: no se crea ninguna capa de fondo); y cada archivo exporta.


```
$ node --version
v22.23.5
[código de salida 0]
$ npm --version
10.9.9
[código de salida 0]
$ npm ci --no-fund --no-audit

added 11 packages in 682ms
[código de salida 0]
$ npm run build

> tramos-mapa@0.1.0 build
> tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild src/main.ts --format=esm --outfile=dist/main.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css


  dist/mapa.js  382.1kb

⚡ Done in 13ms

  dist/main.js  408b 

⚡ Done in 2ms

  dist/leaflet.css  12.7kb

⚡ Done in 2ms
[código de salida 0]
$ ls -l dist
total 404
-rw-r--r--    1 node     node         13002 Dec  9 10:40 leaflet.css
-rw-r--r--    1 node     node           408 Dec  9 10:40 main.js
-rw-r--r--    1 node     node        391302 Dec  9 10:40 mapa.js
[código de salida 0]
$ grep -c 'from "./mapa.js"' dist/main.js
1
[código de salida 0]
$ grep -c -e 'fetch(' -e XMLHttpRequest -e WebSocket -e localStorage -e sessionStorage src/mapa.ts src/tramos.ts src/dibujo-leaflet.ts
src/mapa.ts:0
src/tramos.ts:0
src/dibujo-leaflet.ts:0
[código de salida 1]
$ grep -o 'tile.openstreetmap[^"]*' dist/mapa.js | head -3; grep -c 'tileLayer\|TileLayer' dist/mapa.js
18
[código de salida 0]
$ grep '^export' dist/main.js dist/mapa.js
dist/main.js:export {
dist/mapa.js:export {
[código de salida 0]
```

## 2. La batería: `npm test`

Esta es la batería con el fixture de un solo tramo. Con el tramo sin código que se sumó después, la prueba 4 cuenta dos líneas y la batería vuelve a dar 7 de 7 (apartado 11).

Corre con `node --test`, sin navegador y sin .NET. Las pruebas 4 a 7 usan el núcleo del mapa (`tramos.ts`) con un doble del dibujo, porque Leaflet necesita un navegador; las 1 a 3 prueban el **artefacto** `dist/main.js`: la batería lo copia a una carpeta temporal junto a un `mapa.js` doble y le pasa un doble de la referencia .NET. La segunda prueba deja en `build/llamada-hacia-dotnet.json` lo que `main.js` le mandaría a .NET; la prueba del viaje (apartado 6) lo despacha a la biblioteca. La línea «El acuse no llegó a .NET» es la tercera prueba: el doble rechaza la llamada y `main.js` la atrapa y la deja en la consola.


```
$ npm test

> tramos-mapa@0.1.0 test
> tsc -p tsconfig.pruebas.json && node --test build/pruebas/*.test.js

TAP version 13
# Subtest: dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
ok 1 - dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
  ---
  duration_ms: 1.381364
  type: 'test'
  ...
# llamada hacia .NET: {"metodo":"TramoActivado","argsJson":"[{\\"tipo\\":\\"tramo-activado\\",\\"version\\":1,\\"id\\":\\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\\",\\"codigo\\":\\"RN99990040\\",\\"momento\\":\\"2026-12-09T10:40:13.934Z\\"}]"}
# El acuse no llegó a .NET: Error: circuito cerrado
#     at Object.invokeMethodAsync (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/pruebas/main.test.js:49:66)
#     at Object.alActivar (file:///tmp/costura-PjBNDb/main.js:5:18)
#     at Module.activar (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/tramos.js:33:39)
#     at TestContext.<anonymous> (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/pruebas/main.test.js:53:10)
#     at Test.runInAsyncScope (node:async_hooks:214:14)
#     at Test.run (node:internal/test_runner/test:1047:25)
#     at Test.processPendingSubtests (node:internal/test_runner/test:744:18)
#     at Test.postRun (node:internal/test_runner/test:1173:19)
#     at Test.run (node:internal/test_runner/test:1101:12)
#     at async Test.processPendingSubtests (node:internal/test_runner/test:744:7)
# Subtest: al tocar el tramo, main.js llama a .NET con un método y el acuse
ok 2 - al tocar el tramo, main.js llama a .NET con un método y el acuse
  ---
  duration_ms: 7.625216
  type: 'test'
  ...
# Subtest: si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
ok 3 - si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
  ---
  duration_ms: 20.753804
  type: 'test'
  ...
# Subtest: la vista del fixture, al tocar su tramo, da el acuse del fixture
ok 4 - la vista del fixture, al tocar su tramo, da el acuse del fixture
  ---
  duration_ms: 3.098024
  type: 'test'
  ...
# Subtest: un tramo que la vista no trae da un acuse con codigo null
ok 5 - un tramo que la vista no trae da un acuse con codigo null
  ---
  duration_ms: 1.096127
  type: 'test'
  ...
# Subtest: una vista con otra versión del contrato no se dibuja
ok 6 - una vista con otra versión del contrato no se dibuja
  ---
  duration_ms: 0.693276
  type: 'test'
  ...
# Subtest: montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
ok 7 - montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
  ---
  duration_ms: 0.447363
  type: 'test'
  ...
1..7
# tests 7
# suites 0
# pass 7
# fail 0
# cancelled 0
# skipped 0
# todo 0
# duration_ms 187.035388
[código de salida 0]
$ cat build/llamada-hacia-dotnet.json
{
  "metodo": "TramoActivado",
  "argsJson": "[{\"tipo\":\"tramo-activado\",\"version\":1,\"id\":\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\",\"codigo\":\"RN99990040\",\"momento\":\"2026-12-09T10:40:13.934Z\"}]"
}
[código de salida 0]
```

## 3. El anfitrión HTML, servido

`npm run anfitrion` sirve `mapa-tramo/` con un servidor mínimo de Node (`anfitrion-html/servir.mjs`, sin dependencias). `wget` comprueba que todo lo que pide la página existe: la página carga `../dist/main.js`, la salida del proyecto, y no una copia. Abrirla en un navegador y tocar la línea no se pudo hacer (último apartado).


```
$ npm run anfitrion &
$ wget -q -S -O /dev/null http://localhost:8080/anfitrion-html/
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/anfitrion-html/anfitrion.js
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/dist/main.js
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/dist/mapa.js
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/dist/leaflet.css
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/fixture/viaje.json
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/node_modules/bootstrap/dist/css/bootstrap.min.css
  HTTP/1.1 200 OK
$ wget -q -S -O /dev/null http://localhost:8080/anfitrion-html/no-existe.js
  HTTP/1.1 404 Not Found
Anfitrión HTML en http://localhost:8080/anfitrion-html/
```

## 4. Sin Node y sin el bundle construido

Lo que ve quien clona el repo y construye la biblioteca sin Node: el target `ConstruirBundle` corre porque falta `dist/`, no encuentra `node` (código 127) y el build se corta con un mensaje que dice qué falta. Para la captura se apartó `dist/` un momento (`mv mapa-tramo/dist mapa-tramo/dist.aparte`) y se devolvió después.


```
$ dotnet --version
10.0.403
[código de salida 0]
$ command -v node || echo 'no hay node en esta imagen'
no hay node en esta imagen
[código de salida 0]
$ dotnet build src/EJ-N4.21.Tramos.Mapa -nologo -v q
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj(27,5): warning MSB3073: The command "node --version" exited with code 127.
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj(30,5): error : Para construir el mapa hace falta Node, en la versión que pide mapa-tramo/package.json («engines»). Instalalo, o construí el bundle aparte con «npm ci» y «npm run build» en mapa-tramo/.

Build FAILED.

/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj(27,5): warning MSB3073: The command "node --version" exited with code 127.
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj(30,5): error : Para construir el mapa hace falta Node, en la versión que pide mapa-tramo/package.json («engines»). Instalalo, o construí el bundle aparte con «npm ci» y «npm run build» en mapa-tramo/.
    1 Warning(s)
    1 Error(s)

Time Elapsed 00:00:00.84
[código de salida 1]
```

## 5. `dotnet build` desde limpio, con el bundle ya construido

Sin `bin/`, `obj/` ni `wwwroot/` en la biblioteca. `ConstruirBundle` se salta porque `dist/` es más nuevo que todas sus fuentes (`Inputs` y `Outputs`); `EntregarBundle` copia la salida a `wwwroot/js/` y `wwwroot/css/`, y `DeclararArtefactos` la registra como estático **en el primer build**: `main.js` ya está en `staticwebassets.build.json`. La última orden muestra el orden de los tres targets con `-v:d`.


```
$ ls mapa-tramo/dist; ls src/EJ-N4.21.Tramos.Mapa/wwwroot 2>&1
leaflet.css
main.js
mapa.js
ls: cannot access 'src/EJ-N4.21.Tramos.Mapa/wwwroot': No such file or directory
[código de salida 2]
$ dotnet build EJ-N4.21-Costura-Mapa.slnx -nologo
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Panel/EJ-N4.21.Tramos.Panel.csproj (in 2.06 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/EJ-N4.21.Tramos.Mapa.Tests.csproj (in 4.95 sec).
  EJ-N4.21.Tramos.Mapa -> /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/bin/Debug/net10.0/Tramos.Mapa.dll
  EJ-N4.21.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.21.Tramos.Mapa.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.47
[código de salida 0]
$ ls src/EJ-N4.21.Tramos.Mapa/wwwroot/js src/EJ-N4.21.Tramos.Mapa/wwwroot/css
src/EJ-N4.21.Tramos.Mapa/wwwroot/css:
leaflet.css

src/EJ-N4.21.Tramos.Mapa/wwwroot/js:
main.js
mapa.js
[código de salida 0]
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Debug/net10.0/staticwebassets.build.json
1
[código de salida 0]
$ dotnet build src/EJ-N4.21.Tramos.Mapa -nologo -v:d | grep -E 'target "(ConstruirBundle|EntregarBundle|DeclararArtefactos)"' | head -6
   1:7>Target "ConstruirBundle" in project "/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj" (target "EntregarBundle" depends on it):
   1:7>Skipping target "ConstruirBundle" because all output files are up-to-date with respect to the input files.
   1:7>Done building target "ConstruirBundle" in project "EJ-N4.21.Tramos.Mapa.csproj".
   1:7>Done building target "EntregarBundle" in project "EJ-N4.21.Tramos.Mapa.csproj".
   1:7>Done building target "DeclararArtefactos" in project "EJ-N4.21.Tramos.Mapa.csproj".
[código de salida 0]
```

## 6. Las pruebas .NET: el lado .NET de la costura

Con un solo tramo en el fixture. Con el tramo sin código, la vista que sale de C# lleva `"codigo":null` y sigue siendo igual a la del fixture; las seis pasan (apartado 11).

`NavegadorDePrueba` hereda del `JSRuntime` real de .NET: las llamadas de C# a JavaScript pasan por la misma serialización que en el panel (la referencia .NET viaja como `{"__dotNetObject":1}`, el elemento como `{"__internalId":…}`) y la vuelta entra por el mismo despachador (`DotNetDispatcher`). Lo que falta es el JavaScript: el doble anota cada llamada (las líneas `JS ←`) y contesta. Las seis pruebas: el import va después del primer render y una sola vez; la vista que sale de .NET es, campo por campo, la del fixture que consume la batería; **el viaje**: la llamada que `main.js` hizo en la batería (`TramoActivado` con el acuse) llega al `EventCallback`; un acuse con otra versión del contrato no llega; al descartar, se destruye el mapa, se libera el módulo y JavaScript ya no puede llamar a la referencia; con el circuito cerrado, descartar no rompe. La salida detallada imprime cada mensaje dos veces (al correr y por prueba): va completa.


```
$ dotnet test EJ-N4.21-Costura-Mapa.slnx --no-build --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
  JavaScript llama después de descartar: There is no tracked object with id '1'. Perhaps the DotNetObjectReference instance was already disposed. (Parameter 'dotNetObjectId')
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])
  JS ← modulo.destruir([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"}])
  JS ← DotNet.disposeJSObjectReferenceById([1])

  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"e9c1686a-2d88-4114-be6c-83b99883879a"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"e9c1686a-2d88-4114-be6c-83b99883879a"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])
  JS ← modulo.destruir → JSDisconnectedException

  main.js llamó a «TramoActivado» con [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T10:40:18.369Z"}]
  .NET respondió: Success=True  
  EventCallback recibió: AcuseDeActivacion { Tipo = tramo-activado, Version = 1, Id = 6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31, Codigo = RN99990040, Momento = 2026-12-09T10:40:18.369Z }
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"79fb05cc-1caf-4753-8ec9-8aaeac9764d9"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"79fb05cc-1caf-4753-8ec9-8aaeac9764d9"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])

  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"7043c007-ae8e-4067-8f75-b293649e0a12"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"7043c007-ae8e-4067-8f75-b293649e0a12"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])

  vista enviada: {"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"a03c0273-43ff-436f-ab5a-3964ac03bad2"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"a03c0273-43ff-436f-ab5a-3964ac03bad2"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])

  .NET respondió: Success=False Contrato del mapa: el acuse trae la versión 2 y esta biblioteca entiende la 1.
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"5f1e14af-e563-4761-b551-918cafbea877"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"5f1e14af-e563-4761-b551-918cafbea877"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Al_descartar_destruye_el_mapa_libera_el_modulo_y_suelta_la_referencia [383 ms]
  Standard Output Messages:
   JavaScript llama después de descartar: There is no tracked object with id '1'. Perhaps the DotNetObjectReference instance was already disposed. (Parameter 'dotNetObjectId')
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])
   JS ← modulo.destruir([{"__internalId":"c7f3fb13-7813-42f3-86c7-5910b54eddfb"}])
   JS ← DotNet.disposeJSObjectReferenceById([1])


  Passed Con_el_circuito_cerrado_descartar_no_rompe_y_suelta_la_referencia [6 ms]
  Standard Output Messages:
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"e9c1686a-2d88-4114-be6c-83b99883879a"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"e9c1686a-2d88-4114-be6c-83b99883879a"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])
   JS ← modulo.destruir → JSDisconnectedException


  Passed El_viaje_lo_que_main_js_manda_llega_al_EventCallback [14 ms]
  Standard Output Messages:
   main.js llamó a «TramoActivado» con [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T10:40:18.369Z"}]
   .NET respondió: Success=True  
   EventCallback recibió: AcuseDeActivacion { Tipo = tramo-activado, Version = 1, Id = 6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31, Codigo = RN99990040, Momento = 2026-12-09T10:40:18.369Z }
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"79fb05cc-1caf-4753-8ec9-8aaeac9764d9"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"79fb05cc-1caf-4753-8ec9-8aaeac9764d9"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])


  Passed Importa_main_js_de_la_biblioteca_despues_del_primer_render_y_una_sola_vez [6 ms]
  Standard Output Messages:
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"7043c007-ae8e-4067-8f75-b293649e0a12"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"7043c007-ae8e-4067-8f75-b293649e0a12"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])


  Passed La_vista_que_sale_de_NET_es_la_del_fixture [5 ms]
  Standard Output Messages:
   vista enviada: {"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"a03c0273-43ff-436f-ab5a-3964ac03bad2"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"a03c0273-43ff-436f-ab5a-3964ac03bad2"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])


  Passed Un_acuse_con_otra_version_del_contrato_no_llega [12 ms]
  Standard Output Messages:
   .NET respondió: Success=False Contrato del mapa: el acuse trae la versión 2 y esta biblioteca entiende la 1.
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"5f1e14af-e563-4761-b551-918cafbea877"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"5f1e14af-e563-4761-b551-918cafbea877"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])



Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 1.0670 Seconds
[código de salida 0]
```

## 7. El panel levantado: la página prerenderizada y los estáticos de la biblioteca

`curl` no ejecuta JavaScript: ve la página como sale del prerender, con el contenedor vacío del mapa y sin acuse. Ningún `<script>` carga `main.js`; el HTML nombra los tres archivos de la biblioteca, con y sin huella (`main.q7syx0x12s.js`), fuera de cualquier `<script>`. Los tres archivos se sirven desde la biblioteca en `_content/Tramos.Mapa/`.


```
$ dotnet run --project src/EJ-N4.21.Tramos.Panel --no-build --launch-profile http &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5261/mapa
200
[código de salida 0]
$ curl -s http://localhost:5261/mapa | sed -n '/<h1>/,/<\/pre>/p'
<h1>Mapa del tramo</h1>
<p>Tocá la línea del tramo: el mapa (JavaScript) avisa a esta página (C#), y la página muestra el acuse.</p>

<div class="mapa-tramo" role="region" aria-label="Mapa del tramo" b-59esngh810></div>

<p id="acuse">Todav&#xED;a no tocaste ning&#xFA;n tramo.</p>

<pre id="viaje"></pre><!--Blazor:{"prerenderId":"5f88b06ca1da477590431051cdef2677"}-->
[código de salida 0]
$ curl -s http://localhost:5261/mapa | grep -c 'script[^>]*main.js'
0
[código de salida 1]
$ curl -s http://localhost:5261/mapa | grep -o '_content/Tramos.Mapa/[^"]*' | sort -u
_content/Tramos.Mapa/css/leaflet.gwsi54p0mc.css
_content/Tramos.Mapa/js/main.js
_content/Tramos.Mapa/js/main.q7syx0x12s.js
_content/Tramos.Mapa/js/mapa.bzd85ob1rv.js
_content/Tramos.Mapa/js/mapa.js
[código de salida 0]
$ curl -s -o /dev/null -w "%{http_code} %{content_type} %{size_download}\n" http://localhost:5261/_content/Tramos.Mapa/js/main.js
200 text/javascript 408
[código de salida 0]
$ curl -s -o /dev/null -w "%{http_code} %{content_type} %{size_download}\n" http://localhost:5261/_content/Tramos.Mapa/js/mapa.js
200 text/javascript 391302
[código de salida 0]
$ curl -s -o /dev/null -w "%{http_code} %{content_type} %{size_download}\n" http://localhost:5261/_content/Tramos.Mapa/css/leaflet.css
200 text/css 13002
[código de salida 0]
$ curl -s http://localhost:5261/_content/Tramos.Mapa/js/main.js
import { activar, destruir, montar as montarMapa, render } from "./mapa.js";
function montar(contenedor, referencia, metodo = "TramoActivado") {
  montarMapa(contenedor, {
    alActivar: (acuse) => {
      referencia.invokeMethodAsync(metodo, acuse).catch((error) => {
        console.warn("El acuse no lleg\xF3 a .NET:", error);
      });
    }
  });
}
export {
  activar,
  destruir,
  montar,
  render
};
[código de salida 0]
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

## 8. Fallas provocadas

### F1. El callback con otro nombre de un lado

Se cambia el literal en `main.ts` y nada más. Los tipos pasan, el bundle se construye y **la batería sigue verde**: no sabe qué nombre espera .NET. La llamada que deja (`AlActivarTramo`) se despacha en la prueba del viaje, y ahí .NET la rechaza. En un navegador, ese rechazo volvería a la promesa de `invokeMethodAsync`, que `main.js` atrapa y deja en la consola (la batería lo mide con un doble: apartado 2, tercera prueba); en el navegador no se corrió.

En el contenedor de Node:


```
$ diff -u /tmp/main.ts.orig src/main.ts
--- /tmp/main.ts.orig
+++ src/main.ts
@@ -10,7 +10,7 @@
 
 // "TramoActivado" es el mismo literal que [JSInvokable] en la biblioteca Razor (Contrato.AlActivar).
 // Ningún compilador lo compara: si difieren, el acuse deja de llegar a la página.
-export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "TramoActivado"): void {
+export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "AlActivarTramo"): void {
   montarMapa(contenedor, {
     alActivar: (acuse) => {
       referencia.invokeMethodAsync(metodo, acuse).catch((error: unknown) => {
[código de salida 1]
$ npm run build

> tramos-mapa@0.1.0 build
> tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild src/main.ts --format=esm --outfile=dist/main.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css


  dist/mapa.js  382.1kb

⚡ Done in 13ms

  dist/main.js  409b 

⚡ Done in 3ms

  dist/leaflet.css  12.7kb

⚡ Done in 2ms
[código de salida 0]
$ npm test

> tramos-mapa@0.1.0 test
> tsc -p tsconfig.pruebas.json && node --test build/pruebas/*.test.js

TAP version 13
# Subtest: dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
ok 1 - dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
  ---
  duration_ms: 1.281844
  type: 'test'
  ...
# El acuse no llegó a .NET: Error: circuito cerrado
#     at Object.invokeMethodAsync (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/pruebas/main.test.js:49:66)
#     at Object.alActivar (file:///tmp/costura-aKgfek/main.js:5:18)
#     at Module.activar (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/tramos.js:33:39)
#     at TestContext.<anonymous> (file:///repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/build/pruebas/main.test.js:53:10)
#     at Test.runInAsyncScope (node:async_hooks:214:14)
#     at Test.run (node:internal/test_runner/test:1047:25)
#     at Test.processPendingSubtests (node:internal/test_runner/test:744:18)
#     at Test.postRun (node:internal/test_runner/test:1173:19)
#     at Test.run (node:internal/test_runner/test:1101:12)
#     at async Test.processPendingSubtests (node:internal/test_runner/test:744:7)
# llamada hacia .NET: {"metodo":"AlActivarTramo","argsJson":"[{\\"tipo\\":\\"tramo-activado\\",\\"version\\":1,\\"id\\":\\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\\",\\"codigo\\":\\"RN99990040\\",\\"momento\\":\\"2026-12-09T10:40:16.169Z\\"}]"}
# Subtest: al tocar el tramo, main.js llama a .NET con un método y el acuse
ok 2 - al tocar el tramo, main.js llama a .NET con un método y el acuse
  ---
  duration_ms: 6.36109
  type: 'test'
  ...
# Subtest: si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
ok 3 - si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
  ---
  duration_ms: 21.031032
  type: 'test'
  ...
# Subtest: la vista del fixture, al tocar su tramo, da el acuse del fixture
ok 4 - la vista del fixture, al tocar su tramo, da el acuse del fixture
  ---
  duration_ms: 4.419554
  type: 'test'
  ...
# Subtest: un tramo que la vista no trae da un acuse con codigo null
ok 5 - un tramo que la vista no trae da un acuse con codigo null
  ---
  duration_ms: 1.013726
  type: 'test'
  ...
# Subtest: una vista con otra versión del contrato no se dibuja
ok 6 - una vista con otra versión del contrato no se dibuja
  ---
  duration_ms: 0.651838
  type: 'test'
  ...
# Subtest: montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
ok 7 - montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
  ---
  duration_ms: 0.49059
  type: 'test'
  ...
1..7
# tests 7
# suites 0
# pass 7
# fail 0
# cancelled 0
# skipped 0
# todo 0
# duration_ms 178.073361
[código de salida 0]
$ cat build/llamada-hacia-dotnet.json
{
  "metodo": "AlActivarTramo",
  "argsJson": "[{\"tipo\":\"tramo-activado\",\"version\":1,\"id\":\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\",\"codigo\":\"RN99990040\",\"momento\":\"2026-12-09T10:40:16.169Z\"}]"
}
[código de salida 0]
```

En el contenedor de .NET (la llamada de arriba se copió a `build/llamada-hacia-dotnet.json`; después se volvió a la correcta):


```
$ cat mapa-tramo/build/llamada-hacia-dotnet.json
{
  "metodo": "AlActivarTramo",
  "argsJson": "[{\"tipo\":\"tramo-activado\",\"version\":1,\"id\":\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\",\"codigo\":\"RN99990040\",\"momento\":\"2026-12-09T10:40:16.169Z\"}]"
}
[código de salida 0]
$ dotnet test tests/EJ-N4.21.Tramos.Mapa.Tests --no-build --filter "Name~El_viaje" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/bin/Debug/net10.0/Tramos.Mapa.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
  main.js llamó a «AlActivarTramo» con [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T10:40:16.169Z"}]
  .NET respondió: Success=False ArgumentException The type 'MapaTramo' does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")].
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"7a2f5983-fc14-46aa-b36d-d6d725d974a9"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"7a2f5983-fc14-46aa-b36d-d6d725d974a9"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_viaje_lo_que_main_js_manda_llega_al_EventCallback [257 ms]
  Error Message:
     The type 'MapaTramo' does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")].
Assert.That(resultado.Success, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Mapa.Tests.CosturaTests.El_viaje_lo_que_main_js_manda_llega_al_EventCallback() in /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/CosturaTests.cs:line 82
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.Mapa.Tests.CosturaTests.El_viaje_lo_que_main_js_manda_llega_al_EventCallback() in /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/tests/EJ-N4.21.Tramos.Mapa.Tests/CosturaTests.cs:line 82
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.Mapa.Tests.CosturaTests.El_viaje_lo_que_main_js_manda_llega_al_EventCallback()


  Standard Output Messages:
   main.js llamó a «AlActivarTramo» con [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T10:40:16.169Z"}]
   .NET respondió: Success=False ArgumentException The type 'MapaTramo' does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")].
   JS ← import(["./_content/Tramos.Mapa/js/main.js"])
   JS ← modulo.montar([{"__internalId":"7a2f5983-fc14-46aa-b36d-d6d725d974a9"},{"__dotNetObject":1}])
   JS ← modulo.render([{"__internalId":"7a2f5983-fc14-46aa-b36d-d6d725d974a9"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]}],"version":1}])



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.8126 Seconds
[código de salida 1]
```

### F2. El artefacto sin declarar dentro de un target

Se apaga `DeclararArtefactos`, y queda sólo el glob de `wwwroot/**` del SDK, que se evalúa antes de que corra cualquier target. **F2a:** en un build desde limpio, el archivo se copia pero no entra al manifiesto (0); con `dotnet run` (Development) igual se sirve, porque en desarrollo el panel sirve la carpeta `wwwroot` de la biblioteca: la falla no se ve. **F2b:** `dotnet publish` desde limpio deja la app publicada **sin** `js/`, y la app publicada (Production) da 404 con el build verde. **F2c:** el segundo publish, sin borrar nada, ya lo trae: la falla desaparece sola. **F2d:** con el target, el primer publish desde limpio lo trae.


```
$ diff -u /tmp/csproj.orig src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj
--- /tmp/csproj.orig	2026-12-09 10:47:51.071841670 +0000
+++ src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj	2026-12-09 10:47:51.071841670 +0000
@@ -42,7 +42,7 @@
   <!-- 3. Declarar lo copiado como estático DENTRO de un target. Los ítems se evalúan antes de que corra
        cualquier target: en un build desde limpio, el glob de wwwroot/** no ve lo que se copió recién.
        Exclude="@(Content)": si ya estaba al evaluar (segundo build), el glob lo trajo y no se agrega dos veces. -->
-  <Target Name="DeclararArtefactos" AfterTargets="EntregarBundle" BeforeTargets="ResolveStaticWebAssetsInputs">
+  <Target Name="DeclararArtefactos" Condition="false" AfterTargets="EntregarBundle" BeforeTargets="ResolveStaticWebAssetsInputs">
     <ItemGroup>
       <Content Include="wwwroot\js\mapa.js;wwwroot\js\main.js;wwwroot\css\leaflet.css" Exclude="@(Content)" />
     </ItemGroup>
[código de salida 1]
-- F2a. build desde limpio y dotnet run (Development)
$ rm -rf src/EJ-N4.21.Tramos.Mapa/bin src/EJ-N4.21.Tramos.Mapa/obj src/EJ-N4.21.Tramos.Mapa/wwwroot src/EJ-N4.21.Tramos.Panel/bin src/EJ-N4.21.Tramos.Panel/obj
$ dotnet build src/EJ-N4.21.Tramos.Panel -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.99
[código de salida 0]
$ ls src/EJ-N4.21.Tramos.Mapa/wwwroot/js
main.js
mapa.js
[código de salida 0]
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Debug/net10.0/staticwebassets.build.json
0
[código de salida 1]
$ dotnet run --project src/EJ-N4.21.Tramos.Panel --no-build --launch-profile http &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5261/_content/Tramos.Mapa/js/main.js
200
[código de salida 0]
-- F2b. publish desde limpio y la app publicada (Production)
$ rm -rf src/EJ-N4.21.Tramos.Mapa/bin src/EJ-N4.21.Tramos.Mapa/obj src/EJ-N4.21.Tramos.Mapa/wwwroot src/EJ-N4.21.Tramos.Panel/bin src/EJ-N4.21.Tramos.Panel/obj
$ dotnet publish src/EJ-N4.21.Tramos.Panel -nologo -v q -o /tmp/publicado1
[código de salida 0]
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Release/net10.0/staticwebassets.build.json
0
[código de salida 1]
$ ls /tmp/publicado1/wwwroot/_content/Tramos.Mapa/ /tmp/publicado1/wwwroot/_content/Tramos.Mapa/js 2>&1
ls: cannot access '/tmp/publicado1/wwwroot/_content/Tramos.Mapa/js': No such file or directory
/tmp/publicado1/wwwroot/_content/Tramos.Mapa/:
Tramos.Mapa.w2bm62yd8e.bundle.scp.css
Tramos.Mapa.w2bm62yd8e.bundle.scp.css.br
Tramos.Mapa.w2bm62yd8e.bundle.scp.css.gz
[código de salida 2]
$ cd /tmp/publicado1 && dotnet Tramos.Panel.dll --urls http://localhost:5262 &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
404
[código de salida 0]
-- F2c. segundo publish, sin borrar nada
$ dotnet publish src/EJ-N4.21.Tramos.Panel -nologo -v q -o /tmp/publicado2
[código de salida 0]
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Release/net10.0/staticwebassets.build.json
1
[código de salida 0]
$ cd /tmp/publicado2 && dotnet Tramos.Panel.dll --urls http://localhost:5262 &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
200
[código de salida 0]
-- F2d. con el target, publish desde limpio
$ rm -rf src/EJ-N4.21.Tramos.Mapa/bin src/EJ-N4.21.Tramos.Mapa/obj src/EJ-N4.21.Tramos.Mapa/wwwroot src/EJ-N4.21.Tramos.Panel/bin src/EJ-N4.21.Tramos.Panel/obj
$ dotnet publish src/EJ-N4.21.Tramos.Panel -nologo -v q -o /tmp/publicado3
[código de salida 0]
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Release/net10.0/staticwebassets.build.json
1
[código de salida 0]
$ ls /tmp/publicado3/wwwroot/_content/Tramos.Mapa/js
main.js
main.js.br
main.js.gz
mapa.js
mapa.js.br
mapa.js.gz
[código de salida 0]
$ cd /tmp/publicado3 && dotnet Tramos.Panel.dll --urls http://localhost:5262 &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
200
[código de salida 0]
```

### F3. El import en `OnInitializedAsync`

El import pasa a `OnInitializedAsync`, que también corre en el prerender. La página da 500 y el registro del panel dice por qué.


```
$ diff -u /tmp/MapaTramo.razor.orig src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor
--- /tmp/MapaTramo.razor.orig	2026-12-09 10:48:19.800963313 +0000
+++ src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor	2026-12-09 10:48:19.800963313 +0000
@@ -17,12 +17,15 @@
 
     [Parameter] public EventCallback<AcuseDeActivacion> AlActivarTramo { get; set; }
 
+    protected override async Task OnInitializedAsync()
+    {
+        modulo = await JS.InvokeAsync<IJSObjectReference>("import", RutaDelModulo);
+    }
+
     protected override async Task OnAfterRenderAsync(bool primeraVez)
     {
         if (primeraVez)
         {
-            // Recién acá hay navegador: en el prerender, la página se arma en el servidor y no hay JavaScript.
-            modulo = await JS.InvokeAsync<IJSObjectReference>("import", RutaDelModulo);
             referencia = DotNetObjectReference.Create(this);
             await modulo.InvokeVoidAsync("montar", contenedor, referencia);
         }
[código de salida 1]
$ dotnet build src/EJ-N4.21.Tramos.Panel -nologo -v q
/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor(30,19): warning CS8604: Possible null reference argument for parameter 'jsObjectReference' in 'ValueTask JSObjectReferenceExtensions.InvokeVoidAsync(IJSObjectReference jsObjectReference, string identifier, params object?[]? args)'. [/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj]

Build succeeded.

/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor(30,19): warning CS8604: Possible null reference argument for parameter 'jsObjectReference' in 'ValueTask JSObjectReferenceExtensions.InvokeVoidAsync(IJSObjectReference jsObjectReference, string identifier, params object?[]? args)'. [/repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.65
[código de salida 0]
$ dotnet run --project src/EJ-N4.21.Tramos.Panel --no-build --launch-profile http &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5261/mapa
500
[código de salida 0]
$ grep -m1 -A4 'InvalidOperationException' /tmp/panel.log
      System.InvalidOperationException: JavaScript interop calls cannot be issued at this time. This is because the component is being statically rendered. When prerendering is enabled, JavaScript interop calls can only be performed during the OnAfterRenderAsync lifecycle method.
         at Microsoft.AspNetCore.Components.Server.Circuits.RemoteJSRuntime.BeginInvokeJS(JSInvocationInfo& invocationInfo)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, JSCallType callType, CancellationToken cancellationToken, Object[] args)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, JSCallType callType, Object[] args)
         at Tramos.Mapa.MapaTramo.OnInitializedAsync() in /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor:line 22
[código de salida 0]
```

### F4. Otra versión de Node que la pedida

La versión de Node está en un solo lugar, `engines` de `package.json`, y `.npmrc` (`engine-strict=true`) hace que npm la compare. Para la captura se pidió `>=24` con Node 22.23.5; después se devolvió el `package.json` original y se volvió a correr `npm ci`, `npm run build` y `npm test`.


```
$ grep -A2 engines package.json
  "engines": {
    "node": ">=24"
  },
[código de salida 0]
$ npm ci --no-fund --no-audit
npm error code EBADENGINE
npm error engine Unsupported engine
npm error engine Not compatible with your version of node/npm: tramos-mapa@0.1.0
npm error notsup Not compatible with your version of node/npm: tramos-mapa@0.1.0
npm error notsup Required: {"node":">=24"}
npm error notsup Actual:   {"npm":"10.9.9","node":"v22.23.5"}
npm error A complete log of this run can be found in: /tmp/.npm/_logs/2026-12-09T10_40_16_339Z-debug-0.log
[código de salida 1]
```

## 9. Estado final y la matriz

Todo restaurado, desde limpio: la solución compila sin advertencias y las seis pruebas pasan. En el contenedor de Node, después de devolver `package.json`, la batería volvió a dar 7 de 7 y la llamada volvió a ser `TramoActivado`.


```
$ dotnet build EJ-N4.21-Costura-Mapa.slnx -nologo -v q && dotnet test EJ-N4.21-Costura-Mapa.slnx --no-build 2>&1 | tail -3

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.55
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 585 ms - Tramos.Mapa.Tests.dll (net10.0)
[código de salida 0]
```

Dónde quedó cada falla, según los tres instrumentos que se corrieron:

| Falla | Batería (`npm test`) | Anfitrión HTML | Pruebas .NET / panel | Dónde está |
| --- | --- | --- | --- | --- |
| F1, callback distinto | pasa | no corrido; por el código del doble (`anfitrion.js`), que anota cualquier nombre de método, ahí no se vería | la del viaje falla: «does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")]» | la costura: el literal de un lado |
| F2, artefacto sin target | pasa | — | pruebas verdes; publicado desde limpio: 404 en `_content/Tramos.Mapa/js/main.js` | el registro de estáticos de la biblioteca |
| F3, import en `OnInitializedAsync` | pasa | — | panel: 500 en el prerender, `InvalidOperationException` | el ciclo de vida del componente |
| F4, Node distinto | `npm ci` no arranca: `EBADENGINE` | — | — | la cadena de construcción |
| Sin Node (apartado 4) | — | — | `dotnet build` se corta con el mensaje del target | la cadena de construcción |

## 10. SIN VERIFICAR

- **El clic en el navegador:** ya corrió (apartado 11). Queda sin ver en un navegador la falla F1: el rechazo de .NET y el aviso «El acuse no llegó a .NET» en la consola, que mide la batería con un doble.
- **Un solo comando con Node y el SDK juntos.** `dotnet build` con Node instalado debería correr `npm ci` y `npm run build` desde un clon limpio; acá se corrió cada parte en su contenedor (apartados 1 y 5). El target que llama a npm sólo se vio cortarse sin Node (apartado 4).
- **El fin de soporte de Node 22:** no se midió.
- **Otros navegadores:** el viaje corrió en Chromium; Firefox y WebKit, que trae la misma imagen, no.

## 11. El tramo sin código y el viaje en un navegador

Una segunda corrida, el 2026-12-09 de 10:22 a 10:38 (hora de Argentina; 13:22:37 a 13:37:49 UTC, como la muestran los contenedores).

**Qué cambió en el ejemplo antes de correr.** El fixture suma un segundo tramo, ILUSTRATIVO, que llegó sin código (`"codigo": null`), con su propia línea. La misma vista está en C#, en `ProyectoDelBundle.VistaDelFixture()` (las pruebas .NET) y en la página `/mapa` del panel. La prueba 4 de la batería cuenta ahora dos líneas. Y `navegador/viaje.cjs` es el guion del viaje: abre los dos anfitriones en Chromium, toca cada línea donde el navegador la dibujó y lee lo que llegó del otro lado. También mira los mensajes del circuito (el WebSocket de Blazor) que llevan la referencia al elemento o la llamada a .NET.

**Cómo se abren los contenedores** (desde la raíz del repo). Primero Node, después el SDK, que deja el panel escuchando, y el navegador en la red del panel, así que ve el panel y el anfitrión HTML en `localhost`:

```bash
# Node: la batería (Node v22.23.5, como arriba)
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh

# .NET: las pruebas y, al final, el panel en primer plano (http://localhost:5261)
docker run --rm -it --name ej-n4-21-panel -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# El navegador: la imagen oficial de Playwright, con Chromium, Firefox y WebKit, y Node v24.18.1
docker run --rm -it --network container:ej-n4-21-panel --cpus 2 \
  -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/playwright:v1.62.1-noble bash
```

La imagen de Playwright trae los navegadores pero no el paquete de npm: `playwright-core` 1.62.1, la versión de la imagen, se instala en `/tmp/pw`, fuera del ejemplo, y el guion lo encuentra con `NODE_PATH`. El anfitrión HTML lo sirve `servir.mjs` con el Node de esa imagen: no tiene dependencias. Al terminar, el panel se paró con `docker stop` (`SIGTERM`).

**Resultado.**

| Qué | Resultado |
| --- | --- |
| La batería, con dos tramos | 7 de 7 |
| Las pruebas .NET | 6 de 6. La vista que sale de C# trae el segundo tramo con `"codigo":null`, igual al fixture |
| El anfitrión HTML en Chromium 151 | Leaflet dibuja las dos líneas. Tocarlas deja en la página las dos llamadas que recibiría .NET: `TramoActivado` con `"codigo":"RN99990040"` y con `"codigo":null` (`capturas/1-anfitrion-html.png`) |
| El panel en Chromium 151 | Antes del circuito, la página prerenderizada dice «Todavía no tocaste ningún tramo.». Con el circuito arriba, Leaflet monta sobre el `div.mapa-tramo` y dibuja las dos líneas. El primer clic deja «Llegó el acuse: tocaste el tramo RN99990040.»; el segundo, «Llegó el acuse: tocaste el tramo (sin código).», y `#viaje` muestra la vista y el acuse con `"codigo": null` (`capturas/2-panel-mapa.png`) |
| Lo que viaja por el circuito | De .NET al navegador, `montar` y `render` llevan el elemento como `{"__internalId":"…"}` y la referencia como `{"__dotNetObject":2}`. Del navegador a .NET, `BeginInvokeDotNetFromJS` con `TramoActivado` y el acuse. Es la forma que imita el doble de las pruebas .NET (apartado 6) |
| La consola del navegador | Sólo las dos líneas de Blazor al conectar el WebSocket; ningún «El acuse no llegó a .NET» ni ningún error |

Los mensajes del circuito son binarios (el protocolo de Blazor Server sobre SignalR): el guion muestra el tramo de texto que rodea al nombre buscado y cambia por `·` los bytes que no son texto.

**La salida, tal cual.** Cada orden empieza con `$` y termina con `[rc=…]`; la primera y la última línea de cada contenedor son su hora de inicio y de fin (la batería, de 13:22:37 a 13:22:41 UTC; la imagen de Node no imprime la zona). En el contenedor del SDK, la orden que levanta el panel no lleva `[rc=…]`: quedó en primer plano hasta el `docker stop`.

```text
2026-12-09T13:22:37
$ node --version && npm --version
v22.23.5
10.9.9
[rc=0]

$ npm ci --no-fund --no-audit 2>&1 | tail -n 3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]

$ npm run build 2>&1 | tail -n 8

  dist/main.js  408b 

⚡ Done in 1ms

  dist/leaflet.css  12.7kb

⚡ Done in 3ms
[rc=0]

$ npm test 2>&1 | grep -E "^# (Subtest|tests|pass|fail)|^not ok|^ok"
# Subtest: dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
ok 1 - dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet
# Subtest: al tocar el tramo, main.js llama a .NET con un método y el acuse
ok 2 - al tocar el tramo, main.js llama a .NET con un método y el acuse
# Subtest: si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
ok 3 - si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta
# Subtest: la vista del fixture, al tocar su tramo, da el acuse del fixture
ok 4 - la vista del fixture, al tocar su tramo, da el acuse del fixture
# Subtest: un tramo que la vista no trae da un acuse con codigo null
ok 5 - un tramo que la vista no trae da un acuse con codigo null
# Subtest: una vista con otra versión del contrato no se dibuja
ok 6 - una vista con otra versión del contrato no se dibuja
# Subtest: montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
ok 7 - montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
# tests 7
# pass 7
# fail 0
[rc=0]

$ cat build/llamada-hacia-dotnet.json; echo
{
  "metodo": "TramoActivado",
  "argsJson": "[{\"tipo\":\"tramo-activado\",\"version\":1,\"id\":\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\",\"codigo\":\"RN99990040\",\"momento\":\"2026-12-09T13:22:41.302Z\"}]"
}

[rc=0]

2026-12-09T13:22:41
```

```text
2026-12-09T13:31:05+00:00
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N4.21-Costura-Mapa.slnx -nologo 2>&1 | tail -n 5
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:14.32
[rc=0]

$ dotnet test EJ-N4.21-Costura-Mapa.slnx --no-build --logger "console;verbosity=normal" 2>&1 | grep -E "^\s+(Passed|Failed) |vista enviada|EventCallback recibió|^(Passed|Failed)!"
  EventCallback recibió: AcuseDeActivacion { Tipo = tramo-activado, Version = 1, Id = 6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31, Codigo = RN99990040, Momento = 2026-12-09T13:22:41.302Z }
  vista enviada: {"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.0287}]},{"id":"b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07","codigo":null,"puntos":[{"latitud":-38.9601,"longitud":-68.0552},{"latitud":-38.9574,"longitud":-68.0405},{"latitud":-38.9549,"longitud":-68.0302}]}],"version":1}
  Passed Al_descartar_destruye_el_mapa_libera_el_modulo_y_suelta_la_referencia [365 ms]
  Passed Con_el_circuito_cerrado_descartar_no_rompe_y_suelta_la_referencia [10 ms]
  Passed El_viaje_lo_que_main_js_manda_llega_al_EventCallback [45 ms]
  Passed Importa_main_js_de_la_biblioteca_despues_del_primer_render_y_una_sola_vez [7 ms]
  Passed La_vista_que_sale_de_NET_es_la_del_fixture [3 ms]
  Passed Un_acuse_con_otra_version_del_contrato_no_llega [11 ms]
[rc=0]

2026-12-09T13:31:22+00:00
$ dotnet run --project src/EJ-N4.21.Tramos.Panel --no-build --launch-profile http
Using launch settings from src/EJ-N4.21.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {b0f91a6c-2640-4c32-8f5d-041a27c14be5} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5261'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5261
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/src/EJ-N4.21.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

```text
2026-12-09T13:37:38+00:00
$ node --version
v24.18.1
[rc=0]

$ ls /ms-playwright
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
[rc=0]

$ npm install --prefix /tmp/pw --no-save --no-fund --no-audit playwright-core@1.62.1 2>&1 | tail -n 2
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]

$ cd mapa-tramo && (node anfitrion-html/servir.mjs > /tmp/anfitrion.log 2>&1 &) && sleep 1 && cat /tmp/anfitrion.log
Anfitrión HTML en http://localhost:8080/anfitrion-html/
[rc=0]

$ NODE_PATH=/tmp/pw/node_modules node navegador/viaje.cjs
Chromium 151.0.7922.34
== El anfitrión HTML: http://localhost:8080/anfitrion-html/
  la página respondió 200
  Leaflet dibujó 2 líneas en #mapa
  clic en la línea 1, en (502, 195): el medio del trazo
  clic en la línea 2, en (515, 343): el medio del trazo
  lo que anotó el doble de la referencia .NET (#recibido):
    TramoActivado [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T13:37:44.495Z"}]
    TramoActivado [{"tipo":"tramo-activado","version":1,"id":"b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07","codigo":null,"momento":"2026-12-09T13:37:44.531Z"}]
  captura: capturas/1-anfitrion-html.png
== El panel (Blazor, Interactive Server): http://localhost:5261/mapa
  la página respondió 200
  antes del circuito, #acuse dice: «Todavía no tocaste ningún tramo.»
  [consola del navegador, panel] info: [2026-12-09T13:37:45.242Z] Information: Normalizing '_blazor' to 'http://localhost:5261/_blazor'.
  [consola del navegador, panel] info: [2026-12-09T13:37:45.412Z] Information: WebSocket connected to ws://localhost:5261/_blazor?id=lLG0pLRGvs7KgRmB9WeIAQ.
  Leaflet dibujó 2 líneas; el contenedor quedó con class="mapa-tramo leaflet-container leaflet-touch leaflet-fade-anim leaflet-grab leaflet-touch-drag leaflet-touch-zoom"
  clic en la línea 1, en (502, 218): el medio del trazo
  #acuse: «Llegó el acuse: tocaste el tramo RN99990040.»
  clic en la línea 2, en (515, 366): el medio del trazo
  #acuse: «Llegó el acuse: tocaste el tramo (sin código).»
  #viaje, después del segundo clic:
    {
      "vista": {
        "tramos": [
          {
            "id": "6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31",
            "codigo": "RN99990040",
            "puntos": [
              {
                "latitud": -38.9516,
                "longitud": -68.0591
              },
              {
                "latitud": -38.9475,
                "longitud": -68.042
              },
              {
                "latitud": -38.9433,
                "longitud": -68.0287
              }
            ]
          },
          {
            "id": "b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07",
            "codigo": null,
            "puntos": [
              {
                "latitud": -38.9601,
                "longitud": -68.0552
              },
              {
                "latitud": -38.9574,
                "longitud": -68.0405
              },
              {
                "latitud": -38.9549,
                "longitud": -68.0302
              }
            ]
          }
        ],
        "version": 1
      },
      "acuse": {
        "tipo": "tramo-activado",
        "version": 1,
        "id": "b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07",
        "codigo": null,
        "momento": "2026-12-09T13:37:45.873Z"
      }
    }
  los mensajes del circuito que llevan la referencia al elemento o la llamada a .NET:
    servidor → navegador [__internalId] …r·····JS.BeginInvokeJS···montar·N[{"__internalId":"b30c8fad-2ada-4697-9590-2177337c7fc6"},{"__dotNetObject":2}]····…
    servidor → navegador [__internalId] …·······JS.BeginInvokeJS···render···[{"__internalId":"b30c8fad-2ada-4697-9590-2177337c7fc6"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},{"latitud":-38.9475,"longitud":-68.042},{"latitud":-38.9433,"longitud":-68.02…
    navegador → servidor [TramoActivado] …·······BeginInvokeDotNetFromJS··1··TramoActivado··[{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T13:37:45.849Z"}]…
    navegador → servidor [TramoActivado] …·······BeginInvokeDotNetFromJS··2··TramoActivado··[{"tipo":"tramo-activado","version":1,"id":"b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07","codigo":null,"momento":"2026-12-09T13:37:45.873Z"}]…
  captura: capturas/2-panel-mapa.png
[rc=0]

$ ls -l capturas/
total 120
-rw-r--r-- 1 ubuntu ubuntu 42393 Dec  9 13:37 1-anfitrion-html.png
-rw-r--r-- 1 ubuntu ubuntu 75412 Dec  9 13:37 2-panel-mapa.png
[rc=0]

2026-12-09T13:37:49+00:00
```
