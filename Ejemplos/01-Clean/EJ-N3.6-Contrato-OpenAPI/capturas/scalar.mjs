// EJ-N3.6 (U-N3.2): Scalar abierto en un navegador. La página, el esquema Bearer, el campo del token y una
// operación mandada desde la página sin token y con token. Chromium de la imagen de Playwright, sin interfaz.
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import crypto from 'node:crypto';
import fs from 'node:fs';

const OUT = process.env.OUT;
const DOTNET = process.env.DOTNET;
const CAP = `${OUT}/capturas`;
const BASE = 'http://127.0.0.1:5071';
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
const json = o => JSON.stringify(o);
let fallas = 0;
const comprobar = (cond, que) => { log(cond ? 'OK   ' : 'FALLA', que); if (!cond) fallas++; };

// Los valores de prueba de EJ-N3.6 (TokenDePrueba.cs): inventados, ILUSTRATIVOS.
const Emisor = 'https://identidad.ejemplo.invalid', Audiencia = 'tramos-api';
const Clave = 'clave-de-prueba-de-32-caracteres-o-mas-solo-para-las-pruebas';
const b64 = o => Buffer.from(typeof o === 'string' ? o : JSON.stringify(o)).toString('base64url');
function token() {
  const ahora = Math.floor(Date.now() / 1000);
  const cuerpo = `${b64({ alg: 'HS256', typ: 'JWT' })}.${b64({ iss: Emisor, aud: Audiencia, sub: 'carga.ejemplo', nbf: ahora - 5, iat: ahora - 5, exp: ahora + 300 })}`;
  return `${cuerpo}.${crypto.createHmac('sha256', Clave).update(cuerpo).digest('base64url')}`;
}

const dir = `${OUT}/pub/ej-n3.6`;
const api = spawn(DOTNET, [`${dir}/Tramos.WebAPI.dll`, '--urls', BASE], {
  cwd: dir, stdio: ['ignore', 'pipe', 'pipe'],
  env: { ...process.env, HOME: '/tmp', ASPNETCORE_ENVIRONMENT: 'Development',
    ConnectionStrings__Tramos: 'Host=localhost;Port=5432;Database=tramos_api;Username=postgres;Password=guias',
    Autenticacion__Emisor: Emisor, Autenticacion__Audiencia: Audiencia, Autenticacion__ClaveDeFirma: Clave } });
const reg = fs.createWriteStream(`${OUT}/ej-n3.6-api.log`); api.stdout.pipe(reg); api.stderr.pipe(reg);
for (let i = 0; i < 150; i++) { try { await fetch(`${BASE}/capas`); break; } catch { await dormir(200); } }

const browser = await chromium.launch();
log('Chromium', browser.version());
const ctx = await browser.newContext({ viewport: { width: 1400, height: 900 }, locale: 'es-AR' });
const page = await ctx.newPage();
const pedidos = [];
page.on('request', r => { if (r.url().includes('/api/tramos')) pedidos.push({ metodo: r.method(), url: r.url().replace(BASE, ''), authorization: r.headers()['authorization'] ?? '(sin encabezado)' }); });
const estados = [];
page.on('response', r => { if (r.url().includes('/api/tramos')) estados.push(r.status()); if (r.url().includes('/api/tramos')) log(`respuesta a ${r.request().method()} ${r.url().replace(BASE, '')}: ${r.status()}`); });
page.on('pageerror', e => log('error de la página:', e.message));
const externos = new Set();
page.on('request', r => { const u = new URL(r.url()); if (u.origin !== BASE) externos.add(u.origin); });

log('--- 1. /scalar/v1: la página lee el documento y lista las operaciones');
const resp = await page.goto(`${BASE}/scalar/v1`, { waitUntil: 'networkidle' });
log('GET /scalar/v1:', resp.status());
await dormir(1500);
const texto = await page.evaluate(() => document.body.innerText);
const ops = ['/api/tramos', '/api/tramos/{id}'].map(o => `${o}: ${texto.includes(o)}`);
log('título:', await page.title(), '| operaciones en la página:', ops.join(', '));
comprobar(resp.status() === 200 && texto.includes('/api/tramos'), 'la página se sirve sin token y muestra las operaciones del documento');
comprobar(/Bearer/i.test(texto), 'la página muestra el esquema Bearer');
await page.screenshot({ path: `${CAP}/n3.6-1-scalar.png` });

