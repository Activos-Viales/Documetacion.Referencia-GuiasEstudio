// EJ-N13.13: la foto del hallazgo con la capacidad opcional camera.capture, en el puente SIMULADO de UICascaron
// (Testing/puente-simulado.js), y lo que todavía no hay: la ubicación. Usa el contenido v1 publicado de la demo,
// el simulador servido en _framework/hybridwebview.js y las definiciones de la demo, como el recorrido del framework.
// Variables: V1 (wwwroot publicado), SIM (puente-simulado.js), DEFINICIONES (carpeta definiciones/),
// DECLARACION (declaracion-del-contenido.json), SALIDA (capturas), PLAYWRIGHT_CORE (módulo playwright-core).
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require(process.env.PLAYWRIGHT_CORE);
const TIPOS = {
    '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.mjs': 'text/javascript', '.css': 'text/css',
    '.json': 'application/json', '.wasm': 'application/wasm', '.dat': 'application/octet-stream', '.png': 'image/png'
};
function servir(raiz, puerto) {
    const servidor = http.createServer((pedido, respuesta) => {
        const ruta = decodeURIComponent(new URL(pedido.url, 'http://x').pathname);
        let archivo;
        if (ruta === '/_framework/hybridwebview.js') archivo = process.env.SIM;
        else if (ruta.startsWith('/sim/definiciones/')) archivo = path.join(process.env.DEFINICIONES, ruta.slice('/sim/definiciones/'.length));
        else archivo = path.join(raiz, ruta);
        if (!fs.existsSync(archivo) || fs.statSync(archivo).isDirectory()) archivo = path.join(raiz, 'index.html');
        respuesta.writeHead(200, { 'Content-Type': TIPOS[path.extname(archivo)] || 'application/octet-stream', 'Cache-Control': 'no-store' });
        fs.createReadStream(archivo).pipe(respuesta);
    });
    return new Promise(listo => servidor.listen(puerto, '127.0.0.1', () => listo(servidor)));
}

const PUERTO = Number(process.env.PUERTO || 18780);
const fallas = [];
let ok = 0;
const comprobar = (cond, texto) => { console.log((cond ? 'OK    ' : 'FALLA ') + texto); cond ? ok++ : fallas.push(texto); };
const hay = (p, id) => p.locator(`[data-testid="${id}"]`).count().then(n => n > 0);
const sobres = (p, m) => p.evaluate(m => window.puenteSimulado.llamadas.filter(s => s.method === m), m);

// 1. La declaración del contenido: la cámara es opcional y no hay capacidad de ubicación.
const decl = JSON.parse(fs.readFileSync(process.env.DECLARACION, 'utf8')).capabilities;
const ids = l => (l || []).map(c => c.id);
console.log('requires: ' + ids(decl.requires).join(', ') + ' | optional: ' + ids(decl.optional).join(', '));
comprobar(ids(decl.optional).includes('camera.capture') && !ids(decl.requires).includes('camera.capture'), 'Declaración: camera.capture está en «optional», no en «requires»');
comprobar(!ids(decl.requires).concat(ids(decl.optional)).some(i => /locat|geo|gps/i.test(i)), 'Declaración: ninguna capacidad de ubicación');

