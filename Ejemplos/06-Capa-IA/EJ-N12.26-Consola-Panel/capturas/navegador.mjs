// La consola en un navegador (EJ-N12.26): una captura por estado a 1280, 768 y 390 px, el menú de sesión con la
// consola abierta, el foco y «Revisar y registrar». Chromium de la imagen de Playwright, sin interfaz.
// El panel corre publicado, cuatro veces, con configuraciones distintas; la API de tramos es un doble en Node
// (dos tramos ILUSTRATIVOS), porque la consola no la usa y el panel sólo la necesita para dibujar la lista.
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import http from 'node:http';
import fs from 'node:fs';

const OUT = process.env.OUT;
const DOTNET = process.env.DOTNET;
const PUB = process.env.PUB;
const CAP = `${OUT}/capturas`;
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
let fallas = 0;
const comprobar = (cond, que, dato = '') => { log(cond ? 'OK   ' : 'FALLA', que, dato); if (!cond) fallas++; };

// ---------- El doble de la API de tramos (sólo lectura) ----------
const tramos = [
  { id: '8f1c2a3e-0000-4000-8000-000000000020', codigo: 'RN99990020', superficie: 'Pavimentada', progresivaOrigenKm: 0, progresivaDestinoKm: 12.5 },
  { id: '8f1c2a3e-0000-4000-8000-000000000030', codigo: 'RN99990030', superficie: 'NoPavimentada', progresivaOrigenKm: 12.5, progresivaDestinoKm: 20 },
];
const api = http.createServer((req, res) => {
  const url = new URL(req.url, 'http://x');
  const json = (code, o) => { res.writeHead(code, { 'content-type': 'application/json' }); res.end(JSON.stringify(o)); };
  if (req.method === 'GET' && url.pathname === '/api/tramos/pagina') {
    const q = (url.searchParams.get('q') || '').toUpperCase();
    const lista = tramos.filter(t => t.codigo.includes(q));
    return json(200, { tramos: lista, total: lista.length, pagina: 1, tamano: Number(url.searchParams.get('size') || 10) });
  }
  const m = url.pathname.match(/^\/api\/tramos\/([0-9a-f-]{36})$/);
  if (req.method === 'GET' && m) { const t = tramos.find(x => x.id === m[1]); return t ? json(200, t) : json(404, {}); }
  json(404, {});
});
await new Promise(r => api.listen(5090, '127.0.0.1', r));
log('el doble de la API escucha en http://127.0.0.1:5090');

// ---------- Cuatro paneles, una configuración cada uno ----------
const comun = {
  ...process.env, HOME: '/tmp', ASPNETCORE_ENVIRONMENT: 'Production',
  Api__BaseUrl: 'http://127.0.0.1:5090/', Consola__EsperaMaxima: '00:00:08',
};
const paneles = {
  A: { puerto: 5081, que: 'redacción guionada (sin red), rol carga', env: { Consola__Redaccion: 'guionada' } },
  B: { puerto: 5082, que: 'IA apagada, rol carga', env: {} },
  C: { puerto: 5083, que: 'consola apagada', env: { Consola__Encendida: 'false' } },
  D: { puerto: 5084, que: 'IA apagada, rol consulta', env: { Consola__Rol: 'consulta' } },
};
const procesos = [];
for (const [nombre, p] of Object.entries(paneles)) {
  p.url = `http://127.0.0.1:${p.puerto}`;
  const proc = spawn(DOTNET, [`${PUB}/Tramos.Panel.dll`, '--urls', p.url], {
    cwd: PUB, env: { ...comun, ...p.env }, stdio: ['ignore', 'pipe', 'pipe'] });
  const reg = fs.createWriteStream(`${OUT}/panel-${nombre}.log`);
  proc.stdout.pipe(reg); proc.stderr.pipe(reg);
  procesos.push(proc);
  log(`panel ${nombre} (${p.que}) en ${p.url}`, JSON.stringify(p.env));
}
for (const p of Object.values(paneles)) {
  for (let i = 0; ; i++) {
    try { const r = await fetch(p.url + '/'); if (r.status < 500) break; } catch { }
    if (i > 150) throw new Error(`no arrancó ${p.url}`);
    await dormir(200);
  }
}
log('los cuatro paneles responden');

const browser = await chromium.launch();
log('Chromium', browser.version());

