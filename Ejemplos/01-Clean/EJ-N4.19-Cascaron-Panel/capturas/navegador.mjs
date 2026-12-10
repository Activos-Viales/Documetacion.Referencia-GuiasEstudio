// Lo que sólo se ve en un navegador, en EJ-N4.19 (U-N4.9) y en EJ-N4.4 (U-N4.1).
// Chromium de la imagen de Playwright, sin interfaz. Cada línea dice qué se hizo y qué se midió.
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import fs from 'node:fs';

const OUT = process.env.OUT;
const DOTNET = process.env.DOTNET;
const CAP = `${OUT}/capturas`;
// EJ-N4.19 se recorre siempre; EJ-N4.4, si EJEMPLOS lo nombra (por omisión, los dos; EJEMPLOS=n4.19, sólo el cascarón).
const EJEMPLOS = (process.env.EJEMPLOS ?? 'n4.19 n4.4').split(/[ ,]+/);
const t0 = Date.now();
const dormir = ms => new Promise(r => setTimeout(r, ms));
const log = (...a) => console.log(`[${((Date.now() - t0) / 1000).toFixed(1).padStart(6)} s]`, ...a);
const json = o => JSON.stringify(o);
let fallas = 0;
const comprobar = (cond, que) => { log(cond ? 'OK   ' : 'FALLA', que); if (!cond) fallas++; };

function arrancar(nombre, carpeta, url) {
  const p = spawn(DOTNET, [`${carpeta}/Tramos.Panel.dll`, '--urls', url], {
    cwd: carpeta, env: { ...process.env, HOME: '/tmp' }, stdio: ['ignore', 'pipe', 'pipe'] });
  const reg = fs.createWriteStream(`${OUT}/${nombre}.log`, { flags: 'a' });
  p.stdout.pipe(reg); p.stderr.pipe(reg);
  return p;
}
async function esperarArriba(url) {
  for (let i = 0; i < 150; i++) {
    try { const r = await fetch(url); if (r.status < 500) return; } catch { }
    await dormir(200);
  }
  throw new Error(`no arrancó ${url}`);
}
const terminar = p => new Promise(r => { if (p.exitCode !== null) return r(); p.once('exit', r); p.kill('SIGTERM'); });

// Registra, desde antes de que corra cualquier script de la página, el tema al entrar la primera hoja
// y cada cambio del atributo data-theme de <html>.
const registroDelTema = () => {
  const reg = { alPrimeraHoja: null, cambios: [] };
  window.__tema = reg;
  let observado = false;
  new MutationObserver(() => {
    const html = document.documentElement;
    if (html && !observado) {
      observado = true;
      new MutationObserver(() => reg.cambios.push(`${Math.round(performance.now())} ms: ${html.getAttribute('data-theme') ?? '(sin atributo)'}`))
        .observe(html, { attributes: true, attributeFilter: ['data-theme'] });
    }
    if (reg.alPrimeraHoja === null && document.querySelector('link[rel=stylesheet]')) {
      reg.alPrimeraHoja = document.documentElement.getAttribute('data-theme') ?? '(sin atributo)';
    }
  }).observe(document, { childList: true, subtree: true });
};

const describir = () => {
  const e = document.activeElement;
  if (!e || e === document.body) return 'body';
  return `${e.tagName.toLowerCase()}${e.className ? '.' + String(e.className).trim().split(/\s+/).join('.') : ''} «${(e.textContent || '').trim().replace(/\s+/g, ' ').slice(0, 30)}»`;
};

