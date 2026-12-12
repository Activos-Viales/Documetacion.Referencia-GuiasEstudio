// EJ-N9.I · El mapa: sirve la página, la capa de interop de la costura (dist/main.js de EJ-N4.21) y el bundle del mapa
// con capa (dist/mapa.js de EJ-N9.6), los dos por su ruta en el repositorio y sin regenerarlos, y le pasa a la API el
// pedido de la capa (/api/capa). La página y la capa salen del mismo origen: el navegador no habla con otro servidor.
// Sin dependencias: sólo Node. Uso: API=http://localhost:8090 PUERTO=8091 node mapa/servir.mjs
import { createServer } from "node:http";
import { readFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";

const aqui = (ruta) => fileURLToPath(new URL(ruta, import.meta.url));
const COSTURA = "../../../Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/";
const CAPA = "../../../Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/";

const archivos = {
  "/": [aqui("./index.html"), "text/html; charset=utf-8"],
  "/js/main.js": [aqui(COSTURA + "main.js"), "text/javascript"],
  "/js/mapa.js": [aqui(CAPA + "mapa.js"), "text/javascript"],
  "/css/leaflet.css": [aqui(CAPA + "leaflet.css"), "text/css"],
};

const API = process.env.API ?? "http://localhost:8090";
const puerto = Number(process.env.PUERTO ?? 8091);

createServer(async (pedido, respuesta) => {
  const ruta = new URL(pedido.url ?? "/", "http://localhost").pathname;
  try {
    if (ruta === "/api/capa") {
      const deLaApi = await fetch(API + "/api/capa");
      console.log(`${pedido.method} ${ruta} → API ${deLaApi.status}`);
      return respuesta
        .writeHead(deLaApi.status, {
          "content-type": deLaApi.headers.get("content-type") ?? "application/octet-stream",
          "x-tramos-sin-dibujo": deLaApi.headers.get("x-tramos-sin-dibujo") ?? "",
        })
        .end(Buffer.from(await deLaApi.arrayBuffer()));
    }
    const destino = archivos[ruta];
    console.log(`${pedido.method} ${ruta} → ${destino ? 200 : 404}`);
    if (!destino) return respuesta.writeHead(404).end();
    respuesta.writeHead(200, { "content-type": destino[1] }).end(await readFile(destino[0]));
  } catch (e) {
    console.log(`${pedido.method} ${ruta} → 502 (${e.message})`);
    respuesta.writeHead(502, { "content-type": "text/plain; charset=utf-8" }).end(`La API no respondió: ${e.message}\n`);
  }
}).listen(puerto, () => console.log(`mapa en http://localhost:${puerto}/ · capa desde ${API}/api/capa`));
