// La capa de interop, probada sobre su artefacto (dist/main.js) y no sobre la fuente.
// main.js importa "./mapa.js": la batería lo copia a una carpeta temporal junto a un mapa.js que
// reexporta el núcleo real con el dibujo doble. La referencia .NET es un doble que anota cada llamada.
import assert from "node:assert/strict";
import { copyFileSync, mkdtempSync, readFileSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, resolve } from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import type { AcuseDeActivacion, VistaDto } from "../contrato.js";

const fixture = JSON.parse(readFileSync("fixture/viaje.json", "utf8")) as { vista: VistaDto; acuse: AcuseDeActivacion };

const carpeta = mkdtempSync(join(tmpdir(), "costura-"));
copyFileSync("dist/main.js", join(carpeta, "main.js"));
const urlDelDoble = pathToFileURL(resolve("build/pruebas/mapa-doble.js")).href;
writeFileSync(join(carpeta, "mapa.js"), `export * from ${JSON.stringify(urlDelDoble)};\n`);

const main = await import(pathToFileURL(join(carpeta, "main.js")).href);
const { dibujante } = await import(urlDelDoble);

test("dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet", () => {
  const codigo = readFileSync("dist/main.js", "utf8");
  assert.equal(codigo.split('from "./mapa.js"').length - 1, 1);
  assert.equal(/leaflet/i.test(codigo), false);
});

test("al tocar el tramo, main.js llama a .NET con un método y el acuse", async () => {
  const llamadas: { metodo: string; args: unknown[] }[] = [];
  const referencia = {
    invokeMethodAsync: async (metodo: string, ...args: unknown[]) => {
      llamadas.push({ metodo, args });
    },
  };
  const c = {} as HTMLElement;

  main.montar(c, referencia);
  main.render(c, fixture.vista);
  const lienzo = [...dibujante.vivos].at(-1);
  lienzo.tocar(fixture.acuse.id);
  await new Promise((r) => setImmediate(r));

  assert.equal(llamadas.length, 1);
  const [llamada] = llamadas;
  assert.deepEqual({ ...(llamada!.args[0] as AcuseDeActivacion), momento: "" }, { ...fixture.acuse, momento: "" });

  // Lo que .NET va a recibir: el nombre del método y los argumentos en JSON, como los manda Blazor.
  // La prueba del viaje (dotnet test) lo despacha a la biblioteca Razor. La batería no sabe qué nombre espera .NET.
  const salida = { metodo: llamada!.metodo, argsJson: JSON.stringify(llamada!.args) };
  writeFileSync("build/llamada-hacia-dotnet.json", JSON.stringify(salida, null, 2) + "\n");
  console.log("llamada hacia .NET:", JSON.stringify(salida));
  main.destruir(c);
});

test("si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta", async () => {
  let suelta = false;
  const alSoltar = () => (suelta = true);
  process.on("unhandledRejection", alSoltar);
  const referencia = { invokeMethodAsync: () => Promise.reject(new Error("circuito cerrado")) };
  const c = {} as HTMLElement;

  main.montar(c, referencia);
  main.render(c, fixture.vista);
  main.activar(c, fixture.acuse.id);
  await new Promise((r) => setTimeout(r, 20));

  process.off("unhandledRejection", alSoltar);
  assert.equal(suelta, false);
  main.destruir(c);
});