const estadoDelCascaron = () => {
  const q = s => document.querySelector(s);
  const cs = e => getComputedStyle(e);
  const lat = q('#menu-lateral'); const r = lat.getBoundingClientRect();
  const e = document.activeElement;
  return {
    ancho: innerWidth,
    tema: document.documentElement.getAttribute('data-theme') ?? '(sin atributo)',
    guardado: localStorage.getItem('tema'),
    activo: [...document.querySelectorAll('#menu-lateral a.is-active')].map(a => `${a.textContent.trim()} aria-current=${a.getAttribute('aria-current')}`),
    gruposAbiertos: [...document.querySelectorAll('.sidebar__submenu')].filter(d => !d.hidden).map(d => d.id),
    secciones: { 'aria-expanded': q('.horizontal-nav__trigger').getAttribute('aria-expanded'), hidden: q('#menu-secciones').hidden, barra: cs(q('.horizontal-nav')).display },
    usuario: { 'aria-expanded': q('button.user').getAttribute('aria-expanded'), hidden: q('#menu-usuario').hidden },
    lateral: { x: Math.round(r.x), ancho: Math.round(r.width), visibility: cs(lat).visibility, transform: cs(lat).transform, 'is-open': lat.classList.contains('is-open') },
    botonDelCajon: cs(q('.topbar__menu')).display,
    fondo: !!q('.sidebar__backdrop'),
    foco: (!e || e === document.body) ? 'body' : `${e.tagName.toLowerCase()} «${(e.textContent || '').trim().replace(/\s+/g, ' ').slice(0, 30)}»`,
  };
};

const anilloDelFoco = () => {
  const e = document.activeElement; const s = getComputedStyle(e);
  return { elemento: `${e.tagName.toLowerCase()}.${String(e.className).trim().split(/\s+/).join('.')}`, ':focus-visible': e.matches(':focus-visible'), 'outline-style': s.outlineStyle, 'outline-width': s.outlineWidth, 'outline-color': s.outlineColor, 'outline-offset': s.outlineOffset };
};

// Espera una condición en la página, aunque la página se recargue en el medio.
async function esperar(page, fn, ms) {
  const fin = Date.now() + ms;
  while (Date.now() < fin) {
    try { if (await page.evaluate(fn)) return; } catch { }
    await dormir(150);
  }
  throw new Error(`no se cumplió en ${ms} ms: ${fn.toString().slice(0, 120)}`);
}

async function circuitoAbierto(page, abrir) {
  const ws = page.waitForEvent('websocket', { predicate: w => w.url().includes('/_blazor'), timeout: 20000 });
  await abrir();
  const w = await ws;
  await page.waitForFunction(() => window.Blazor !== undefined);
  await dormir(800);
  return w;
}

const browser = await chromium.launch();
log('Chromium', browser.version());

