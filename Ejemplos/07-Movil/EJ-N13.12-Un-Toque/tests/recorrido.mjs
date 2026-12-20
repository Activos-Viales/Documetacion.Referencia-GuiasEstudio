// EJ-N13.12 · El toque en un Chromium sin ventana, con el puente simulado de UICascaron (Testing/puente-simulado.js
// de la etiqueta). El simulador trae sólo las acciones de su demo: acá se le suma «hallazgos.alta» como encolable,
// igual que la declara src/AccionesDeLaApp.cs. Variables: PLAYWRIGHT_CORE, SIM (el simulador), RAIZ (el wwwroot
// publicado), SALIDA (capturas y cuerpo.json). Datos ILUSTRATIVOS.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { chromium } = require(process.env.PLAYWRIGHT_CORE);
const RAIZ = process.env.RAIZ, SALIDA = process.env.SALIDA, PUERTO = 18761;

const original = fs.readFileSync(process.env.SIM, 'utf8');
const ancla = "{ accion: 'jornada.terminar'";
if (!original.includes(ancla)) { console.log('FALLA: el simulador no tiene la política esperada'); process.exit(1); }
const sim = original.replace(ancla, "{ accion: 'hallazgos.alta', clase: 'encolable', deLaApp: true },\n            " + ancla);

const TIPOS = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json',
    '.wasm': 'application/wasm', '.dat': 'application/octet-stream', '.png': 'image/png', '.svg': 'image/svg+xml' };
const servidor = http.createServer((pedido, respuesta) => {
    const ruta = decodeURIComponent(new URL(pedido.url, 'http://x').pathname);
    if (ruta === '/_framework/hybridwebview.js') { respuesta.writeHead(200, { 'Content-Type': 'text/javascript' }); return respuesta.end(sim); }
    let archivo = path.join(RAIZ, ruta);
    if (!fs.existsSync(archivo) || fs.statSync(archivo).isDirectory()) archivo = path.join(RAIZ, 'index.html');
    respuesta.writeHead(200, { 'Content-Type': TIPOS[path.extname(archivo)] || 'application/octet-stream', 'Cache-Control': 'no-store' });
    fs.createReadStream(archivo).pipe(respuesta);
});
await new Promise(listo => servidor.listen(PUERTO, '127.0.0.1', listo));

let fallas = 0, total = 0;
const comprobar = (ok, texto) => { total++; if (!ok) fallas++; console.log((ok ? 'OK    ' : 'FALLA ') + texto); };
const navegador = await chromium.launch({ args: ['--no-sandbox'] });
const pagina = await navegador.newPage({ viewport: { width: 412, height: 915 } });
const base = `http://127.0.0.1:${PUERTO}`;
const texto = async id => (await pagina.locator(`[data-testid="${id}"]`).first().innerText()).trim();
const outbox = () => pagina.evaluate(() => window.puenteSimulado.outbox().length);
const captura = nombre => pagina.screenshot({ path: path.join(SALIDA, nombre) });

try {
    await pagina.goto(`${base}/?red=0&reiniciar=1`);
    await pagina.waitForSelector('[data-testid="inicio-version-contenido"]', { timeout: 60000 });
    const versionContenido = await texto('inicio-version-contenido');
    await pagina.goto(`${base}/hallazgo?ventana=1500`);
    await pagina.waitForSelector('[data-testid="toque-bache"]', { timeout: 60000 });

    // 1. Sin señal: un toque con aviso a planeamiento. Durante la ventana no hay nada en el outbox.
    await pagina.check('[data-testid="avisar"]');
    await pagina.click('[data-testid="toque-bache"]');
    comprobar(await pagina.isVisible('[data-testid="deshacer"]'), 'el toque ofrece «Deshacer»');
    comprobar(await outbox() === 0, 'durante la ventana de deshacer, el outbox está vacío');
    await pagina.waitForTimeout(2500);
    comprobar(await outbox() === 1, 'pasada la ventana, una fila en el outbox (sin señal)');
    comprobar(await texto('pendientes') === 'Sin subir: 1', `pendientes: «${await texto('pendientes')}»`);
    const fila = await texto('hallazgo');
    comprobar(fila.includes('Bache') && fila.includes('avisa a planeamiento') && fila.includes('guardado en el teléfono'), `lista del día: «${fila.replace(/^\S+/, '<hora>')}»`);
    await captura('01-sin-senal-guardado.png');

    // 2. Otro toque, deshecho dentro de la ventana: no llega al outbox ni a la lista.
    await pagina.uncheck('[data-testid="avisar"]');
    await pagina.click('[data-testid="toque-senal-caida"]');
    await pagina.click('[data-testid="deshacer"]');
    await pagina.waitForTimeout(2500);
    comprobar(await outbox() === 1, 'deshecho: el outbox sigue con una fila');
    comprobar(await pagina.locator('[data-testid="hallazgo"]').count() === 1, 'deshecho: la lista del día tiene un hallazgo');
    await captura('02-deshecho.png');

    // 3. El cuerpo: el sobre de acciones.ejecutar y la clave que quedó en el outbox, en la forma del envío al receptor.
    const { sobre, fila: enCola } = await pagina.evaluate(() => ({
        sobre: window.puenteSimulado.llamadas.filter(s => s.method === 'acciones.ejecutar').pop(),
        fila: window.puenteSimulado.outbox()[0] }));
    const p = sobre.params;
    const cuerpo = { accion: p.accion, coleccion: p.coleccion, idDelDocumento: p.id, claveIdempotencia: enCola.claveIdempotencia,
        versionContenido: versionContenido, versionesDeReferencia: enCola.versionesDeReferencia, datos: p.datos };
    fs.writeFileSync(path.join(SALIDA, 'cuerpo.json'), JSON.stringify(cuerpo, null, 2) + '\n');
    // La ubicación es A CONSTRUIR: el contenido manda null y el contrato del puente omite las propiedades nulas
    // (UICascaron v0.5.3, Demo/src/UICascaron.Core/Contracts/JsonDelContrato.cs, L20): en el sobre no está.
    comprobar(p.accion === 'hallazgos.alta' && p.datos.alertaPlaneamiento === true && !('ubicacion' in p.datos), 'el sobre: hallazgos.alta, alertaPlaneamiento true, sin ubicacion');

    // 4. Vuelve la señal: el cascarón (simulado) vacía el outbox sin que nadie toque nada.
    await pagina.evaluate(() => window.puenteSimulado.cambiarRed(true));
    await pagina.waitForTimeout(1500);
    comprobar(await outbox() === 0, 'con señal, el outbox queda vacío');
    comprobar(await texto('pendientes') === 'Sin subir: 0', `pendientes: «${await texto('pendientes')}»`);
    await captura('03-con-senal-subido.png');
} catch (e) { comprobar(false, 'el recorrido cortó: ' + e.message.split('\n')[0]); }

await navegador.close(); servidor.close();
console.log(`${total} comprobaciones, ${fallas} fallas`);
process.exit(fallas ? 1 : 0);