// Lo que la página ofrece para la autenticación: los campos de texto visibles, con su rótulo.
const campos = () => page.evaluate(() => [...document.querySelectorAll('input, textarea, [contenteditable="true"]')]
  .filter(e => e.offsetParent !== null)
  .map(e => ({ tag: e.tagName.toLowerCase(), type: e.type ?? '', placeholder: e.placeholder ?? '', aria: e.getAttribute('aria-label') ?? '', id: e.id })));
log('campos visibles en la referencia:', json(await campos()));

log('--- 2. La operación GET /api/tramos?ruta= desde el cliente de la página: sin token');
const ids = await page.evaluate(() => [...document.querySelectorAll('[id*="api/tramos"]')].map(e => e.id));
log('secciones de operaciones en la página:', json(ids));
const idGet = ids.find(x => /GET\/api\/tramos$/.test(x));
let abierto = false;
if (idGet) {
  const b = page.locator(`[id="${idGet}"]`).getByRole('button', { name: /Test Request/i }).first();
  if (await b.count()) { await b.click(); await dormir(1500); abierto = true; }
}
log('cliente abierto en GET /api/tramos:', abierto, '| dirección:', await page.locator('text=/api/tramos').first().textContent().catch(() => '?'));
const metodo = await page.evaluate(() => [...document.querySelectorAll('*')].find(e => e.children.length === 0 && /^(GET|POST)$/.test(e.textContent.trim()) && e.closest('[role="dialog"], .scalar-client, .api-client'))?.textContent.trim() ?? '(no se encontró)');
log('método en la barra del cliente:', metodo);
// El valor de «ruta» en «Query Parameters»: la fila cuya clave dice ruta.
async function ponerRuta(valor) {
  const i = await page.evaluate(() => [...document.querySelectorAll('[aria-label=" Key"]')].filter(e => e.offsetParent !== null).findIndex(e => e.textContent.trim() === 'ruta'));
  log('fila «ruta» en los parámetros:', i);
  if (i < 0) return false;
  const v = page.locator('[aria-label=" Value"]').filter({ visible: true }).nth(i);
  await v.click(); await page.keyboard.press('Control+A'); await page.keyboard.type(valor); await dormir(300);
  return true;
}
const campoDelCliente = page.locator('input[id^="scalar-client"][placeholder="Token"]').first();
async function mandar() {
  const enviar = page.getByRole('button', { name: /^Send/i }).first();
  if (!(await enviar.count())) return false;
  await enviar.click(); await dormir(2500); return true;
}
if (abierto) {
  log('ruta=RN9999:', await ponerRuta('RN9999'));
  log('campo del token en el cliente:', await campoDelCliente.count(), '| valor:', json(await campoDelCliente.inputValue().catch(() => null)));
  const n0 = pedidos.length;
  log('envío sin token:', await mandar());
  const sinToken = pedidos.slice(n0).at(-1);
  log('pedido mandado por la página:', json(sinToken ?? null), '| respuesta:', estados.at(-1));
  comprobar(!!sinToken && sinToken.metodo === 'GET' && /ruta=RN9999/.test(sinToken.url) && estados.at(-1) === 401, 'sin token, GET /api/tramos?ruta=RN9999 desde la página: 401');
  await page.screenshot({ path: `${CAP}/n3.6-3-sin-token.png` });

  log('--- 3. Con token: se pega en el campo «Bearer Token» del cliente');
  const tk = token();
  await campoDelCliente.fill(tk); await dormir(300);
  const n1 = pedidos.length;
  log('envío con token:', await mandar());
  const conToken = pedidos.slice(n1).at(-1);
  log('pedido mandado por la página:', json(conToken ? { ...conToken, authorization: conToken.authorization.replace(/(Bearer \S{12})\S+/, '$1…') } : null), '| respuesta:', estados.at(-1));
  comprobar(!!conToken && conToken.authorization === `Bearer ${tk}` && estados.at(-1) === 200, 'con token, la página manda Authorization: Bearer <el token pegado> y la API responde 200');
  const cuerpo = (await page.evaluate(() => document.body.innerText)).match(/RN9999\d{4}/g) ?? [];
  log('códigos de tramo que muestra la respuesta en la página:', json([...new Set(cuerpo)]));
  await page.screenshot({ path: `${CAP}/n3.6-4-con-token.png` });
} else { log('no se abrió el cliente en GET /api/tramos'); fallas++; }
log('orígenes externos que pidió la página:', json([...externos]));

await browser.close();
api.kill('SIGTERM');
log(`fallas: ${fallas}`);
process.exit(fallas === 0 ? 0 : 1);
