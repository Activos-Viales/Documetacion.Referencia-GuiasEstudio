// El foco en EJ-N12.26 cuando el control que lo tenía sale de la página: «Detener», una sugerencia (tarjeta y píldora)
// y la conversación que vence. A 1280, 768 y 390 px, en Chromium sin interfaz. Dos paneles: A, con la redacción
// guionada (sin red), para tener «Detener»; B, con la IA apagada. La consola no usa la API de tramos: no hay doble.
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import fs from 'node:fs';

const { OUT, DOTNET, PUB } = process.env;
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
let fallas = 0;
const comprobar = (cond, que, dato = '') => { log(cond ? 'OK   ' : 'FALLA', que, dato); if (!cond) fallas++; };

const comun = { ...process.env, HOME: '/tmp', ASPNETCORE_ENVIRONMENT: 'Production', Api__BaseUrl: 'http://127.0.0.1:5090/' };
const paneles = {
  A: { puerto: 5081, que: 'redacción guionada (sin red), rol carga', env: { Consola__Redaccion: 'guionada' } },
  B: { puerto: 5082, que: 'IA apagada, rol carga', env: {} },
};
const procesos = [];
for (const [nombre, p] of Object.entries(paneles)) {
  p.url = `http://127.0.0.1:${p.puerto}`;
  const proc = spawn(DOTNET, [`${PUB}/Tramos.Panel.dll`, '--urls', p.url], { cwd: PUB, env: { ...comun, ...p.env }, stdio: ['ignore', 'pipe', 'pipe'] });
  const reg = fs.createWriteStream(`${OUT}/panel-foco-${nombre}.log`);
  proc.stdout.pipe(reg); proc.stderr.pipe(reg);
  procesos.push(proc);
  log(`panel ${nombre} (${p.que}) en ${p.url}`);
}
for (const p of Object.values(paneles)) {
  for (let i = 0; ; i++) {
    try { const r = await fetch(p.url + '/'); if (r.status < 500) break; } catch { }
    if (i > 150) throw new Error(`no arrancó ${p.url}`);
    await dormir(200);
  }
}
const browser = await chromium.launch();
log('Chromium', browser.version());

const nombreDelFoco = () => {
  const e = document.activeElement;
  if (!e || e === document.body) return 'body';
  return `${e.tagName.toLowerCase()}${e.id ? '#' + e.id : ''}${e.dataset.accion ? '[data-accion=' + e.dataset.accion + ']' : ''}`;
};
async function abrir(ctx, panel) {
  const page = await ctx.newPage();
  await page.goto(paneles[panel].url + '/');
  await page.waitForSelector('[data-interactiva=si]', { state: 'attached', timeout: 20000 });
  await page.click('button[data-accion=abrir]');
  await page.waitForSelector('section#consola');
  await dormir(150);
  return page;
}
const foco = page => page.evaluate(nombreDelFoco);

for (const [w, h] of [[1280, 800], [768, 1024], [390, 844]]) {
  log(`===== ${w} × ${h} =====`);
  const ctx = await browser.newContext({ viewport: { width: w, height: h }, locale: 'es-AR' });

  // Panel A: la sugerencia del vacío (tarjeta), «Detener» y una píldora.
  let page = await abrir(ctx, 'A');
  await page.click('[aria-label=Sugerencias] button:has-text("progresiva")');
  await page.waitForSelector('[data-borrador]', { timeout: 10000 });
  await dormir(200);
  comprobar(await page.locator('[aria-label=Sugerencias]').count() === 0, `${w} la tarjeta elegida ya no está en la página`);
  comprobar(await foco(page) === 'textarea#consola-campo', `${w} una sugerencia (tarjeta): el foco pasa al campo`, await foco(page));
  await page.waitForFunction(() => (document.querySelector('[data-borrador]')?.textContent || '').length > 40, null, { timeout: 10000 });
  await page.click('[data-accion=detener]');
  await page.waitForFunction(() => /Detuviste/.test(document.querySelector('[data-turno="1"]')?.textContent || ''), null, { timeout: 10000 });
  await dormir(200);
  comprobar(await page.locator('[data-accion=detener]').count() === 0, `${w} «Detener» ya no está en la página`);
  comprobar(await foco(page) === 'textarea#consola-campo', `${w} «Detener»: el foco pasa al campo`, await foco(page));
  await page.click('[aria-label="Probá con"] button >> nth=0');
  await page.waitForSelector('[data-turno="2"]');
  await dormir(200);
  comprobar(await foco(page) === 'textarea#consola-campo', `${w} una sugerencia (píldora): el foco pasa al campo`, await foco(page));
  await page.close();

  // Panel B: la conversación vence mientras se espera; el compositor se va.
  page = await abrir(ctx, 'B');
  await page.fill('#consola-campo', 'Retomá la conversación de ayer');
  await page.press('#consola-campo', 'Enter');
  await page.waitForSelector('[data-no-disponible]');
  await dormir(200);
  comprobar(await page.locator('#consola-campo').count() === 0, `${w} no disponible: el campo ya no está en la página`);
  comprobar(await foco(page) === 'h2#consola-titulo', `${w} no disponible: el foco va al título de la consola`, await foco(page));
  await page.keyboard.press('Tab');
  log(`${w} no disponible, con Tab desde el título:`, await foco(page));
  await page.close();
  await ctx.close();
}

await browser.close();
for (const p of procesos) p.kill('SIGTERM');
await dormir(500);
for (const n of Object.keys(paneles)) {
  const errores = fs.readFileSync(`${OUT}/panel-foco-${n}.log`, 'utf8').split('\n').filter(l => /^fail:|Unhandled exception|JSException/.test(l));
  comprobar(errores.length === 0, `panel ${n}: sin errores en el registro del servidor`, errores.slice(0, 3).join(' | '));
}
log(`fallas: ${fallas}`);
process.exit(fallas ? 1 : 0);
