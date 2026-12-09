// El viaje en un navegador de verdad (Chromium, con Playwright): abre los dos anfitriones, toca cada línea que
// dibujó Leaflet y lee lo que llegó del otro lado. No es una prueba de la batería: es la corrida que cierra lo que
// la batería y las pruebas .NET no ven (el dibujo, el clic y el circuito de Blazor).
//
// Pide el paquete playwright-core en la misma versión que los navegadores instalados, y los dos anfitriones
// levantados: el HTML (npm run anfitrion, en mapa-tramo/) y el panel (dotnet run, perfil http).
// Uso: NODE_PATH=<carpeta con playwright-core> node navegador/viaje.cjs
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");
const { join } = require("node:path");

const ANFITRION = process.env.ANFITRION ?? "http://localhost:8080/anfitrion-html/";
const PANEL = process.env.PANEL ?? "http://localhost:5261/mapa";
const CAPTURAS = join(__dirname, "..", "capturas");
const ESPERA = 30_000;

const lineas = (contenedor) => `${contenedor} path.leaflet-interactive`;

// Un punto de la línea que, en la pantalla, cae sobre ella: el medio del trazo, y si ahí hay otra cosa, el primero
// de una grilla sobre su rectángulo que el navegador da como la misma línea (document.elementFromPoint).
async function puntoSobreLaLinea(pagina, selector, indice) {
  return pagina.locator(selector).nth(indice).evaluate((linea) => {
    const esLaLinea = (x, y) => document.elementFromPoint(x, y) === linea;
    const medio = linea.getPointAtLength(linea.getTotalLength() / 2);
    const m = linea.getScreenCTM();
    const x = medio.x * m.a + medio.y * m.c + m.e;
    const y = medio.x * m.b + medio.y * m.d + m.f;
    if (esLaLinea(x, y)) return { x, y, como: "el medio del trazo" };
    const r = linea.getBoundingClientRect();
    for (let i = 1; i < 40; i++)
      for (let j = 1; j < 40; j++) {
        const px = r.left + (r.width * i) / 40;
        const py = r.top + (r.height * j) / 40;
        if (esLaLinea(px, py)) return { x: px, y: py, como: "un punto de la grilla" };
      }
    return null;
  });
}

async function tocar(pagina, selector, indice) {
  const punto = await puntoSobreLaLinea(pagina, selector, indice);
  if (!punto) throw new Error(`la línea ${indice + 1} no tiene ningún punto visible`);
  console.log(`  clic en la línea ${indice + 1}, en (${Math.round(punto.x)}, ${Math.round(punto.y)}): ${punto.como}`);
  await pagina.mouse.click(punto.x, punto.y);
}

async function abrir(pagina, url) {
  const hasta = Date.now() + 60_000; // el anfitrión puede estar terminando de arrancar
  for (;;) {
    try {
      return await pagina.goto(url, { waitUntil: "load" });
    } catch (error) {
      if (Date.now() > hasta) throw error;
      await new Promise((r) => setTimeout(r, 1000));
    }
  }
}

function escucharConsola(pagina, quien) {
  pagina.on("console", (m) => console.log(`  [consola del navegador, ${quien}] ${m.type()}: ${m.text()}`));
  pagina.on("pageerror", (e) => console.log(`  [error de la página, ${quien}] ${e.message}`));
}

async function anfitrionHtml(navegador) {
  console.log(`== El anfitrión HTML: ${ANFITRION}`);
  const pagina = await navegador.newPage({ viewport: { width: 1000, height: 700 } });
  escucharConsola(pagina, "anfitrión HTML");
  const respuesta = await abrir(pagina, ANFITRION);
  console.log(`  la página respondió ${respuesta.status()}`);

  await pagina.waitForFunction((s) => document.querySelectorAll(s).length === 2, lineas("#mapa"), { timeout: ESPERA });
  console.log(`  Leaflet dibujó ${await pagina.locator(lineas("#mapa")).count()} líneas en #mapa`);

  const recibido = pagina.locator("#recibido");
  for (const indice of [0, 1]) {
    await tocar(pagina, lineas("#mapa"), indice);
    await pagina.waitForFunction((n) => document.getElementById("recibido").textContent.trim().split("\n").length === n,
      indice + 1, { timeout: ESPERA });
  }
  console.log("  lo que anotó el doble de la referencia .NET (#recibido):");
  for (const linea of (await recibido.textContent()).trim().split("\n")) console.log(`    ${linea}`);

  await pagina.screenshot({ path: join(CAPTURAS, "1-anfitrion-html.png"), fullPage: true });
  console.log("  captura: capturas/1-anfitrion-html.png");
  await pagina.close();
}