// ======================================================================================
// EJ-N4.19 · El cascarón del panel (U-N4.9)
// ======================================================================================
log('==== EJ-N4.19: el cascarón, en http://127.0.0.1:5081 ====');
const panel19 = arrancar('ej-n4.19-panel', `${OUT}/pub/ej-n4.19`, 'http://127.0.0.1:5081');
await esperarArriba('http://127.0.0.1:5081/');
{
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 800 }, locale: 'es-AR' });
  await ctx.addInitScript(registroDelTema);
  const page = await ctx.newPage();
  page.on('pageerror', e => log('error de la página:', e.message));
  const B = '.horizontal-nav__trigger';

  log('--- 1. /tramos/12 a 1280 px: el circuito, el ítem activo y el menú lateral anclado');
  const ws = await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5081/tramos/12'));
  log('websocket del circuito:', ws.url().replace(/id=[^&]+/, 'id=…'));
  let e = await page.evaluate(estadoDelCascaron); log(json(e));
  comprobar(e.activo.length === 1 && e.activo[0].startsWith('Tramos'), 'un solo ítem activo, «Tramos»');
  comprobar(e.lateral.x === 0 && e.lateral.visibility === 'visible' && e.botonDelCajon === 'none', 'a 1280 px el menú lateral está anclado y el botón del cajón no se ve');
  await page.screenshot({ path: `${CAP}/n4.19-8-tramos-12-1280.png` });

  log('--- 2. El menú horizontal con el teclado: Tab hasta «Secciones»');
  await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5081/tramos'));
  const recorrido = [];
  for (let i = 0; i < 8; i++) {
    await page.keyboard.press('Tab');
    const d = await page.evaluate(describir); recorrido.push(d);
    if (await page.evaluate(s => document.activeElement?.matches(s), B)) break;
  }
  log('recorrido con Tab:', recorrido.join(' → '));
  await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('con el foco en «Secciones»:', json(e.secciones));
  comprobar(e.secciones['aria-expanded'] === 'false' && e.secciones.hidden, 'el foco solo no abre la lista');
  const anillo = await page.evaluate(anilloDelFoco); log('anillo del foco:', json(anillo));
  comprobar(anillo[':focus-visible'] && anillo['outline-style'] === 'solid' && anillo['outline-width'] === '2px', 'el foco se ve: contorno sólido de 2 px');
  await page.screenshot({ path: `${CAP}/n4.19-2-foco-en-secciones.png`, clip: { x: 0, y: 0, width: 1280, height: 120 } });

  await page.keyboard.press('Enter'); await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('Enter:', json(e.secciones));
  comprobar(e.secciones['aria-expanded'] === 'true' && !e.secciones.hidden, 'Enter abre la lista');
  await page.screenshot({ path: `${CAP}/n4.19-3-secciones-abierto.png`, clip: { x: 0, y: 0, width: 1280, height: 320 } });

  for (let i = 1; i <= 4; i++) {
    await page.keyboard.press('Tab'); await dormir(400);
    e = await page.evaluate(estadoDelCascaron); log(`Tab ${i}: foco en ${e.foco}; lista ${e.secciones.hidden ? 'cerrada' : 'abierta'}`);
  }
  comprobar(!e.secciones.hidden, 'con Tab dentro de la lista, la lista sigue abierta');
  await page.keyboard.press('Tab'); await dormir(600);
  e = await page.evaluate(estadoDelCascaron); log(`Tab 5: foco en ${e.foco}; secciones ${json(e.secciones)}; usuario ${json(e.usuario)}`);
  comprobar(e.secciones.hidden && e.secciones['aria-expanded'] === 'false', 'al salir el foco de la lista, se cierra');

  await page.keyboard.press('Shift+Tab'); await dormir(400);
  log('Shift+Tab: foco en', await page.evaluate(describir));
  await page.keyboard.press(' '); await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('Espacio:', json(e.secciones));
  comprobar(!e.secciones.hidden, 'Espacio abre la lista');
  await page.keyboard.press('Escape'); await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('Escape:', json(e.secciones), 'foco en', e.foco);
  comprobar(e.secciones.hidden, 'Escape cierra la lista');

  log('--- 3. Con el mouse: pasar por encima, clic, y el otro menú');
  await page.mouse.move(5, 790); await page.hover(B); await dormir(600);
  e = await page.evaluate(estadoDelCascaron); log('mouse encima, sin clic:', json(e.secciones));
  comprobar(e.secciones.hidden, 'pasar el mouse no abre la lista');
  await page.click(B); await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('clic:', json(e.secciones));
  comprobar(!e.secciones.hidden, 'el clic abre la lista');
  await page.click('button.user'); await dormir(600);
  e = await page.evaluate(estadoDelCascaron); log('clic en el menú de usuario:', 'secciones', json(e.secciones), 'usuario', json(e.usuario));
  comprobar(e.secciones.hidden && !e.usuario.hidden, 'abrir el menú de usuario cierra la lista de secciones (el foco salió)');
  await page.keyboard.press('Escape'); await dormir(400);

  log('--- 4. Seguir un enlace de la lista: navegación mejorada, menús e ítem activo');
  await page.evaluate(() => { window.__mismoDocumento = true; });
  await page.click(B); await dormir(400);
  await page.click('#menu-secciones a[href="bacheos"]');
  await page.waitForURL('**/bacheos'); await dormir(1000);
  e = await page.evaluate(estadoDelCascaron);
  const mismo = await page.evaluate(() => window.__mismoDocumento === true);
  log('en /bacheos:', json({ mismoDocumento: mismo, secciones: e.secciones, activo: e.activo, gruposAbiertos: e.gruposAbiertos }));
  comprobar(mismo, 'fue navegación mejorada: el documento es el mismo, sin recarga');
  comprobar(e.secciones.hidden, 'al navegar, la lista de secciones quedó cerrada');
  comprobar(e.activo.length === 1 && e.activo[0].startsWith('Bacheos') && e.gruposAbiertos.join() === 'grupo-activos', 'el ítem activo pasó a «Bacheos» y se abrió su grupo');

  log('--- 5. El tema: elegir oscuro, navegar, recargar');
  await page.click('button.user'); await dormir(300);
  await page.click('#tema'); await dormir(600);
  e = await page.evaluate(estadoDelCascaron);
  const rotulo = (await page.textContent('#tema')).trim();
  log('después de «Modo oscuro»:', json({ tema: e.tema, guardado: e.guardado, rotulo }));
  comprobar(e.tema === 'dark' && e.guardado === 'oscuro' && rotulo === 'Modo claro', 'el tema cambia, se guarda y el botón cambia su rótulo');
  await page.keyboard.press('Escape'); await dormir(300);
  await page.screenshot({ path: `${CAP}/n4.19-4-tema-oscuro.png` });
  await page.click('#menu-lateral button[aria-controls="grupo-red-vial"]'); await dormir(400);
  await page.click('#grupo-red-vial a[href="rutas"]');
  await page.waitForURL('**/rutas'); await dormir(1000);
  const tr = await page.evaluate(() => ({ tema: document.documentElement.getAttribute('data-theme') ?? '(sin atributo)', mismo: window.__mismoDocumento === true, cambios: window.__tema.cambios }));
  log('en /rutas por navegación mejorada:', json(tr));
  comprobar(tr.mismo && tr.tema === 'dark', 'después de la navegación mejorada el tema sigue oscuro');
  await circuitoAbierto(page, () => page.reload());
  const rec = await page.evaluate(() => ({ tema: document.documentElement.getAttribute('data-theme') ?? '(sin atributo)', alPrimeraHoja: window.__tema.alPrimeraHoja, cambios: window.__tema.cambios }));
  log('después de recargar:', json(rec));
  comprobar(rec.tema === 'dark' && rec.alPrimeraHoja === 'dark', 'al recargar, el tema oscuro ya está puesto cuando entra la primera hoja');
  await page.click('button.user'); await dormir(300); await page.click('#tema'); await dormir(500); await page.keyboard.press('Escape');
  log('vuelta al claro:', await page.evaluate(() => document.documentElement.getAttribute('data-theme') ?? '(sin atributo)'), 'guardado', await page.evaluate(() => localStorage.getItem('tema')));

  log('--- 6. Los puntos de corte: 1025, 1024, 992 y 991 px');
  await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5081/tramos'));
  for (const ancho of [1025, 1024, 992, 991]) {
    await page.setViewportSize({ width: ancho, height: 800 }); await dormir(600);
    e = await page.evaluate(estadoDelCascaron);
    log(`${ancho} px:`, json({ barraHorizontal: e.secciones.barra, botonDelCajon: e.botonDelCajon, lateral: e.lateral }));
    if (ancho === 1025) comprobar(e.secciones.barra === 'flex', '1025 px: el menú horizontal se ve');
    if (ancho === 1024) comprobar(e.secciones.barra === 'none', '1024 px: el menú horizontal se oculta');
    if (ancho === 992) comprobar(e.lateral.x === 0 && e.lateral.visibility === 'visible' && e.botonDelCajon === 'none', '992 px: el menú lateral sigue anclado');
    if (ancho === 992) await page.screenshot({ path: `${CAP}/n4.19-9-992-anclado.png` });
    if (ancho === 991) comprobar(e.lateral.visibility === 'hidden' && e.lateral.x < 0 && e.botonDelCajon !== 'none', '991 px: el menú lateral es un cajón cerrado y aparece su botón');
  }
  await page.screenshot({ path: `${CAP}/n4.19-5-991-cajon-cerrado.png` });

  log('--- 7. El cajón a 991 px: abrir, cerrar con el fondo, cerrar al navegar');
  await page.click('.topbar__menu'); await dormir(600);
  e = await page.evaluate(estadoDelCascaron); log('botón del cajón:', json({ lateral: e.lateral, fondo: e.fondo }));
  comprobar(e.lateral['is-open'] && e.lateral.x === 0 && e.lateral.visibility === 'visible' && e.fondo, 'el botón abre el cajón, con el fondo');
  await page.screenshot({ path: `${CAP}/n4.19-6-991-cajon-abierto.png` });
  await page.mouse.click(970, 400); await dormir(600);
  e = await page.evaluate(estadoDelCascaron); log('clic en el fondo:', json({ lateral: e.lateral, fondo: e.fondo }));
  comprobar(!e.lateral['is-open'] && e.lateral.visibility === 'hidden' && !e.fondo, 'el fondo cierra el cajón');
  await page.click('.topbar__menu'); await dormir(600);
  await page.evaluate(() => { window.__mismoDocumento = true; });
  await page.click('#grupo-red-vial a[href="zonas"]');
  await page.waitForURL('**/zonas'); await dormir(1000);
  e = await page.evaluate(estadoDelCascaron);
  const mismo2 = await page.evaluate(() => window.__mismoDocumento === true);
  log('enlace del cajón a /zonas:', json({ mismoDocumento: mismo2, lateral: e.lateral, fondo: e.fondo, activo: e.activo }));
  comprobar(mismo2 && !e.lateral['is-open'] && e.lateral.visibility === 'hidden' && e.activo[0]?.startsWith('Zonas'), 'al navegar desde el cajón, el cajón se cierra y el ítem activo pasa a «Zonas»');

  log('--- 8. El foco visible en el menú lateral, a 1280 px');
  await page.setViewportSize({ width: 1280, height: 800 });
  await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5081/tramos'));
  await page.focus('#menu-lateral a[href="tramos"]');
  await page.keyboard.press('Shift+Tab'); await page.keyboard.press('Tab'); await dormir(300);
  const anillo2 = await page.evaluate(anilloDelFoco); log('anillo del foco en el menú lateral:', json(anillo2));
  comprobar(anillo2[':focus-visible'] && anillo2['outline-style'] === 'solid', 'el enlace del menú lateral muestra el foco');
  await page.screenshot({ path: `${CAP}/n4.19-7-foco-en-el-menu-lateral.png`, clip: { x: 0, y: 0, width: 640, height: 400 } });

  log('--- 9. El aviso de reconexión: el servidor se congela (SIGSTOP) y vuelve (SIGCONT)');
  const aviso = () => page.evaluate(() => {
    const a = document.getElementById('components-reconnect-modal');
    const cs = getComputedStyle(a); const raiz = getComputedStyle(document.documentElement);
    const vis = [...a.querySelectorAll('[data-visible-en]')].filter(x => getComputedStyle(x).display !== 'none')
      .map(x => x.textContent.trim().replace(/\s+/g, ' '));
    return { avisos: document.querySelectorAll('#components-reconnect-modal').length, clase: a.className.split(' ')[0],
      role: a.getAttribute('role'), 'data-estado': a.dataset.estado, display: cs.display, visible: vis,
      innerText: a.innerText.trim().replace(/\s+/g, ' '),
      fondo: cs.backgroundColor, borde: cs.borderTopColor, texto: cs.color,
      tokens: { '--warning-tint': raiz.getPropertyValue('--warning-tint').trim(), '--warning': raiz.getPropertyValue('--warning').trim(), '--ink': raiz.getPropertyValue('--ink').trim() } };
  });
  await page.setViewportSize({ width: 1280, height: 800 });
  await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5081/tramos/12'));
  let av = await aviso(); log(json(av));
  comprobar(av.avisos === 1 && av.clase === 'aviso-reconexion' && av.role === 'status' && av['data-estado'] === 'oculto' && av.display === 'none',
    'con el circuito abierto, un solo elemento components-reconnect-modal: el aviso propio, oculto');
  panel19.kill('SIGSTOP'); log('servidor congelado');
  await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado !== 'oculto', 90000);
  av = await aviso(); log('aviso:', json(av));
  comprobar(av.display === 'flex' && av.visible.length === 1, 'el aviso aparece abajo, con un solo texto, el de su estado');
  log('árbol de accesibilidad del aviso:\n' + await page.locator('#components-reconnect-modal').ariaSnapshot());
  await page.screenshot({ path: `${CAP}/n4.19-10-aviso-reconectando.png` });
  try {
    await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado === 'reintentando', 60000);
    await dormir(300);
    av = await aviso(); log('aviso:', json({ 'data-estado': av['data-estado'], visible: av.visible, innerText: av.innerText }));
    comprobar(/ en \d+ segundos\./.test(av.innerText), 'lo que se ve del contador conserva los espacios («en N segundos»)');
    await page.screenshot({ path: `${CAP}/n4.19-11-aviso-reintentando.png`, clip: { x: 0, y: 680, width: 1280, height: 120 } });
  } catch (err) { log('el estado «reintentando» no llegó:', err.message.split('\n')[0]); fallas++; }
  panel19.kill('SIGCONT'); log('servidor reanudado');
  await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado === 'oculto', 90000);
  await dormir(800);
  av = await aviso(); log('aviso:', json({ 'data-estado': av['data-estado'], display: av.display }));
  await page.click(B); await dormir(500);
  e = await page.evaluate(estadoDelCascaron); log('clic en «Secciones» después de volver:', json(e.secciones));
  comprobar(av.display === 'none' && e.secciones['aria-expanded'] === 'true', 'al volver al mismo circuito el aviso se oculta y el menú sigue respondiendo');

  await ctx.close();
}
await terminar(panel19);

