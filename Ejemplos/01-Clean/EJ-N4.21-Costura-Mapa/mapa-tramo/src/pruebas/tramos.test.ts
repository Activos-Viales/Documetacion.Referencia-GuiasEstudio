// La batería del bundle: corre con node --test, sin navegador y sin .NET, sobre el fixture.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import type { AcuseDeActivacion, VistaDto } from "../contrato.js";
import { crearMapa } from "../tramos.js";
import { contenedor, crearDibujanteDoble } from "./dibujo-doble.js";

const fixture = JSON.parse(readFileSync("fixture/viaje.json", "utf8")) as { vista: VistaDto; acuse: AcuseDeActivacion };
const sinMomento = (a: AcuseDeActivacion) => ({ ...a, momento: "" });

test("la vista del fixture, al tocar su tramo, da el acuse del fixture", () => {
  const dibujante = crearDibujanteDoble();
  const mapa = crearMapa(dibujante);
  const c = contenedor();
  let recibido: AcuseDeActivacion | null = null;

  mapa.montar(c, { alActivar: (a) => (recibido = a) });
  mapa.render(c, fixture.vista);
  const [lienzo] = [...dibujante.vivos];
  assert.equal(lienzo?.tramos.length, 2);
  lienzo?.tocar(fixture.acuse.id);

  assert.ok(recibido, "no llegó ningún acuse");
  assert.deepEqual(sinMomento(recibido), sinMomento(fixture.acuse));
  assert.match((recibido as AcuseDeActivacion).momento, /^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d\.\d{3}Z$/);
});

test("un tramo que la vista no trae da un acuse con codigo null", () => {
  const mapa = crearMapa(crearDibujanteDoble());
  const c = contenedor();
  let recibido: AcuseDeActivacion | null = null;
  mapa.montar(c, { alActivar: (a) => (recibido = a) });
  mapa.render(c, fixture.vista);

  mapa.activar(c, "00000000-0000-0000-0000-000000000000");

  assert.equal((recibido as AcuseDeActivacion | null)?.codigo, null);
});

test("una vista con otra versión del contrato no se dibuja", () => {
  const mapa = crearMapa(crearDibujanteDoble());
  const c = contenedor();
  mapa.montar(c);
  assert.throws(() => mapa.render(c, { ...fixture.vista, version: 2 }), /versión 2 .* entiende la 1/);
});

test("montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno", () => {
  const dibujante = crearDibujanteDoble();
  const mapa = crearMapa(dibujante);
  for (let i = 0; i < 100; i++) {
    const c = contenedor();
    mapa.montar(c);
    mapa.render(c, fixture.vista);
    mapa.destruir(c);
  }
  assert.equal(dibujante.vivos.size, 0);

  const c = contenedor();
  mapa.montar(c);
  mapa.montar(c);
  assert.equal(dibujante.vivos.size, 1);
});