const navegador = await chromium.launch({ args: ['--no-sandbox'] });
const servidor = await servir(process.env.V1, PUERTO);
const abrir = async consulta => {
    const contexto = await navegador.newContext({ viewport: { width: 412, height: 915 }, deviceScaleFactor: 1, locale: 'es-AR' });
    const p = await contexto.newPage();
    p.errores = [];
    p.on('pageerror', e => p.errores.push(e.message));
    p.on('console', m => { if (m.type() === 'error') p.errores.push(m.text()); });
    // Cuenta las llamadas a navigator.geolocation: el contenido no debe usarla (no es una capacidad del puente).
    await p.addInitScript(() => {
        window.__geo = 0;
        if (navigator.geolocation) for (const f of ['getCurrentPosition', 'watchPosition'])
            navigator.geolocation[f] = () => { window.__geo++; };
    });
    await p.goto(`http://127.0.0.1:${PUERTO}/${consulta}`, { waitUntil: 'load' });
    await p.waitForSelector('[data-testid=linea-de-estado], [data-testid=estado-puente]', { timeout: 60000 });
    await p.click('a[href=formulario]');
    await p.waitForSelector('[data-testid=paso-1]');
    await p.fill('#pregunta-nombre', 'Ana Pérez');
    await p.fill('#pregunta-edad', '34');
    await p.fill('#pregunta-medida', '12.5');
    await p.click('[data-testid=boton-siguiente]');
    await p.waitForSelector('[data-testid=paso-2]');
    await p.selectOption('#pregunta-motivo', 'prueba');
    await p.check('[data-testid=opcion-etiquetas-a]');
    await p.waitForSelector('[data-testid=capacidad-camara]');
    return p;
};
const capturar = async (p, nombre) => {
    await p.locator('[data-testid=capacidad-camara]').first().scrollIntoViewIfNeeded();
    await p.waitForTimeout(250);
    const archivo = path.join(process.env.SALIDA, nombre + '.png');
    await p.screenshot({ path: archivo }); // sólo la ventana: todas de 412 × 915
    console.log('captura ' + nombre + '.png');
};
let p = null;
try {
    // 2. Sin ?camara=1 el catálogo no trae la cámara: el campo no ofrece «Agregar foto».
    p = await abrir('?reiniciar=1');
    const catalogo = await p.evaluate(() => window.puenteSimulado.config.catalogo);
    console.log('catálogo sin ?camara=1: ' + catalogo);
    comprobar(!(await hay(p, 'foto-agregar')), 'Sin camera.capture en el catálogo: no hay «Agregar foto» y el formulario sigue');
    comprobar(!/locat|geo|gps/i.test(catalogo), 'Catálogo del simulador: ninguna capacidad de ubicación');
    await p.context().close();

    // 3. Con ?camara=1: agregar, miniatura, registrar con envio.fotos.
    p = await abrir('?reiniciar=1&camara=1');
    await p.click('[data-testid=foto-agregar]');
    await p.waitForSelector('[data-testid=foto-miniatura]');
    const cap = (await sobres(p, 'camera.capture'))[0];
    comprobar(cap?.params?.maxLado === 1600 && cap?.params?.calidad === 80, `camera.capture con ${JSON.stringify(cap?.params)}`);
    const sacadas = (await p.evaluate(() => window.puenteSimulado.fotos())).sacadas;
    await capturar(p, '01-foto-agregada');
    await p.click('[data-testid=boton-siguiente]');
    await p.waitForSelector('[data-testid=resumen]');
    const envio = (await sobres(p, 'encuestas.enqueueRespuesta')).pop();
    comprobar(JSON.stringify(envio?.params?.envio?.fotos) === JSON.stringify(sacadas), `Registrado con envio.fotos = ${JSON.stringify(envio?.params?.envio?.fotos)}`);
    const geo = await p.evaluate(() => window.__geo);
    comprobar(geo === 0, `Ubicación: el contenido no llamó a navigator.geolocation (${geo} llamadas); el registro sale sin ella`);
    comprobar(p.errores.length === 0, `Sin errores de consola (${p.errores.join(' | ')})`);
    await p.context().close();

    // 4. Las cinco respuestas de ?camaraFalla=: qué muestra el campo y si el formulario se registra igual.
    for (const falla of ['cancelar', 'negar', 'negarSiempre', 'sincamara', 'bloqueada']) {
        p = await abrir(`?reiniciar=1&camara=1&camaraFalla=${falla}`);
        await p.click('[data-testid=foto-agregar]');
        await p.waitForFunction(() => window.puenteSimulado.llamadas.some(s => s.method === 'camera.capture'));
        await p.waitForTimeout(500);
        const mensaje = (await hay(p, 'foto-error-mensaje')) ? (await p.locator('[data-testid=foto-error-mensaje]').first().innerText()).trim() : '(sin aviso)';
        const banda = (await hay(p, 'aviso')) ? (await p.locator('[data-testid=aviso]').first().innerText()).trim().replace(/\s+/g, ' ') : '';
        if (falla === 'bloqueada') await capturar(p, '02-camara-bloqueada');
        await p.click('[data-testid=boton-siguiente]');
        const registrado = await p.waitForSelector('[data-testid=resumen]', { timeout: 15000 }).then(() => true, () => false);
        const env = registrado ? (await sobres(p, 'encuestas.enqueueRespuesta')).pop() : null;
        comprobar(!(await hay(p, 'foto-miniatura')), `camaraFalla=${falla}: campo «${mensaje}»${banda ? ', banda de la página «' + banda + '»' : ''}; registrado ${registrado ? 'sí, envio.fotos ' + JSON.stringify(env?.params?.envio?.fotos ?? null) : 'no'}`);
        await p.context().close();
    }
} catch (e) {
    fallas.push('excepción: ' + e.message);
    console.log('FALLA excepción: ' + e.message);
    if (p) console.log('texto visible: ' + (await p.locator('body').innerText().catch(() => '?')).replace(/\s+/g, ' ').slice(0, 800));
} finally {
    await navegador.close();
    servidor.close();
}
console.log(`\n${ok} comprobaciones OK, ${fallas.length} fallas`);
process.exit(fallas.length === 0 ? 0 : 1);
