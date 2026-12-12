// EJ-N12.I en un navegador: la consola dentro del sistema de ID-1, con la API y la base de verdad.
// Chromium de la imagen de Playwright, sin interfaz. El sistema ya está arriba (compose de ID-1 más compose.ia.yaml).
// Lo que mira: que la lista salga de la API; que «Revisar y registrar» abra el alta con los campos puestos y que,
// recién cuando la persona confirma, el tramo quede en la base; que la regla del servidor siga mandando (el mismo
// alta otra vez es rechazada); y qué pasa cuando la respuesta fija de la consola no coincide con la base.
import { chromium } from 'playwright-core';

const PANEL = process.env.PANEL;   // http://127.0.0.1:8081
const API = process.env.API;       // http://127.0.0.1:8080
const CAP = `${process.env.OUT}/capturas`;
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
let fallas = 0;
const comprobar = (cond, que, dato = '') => { log(cond ? 'OK   ' : 'FALLA', que, dato); if (!cond) fallas++; };

async function codigosEnLaBase() {
  const r = await fetch(`${API}/api/tramos/pagina?page=1&size=50`);
  const j = await r.json();
  return j.tramos.map(t => t.codigo);
}

const browser = await chromium.launch();
log('Chromium', browser.version());

async function abrir(ctx, ruta) {
  const page = await ctx.newPage();
  await page.goto(PANEL + ruta);
  await page.waitForSelector('[data-interactiva=si]', { state: 'attached', timeout: 30000 });
  await page.waitForSelector('.section-label__count, [data-vacio]', { timeout: 15000 }).catch(() => {});
  return page;
}
async function abrirConsola(page) {
  await page.click('button[data-accion=abrir]');
  await page.waitForSelector('section#consola');
  await dormir(150);
}
async function captura(page, nombre) {
  const archivo = `${CAP}/n12.i-${nombre}.png`;
  await page.screenshot({ path: archivo });
  log('captura', archivo.replace(process.env.OUT + '/', ''));
}
async function hastaConfirmar(page) {
  for (let i = 0; i < 5 && await page.locator('[data-accion=confirmar]').count() === 0; i++) {
    await page.click('[data-accion=siguiente]');
    await dormir(200);
  }
}

log('en la base antes:', JSON.stringify(await codigosEnLaBase()));