async function panel(navegador) {
  console.log(`== El panel (Blazor, Interactive Server): ${PANEL}`);
  const pagina = await navegador.newPage({ viewport: { width: 1000, height: 900 } });
  escucharConsola(pagina, "panel");

  // El circuito viaja por un WebSocket. Se guardan los mensajes que llevan la referencia al elemento
  // (servidor → navegador) y la llamada a TramoActivado (navegador → servidor), para ver la forma con que viajan.
  const mensajes = [];
  pagina.on("websocket", (ws) => {
    const mirar = (sentido) => (marco) => {
      const datos = Buffer.isBuffer(marco.payload) ? marco.payload : Buffer.from(marco.payload);
      for (const buscado of ["__internalId", "TramoActivado"]) {
        const i = datos.indexOf(buscado);
        if (i >= 0) {
          const tramo = datos.subarray(Math.max(0, i - 60), i + 260).toString("utf8").replace(/[^\x20-\x7e -ɏ]/g, "·");
          mensajes.push(`${sentido} [${buscado}] …${tramo}…`);
        }
      }
    };
    ws.on("framereceived", mirar("servidor → navegador"));
    ws.on("framesent", mirar("navegador → servidor"));
  });

  const respuesta = await abrir(pagina, PANEL);
  console.log(`  la página respondió ${respuesta.status()}`);
  console.log(`  antes del circuito, #acuse dice: «${(await pagina.locator("#acuse").textContent()).trim()}»`);

  // Las líneas aparecen recién cuando el circuito está arriba: OnAfterRenderAsync importa main.js y llama a montar.
  await pagina.waitForFunction((s) => document.querySelectorAll(s).length === 2, lineas("div.mapa-tramo"), { timeout: ESPERA });
  const clases = await pagina.locator("div.mapa-tramo").getAttribute("class");
  console.log(`  Leaflet dibujó ${await pagina.locator(lineas("div.mapa-tramo")).count()} líneas; el contenedor quedó con class="${clases}"`);

  const esperados = ["tocaste el tramo RN99990040.", "tocaste el tramo (sin código)."];
  for (const indice of [0, 1]) {
    await tocar(pagina, lineas("div.mapa-tramo"), indice);
    await pagina.waitForFunction((t) => document.getElementById("acuse").textContent.includes(t), esperados[indice], { timeout: ESPERA });
    console.log(`  #acuse: «${(await pagina.locator("#acuse").textContent()).trim()}»`);
  }
  console.log("  #viaje, después del segundo clic:");
  for (const linea of (await pagina.locator("#viaje").textContent()).split("\n")) console.log(`    ${linea}`);

  console.log("  los mensajes del circuito que llevan la referencia al elemento o la llamada a .NET:");
  for (const m of mensajes) console.log(`    ${m}`);

  await pagina.screenshot({ path: join(CAPTURAS, "2-panel-mapa.png"), fullPage: true });
  console.log("  captura: capturas/2-panel-mapa.png");
  await pagina.close();
}

(async () => {
  mkdirSync(CAPTURAS, { recursive: true });
  const navegador = await chromium.launch();
  console.log(`Chromium ${navegador.version()}`);
  try {
    await anfitrionHtml(navegador);
    await panel(navegador);
  } finally {
    await navegador.close();
  }
})().catch((error) => {
  console.error(`El viaje falló: ${error.message}`);
  process.exit(1);
});