const anchos = [{ w: 1280, h: 800 }, { w: 768, h: 1024 }, { w: 390, h: 844 }];
const nombreDelFoco = () => {
  const e = document.activeElement;
  if (!e || e === document.body) return 'body';
  return `${e.tagName.toLowerCase()}${e.id ? '#' + e.id : ''}${e.dataset.accion ? '[data-accion=' + e.dataset.accion + ']' : ''}`;
};

async function abrir(ctx, panel, ruta = '/') {
  const page = await ctx.newPage();
  await page.goto(paneles[panel].url + ruta);
  if (panel !== 'C') await page.waitForSelector('[data-interactiva=si]', { state: 'attached', timeout: 20000 });
  else await page.waitForFunction(() => window.Blazor !== undefined, null, { timeout: 20000 });
  return page;
}
async function abrirConsola(page) {
  await page.click('button[data-accion=abrir]');
  await page.waitForSelector('section#consola');
  await dormir(150);
}
async function preguntar(page, texto) {
  await page.fill('#consola-campo', texto);
  await page.press('#consola-campo', 'Enter');   // Enter envía (consola.js)
}
const estado = page => page.getAttribute('section#consola', 'data-estado');
async function captura(page, nombre) {
  const archivo = `${CAP}/n12.26-${nombre}.png`;
  await page.screenshot({ path: archivo });
  log('captura', archivo.replace(OUT + '/', ''));
}

