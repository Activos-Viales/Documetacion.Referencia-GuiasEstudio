// EJ-N9.8 · Un anfitrión mínimo que hace de «contenido»: sirve la página, el bundle, el tramo y las teselas
// propias desde el disco. No pide nada a otro servidor. Anota cada pedido con su estado.
// Uso: node src/anfitrion/servir.mjs  →  http://localhost:8080/ (otro puerto: PUERTO=…)
import { createServer } from "node:http";
import { readFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";

const aqui = (ruta) => fileURLToPath(new URL(ruta, import.meta.url));
const TIPOS = { ".html": "text/html; charset=utf-8", ".js": "text/javascript", ".css": "text/css",
                ".geojson": "application/geo+json", ".png": "image/png" };

const fijas = {
  "/": "../contenido/index.html",
  "/mapa.js": "../../dist/mapa.js",
  "/leaflet.css": "../../dist/leaflet.css",
  "/tramo.geojson": "../contenido/tramo.geojson",
};

function destino(ruta) {
  if (fijas[ruta]) return aqui(fijas[ruta]);
  // Las teselas: sólo /teselas/<z>/<x>/<y>.png, con números; nada de «..».
  if (/^\/teselas\/\d+\/\d+\/\d+\.png$/.test(ruta)) return aqui("../../dist" + ruta);
  return null;
}

const puerto = Number(process.env.PUERTO ?? 8080);
createServer(async (pedido, respuesta) => {
  const ruta = new URL(pedido.url ?? "/", "http://localhost").pathname;
  const archivo = destino(ruta);
  let cuerpo = null;
  if (archivo) cuerpo = await readFile(archivo).catch(() => null);
  const estado = cuerpo ? 200 : 404;
  console.log(`${pedido.method} ${ruta} → ${estado}`);
  if (!cuerpo) return respuesta.writeHead(404).end();
  const extension = ruta === "/" ? ".html" : ruta.slice(ruta.lastIndexOf("."));
  respuesta.writeHead(200, { "content-type": TIPOS[extension] ?? "application/octet-stream" }).end(cuerpo);
}).listen(puerto, () => console.log(`anfitrión en http://localhost:${puerto}/`));
