// EJ-N13.3, captura extra: la capacidad opcional camera.capture que el catálogo no trae, en el último paso
// del formulario. Usa lo mismo que el recorrido del framework (Testing/recorrido.mjs): el contenido v1
// publicado, el puente SIMULADO servido en _framework/hybridwebview.js y las definiciones de la demo.
// Variables: V1 (wwwroot publicado), SIM (puente-simulado.js), DEFINICIONES (carpeta definiciones/),
// SALIDA (dónde dejar la captura), PLAYWRIGHT_CORE (módulo playwright-core).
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

// El mismo servidor estático que recorrido.mjs (L26-L38 en v0.1.3).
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

const navegador = await chromium.launch({ args: ['--no-sandbox'] });
const servidor = await servir(process.env.V1, 5101);
let codigo = 0;
try {
    const contexto = await navegador.newContext({ viewport: { width: 412, height: 915 }, deviceScaleFactor: 1, locale: 'es-AR' });
    const p = await contexto.newPage();
    await p.goto('http://127.0.0.1:5101/?reiniciar=1&definicion=1', { waitUntil: 'load' });
    await p.waitForSelector('[data-testid=linea-de-estado], [data-testid=estado-puente]', { timeout: 60000 });
    // Los pasos 1 y 2 del formulario, como completarPaso1 y completarPaso2 de recorrido.mjs.
    await p.click('a[href=formulario]');
    await p.waitForSelector('[data-testid=paso-1]');
    await p.fill('#pregunta-nombre', 'Ana Pérez');
    await p.fill('#pregunta-edad', '34');
    await p.fill('#pregunta-medida', '12.5');
    await p.click('[data-testid=boton-siguiente]');
    await p.waitForSelector('[data-testid=paso-2]');
    const bloque = p.locator('[data-testid="capacidad-camara"]').first();
    await bloque.scrollIntoViewIfNeeded();
    const catalogo = await p.evaluate(() => window.puenteSimulado?.config?.catalogo ?? null);
    console.log('catálogo del puente simulado (config.catalogo): ' + catalogo);
    console.log('texto de [data-testid=capacidad-camara]:');
    console.log(await bloque.innerText());
    await p.waitForTimeout(250);
    const archivo = path.join(process.env.SALIDA, '14-formulario-camara-no-disponible.png');
    await p.screenshot({ path: archivo, fullPage: true });
    fs.writeFileSync(archivo.replace(/\.png$/, '.txt'), [
        'Formulario, paso 2 (el último): la foto, capacidad opcional camera.capture, no está en el catálogo y se explica por qué.',
        `Chromium headless (playwright-core ${require(process.env.PLAYWRIGHT_CORE + '/package.json').version}), puente SIMULADO (Testing/puente-simulado.js), ${new Date().toISOString()}; NO es el cascarón ni el teléfono.`,
        'Comprobado: el bloque capacidad-camara dice «La foto llega en una versión próxima de la app.» y «Detalle técnico» trae el motivo de BridgeSession.'
    ].join('\n') + '\n');
    console.log('captura ' + archivo);
    // Desde la 0.5.0 el bloque dice «La foto llega en una versión próxima de la app.» y el motivo de BridgeSession
    // queda plegado en «Detalle técnico»: se comprueba el texto visible y, abierto el detalle, el motivo.
    const visible = await bloque.innerText();
    await bloque.locator('summary', { hasText: 'Detalle técnico' }).click();
    const motivo = (await bloque.locator('details').innerText()).replace('Detalle técnico', '').trim();
    console.log('«Detalle técnico», abierto: ' + motivo);
    if (!visible.includes('La foto llega en una versión próxima de la app.') || !motivo.includes('«camera.capture»')) { console.log('FALLA: el bloque no trae el texto nuevo o «Detalle técnico» no dice el motivo'); codigo = 1; }
    await contexto.close();
} catch (e) {
    console.log('FALLA: ' + e.message);
    codigo = 1;
} finally {
    await navegador.close();
    servidor.close();
}
process.exit(codigo);
