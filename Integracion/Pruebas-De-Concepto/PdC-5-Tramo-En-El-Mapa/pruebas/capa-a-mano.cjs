// PdC-5 · La falla provocada: «una capa cargada a mano». Un intermediario entre el panel y la API que deja pasar todo
// tal cual (el ingreso, la cookie de la sesión, los tramos) salvo la capa: a GET /api/capa contesta siempre con el
// mismo GeoJSON, escrito a mano. El panel no cambia: sólo cambia a quién le pide los datos (Api__BaseUrl).
// Node sin paquetes. Variables: API (la API de verdad) y CAPA (el archivo GeoJSON fijo).
const http = require("node:http");
const { readFileSync } = require("node:fs");

const API = new URL(process.env.API ?? "http://api:8080/");
const CAPA = readFileSync(process.env.CAPA ?? "/pdc5/capa-a-mano.geojson");

http
  .createServer((pedido, respuesta) => {
    if (pedido.method === "GET" && pedido.url.split("?")[0] === "/api/capa") {
      console.log("GET /api/capa → la capa a mano");
      respuesta.writeHead(200, { "Content-Type": "application/geo+json" });
      respuesta.end(CAPA);
      return;
    }
    const reenvio = http.request(
      { host: API.hostname, port: API.port, path: pedido.url, method: pedido.method, headers: { ...pedido.headers, host: API.host } },
      (r) => {
        respuesta.writeHead(r.statusCode ?? 502, r.headers);
        r.pipe(respuesta);
      },
    );
    reenvio.on("error", (e) => {
      respuesta.writeHead(502);
      respuesta.end(String(e));
    });
    pedido.pipe(reenvio);
  })
  .listen(8080, () => console.log(`capa a mano en :8080; lo demás, a ${API.origin}`));