// ======================================================================================
// EJ-N4.4 · El aviso de reconexión (U-N4.1)
// ======================================================================================
if (EJEMPLOS.includes('n4.4')) {
log('==== EJ-N4.4: el aviso de reconexión, en http://127.0.0.1:5084 ====');
const DIR44 = `${OUT}/pub/ej-n4.4`;
let panel44 = arrancar('ej-n4.4-panel', DIR44, 'http://127.0.0.1:5084');
await esperarArriba('http://127.0.0.1:5084/');
{
  const ctx = await browser.newContext({ viewport: { width: 1000, height: 600 }, locale: 'es-AR' });
  await ctx.exposeFunction('registrarEstado', (s) => log('  evento components-reconnect-state-changed:', s));
  await ctx.addInitScript(() => {
    document.addEventListener('components-reconnect-state-changed', ev => window.registrarEstado(ev.detail.state), true);
  });
  const page = await ctx.newPage();
  page.on('load', () => log('  la página se cargó (load):', page.url()));
  page.on('pageerror', e => log('  error de la página:', e.message));
  const aviso = () => page.evaluate(() => {
    const a = document.getElementById('components-reconnect-modal');
    const vis = [...a.querySelectorAll('[data-visible-en]')].filter(x => getComputedStyle(x).display !== 'none')
      .map(x => x.textContent.trim().replace(/\s+/g, ' '));
    return { 'data-estado': a.dataset.estado, display: getComputedStyle(a).display, visible: vis, resumen: document.getElementById('resumen').textContent.trim() };
  });

  log('--- 1. /tramos con el circuito abierto: el aviso oculto y un clic que viaja por el circuito');
  await circuitoAbierto(page, () => page.goto('http://127.0.0.1:5084/tramos'));
  let a = await aviso(); log(json(a));
  comprobar(a['data-estado'] === 'oculto' && a.display === 'none', 'con el circuito abierto el aviso no se ve');
  await page.click('#sumar'); await dormir(800);
  a = await aviso(); log('clic en «Sumar un tramo de prueba»:', a.resumen, '| filas:', await page.locator('tbody tr').count());
  comprobar(a.resumen.startsWith('Hay 4 tramos'), 'el clic cambia el dato y la página se vuelve a pintar');

  log('--- 2. El servidor se congela (SIGSTOP) y vuelve (SIGCONT): el mismo circuito');
  panel44.kill('SIGSTOP'); log('servidor congelado');
  await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado !== 'oculto', 90000);
  a = await aviso(); log('aviso:', json(a));
  comprobar(a.display === 'flex' && a.visible.length > 0, 'el aviso aparece abajo, con el texto de su estado');
  log('árbol de accesibilidad del aviso:\n' + await page.locator('#components-reconnect-modal').ariaSnapshot());
  await page.screenshot({ path: `${CAP}/n4.4-1-reconectando.png` });
  await dormir(3000);
  panel44.kill('SIGCONT'); log('servidor reanudado');
  await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado === 'oculto', 90000);
  await dormir(800);
  a = await aviso(); log('aviso:', json(a));
  comprobar(a.resumen.startsWith('Hay 4 tramos'), 'al volver al mismo circuito, lo que había en la página sigue (4 tramos)');

  log('--- 3. El servidor se detiene y vuelve a arrancar: otro proceso, sin el circuito');
  await terminar(panel44); log('servidor detenido');
  await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado !== 'oculto', 30000);
  await dormir(1500);
  a = await aviso(); log('aviso:', json(a));
  await page.screenshot({ path: `${CAP}/n4.4-2-servidor-detenido.png` });
  await page.click('#sumar', { force: true, timeout: 3000 }).catch(err => log('clic durante el corte:', err.message.split('\n')[0]));
  await dormir(800);
  a = await aviso(); log('después de un clic en «Sumar» durante el corte:', a.resumen);
  panel44 = arrancar('ej-n4.4-panel', DIR44, 'http://127.0.0.1:5084');
  await esperarArriba('http://127.0.0.1:5084/'); log('servidor arrancado otra vez');
  await esperar(page, () => window.Blazor && document.getElementById('components-reconnect-modal')?.dataset.estado === 'oculto' && !!document.getElementById('resumen'), 90000);
  await dormir(1500);
  a = await aviso(); log('aviso:', json(a));
  log('resumen después del regreso:', a.resumen);

  log('--- 4. El servidor no vuelve: el estado de falla y el botón');
  await terminar(panel44); log('servidor detenido');
  try {
    await esperar(page, () => document.getElementById('components-reconnect-modal').dataset.estado === 'fallo', 240000);
    a = await aviso(); log('aviso:', json(a));
    await page.screenshot({ path: `${CAP}/n4.4-3-fallo.png` });
    panel44 = arrancar('ej-n4.4-panel', DIR44, 'http://127.0.0.1:5084');
    await esperarArriba('http://127.0.0.1:5084/'); log('servidor arrancado otra vez; clic en «Reintentar la conexión»');
    await page.click('#components-reconnect-button');
    await esperar(page, () => window.Blazor && document.getElementById('components-reconnect-modal')?.dataset.estado === 'oculto' && !!document.getElementById('resumen'), 60000);
    await dormir(1500);
    a = await aviso(); log('aviso:', json(a));
  } catch (err) { log('el estado «fallo» no llegó:', err.message.split('\n')[0]); a = await aviso().catch(() => null); log('aviso:', json(a)); fallas++; }
  await ctx.close();
}
await terminar(panel44);
}
await browser.close();
log(`fallas: ${fallas}`);
process.exit(fallas === 0 ? 0 : 1);
