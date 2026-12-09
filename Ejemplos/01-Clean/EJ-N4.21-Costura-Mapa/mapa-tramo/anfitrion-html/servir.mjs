// Un servidor de archivos mínimo, sin dependencias, para abrir el anfitrión HTML en el navegador.
// Sirve la carpeta mapa-tramo/ en http://localhost:8080 (o el puerto de la variable PUERTO).
import { createReadStream, statSync } from "node:fs";
import { createServer } from "node:http";
import { extname, join, normalize, resolve } from "node:path";

const raiz = resolve(import.meta.dirname, "..");
const tipos = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".json": "application/json" };
const puerto = Number(process.env.PUERTO ?? 8080);

createServer((pedido, respuesta) => {
  const ruta = normalize(decodeURIComponent(new URL(pedido.url, "http://x").pathname));
  let archivo = join(raiz, ruta);
  try {
    if (statSync(archivo).isDirectory()) archivo = join(archivo, "index.html");
    statSync(archivo);
  } catch {
    respuesta.writeHead(404).end("no existe\n");
    return;
  }
  respuesta.writeHead(200, { "content-type": tipos[extname(archivo)] ?? "application/octet-stream" });
  createReadStream(archivo).pipe(respuesta);
}).listen(puerto, () => console.log(`Anfitrión HTML en http://localhost:${puerto}/anfitrion-html/`));
