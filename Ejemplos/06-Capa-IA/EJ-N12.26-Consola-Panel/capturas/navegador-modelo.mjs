// La corrida con modelo de EJ-N12.26: el panel con «Consola:Redaccion=modelo» y la raíz de IA de EJ-N12.25 apuntada
// al servidor Ollama local. Las dos preguntas redactables, a 1280 y a 390 px: la captura mientras redacta, la del
// resultado, el texto, el rótulo de origen y el aviso, con sus tiempos. La API de tramos es el doble de navegador.mjs.
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import http from 'node:http';
import fs from 'node:fs';

const OUT = process.env.OUT, DOTNET = process.env.DOTNET, PUB = process.env.PUB;
const IA = { IA__Proveedor: 'ollama', IA__Endpoint: process.env.IA__Endpoint, IA__Modelo: process.env.IA__Modelo, IA__Contexto: '2048' };
const CAP = `${OUT}/capturas`;
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
let fallas = 0;
const comprobar = (cond, que, dato = '') => { log(cond ? 'OK   ' : 'FALLA', que, dato); if (!cond) fallas++; };

// El servidor: versión y modelo, antes de abrir el panel.
for (const ruta of ['/api/version', '/api/tags']) {
  const r = await fetch(IA.IA__Endpoint + ruta);
  const j = await r.json();
  const dato = ruta === '/api/tags' ? JSON.stringify(j.models.map(m => ({ nombre: m.name, digest: m.digest, tamano: m.size }))) : JSON.stringify(j);
  log(`GET ${ruta}`, r.status, dato);
}

// El doble de la API de tramos (sólo lectura), como en navegador.mjs.
const tramos = [
  { id: '8f1c2a3e-0000-4000-8000-000000000020', codigo: 'RN99990020', superficie: 'Pavimentada', progresivaOrigenKm: 0, progresivaDestinoKm: 12.5 },
  { id: '8f1c2a3e-0000-4000-8000-000000000030', codigo: 'RN99990030', superficie: 'NoPavimentada', progresivaOrigenKm: 12.5, progresivaDestinoKm: 20 },
];
const api = http.createServer((req, res) => {
  const url = new URL(req.url, 'http://x');
  const json = (code, o) => { res.writeHead(code, { 'content-type': 'application/json' }); res.end(JSON.stringify(o)); };
  if (req.method === 'GET' && url.pathname === '/api/tramos/pagina')
    return json(200, { tramos, total: tramos.length, pagina: 1, tamano: 10 });
  json(404, {});
});
await new Promise(r => api.listen(5090, '127.0.0.1', r));

const url = 'http://127.0.0.1:5085';
const env = { ...process.env, ...IA, HOME: '/tmp', ASPNETCORE_ENVIRONMENT: 'Production', Api__BaseUrl: 'http://127.0.0.1:5090/', Consola__Redaccion: 'modelo' };
const proc = spawn(DOTNET, [`${PUB}/Tramos.Panel.dll`, '--urls', url], { cwd: PUB, env, stdio: ['ignore', 'pipe', 'pipe'] });
const reg = fs.createWriteStream(`${OUT}/panel-M.log`); proc.stdout.pipe(reg); proc.stderr.pipe(reg);
log(`panel M (redacción con modelo) en ${url}`, JSON.stringify({ Consola__Redaccion: 'modelo', ...IA }));
for (let i = 0; ; i++) {
  try { const r = await fetch(url + '/'); if (r.status < 500) break; } catch { }
  if (i > 150) throw new Error('no arrancó el panel');
  await dormir(200);
}