for (const [w, h] of [[1280, 800], [768, 1024], [390, 844]]) {
  const ctx = await browser.newContext({ viewport: { width: w, height: h } });

  if (w === 1280) {
    // 1. La lista sale de la API de ID-1 (la base nace sin tramos), con la consola en el layout.
    let page = await abrir(ctx, '/tramos');
    const vacia = await page.locator('[data-vacio=sin-datos]').count();
    comprobar(vacia === 1, `${w} la lista viene de la API: la base todavía no tiene tramos`);
    await captura(page, `01-lista-desde-la-api-${w}`);

    // 2. «Revisar y registrar»: la consola arma el destino D-06; no guarda nada.
    await abrirConsola(page);
    comprobar(await page.locator('[data-motivo]').count() === 1, `${w} la cabecera dice que la redacción con IA está apagada`,
      await page.locator('[data-motivo]').textContent());
    await page.click('[aria-label=Sugerencias] button:has-text("Cargá")');
    await page.waitForSelector('a[data-destino]');
    await captura(page, `02-revisar-y-registrar-${w}`);
    comprobar(!(await codigosEnLaBase()).includes('RN99990040'), `${w} con el destino armado, la base sigue sin RN99990040`);

    // 3. El alta del panel se abre con los campos puestos; la persona revisa y confirma.
    await page.click('a[data-destino]');
    await page.waitForSelector('#alta-codigo', { timeout: 15000 });
    await dormir(400);
    log(`${w} dirección: ${page.url().replace(PANEL, '')}`);
    comprobar(await page.inputValue('#alta-codigo') === 'RN99990040', `${w} el alta se abrió con el código puesto`);
    comprobar(await page.inputValue('#alta-superficie') === 'NoPavimentada', `${w} y con la superficie`);
    await captura(page, `03-alta-con-los-campos-${w}`);
    await hastaConfirmar(page);
    await captura(page, `04-antes-de-confirmar-${w}`);
    comprobar(!(await codigosEnLaBase()).includes('RN99990040'), `${w} antes de «Dar de alta», la base sigue sin RN99990040`);
    await page.click('[data-accion=confirmar]');
    await page.waitForSelector('[data-acuse]', { timeout: 15000 });
    const acuse = await page.textContent('[data-acuse]');
    comprobar(acuse === 'Tramo RN99990040 guardado.', `${w} el acuse sale del servidor`, acuse);
    await dormir(400);
    await captura(page, `05-acuse-${w}`);
    const enLaBase = await codigosEnLaBase();
    comprobar(enLaBase.includes('RN99990040'), `${w} después de confirmar, RN99990040 está en la base`, JSON.stringify(enLaBase));
    await page.close();
  }

  if (w === 768) {
    // 4. La respuesta fija frente a la base: el guion de la consola no lee la base.
    const page = await abrir(ctx, '/tramos');
    await abrirConsola(page);
    await page.click('[aria-label=Sugerencias] button:has-text("RN9999")');
    await page.waitForSelector('[data-texto]');
    const texto = await page.textContent('[data-texto]');
    log(`${w} respuesta de la consola: ${texto}`);
    const enLaBase = await codigosEnLaBase();
    log(`${w} tramos de RN9999 en la base: ${JSON.stringify(enLaBase.filter(c => c.startsWith('RN9999')))}`);
    const nombrados = [...texto.matchAll(/RN9999\d{4}/g)].map(m => m[0]);
    const ausentes = nombrados.filter(c => !enLaBase.includes(c));
    log(ausentes.length ? 'DESACUERDO' : 'ACUERDO', `${w} tramos que nombra la respuesta fija y no están en la base: ${JSON.stringify(ausentes)}`);
    await captura(page, `06-respuesta-fija-${w}`);
    await page.click('a[data-destino]');
    await page.waitForSelector('.section-label__count, [data-vacio]', { timeout: 15000 });
    await dormir(400);
    log(`${w} dirección: ${page.url().replace(PANEL, '')}`);
    const filas = (await page.locator('tbody tr td:first-child').allTextContents()).map(s => s.trim());
    log(`${w} la lista del destino D-02 (de la API): ${JSON.stringify(filas)}`);
    comprobar(filas.includes('RN99990040'), `${w} el destino lleva a la lista de la base`);
    await captura(page, `07-destino-a-la-lista-${w}`);
    await page.close();
  }

  if (w === 390) {
    // 5. El mismo alta otra vez: el servidor la rechaza y el rechazo queda en el formulario.
    const page = await abrir(ctx, '/tramos');
    await abrirConsola(page);
    await page.click('[aria-label=Sugerencias] button:has-text("Cargá")');
    await page.waitForSelector('a[data-destino]');
    await captura(page, `08-revisar-y-registrar-${w}`);
    await page.click('a[data-destino]');
    await page.waitForSelector('#alta-codigo', { timeout: 15000 });
    await dormir(400);
    await hastaConfirmar(page);
    await page.click('[data-accion=confirmar]');
    await page.waitForFunction(() => document.querySelector('.form__error')?.textContent?.trim()
      || [...document.querySelectorAll('.form__error')].some(e => e.textContent.trim()), null, { timeout: 15000 }).catch(() => {});
    await dormir(400);
    const errores = (await page.locator('.form__error').allTextContents()).map(s => s.trim()).filter(Boolean);
    log(`${w} rechazo en el formulario: ${JSON.stringify(errores)}`);
    comprobar(errores.length > 0, `${w} el servidor rechaza el mismo alta y el rechazo queda en el formulario`);
    comprobar(await page.locator('[data-acuse]').count() === 0, `${w} sin acuse`);
    await captura(page, `09-rechazo-del-servidor-${w}`);
    const enLaBase = await codigosEnLaBase();
    comprobar(enLaBase.filter(c => c === 'RN99990040').length === 1, `${w} RN99990040 sigue una sola vez en la base`, JSON.stringify(enLaBase));
    await page.close();
  }

  await ctx.close();
}

await browser.close();
log(`fallas: ${fallas}`);
process.exit(fallas ? 1 : 0);
