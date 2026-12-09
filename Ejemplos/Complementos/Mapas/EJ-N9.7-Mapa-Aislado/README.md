# EJ-N9.7 · El mapa como componente aislado: se cambia el adaptador, la página no se toca

**Qué demuestra.** La regla de dependencia (guía 1, U-N1.3) aplicada a la interfaz. Las páginas del panel usan un solo componente, `MapaDeTramos`, que no dibuja: le pasa la capa al adaptador que esté registrado. Hay dos adaptadores, uno con Leaflet (por la costura de EJ-N4.21) y otro sin JavaScript (una tabla), y la misma página funciona con los dos; cambiar de uno al otro es una línea en `Program.cs`. Una prueba de arquitectura revisa que ninguna página nombre la librería ni llame a JavaScript.

**Tema.** T-N9.4.3 (el mapa como componente aislado), del capítulo de U-N9.4. Es la base de T-N9.4.5: el aislamiento dice cómo cambiar, no cuándo. No se funde con EJ-N9.6, que es el mapa con su capa.

| Pieza | Dónde | Qué hace |
| --- | --- | --- |
| Lo que necesita cualquier mapa | `src/EJ-N9.7.Panel/Mapa/CapaParaElMapa.cs` | La capa: tramos con código y puntos con nombre (latitud, longitud) |
| El puerto | `src/EJ-N9.7.Panel/Mapa/IProveedorDeMapa.cs` | Qué componente dibuja; `AddMapa<T>()` lo registra |
| El componente que usan las páginas | `src/EJ-N9.7.Panel/Mapa/MapaDeTramos.razor` | Un `DynamicComponent` con el componente registrado y la capa como parámetro |
| El adaptador de Leaflet | `src/EJ-N9.7.Panel/Adaptadores/MapaLeaflet.razor` | Importa `./_content/Tramos.Mapa/js/main.js` (la costura), monta, traduce la capa a la vista de su contrato y la manda |
| El adaptador sin JavaScript | `src/EJ-N9.7.Panel/Adaptadores/MapaEnTabla.razor` | La misma capa como tabla |
| La página | `src/EJ-N9.7.Panel/Paginas/PaginaDeTramos.razor` | `/tramos`: un título y `<MapaDeTramos Capa="capa" />`; la capa es ILUSTRATIVA |
| Las pruebas | `tests/EJ-N9.7.Panel.Tests/` | bUnit con JavaScript en modo estricto, más la prueba de arquitectura |
| La falla | `fallas/TramosConLeafletDirecto.razor` | Una página que llama a Leaflet sin pasar por `MapaDeTramos`; no se compila: se copia a `Paginas/` para correrla |

**Cambiar de adaptador.** En el `Program.cs` del panel, una de estas dos líneas:

```csharp
builder.Services.AddMapa<MapaLeaflet>();   // el mapa con Leaflet
builder.Services.AddMapa<MapaEnTabla>();   // la tabla, sin JavaScript
```

**Precondiciones.** El SDK de .NET 10.0.403, con el `global.json` y el `Directory.Packages.props` de la raíz del repo. Las pruebas no piden navegador, Node ni base: bUnit hace de JavaScript.

**Cómo se corre.** Desde esta carpeta:

```bash
dotnet test EJ-N9.7-Mapa-Aislado.slnx
```

La falla provocada:

```bash
cp fallas/TramosConLeafletDirecto.razor src/EJ-N9.7.Panel/Paginas/
dotnet test EJ-N9.7-Mapa-Aislado.slnx --filter Ninguna_pagina
rm src/EJ-N9.7.Panel/Paginas/TramosConLeafletDirecto.razor
```

**Resultado esperado.** En `SALIDA.md`: 3 de 3. Con Leaflet, la página importa la costura, monta y le manda la capa (versión 1, tres tramos, el último sin código); con la tabla, la misma página da tres filas y ninguna llamada a JavaScript; ninguna página nombra la librería. Con la falla, la prueba de arquitectura nombra las dos líneas de la página que se salteó el componente.

**Decisiones de este ejemplo.**
1. **El puerto es un componente, no un servicio.** Un adaptador de mapa tiene que dibujar algo; con `DynamicComponent`, cada adaptador es un componente con el mismo parámetro.
2. **El segundo adaptador es una tabla, no MapLibre GL JS.** Así la corrida no depende de una librería que no se probó. Un adaptador de MapLibre ocuparía el mismo lugar; no se construyó y su código queda SIN VERIFICAR.
3. **Los puntos llevan nombre** (latitud, longitud) en la capa del panel: el orden de GeoJSON lo resuelve el adaptador, no la página.
4. **El adaptador de Leaflet usa la costura de EJ-N4.21 por su ruta pública** (`_content/Tramos.Mapa/js/main.js`) y la forma de su contrato. En las pruebas no se carga ningún JavaScript: bUnit registra las llamadas.

**Qué no prueba.** La prueba de arquitectura lee el texto de las páginas: una página que usara JavaScript a través de otro servicio, con otro nombre, la pasaría. Tampoco dibuja nada en un navegador: el mapa con Leaflet en un navegador es EJ-N9.6, y en el panel integrado, EJ-N9.I.
