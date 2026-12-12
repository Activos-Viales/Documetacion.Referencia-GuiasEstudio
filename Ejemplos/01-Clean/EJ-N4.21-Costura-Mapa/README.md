# EJ-N4.21 · La costura del mapa: un proyecto TypeScript dentro del panel, por bundle JS

**Qué demuestra.** Cómo llega al panel Blazor un JavaScript que no se escribe en el panel sino en otro proyecto, con su propia construcción, y cómo se sabe en qué lado se rompió la costura. El proyecto `mapa-tramo/` (TypeScript, con Leaflet) emite dos artefactos: el bundle `dist/mapa.js`, que dibuja el tramo como una línea y no sabe nada de .NET, y la capa de interop `dist/main.js`, el único archivo que conoce `invokeMethodAsync`. La biblioteca Razor `Tramos.Mapa` es su único generador: su `dotnet build` construye el bundle, lo copia a sus estáticos y lo registra, y su componente `MapaTramo` lo usa con el ciclo de vida de U-N4.6. Al tocar la línea, el mapa le manda a C# un acuse, `tramo-activado`.

**Temas.** T-N4.10.1 (bundle y capa de interop), T-N4.10.2 (el contrato entre los dos lenguajes), T-N4.10.3 (la cadena de construcción) y T-N4.10.4 (verificar la costura), del capítulo de U-N4.10. Continúa EJ-N4.18, donde el JavaScript estaba escrito a mano dentro del panel. Sobre esta costura se monta el mapa de U-N9.4, que suma la capa, el fondo y la atribución: acá hay dos tramos, sin fondo.

| Pieza | Dónde | Qué hace |
| --- | --- | --- |
| El contrato, lado TypeScript | `mapa-tramo/src/contrato.ts` | La vista, el tramo, el punto y el acuse, más `VERSION_DEL_CONTRATO` |
| El núcleo del mapa | `mapa-tramo/src/tramos.ts` | Una instancia por contenedor, la versión comparada, el acuse. No dibuja |
| El dibujo con Leaflet | `mapa-tramo/src/dibujo-leaflet.ts` | Cada tramo, una línea; sin capa de teselas |
| El bundle | `mapa-tramo/src/mapa.ts` → `dist/mapa.js` | Exporta `montar`, `render`, `activar` y `destruir`; Leaflet va adentro |
| La capa de interop | `mapa-tramo/src/main.ts` → `dist/main.js` | Recibe la referencia .NET y llama a `invokeMethodAsync("TramoActivado", acuse)` |
| La batería | `mapa-tramo/src/pruebas/` | `npm test`, sin navegador ni .NET, sobre el fixture y sobre `dist/main.js` |
| El fixture | `mapa-tramo/fixture/viaje.json` | La vista que manda .NET y el acuse que vuelve: lo leen la batería, el anfitrión HTML y las pruebas .NET |
| El anfitrión HTML | `mapa-tramo/anfitrion-html/` | El mapa sin .NET, con un doble de la referencia; `npm run anfitrion` |
| El contrato, lado .NET | `src/EJ-N4.21.Tramos.Mapa/Contrato.cs` | Los mismos tipos en PascalCase; `Contrato.AlActivar = "TramoActivado"` |
| El envoltorio | `src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor` | Import en `OnAfterRenderAsync`, `[JSInvokable(Contrato.AlActivar)]`, `DisposeAsync` |
| La cadena | `src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj` | Targets `ConstruirBundle`, `EntregarBundle` y `DeclararArtefactos` |
| El anfitrión Blazor | `src/EJ-N4.21.Tramos.Panel/` | La página `/mapa` (Interactive Server), que muestra el acuse y el viaje |
| El viaje en un navegador | `navegador/viaje.cjs` y `capturas/` | Chromium con Playwright: abre los dos anfitriones, toca cada línea y lee lo que llegó del otro lado |
| Las pruebas .NET | `tests/EJ-N4.21.Tramos.Mapa.Tests/` | bUnit con un navegador de prueba sobre el `JSRuntime` real; despachan la llamada que dejó la batería |

**El contrato.** No hay un tipo generado de un lado al otro: hay dos declaraciones que se cambian juntas, en el mismo commit. Lo que tiene que coincidir y ningún compilador compara:

| Qué | TypeScript | C# |
| --- | --- | --- |
| Los nombres de los campos | `latitud`, `codigo` (camelCase) | `Latitud`, `Codigo` (PascalCase; la interop los traduce) |
| La ausencia | `codigo: string \| null` | `string? Codigo` |
| La versión | `VERSION_DEL_CONTRATO = 1`, comparada en `render` | `Contrato.Version = 1`, comparada al recibir el acuse |
| El nombre del callback | `metodo = "TramoActivado"` en `main.ts` | `[JSInvokable(Contrato.AlActivar)]` |
| La ruta del módulo | — | `./_content/Tramos.Mapa/js/main.js`, del `PackageId` |