const browser = await chromium.launch();
log('Chromium', browser.version());
const estado = page => page.getAttribute('section#consola', 'data-estado');
const preguntas = [
  { id: 'progresiva', texto: '¿Qué es una progresiva?', fija: 'Progresiva: el kilómetro de la ruta donde empieza o termina un tramo, o donde está un bacheo.' },
  { id: 'bacheo', texto: '¿Qué es un bacheo?', fija: 'Bacheo: un daño del pavimento registrado sobre un tramo, en un kilómetro y con su área. No es la obra de repararlo.' },
];
let n = 0;
for (const { w, h } of [{ w: 1280, h: 800 }, { w: 390, h: 844 }]) {
  const ctx = await browser.newContext({ viewport: { width: w, height: h }, locale: 'es-AR' });
  for (const p of preguntas) {
    n++;
    log(`===== ${w} px · ${p.texto} =====`);
    const page = await ctx.newPage();
    await page.goto(url + '/');
    await page.waitForSelector('[data-interactiva=si]', { state: 'attached', timeout: 20000 });
    await page.click('button[data-accion=abrir]');
    await page.waitForSelector('section#consola');
    comprobar(await page.getAttribute('section#consola', 'data-ia') === 'encendida', `${w} ${p.id}: la IA está encendida`, await page.getAttribute('section#consola', 'data-ia'));
    const inicio = Date.now();
    await page.fill('#consola-campo', p.texto);
    await page.press('#consola-campo', 'Enter');
    // La primera parte del borrador o, si la redacción falla antes de empezar, el final.
    const terminada = "!['Pensando', 'Redactando'].includes(document.querySelector('section#consola')?.dataset.estado)"
      + " && document.querySelector('[data-texto]') !== null";
    // El borrador aparece con su marca («Borrador, sin verificar») antes de la primera parte: se espera texto del modelo.
    const conBorrador = "(document.querySelector('[data-borrador]')?.textContent || '').replace('Borrador, sin verificar', '').trim().length > 20";
    await page.waitForFunction(`${conBorrador} || (${terminada})`, null, { timeout: 300000 });
    const primero = Date.now() - inicio;
    if (await page.locator('[data-borrador]').count()) {
      comprobar(await estado(page) === 'Redactando', `${w} ${p.id}: data-estado mientras llegan las partes`, await estado(page));
      log(`${w} ${p.id}: borrador «${(await page.textContent('[data-borrador]')).replace('Borrador, sin verificar', '').trim()}»`);
      log(`${w} ${p.id}: más de 20 caracteres del modelo a los ${(primero / 1000).toFixed(1)} s`);
      await captura(page, `m${n}-redactando-${p.id}-${w}`);
    } else comprobar(false, `${w} ${p.id}: no llegó ninguna parte del modelo`);
    await page.waitForFunction(terminada, null, { timeout: 300000 });
    const total = Date.now() - inicio;
    const texto = (await page.textContent('[data-texto]')).trim();
    const origen = (await page.textContent('[data-origen]')).trim();
    const aviso = (await page.locator('[data-aviso]').count()) ? (await page.textContent('[data-aviso]')).trim() : '(sin aviso)';
    log(`${w} ${p.id}: terminó a los ${(total / 1000).toFixed(1)} s · data-estado ${await estado(page)}`);
    log(`${w} ${p.id}: fija     «${p.fija}»`);
    log(`${w} ${p.id}: mostrada «${texto}»`);
    log(`${w} ${p.id}: origen «${origen}» · aviso «${aviso}»`);
    comprobar(origen === 'Redactado con IA: verificá' ? texto !== p.fija : texto === p.fija,
      `${w} ${p.id}: lo mostrado es la redacción con su rótulo, o la fija con el suyo`);
    comprobar(await page.locator('[data-borrador]').count() === 0, `${w} ${p.id}: no queda borrador`);
    await captura(page, `m${n}-resultado-${p.id}-${w}`);
    await page.close();
  }
  await ctx.close();
}
async function captura(page, nombre) {
  const archivo = `${CAP}/n12.26-${nombre}.png`;
  await page.screenshot({ path: archivo });
  log('captura', archivo.replace(OUT + '/', ''));
}
await browser.close();
proc.kill('SIGTERM'); api.close();
log(`comprobaciones con FALLA: ${fallas}`);
process.exit(fallas ? 1 : 0);
