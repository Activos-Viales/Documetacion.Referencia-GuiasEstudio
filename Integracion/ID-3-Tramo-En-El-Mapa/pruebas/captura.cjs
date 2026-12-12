// EJ-N9.I · El mapa en un navegador de verdad (Chromium, con Playwright), en la red interna, sin salida a internet.
// Abre el mapa, cuenta los tramos dibujados y cada pedido que sale de la página, toca el primer tramo (el acuse sale por
// la capa de interop de la costura) y guarda una captura. Todo pedido que no va al servidor del mapa se corta y se anota.
// Uso: NODE_PATH=<carpeta con playwright-core> MAPA=http://mapa:8080/ node captura.cjs <nombre> [osm]
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");
const { join } = require("node:path");

const MAPA = process.env.MAPA ?? "http://localhost:8091/";
const CAPTURAS = join(__dirname, "capturas");
const [nombre = "mapa", fondo = ""] = process.argv.slice(2);
const propio = (url) => new URL(url).host === new URL(MAPA).host;

(async () => {
  mkdirSync(CAPTURAS, { recursive: true });
  const navegador = await chromium.launch();
  const pagina = await navegador.newPage({ viewport: { width: 800, height: 760 } });
  const pedidos = { propios: [], cortados: [] };
  await pagina.route((url) => !propio(url.href), (ruta) => {
    pedidos.cortados.push(ruta.request().url());
    return ruta.abort();
  });
  pagina.on("request", (p) => { if (propio(p.url())) pedidos.propios.push(new URL(p.url()).pathname); });
  pagina.on("pageerror", (e) => console.log(`  error de la página: ${e.message}`));

  console.log(`Chromium ${navegador.version()} · ${MAPA}${fondo ? "?fondo=" + fondo : ""}`);
  await pagina.goto(MAPA + (fondo ? `?fondo=${fondo}` : ""));
  await pagina.waitForFunction(() => window.mapaListo === true, null, { timeout: 30_000 });
  if (fondo) await pagina.waitForTimeout(1500); // que Leaflet termine de pedir las teselas de la vista

  const tramos = pagina.locator("#mapa path.capa-tramo");
  console.log(`  tramos dibujados: ${await tramos.count()} · punteados (incompletos): ${await pagina.locator("#mapa path.capa-tramo[stroke-dasharray]").count()}`);
  console.log(`  tramos sin dibujo, según la API: ${await pagina.locator("#sin-dibujo").innerText()}`);
  const caja = pagina.locator(".leaflet-control-attribution");
  console.log(`  atribución: «${(await caja.innerText()).replace(/\s+/g, " ").trim()}» · visible: ${await caja.isVisible()}`);
  const otros = pedidos.cortados.map((u) => new URL(u).hostname);
  const porServidor = otros.reduce((a, h) => ({ ...a, [h]: (a[h] ?? 0) + 1 }), {});
  console.log(`  pedidos al servidor del mapa: ${pedidos.propios.length} (${[...new Set(pedidos.propios)].join(", ")})`);
  console.log(`  pedidos a otro servidor, cortados antes de salir: ${otros.length} ${JSON.stringify(porServidor)}`);

  if (await tramos.count()) {
    // El medio del trazo del primer tramo, en coordenadas de la pantalla (como en EJ-N4.21 y EJ-N9.6).
    const punto = await tramos.first().evaluate((linea) => {
      const medio = linea.getPointAtLength(linea.getTotalLength() / 2);
      const m = linea.getScreenCTM();
      return { x: medio.x * m.a + medio.y * m.c + m.e, y: medio.x * m.b + medio.y * m.d + m.f };
    });
    await pagina.mouse.click(punto.x, punto.y);
    await pagina.waitForTimeout(300);
    console.log(`  al tocar el primer tramo: ${(await pagina.locator("#acuses").innerText()).trim()}`);
  }
  await pagina.screenshot({ path: join(CAPTURAS, `${nombre}.png`) });
  console.log(`  captura: capturas/${nombre}.png`);
  await navegador.close();
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
