// La batería de la capa, sin navegador: lee el fixture que escribe el lado .NET (CapaGeoJson.cs) y prueba lo que
// el mapa hace con él sin dibujar: el filtro por tipo, el estilo, la vista que rechaza y el acuse.
import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import {
  VERSION_DE_LA_CAPA,
  acuseDe,
  comprobarVista,
  esDelTipo,
  estiloDe,
  type CapaDeTramos,
  type VistaConCapa,
} from "../capa.js";

const capa = JSON.parse(
  readFileSync(new URL("../../fixture/capa.geojson", import.meta.url), "utf8"),
) as CapaDeTramos;

// El límite ILUSTRATIVO de la provincia, el mismo rectángulo de la regla de EJ-N9.5.
const LONGITUD = [-58.6, -58.2] as const;
const LATITUD = [-34.8, -34.4] as const;

const posiciones = (c: CapaDeTramos) =>
  c.features.flatMap((f) => (f.geometry.type === "Point" ? [f.geometry.coordinates] : f.geometry.coordinates));

test("el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos", () => {
  assert.equal(capa.features.filter(esDelTipo("tramo")).length, 3);
  assert.equal(capa.features.filter(esDelTipo("bacheo")).length, 2);
});

test("cada posición viene como [longitud, latitud] y cae dentro de la provincia", () => {
  for (const [lon, lat] of posiciones(capa)) {
    assert.ok(lon >= LONGITUD[0] && lon <= LONGITUD[1], `longitud fuera de la provincia: [${lon}, ${lat}]`);
    assert.ok(lat >= LATITUD[0] && lat <= LATITUD[1], `latitud fuera de la provincia: [${lon}, ${lat}]`);
  }
});

test("el estilo pinta por superficie, puntea el incompleto y distingue el bacheo", () => {
  const estilos = capa.features.map((f) => ({ id: f.properties.id, ...estiloDe(f) }));
  console.log(JSON.stringify(estilos, null, 1));
  const incompleto = capa.features.find((f) => f.properties.tipo === "tramo" && f.properties.incompleto);
  assert.ok(incompleto);
  assert.equal(estiloDe(incompleto).dashArray, "6 6");
  assert.ok(capa.features.filter(esDelTipo("bacheo")).every((f) => estiloDe(f).className === "capa-bacheo"));
});

test("la vista con otra versión, o con un fondo sin atribución, no se dibuja", () => {
  const vista: VistaConCapa = { version: VERSION_DE_LA_CAPA, capa, fondo: null };
  comprobarVista(vista);
  assert.throws(() => comprobarVista({ ...vista, version: 2 }), /versión 2/);
  assert.throws(
    () => comprobarVista({ ...vista, fondo: { url: "https://teselas.example/{z}/{x}/{y}.png", atribucion: " " } }),
    /sin atribución/,
  );
});

test("el acuse es el de la costura: tramo-activado, con la versión de su contrato", () => {
  const acuse = acuseDe("3f1c2a10-0000-4000-8000-000000000050", null);
  assert.equal(acuse.tipo, "tramo-activado");
  assert.equal(acuse.version, 1);
  assert.equal(acuse.codigo, null);
});