**Precondiciones.** Node 22 (la versión exacta la pide `engines` de `mapa-tramo/package.json`, y `.npmrc` hace que npm la compare) y el SDK de .NET 10.0.403, con el `global.json` y el `Directory.Packages.props` de la raíz del repo. Sin Node, la biblioteca no construye mientras falte `dist/`. Las pruebas no piden base ni navegador.

**Cómo se corre.** Con Node y el SDK instalados, desde esta carpeta:

```bash
cd mapa-tramo && npm ci && npm test && cd ..      # la batería; deja build/llamada-hacia-dotnet.json
dotnet build EJ-N4.21-Costura-Mapa.slnx          # con Node, corre npm si cambió alguna fuente (no medido: SALIDA §10)
dotnet test EJ-N4.21-Costura-Mapa.slnx --no-build
dotnet run --project src/EJ-N4.21.Tramos.Panel --launch-profile http   # http://localhost:5261/mapa
```

`npm test` va antes que `dotnet test`: la prueba del viaje despacha a la biblioteca la llamada que `main.js` hizo en la batería. El anfitrión HTML se abre con `npm run anfitrion` (en `mapa-tramo/`) y `http://localhost:8080/anfitrion-html/`. Con contenedores (una imagen de Node y otra del SDK), los pasos están en `SALIDA.md`.

**El viaje en un navegador** (con el panel y el anfitrión HTML levantados; los pasos con contenedores, en `SALIDA.md` §11). Pide el paquete `playwright-core` en la versión de los navegadores instalados:

```bash
npm install --prefix /tmp/pw --no-save playwright-core@1.62.1
NODE_PATH=/tmp/pw/node_modules node navegador/viaje.cjs    # deja capturas/1-anfitrion-html.png y capturas/2-panel-mapa.png
```

**Resultado esperado.** Todo, con la salida, en `SALIDA.md`: el bundle y sus comprobaciones, la batería (7 pruebas), el anfitrión HTML servido, el build sin Node, el build desde limpio con el registro de estáticos en el primer build, las pruebas .NET (6), el panel prerenderizado con los estáticos de la biblioteca y la matriz que ubica cada falla. El recorrido en un navegador (las dos líneas dibujadas, el clic y el acuse en la página, también el del tramo sin código) está en `SALIDA.md` §11, con sus dos capturas.

**Fallas provocadas** (`SALIDA.md` §8): F1, el callback con otro nombre en `main.ts` (la batería sigue verde; la prueba del viaje falla); F2, el artefacto sin declarar dentro de un target (404 en la app publicada desde limpio, que desaparece en el segundo publish); F3, el import en `OnInitializedAsync` (500 en el prerender); F4, otra versión de Node que la pedida (`EBADENGINE`).

**Decisiones de este ejemplo.**
1. **Dos proyectos:** el TypeScript va en su carpeta, al lado de la biblioteca, y no adentro. La biblioteca es el único generador: el panel y las pruebas sólo la referencian.
2. **Construir, entregar y declarar son tres targets.** `ConstruirBundle` corre npm sólo si cambió alguna fuente; por eso un SDK sin Node construye cuando `dist/` está al día.
3. **El núcleo, separado del dibujo.** Leaflet necesita un navegador; la batería prueba el núcleo con un doble del dibujo, y el dibujo con Leaflet queda para el navegador.
4. **`@types/leaflet`** se suma a los paquetes: Leaflet 1.9.4 no trae sus tipos y el tipado es estricto.
5. **`main.js` avisa en la consola** cuando .NET rechaza el acuse, en lugar de callarlo: así la falla F1 deja rastro en el navegador.
6. **Bootstrap** sólo lo usa el anfitrión HTML, servido desde `node_modules/`; el panel no.
7. **Los dos tramos** son ILUSTRATIVOS: el código del conjunto de ejemplo del caso de estudio y coordenadas inventadas. El segundo llegó sin código (`codigo` en `null`), para ver que se dibuja y que su acuse llega igual.

**Qué no es.** No es el módulo escrito a mano de EJ-N4.18: acá el JavaScript viene de otro proyecto, con dependencias y su propia construcción. No versiona `dist/` ni `wwwroot/js/`: se reconstruyen. No trae fondo de mapa ni atribución de terceros: el bundle no le pide nada a la red.
