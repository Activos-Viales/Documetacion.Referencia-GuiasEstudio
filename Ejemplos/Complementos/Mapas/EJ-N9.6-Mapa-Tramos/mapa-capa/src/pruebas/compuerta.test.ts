// La compuerta del fondo, en el texto del bundle: dist/mapa.js no trae ninguna URL de teselas.
// No alcanza sola (una URL armada por partes la pasaría): la corrida en el navegador cuenta los pedidos (SALIDA.md).
import { test } from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";

const bundle = readFileSync(new URL("../../dist/mapa.js", import.meta.url), "utf8");

// Se busca el servidor y no la palabra: Leaflet nombra «OpenStreetMap» dos veces en sus comentarios, como ejemplo
// de atribución, y eso no pide nada a la red.
test("el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas", () => {
  assert.equal(bundle.match(/tile\.openstreetmap\.org/gi)?.length ?? 0, 0);
  assert.equal(bundle.match(/\{z\}/g)?.length ?? 0, 0);
});

test("el bundle exporta las cuatro operaciones que usa la capa de interop de la costura", () => {
  const exportado = bundle.match(/export\s*\{([^}]*)\}/)?.[1] ?? "";
  for (const nombre of ["montar", "render", "activar", "destruir"]) {
    assert.match(exportado, new RegExp(`\\b${nombre}\\b`), `falta ${nombre}`);
  }
});
