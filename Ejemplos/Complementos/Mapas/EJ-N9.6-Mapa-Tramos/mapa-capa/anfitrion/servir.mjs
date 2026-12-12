// El anfitrión HTML: el mapa sin .NET. Sirve la capa de interop de la costura (dist/main.js de EJ-N4.21, por ruta
// relativa: es su salida y no se vuelve a generar), el bundle de este ejemplo y la capa del fixture.
// Sin dependencias: sólo Node. Uso: npm run anfitrion  →  http://localhost:8080/ (otro puerto: PUERTO=…)
import { createServer } from "node:http";
import { readFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";

const aqui = (ruta) => fileURLToPath(new URL(ruta, import.meta.url));
const COSTURA = "../../../../../01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/";

const rutas = {
  "/": [aqui("./index.html"), "text/html; charset=utf-8"],
  "/js/main.js": [aqui(COSTURA + "main.js"), "text/javascript"],
  "/js/mapa.js": [aqui("../dist/mapa.js"), "text/javascript"],
  "/css/leaflet.css": [aqui("../dist/leaflet.css"), "text/css"],
  "/capa.geojson": [aqui("../fixture/capa.geojson"), "application/geo+json"],
};

const puerto = Number(process.env.PUERTO ?? 8080);
createServer(async (pedido, respuesta) => {
  const ruta = new URL(pedido.url ?? "/", "http://localhost").pathname;
  const destino = rutas[ruta];
  console.log(`${pedido.method} ${ruta} → ${destino ? 200 : 404}`);
  if (!destino) return respuesta.writeHead(404).end();
  respuesta.writeHead(200, { "content-type": destino[1] }).end(await readFile(destino[0]));
}).listen(puerto, () => console.log(`anfitrión en http://localhost:${puerto}/`));
