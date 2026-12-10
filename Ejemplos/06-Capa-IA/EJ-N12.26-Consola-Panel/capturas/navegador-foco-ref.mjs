// Variante: EnfocarEntradaAsync decide por la referencia (compositor is not null), con el resto del arreglo puesto.
// Panel R (IA apagada, rol carga): la conversación vence mientras se espera; ¿adónde va el foco?
import { chromium } from 'playwright-core';
import { spawn } from 'node:child_process';
import fs from 'node:fs';
const { OUT, DOTNET } = process.env;
const PUB = `${OUT}/pub-ref/panel`;
const dormir = ms => new Promise(r => setTimeout(r, ms));
const url = 'http://127.0.0.1:5083';
const proc = spawn(DOTNET, [`${PUB}/Tramos.Panel.dll`, '--urls', url], { cwd: PUB, env: { ...process.env, HOME: '/tmp', ASPNETCORE_ENVIRONMENT: 'Production', Api__BaseUrl: 'http://127.0.0.1:5090/' }, stdio: ['ignore', 'pipe', 'pipe'] });
const reg = fs.createWriteStream(`${OUT}/panel-foco-R.log`); proc.stdout.pipe(reg); proc.stderr.pipe(reg);
for (let i = 0; ; i++) { try { const r = await fetch(url + '/'); if (r.status < 500) break; } catch { } if (i > 150) throw new Error('no arrancó'); await dormir(200); }
const browser = await chromium.launch();
let rc = 0;
for (const [w, h] of [[1280, 800], [768, 1024], [390, 844]]) {
  const ctx = await browser.newContext({ viewport: { width: w, height: h }, locale: 'es-AR' });
  const page = await ctx.newPage();
  await page.goto(url + '/');
  await page.waitForSelector('[data-interactiva=si]', { state: 'attached', timeout: 20000 });
  await page.click('button[data-accion=abrir]');
  await page.waitForSelector('section#consola'); await dormir(150);
  await page.fill('#consola-campo', 'Retomá la conversación de ayer');
  await page.press('#consola-campo', 'Enter');
  await page.waitForSelector('[data-no-disponible]'); await dormir(200);
  const f = await page.evaluate(() => { const e = document.activeElement; return !e || e === document.body ? 'body' : `${e.tagName.toLowerCase()}${e.id ? '#' + e.id : ''}`; });
  const campo = await page.locator('#consola-campo').count();
  console.log(`R ${w}: campo en la página: ${campo}; foco después de «no disponible»: ${f}`);
  await ctx.close();
}
await browser.close(); proc.kill('SIGTERM'); await dormir(500);
const errores = fs.readFileSync(`${OUT}/panel-foco-R.log`, 'utf8').split('\n').filter(l => /^fail:|Unhandled exception|JSException/.test(l));
console.log(`panel R, errores en el registro: ${errores.length}`, errores.slice(0, 3).join(' | '));
process.exit(rc);
