// El mapa en un navegador de verdad (Chromium, con Playwright), sobre el anfitrión HTML levantado.
// Cuenta cada pedido que sale de la página: sin fondo no tiene que haber ninguno a otro servidor; con el fondo de
// OpenStreetMap, los pedidos de teselas se cortan acá (y el contenedor corre sin red), así que ninguno llega.
// Uso: NODE_PATH=<carpeta con playwright-core> node navegador/captura.cjs
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");
const { join } = require("node:path");

const ANFITRION = process.env.ANFITRION ?? "http://localhost:8080/";
const CAPTURAS = join(__dirname, "..", "capturas");
const ESPERA = 30_000;

const propio = (url) => new URL(url).hostname === "localhost";

async function abrir(navegador, consulta) {
  const pagina = await navegador.newPage({ viewport: { width: 800, height: 720 } });
  const pedidos = { propios: [], cortados: [] };
  // Todo lo que no va al anfitrión se corta antes de salir y se anota.
  await pagina.route((url) => !propio(url.href), (ruta) => {
    pedidos.cortados.push(ruta.request().url());
    return ruta.abort();
  });
  pagina.on("request", (p) => { if (propio(p.url())) pedidos.propios.push(new URL(p.url()).pathname); });
  pagina.on("console", (m) => console.log(`  consola (${m.type()}): ${m.text()}`));
  pagina.on("pageerror", (e) => console.log(`  error de la página: ${e.message}`));
  await pagina.goto(ANFITRION + consulta);
  await pagina.waitForFunction(() => window.mapaListo === true, null, { timeout: ESPERA });
  return { pagina, pedidos };
}

const contar = (pagina, clase) => pagina.locator(`#mapa path.${clase}`).count();

async function atribucion(pagina) {
  const caja = pagina.locator(".leaflet-control-attribution");
  const texto = (await caja.innerText()).replace(/\s+/g, " ").trim();
  const r = await caja.boundingBox();
  const visible = (await caja.isVisible()) && r !== null && r.width > 0 && r.height > 0;
  return { texto, visible, donde: r && `x=${Math.round(r.x)}, y=${Math.round(r.y)}, ${Math.round(r.width)}×${Math.round(r.height)}` };
}

// El medio del trazo de una línea, en coordenadas de la pantalla (como en EJ-N4.21).
async function tocarLinea(pagina, indice) {
  const punto = await pagina.locator("#mapa path.capa-tramo").nth(indice).evaluate((linea) => {
    const medio = linea.getPointAtLength(linea.getTotalLength() / 2);
    const m = linea.getScreenCTM();
    return { x: medio.x * m.a + medio.y * m.c + m.e, y: medio.x * m.b + medio.y * m.d + m.f };
  });
  await pagina.mouse.click(punto.x, punto.y);
}

function resumen(nombre, pedidos) {
  const otros = pedidos.cortados.map((u) => new URL(u).hostname);
  const porServidor = otros.reduce((a, h) => ({ ...a, [h]: (a[h] ?? 0) + 1 }), {});
  console.log(`  pedidos al anfitrión: ${pedidos.propios.length} (${[...new Set(pedidos.propios)].join(", ")})`);
  console.log(`  pedidos a otro servidor, cortados antes de salir: ${otros.length} ${JSON.stringify(porServidor)}`);
  console.log(`  pedidos de /capa.geojson: ${pedidos.propios.filter((p) => p === "/capa.geojson").length}`);
  if (pedidos.cortados.length) console.log(`  el primero: ${pedidos.cortados[0]}`);
}

(async () => {
  mkdirSync(CAPTURAS, { recursive: true });
  const navegador = await chromium.launch();
  console.log(`Chromium ${navegador.version()}`);

  console.log("\n== 1 · sin fondo: la capa sola");
  const a = await abrir(navegador, "");
  console.log(`  tramos dibujados: ${await contar(a.pagina, "capa-tramo")}; bacheos: ${await contar(a.pagina, "capa-bacheo")}`);
  console.log(`  atribución: ${JSON.stringify(await atribucion(a.pagina))}`);
  resumen("sin fondo", a.pedidos);
  await a.pagina.screenshot({ path: join(CAPTURAS, "1-sin-fondo.png") });
  await a.pagina.close();

  console.log("\n== 2 · con el fondo de OpenStreetMap: las teselas se cortan, la atribución queda");
  const b = await abrir(navegador, "?fondo=osm");
  await b.pagina.waitForTimeout(1500); // que Leaflet termine de pedir las teselas de la vista
  console.log(`  tramos dibujados: ${await contar(b.pagina, "capa-tramo")}; bacheos: ${await contar(b.pagina, "capa-bacheo")}`);
  console.log(`  teselas que el mapa armó (img.leaflet-tile): ${await b.pagina.locator("img.leaflet-tile").count()}`);
  console.log(`  atribución: ${JSON.stringify(await atribucion(b.pagina))}`);
  resumen("con fondo", b.pedidos);
  await b.pagina.screenshot({ path: join(CAPTURAS, "2-fondo-cortado.png") });

  console.log("\n== 3 · el control de capas: se oculta «Bacheos» y se vuelve a mostrar");
  const casilla = b.pagina.locator(".leaflet-control-layers-overlays label", { hasText: "Bacheos" }).locator("input");
  const antes = b.pedidos.propios.length;
  await casilla.uncheck();
  console.log(`  sin bacheos → tramos: ${await contar(b.pagina, "capa-tramo")}; bacheos: ${await contar(b.pagina, "capa-bacheo")}`);
  await b.pagina.screenshot({ path: join(CAPTURAS, "3-sin-bacheos.png") });
  await casilla.check();
  console.log(`  de nuevo   → tramos: ${await contar(b.pagina, "capa-tramo")}; bacheos: ${await contar(b.pagina, "capa-bacheo")}`);
  console.log(`  pedidos al anfitrión durante el cambio: ${b.pedidos.propios.length - antes}`);

  console.log("\n== 4 · tocar un tramo: el acuse sale por la capa de interop de la costura");
  await tocarLinea(b.pagina, 0);
  await tocarLinea(b.pagina, 2);
  await b.pagina.waitForTimeout(300);
  console.log((await b.pagina.locator("#acuses").innerText()).trim().split("\n").map((l) => `  ${l}`).join("\n"));
  await b.pagina.close();

  await navegador.close();
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
