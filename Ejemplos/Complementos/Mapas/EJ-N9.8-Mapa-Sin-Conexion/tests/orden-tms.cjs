// EJ-N9.8 · Falla provocada del orden de las filas, en Chromium SIN RED: la carpeta de las teselas tiene las del
// orden TMS (orden-tms.sh la monta encima de dist/teselas) y el mapa, sin cambios, las pide en orden XYZ.
// Uso: NODE_PATH=<carpeta con playwright-core> node tests/orden-tms.cjs
const { chromium } = require("playwright-core");
const { existsSync } = require("node:fs");
const { join } = require("node:path");

const ANFITRION = process.env.ANFITRION ?? "http://localhost:8080/";
const CAPTURA = join(__dirname, "..", "capturas", "5-orden-tms.png");
const TESELAS = join(__dirname, "..", "dist", "teselas");
const propio = (url) => new URL(url).hostname === "localhost";
let fallas = 0;
const comprobar = (condicion, texto) => {
  console.log(`  ${condicion ? "ok  " : "FALLA"} ${texto}`);
  if (!condicion) fallas++;
};

(async () => {
  const navegador = await chromium.launch();
  console.log(`Chromium ${navegador.version()}`);
  console.log("\n== 6 · falla provocada: teselas en orden TMS, leídas como XYZ (acercamiento 14, sobre el tramo)");
  const pagina = await navegador.newPage({ viewport: { width: 760, height: 560 } });
  const teselas = [];
  const cortados = [];
  await pagina.route((url) => !propio(url.href), (ruta) => {
    cortados.push(ruta.request().url());
    return ruta.abort();
  });
  pagina.on("response", (r) => {
    const ruta = new URL(r.url()).pathname;
    if (propio(r.url()) && ruta.startsWith("/teselas/")) teselas.push({ ruta, estado: r.status() });
  });
  await pagina.goto(ANFITRION);
  await pagina.waitForFunction(() => window.mapaListo === true, null, { timeout: 30_000 });
  await pagina.waitForLoadState("networkidle");
  await pagina.waitForTimeout(500);

  const t = await pagina.evaluate(() => window.teselas);
  const porEstado = teselas.reduce((a, p) => ({ ...a, [p.estado]: (a[p.estado] ?? 0) + 1 }), {});
  console.log(`  teselas cargadas: ${t.cargadas}; con error: ${t.conError}`);
  console.log(`  pedidos de teselas al anfitrión: ${teselas.length} ${JSON.stringify(porEstado)}`);
  console.log(`  pedidos a otro servidor, cortados antes de salir: ${cortados.length}`);
  // Para cada tesela pedida (z/x/y, XYZ), ¿está en la carpeta en la fila invertida, 2^z - 1 - y, la del orden TMS?
  const invertidas = teselas.map(({ ruta }) => {
    const [z, x, y] = ruta.match(/\/teselas\/(\d+)\/(\d+)\/(\d+)\.png$/).slice(1).map(Number);
    return existsSync(join(TESELAS, `${z}`, `${x}`, `${2 ** z - 1 - y}.png`));
  });
  if (teselas.length) {
    const [z, x, y] = teselas[0].ruta.match(/(\d+)\/(\d+)\/(\d+)\.png$/).slice(1).map(Number);
    console.log(`  la primera: ${teselas[0].ruta} → ${teselas[0].estado}; en la carpeta está ${z}/${x}/${2 ** z - 1 - y}.png: ${invertidas[0]}`);
  }
  console.log(`  pedidas cuya fila invertida está en la carpeta: ${invertidas.filter(Boolean).length} de ${teselas.length}`);
  comprobar(t.cargadas === 0 && (porEstado["404"] ?? 0) === teselas.length && teselas.length > 0,
    "no carga ninguna tesela: cada pedido recibe 404 y el fondo queda gris, con el tramo encima");
  comprobar(invertidas.length > 0 && invertidas.every(Boolean), "las teselas están, en la fila del orden TMS");
  comprobar(cortados.length === 0, "ningún pedido a otro servidor");
  await pagina.screenshot({ path: CAPTURA });
  await navegador.close();
  console.log(fallas === 0 ? "== todas las comprobaciones en verde" : `== ${fallas} comprobaciones fallaron`);
  process.exit(fallas === 0 ? 0 : 1);
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