for (const { w, h } of anchos) {
  log(`===== ${w} × ${h} =====`);
  const ctx = await browser.newContext({ viewport: { width: w, height: h }, locale: 'es-AR' });

  // 01 Vacío (panel A: con redacción, sin motivo de apagado). Foco al abrir y al cerrar.
  let page = await abrir(ctx, 'A');
  await abrirConsola(page);
  comprobar(await estado(page) === 'Vacio', `${w} vacío: data-estado`, await estado(page));
  comprobar(await page.evaluate(nombreDelFoco) === 'textarea#consola-campo', `${w} vacío: al abrir, el foco va al compositor`, await page.evaluate(nombreDelFoco));
  const geo = await page.evaluate(() => {
    const b = document.querySelector('.topbar').getBoundingClientRect(), c = document.querySelector('#consola').getBoundingClientRect();
    return { barraAbajo: b.bottom, consola: { top: c.top, left: c.left, width: c.width, height: c.height }, zIndex: getComputedStyle(document.querySelector('#consola')).zIndex };
  });
  log(`${w} superficie:`, JSON.stringify(geo));
  comprobar(geo.consola.top >= geo.barraAbajo - 0.5, `${w} la consola no tapa la barra (su borde de arriba está debajo de la barra)`);
  comprobar(geo.zIndex === '100', `${w} la capa de la consola es --capa-consola`, geo.zIndex);
  const forma = w >= 992 ? 'lateral' : w > 560 ? 'hoja inferior' : 'pantalla completa';
  const esperada = w >= 992 ? geo.consola.width === 380 : w > 560 ? geo.consola.width === w && geo.consola.top > h * 0.3 : geo.consola.width === w;
  comprobar(esperada, `${w} la superficie es ${forma}`);
  await captura(page, `01-vacio-${w}`);
  await page.keyboard.press('Escape');
  await dormir(300);
  comprobar(await page.evaluate(nombreDelFoco) === 'button[data-accion=abrir]', `${w} Escape cierra y el foco vuelve al botón que la abrió`, await page.evaluate(nombreDelFoco));
  await page.close();

  // 02 Pensando y 05 Error (panel B): la consulta tarda más que la espera máxima (8 s).
  page = await abrir(ctx, 'B');
  await abrirConsola(page);
  await preguntar(page, '¿Cuántos bacheos hay en toda la provincia?');
  await page.waitForSelector('[data-buscando]');
  comprobar(await estado(page) === 'Pensando', `${w} pensando: data-estado`);
  comprobar(await page.inputValue('#consola-campo') === '', `${w} pensando: el campo se vació`);
  comprobar(await page.getAttribute('button[data-accion=enviar]', 'aria-disabled') === 'true', `${w} pensando: Enviar con aria-disabled`);
  await captura(page, `02-pensando-${w}`);
  await page.waitForFunction(() => document.querySelector('[data-buscando]')?.textContent === 'Sigue buscando…', null, { timeout: 9000 });
  log(`${w} a los 5 s: «Sigue buscando…»`);
  await page.waitForSelector('section#consola[data-estado=Error]', { timeout: 15000 });
  comprobar(await page.inputValue('#consola-campo') === '¿Cuántos bacheos hay en toda la provincia?', `${w} error: lo escrito volvió al campo`);
  comprobar(await page.evaluate(nombreDelFoco) === 'textarea#consola-campo', `${w} error: el foco queda en el campo`, await page.evaluate(nombreDelFoco));
  comprobar(await page.locator('[data-destino]').count() === 0, `${w} error: sin destino`);
  await captura(page, `05-error-${w}`);
  await page.close();

  // 03 Redactando (panel A, redacción guionada): el borrador marcado y «Detener» arriba.
  page = await abrir(ctx, 'A');
  await abrirConsola(page);
  await page.click('[aria-label=Sugerencias] button:has-text("progresiva")');
  await page.waitForFunction(() => (document.querySelector('[data-borrador]')?.textContent || '').length > 60, null, { timeout: 10000 });
  comprobar(await estado(page) === 'Redactando', `${w} redactando: data-estado`);
  comprobar(await page.getAttribute('[data-borrador]', 'aria-hidden') === 'true', `${w} redactando: el borrador está oculto al lector`);
  await captura(page, `03-redactando-${w}`);
  await page.waitForSelector('[data-texto]', { timeout: 10000 });
  log(`${w} redactado:`, await page.textContent('[data-texto]'), '·', (await page.textContent('[data-origen]')).trim());
  await page.close();

  // 04 Respuesta (panel B): rótulo de origen, destino del catálogo y anuncio de una línea. Nada en el almacenamiento.
  page = await abrir(ctx, 'B');
  await abrirConsola(page);
  await page.click('[aria-label=Sugerencias] button:has-text("RN9999")');
  await page.waitForSelector('[data-texto]');
  comprobar(await estado(page) === 'Respuesta', `${w} respuesta: data-estado`);
  comprobar((await page.textContent('[data-origen]')).trim() === 'Respuesta fija', `${w} respuesta: rótulo de origen`);
  comprobar(await page.getAttribute('a[data-destino]', 'href') === 'tramos?q=RN9999', `${w} respuesta: el destino sale del catálogo`);
  log(`${w} región viva: «${await page.textContent('[data-anuncio]')}»`);
  const almacen = await page.evaluate(() => {
    const todo = s => Object.keys(s).map(k => `${k}=${s.getItem(k)}`);
    return { local: todo(localStorage), sesion: todo(sessionStorage) };
  });
  log(`${w} almacenamiento de la pestaña:`, JSON.stringify(almacen));
  comprobar(![...almacen.local, ...almacen.sesion].some(v => /RN9999|tramos tiene/i.test(v)), `${w} el almacenamiento no guarda texto de la conversación`);
  await captura(page, `04-respuesta-${w}`);
  await page.close();

  // 06 Sin permiso (panel D, rol consulta).
  page = await abrir(ctx, 'D');
  await abrirConsola(page);
  await preguntar(page, 'Cargá el tramo RN99990040, no pavimentado, del km 20 al 32');
  await page.waitForSelector('[data-bloqueo]');
  comprobar(await estado(page) === 'SinPermiso', `${w} sin permiso: data-estado`);
  comprobar(await page.locator('[data-destino]').count() === 0, `${w} sin permiso: no arma el alta`);
  await captura(page, `06-sin-permiso-${w}`);
  await page.close();

  // 07 Aclaración (panel B).
  page = await abrir(ctx, 'B');
  await abrirConsola(page);
  await preguntar(page, '¿Cómo está el bache?');
  await page.waitForSelector('[data-opcion]');
  comprobar(await estado(page) === 'Aclaracion', `${w} aclaración: data-estado`);
  await captura(page, `07-aclaracion-${w}`);
  await page.close();

  // 08 IA apagada (panel B): el motivo en la cabecera y la respuesta fija.
  page = await abrir(ctx, 'B');
  await abrirConsola(page);
  await page.click('[aria-label=Sugerencias] button:has-text("progresiva")');
  await page.waitForSelector('[data-texto]');
  comprobar(await page.getAttribute('section#consola', 'data-ia') === 'apagada', `${w} IA apagada: data-ia`);
  log(`${w} motivo: «${await page.textContent('[data-motivo]')}»`);
  comprobar(await page.locator('[data-accion=detener]').count() === 0, `${w} IA apagada: no hay Detener`);
  await captura(page, `08-ia-apagada-${w}`);
  await page.close();

  // 09 Consola apagada (panel C): ni botón ni panel.
  page = await abrir(ctx, 'C');
  await dormir(500);
  comprobar(await page.locator('button[data-accion=abrir], section#consola, .consola-raiz').count() === 0, `${w} consola apagada: no hay rastro`);
  await captura(page, `09-consola-apagada-${w}`);
  await page.close();

  // 10 Conversación no disponible (panel B).
  page = await abrir(ctx, 'B');
  await abrirConsola(page);
  await preguntar(page, 'Retomá la conversación de ayer');
  await page.waitForSelector('[data-no-disponible]');
  comprobar(await estado(page) === 'NoDisponible', `${w} no disponible: data-estado`);
  await captura(page, `10-no-disponible-${w}`);
  await page.close();

  // 11 El menú de sesión con la consola abierta: responde y queda por encima.
  page = await abrir(ctx, 'A');
  await abrirConsola(page);
  await page.click('button.user');
  await page.waitForSelector('#menu-usuario:not([hidden])');
  const encima = await page.evaluate(() => {
    const r = document.querySelector('#tema').getBoundingClientRect();
    const e = document.elementFromPoint(r.left + r.width / 2, r.top + r.height / 2);
    return { punto: [Math.round(r.left + r.width / 2), Math.round(r.top + r.height / 2)], enElMenu: !!e?.closest('#menu-usuario'), elemento: e?.className || e?.tagName };
  });
  comprobar(encima.enElMenu, `${w} con la consola abierta, el menú de sesión queda arriba`, JSON.stringify(encima));
  await captura(page, `11-menu-de-sesion-${w}`);
  if (w === 1280) {
    // Falla provocada: la barra sin la regla que la sube a la capa de menú mientras tiene un menú abierto.
    await page.addStyleTag({ content: '.topbar:has(.is-open) { z-index: var(--capa-barra) !important; }' });
    await dormir(200);
    const tapado = await page.evaluate(() => {
      const r = document.querySelector('#tema').getBoundingClientRect();
      const e = document.elementFromPoint(r.left + r.width / 2, r.top + r.height / 2);
      return { enElMenu: !!e?.closest('#menu-usuario'), elemento: e?.className || e?.tagName };
    });
    log(tapado.enElMenu ? 'FALLA PROVOCADA NO APARECIÓ' : 'FALLA PROVOCADA', `${w} sin la regla de la barra, el menú de sesión queda debajo de la consola`, JSON.stringify(tapado));
    if (tapado.enElMenu) fallas++;
    await captura(page, `11b-falla-menu-tapado-${w}`);
  }
  await page.close();

  // 12 Revisar y registrar (panel A): la consola arma el destino; el alta del panel se abre con los campos puestos.
  page = await abrir(ctx, 'A');
  await abrirConsola(page);
  await page.click('[aria-label=Sugerencias] button:has-text("Cargá")');
  await page.waitForSelector('a[data-destino]');
  await captura(page, `12a-revisar-y-registrar-${w}`);
  await page.click('a[data-destino]');
  await page.waitForSelector('#alta-codigo', { timeout: 15000 });
  await dormir(400);
  log(`${w} dirección: ${page.url().replace(paneles.A.url, '')}`);
  comprobar(await page.inputValue('#alta-codigo') === 'RN99990040', `${w} el alta se abrió con el código puesto`);
  comprobar(await page.inputValue('#alta-superficie') === 'NoPavimentada', `${w} y con la superficie`);
  const consolaAbierta = await page.locator('section#consola').count();
  log(`${w} consola abierta después de ir: ${consolaAbierta ? 'sí' : 'no'}`);
  if (w <= 560) comprobar(consolaAbierta === 0, `${w} en pantalla completa, ir a un destino cierra la consola`);
  await captura(page, `12b-alta-abierta-${w}`);
  await page.close();

  await ctx.close();
}

await browser.close();
for (const p of procesos) p.kill('SIGTERM');
api.close();
log(`fallas: ${fallas}`);
process.exit(fallas ? 1 : 0);
