// ID-3 · El mapa del panel, en un navegador: ingresa con una cuenta de prueba, abre /mapa y cuenta lo que Leaflet
// dibujó. Todo pedido a otro servidor que el panel se corta antes de salir y se cuenta: sin fondo, tiene que dar 0.
// Uso (dentro del servicio «navegador»): node navegador.cjs <nombre de la captura>
// Variables: PANEL (la dirección del panel), USUARIO y CLAVE (la cuenta), NODE_PATH (donde está playwright-core).
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");
const { join } = require("node:path");

const PANEL = process.env.PANEL ?? "http://localhost:8091/";
const CAPTURAS = join(__dirname, "capturas");
const [nombre = "mapa"] = process.argv.slice(2);
const propio = (url) => new URL(url).host === new URL(PANEL).host;

(async () => {
  mkdirSync(CAPTURAS, { recursive: true });
  const navegador = await chromium.launch();
  const pagina = await navegador.newPage({ viewport: { width: 1000, height: 900 } });
  const cortados = [];
  await pagina.route((url) => !propio(url.href), (ruta) => {
    cortados.push(new URL(ruta.request().url()).hostname);
    return ruta.abort();
  });
  pagina.on("pageerror", (e) => console.log(`  error de la página: ${e.message}`));

  console.log(`Chromium ${navegador.version()} · ${PANEL} · cuenta ${process.env.USUARIO}`);
  await pagina.goto(PANEL + "ingreso");
  await pagina.fill("#usuario", process.env.USUARIO ?? "");
  await pagina.fill("#clave", process.env.CLAVE ?? "");
  await Promise.all([pagina.waitForLoadState("load"), pagina.click("button[type=submit]")]);
  console.log(`  después de ingresar: ${new URL(pagina.url()).pathname}`);

  await pagina.goto(PANEL + "mapa");
  await pagina.waitForSelector("#estado-del-mapa:not([data-dibujados='-1'])", { timeout: 30_000 });
  const tramos = pagina.locator(".mapa-con-capa path.capa-tramo");
  console.log(`  ${(await pagina.locator("#estado-del-mapa").innerText()).trim()}`);
  console.log(`  tramos dibujados: ${await tramos.count()} · sin dibujo, según la API: ${await pagina.locator("#sin-dibujo").innerText()}`);
  const caja = pagina.locator(".leaflet-control-attribution");
  console.log(`  atribución: «${(await caja.innerText()).replace(/\s+/g, " ").trim()}» · visible: ${await caja.isVisible()}`);
  const porServidor = cortados.reduce((a, h) => ({ ...a, [h]: (a[h] ?? 0) + 1 }), {});
  console.log(`  pedidos a otro servidor, cortados antes de salir: ${cortados.length} ${JSON.stringify(porServidor)}`);

  if (await tramos.count()) {
    // Tocar el primer tramo: el acuse cruza la costura (main.js → .NET) y la página lo muestra.
    const punto = await tramos.first().evaluate((linea) => {
      const medio = linea.getPointAtLength(linea.getTotalLength() / 2);
      const m = linea.getScreenCTM();
      return { x: medio.x * m.a + medio.y * m.c + m.e, y: medio.x * m.b + medio.y * m.d + m.f };
    });
    await pagina.mouse.click(punto.x, punto.y);
    await pagina.waitForSelector("#acuse", { timeout: 5_000 }).catch(() => {});
    const acuse = pagina.locator("#acuse");
    console.log(`  al tocar el primer tramo: ${(await acuse.count()) ? (await acuse.innerText()).trim() : "(sin acuse)"}`);
  }
  await pagina.screenshot({ path: join(CAPTURAS, `${nombre}.png`), fullPage: true });
  console.log(`  captura: capturas/${nombre}.png`);
  await navegador.close();
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
