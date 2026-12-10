// PdC-5 · Lo que el mapa dibuja, visto en un navegador. Para cada panel de PANELES ingresa con la cuenta, abre /mapa,
// cuenta las líneas que dibujó Leaflet y toca cada una: el acuse que vuelve por la costura (main.js → .NET) dice el
// código del tramo. Así se sabe QUÉ tramos dibujó, no sólo cuántos. Todo pedido a otro servidor se corta y se cuenta.
// Uso (dentro del servicio «navegador-pdc5»): node navegador.cjs <momento> [captura]
// Variables: PANELES («nombre=url nombre=url»), USUARIO, CLAVE y NODE_PATH (donde está playwright-core).
// Por cada panel escribe una línea «RESULTADO <panel> <líneas> <códigos separados por comas, o «-»>».
const { chromium } = require("playwright-core");
const { mkdirSync } = require("node:fs");

const PANELES = (process.env.PANELES ?? "sistema=http://panel:8080/")
  .split(/\s+/)
  .filter(Boolean)
  .map((p) => ({ nombre: p.split("=")[0], url: p.slice(p.indexOf("=") + 1) }));
const [momento = "momento", captura = ""] = process.argv.slice(2);
const CAPTURAS = "/pdc5/capturas";

async function irA(pagina, url) {
  // El panel puede estar terminando de arrancar: hasta 30 intentos, uno por segundo.
  for (let i = 1; ; i++) {
    try {
      return await pagina.goto(url);
    } catch (e) {
      if (i >= 30) throw e;
      await new Promise((r) => setTimeout(r, 1000));
    }
  }
}

async function mirar(navegador, { nombre, url }) {
  const contexto = await navegador.newContext({ viewport: { width: 1000, height: 900 } });
  const pagina = await contexto.newPage();
  const cortados = [];
  await pagina.route((u) => new URL(u.href).host !== new URL(url).host, (ruta) => {
    cortados.push(new URL(ruta.request().url()).hostname);
    return ruta.abort();
  });
  pagina.on("pageerror", (e) => console.log(`  [${nombre}] error de la página: ${e.message}`));

  await irA(pagina, url + "ingreso");
  await pagina.fill("#usuario", process.env.USUARIO ?? "");
  await pagina.fill("#clave", process.env.CLAVE ?? "");
  await Promise.all([pagina.waitForLoadState("load"), pagina.click("button[type=submit]")]);
  await pagina.goto(url + "mapa");
  await pagina.waitForSelector("#estado-del-mapa:not([data-dibujados='-1'])", { timeout: 30_000 });
  console.log(`  [${nombre}] ${url}mapa · cuenta ${process.env.USUARIO} · ${(await pagina.locator("#estado-del-mapa").innerText()).trim()}`);

  const lineas = pagina.locator(".mapa-con-capa path.capa-tramo");
  const n = await lineas.count();
  const acuse = async () => ((await pagina.locator("#acuse").count()) ? (await pagina.locator("#acuse").innerText()).trim() : "");
  const codigos = [];
  for (let i = 0; i < n; i++) {
    // El punto medio de la línea, en la pantalla; el clic ahí es el del usuario que toca el tramo.
    const punto = await lineas.nth(i).evaluate((linea) => {
      const medio = linea.getPointAtLength(linea.getTotalLength() / 2);
      const m = linea.getScreenCTM();
      return { x: medio.x * m.a + medio.y * m.c + m.e, y: medio.x * m.b + medio.y * m.d + m.f };
    });
    const antes = await acuse();
    await pagina.mouse.click(punto.x, punto.y);
    await pagina
      .waitForFunction((previo) => (document.querySelector("#acuse")?.textContent ?? "").trim() !== previo, antes, { timeout: 5_000 })
      .catch(() => {});
    const texto = await acuse();
    codigos.push((texto.match(/tocado:\s*(\S+)/) ?? [null, "(sin-acuse)"])[1]);
  }
  const porServidor = cortados.reduce((a, h) => ({ ...a, [h]: (a[h] ?? 0) + 1 }), {});
  console.log(`  [${nombre}] líneas de Leaflet: ${n} · tocadas, dicen: ${codigos.join(", ") || "(ninguna)"}`);
  console.log(`  [${nombre}] pedidos a otro servidor, cortados antes de salir: ${cortados.length} ${JSON.stringify(porServidor)}`);
  if (captura) {
    mkdirSync(CAPTURAS, { recursive: true });
    await pagina.screenshot({ path: `${CAPTURAS}/${momento}-${nombre}.png`, fullPage: true });
    console.log(`  [${nombre}] captura: capturas/${momento}-${nombre}.png`);
  }
  console.log(`RESULTADO ${nombre} ${n} ${codigos.sort().join(",") || "-"} ${cortados.length}`);
  await contexto.close();
}

(async () => {
  const navegador = await chromium.launch();
  console.log(`Chromium ${navegador.version()} · momento ${momento}`);
  let rc = 0;
  for (const panel of PANELES) {
    try {
      await mirar(navegador, panel);
    } catch (e) {
      console.log(`RESULTADO ${panel.nombre} ERROR ${String(e.message ?? e).split("\n")[0].replace(/\s+/g, "_")} -`);
      rc = 1;
    }
  }
  await navegador.close();
  process.exit(rc);
})();
