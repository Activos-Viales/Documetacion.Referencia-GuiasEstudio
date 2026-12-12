// EJ-N9.8 · El mapa en un navegador de verdad (Chromium, con Playwright), SIN RED, sobre el anfitrión levantado.
// Todo pedido que no va al anfitrión se corta antes de salir y se anota; además, el contenedor corre sin red.
// Comprueba lo que la guía afirma; si algo no se cumple, termina con 1.
// Uso: NODE_PATH=<carpeta con playwright-core> node tests/captura.cjs
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");
const { join } = require("node:path");

const ANFITRION = process.env.ANFITRION ?? "http://localhost:8080/";
const CAPTURAS = join(__dirname, "..", "capturas");
const propio = (url) => new URL(url).hostname === "localhost";
let fallas = 0;

function comprobar(condicion, texto) {
  console.log(`  ${condicion ? "ok  " : "FALLA"} ${texto}`);
  if (!condicion) fallas++;
}

async function abrir(navegador, consulta) {
  const pagina = await navegador.newPage({ viewport: { width: 760, height: 560 } });
  const pedidos = { teselas: [], otros: [], cortados: [] };
  await pagina.route((url) => !propio(url.href), (ruta) => {
    pedidos.cortados.push(ruta.request().url());
    return ruta.abort();
  });
  pagina.on("response", (r) => {
    if (!propio(r.url())) return;
    const ruta = new URL(r.url()).pathname;
    (ruta.startsWith("/teselas/") ? pedidos.teselas : pedidos.otros).push({ ruta, estado: r.status() });
  });
  pagina.on("pageerror", (e) => console.log(`  error de la página: ${e.message}`));
  await pagina.goto(ANFITRION + consulta);
  await pagina.waitForFunction(() => window.mapaListo === true, null, { timeout: 30_000 });
  await pagina.waitForLoadState("networkidle");
  await pagina.waitForTimeout(500);
  return { pagina, pedidos };
}

async function informe(pagina, pedidos) {
  const t = await pagina.evaluate(() => window.teselas);
  const porEstado = pedidos.teselas.reduce((a, p) => ({ ...a, [p.estado]: (a[p.estado] ?? 0) + 1 }), {});
  const niveles = [...new Set(pedidos.teselas.map((p) => p.ruta.split("/")[2]))].sort();
  const servidores = pedidos.cortados.reduce((a, u) => {
    const h = new URL(u).hostname;
    return { ...a, [h]: (a[h] ?? 0) + 1 };
  }, {});
  const caja = pagina.locator(".leaflet-control-attribution");
  const atribucion = (await caja.innerText()).replace(/\s+/g, " ").trim();
  console.log(`  teselas cargadas: ${t.cargadas}; con error: ${t.conError}; <img> en el mapa: ${await pagina.locator("img.leaflet-tile").count()}`);
  console.log(`  pedidos de teselas al anfitrión: ${pedidos.teselas.length} ${JSON.stringify(porEstado)}; niveles de acercamiento pedidos: ${JSON.stringify(niveles)}`);
  if (pedidos.teselas.length) console.log(`  la primera: ${pedidos.teselas[0].ruta} → ${pedidos.teselas[0].estado}`);
  console.log(`  otros pedidos al anfitrión: ${pedidos.otros.map((p) => `${p.ruta} ${p.estado}`).join(", ")}`);
  console.log(`  pedidos a otro servidor, cortados antes de salir: ${pedidos.cortados.length} ${JSON.stringify(servidores)}`);
  if (pedidos.cortados.length) console.log(`  el primero: ${pedidos.cortados[0]}`);
  console.log(`  atribución: «${atribucion}», visible: ${await caja.isVisible()}`);
  return { t, porEstado, niveles, servidores, atribucion };
}

(async () => {
  mkdirSync(CAPTURAS, { recursive: true });
  const navegador = await chromium.launch();
  console.log(`Chromium ${navegador.version()}`);
  let haciaOsm = 0;

  console.log("\n== 1 · sin señal, con las teselas propias (acercamiento 14, sobre el tramo)");
  let { pagina, pedidos } = await abrir(navegador, "");
  let r = await informe(pagina, pedidos);
  comprobar(r.t.cargadas > 0 && r.t.conError === 0, "el fondo se arma entero con teselas propias");
  comprobar(pedidos.cortados.length === 0, "ningún pedido a otro servidor");
  comprobar(r.atribucion.includes("ILUSTRATIVO"), "la atribución del fondo propio está a la vista");
  await pagina.screenshot({ path: join(CAPTURAS, "1-teselas-propias.png") });
  await pagina.close();

  console.log("\n== 2 · falla provocada: el fondo «de la oficina» (OpenStreetMap), sin señal");
  ({ pagina, pedidos } = await abrir(navegador, "?fondo=oficina"));
  r = await informe(pagina, pedidos);
  haciaOsm += r.servidores["tile.openstreetmap.org"] ?? 0;
  comprobar(r.t.cargadas === 0 && r.t.conError > 0, "no carga ninguna tesela: el fondo queda gris y el tramo se ve igual");
  comprobar(Object.keys(r.servidores).every((h) => h === "tile.openstreetmap.org"), "lo único que intentó salir fueron teselas de OpenStreetMap");
  await pagina.screenshot({ path: join(CAPTURAS, "2-sin-senal-fondo-de-la-oficina.png") });
  await pagina.close();

  console.log("\n== 3 · más cerca que lo empaquetado (acercamiento 17): Leaflet estira las teselas del 15");
  ({ pagina, pedidos } = await abrir(navegador, "?zoom=17"));
  r = await informe(pagina, pedidos);
  comprobar(r.t.cargadas > 0 && r.t.conError === 0, "el fondo se ve");
  comprobar(r.niveles.length === 1 && r.niveles[0] === "15", "sólo se pidieron teselas del nivel 15");
  await pagina.screenshot({ path: join(CAPTURAS, "3-mas-cerca-que-lo-empaquetado.png") });
  await pagina.close();

  console.log("\n== 4 · fuera del área empaquetada, con los límites puestos");
  ({ pagina, pedidos } = await abrir(navegador, "?lugar=fuera"));
  r = await informe(pagina, pedidos);
  comprobar(pedidos.teselas.length === 0 && r.t.conError === 0, "no se pide ninguna tesela: el fondo queda vacío, sin errores");
  await pagina.close();

  console.log("\n== 5 · falla provocada: fuera del área empaquetada, SIN los límites");
  ({ pagina, pedidos } = await abrir(navegador, "?lugar=fuera&limites=no"));
  r = await informe(pagina, pedidos);
  comprobar((r.porEstado["404"] ?? 0) > 0 && r.t.cargadas === 0, "el contenido pide teselas que no empaquetó y recibe 404");
  await pagina.screenshot({ path: join(CAPTURAS, "4-fuera-sin-limites.png") });
  await pagina.close();

  await navegador.close();
  console.log(`\n== compuerta del fondo: pedidos a tile.openstreetmap.org que salieron del navegador: 0 (intentados y cortados: ${haciaOsm}, todos en la falla 2)`);
  console.log(fallas === 0 ? "== todas las comprobaciones en verde" : `== ${fallas} comprobaciones fallaron`);
  process.exit(fallas === 0 ? 0 : 1);
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
