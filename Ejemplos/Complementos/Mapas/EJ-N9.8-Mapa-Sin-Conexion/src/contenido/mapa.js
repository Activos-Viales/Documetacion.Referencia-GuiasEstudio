// EJ-N9.8 · El mapa del contenido: Leaflet 1.9.4 con un fondo que se le pasa desde afuera.
// En la app, este archivo lo empaqueta el bundle JS que carga el Blazor WebAssembly del contenido (la costura de
// U-N4.10); acá lo carga una página HTML mínima, para mirarlo solo.
import L from "leaflet";

// El fondo propio: teselas generadas para el ejemplo, que viajan con el contenido y se piden por una ruta relativa.
// Sólo existen las que se empaquetaron: de la 12 a la 15 de acercamiento y dentro de estos límites.
export const FONDO_PROPIO = {
  url: "teselas/{z}/{x}/{y}.png",
  atribucion: "Fondo de ejemplo propio (ILUSTRATIVO)",
  minNativeZoom: 12,
  maxNativeZoom: 15,
  limites: [[-34.64, -58.42], [-34.58, -58.33]],
};

// Monta el mapa y cuenta las teselas que cargan y las que fallan (window.teselas), para poder mirarlo de afuera.
export function montar(contenedor, { fondo, centro, zoom, conLimites = true }) {
  const mapa = L.map(contenedor, { minZoom: 10, maxZoom: 18 }).setView(centro, zoom);
  const opciones = { attribution: fondo.atribucion, maxZoom: 18 };
  if (fondo.maxNativeZoom !== undefined) {
    // Más cerca que 15, Leaflet estira las teselas de 15; más lejos que 12, achica las de 12.
    opciones.minNativeZoom = fondo.minNativeZoom;
    opciones.maxNativeZoom = fondo.maxNativeZoom;
  }
  if (conLimites && fondo.limites) {
    // Fuera de los límites, Leaflet no pide ninguna tesela: el fondo queda vacío, sin errores.
    opciones.bounds = L.latLngBounds(fondo.limites);
  }
  const teselas = { cargadas: 0, conError: 0 };
  window.teselas = teselas;
  L.tileLayer(fondo.url, opciones)
    .on("tileload", () => teselas.cargadas++)
    .on("tileerror", () => teselas.conError++)
    .addTo(mapa);
  return mapa;
}

// El tramo encima del fondo, como capa GeoJSON (la de U-N9.4).
export function dibujarTramo(mapa, geojson) {
  return L.geoJSON(geojson, { style: { color: "#c62828", weight: 4 } }).addTo(mapa);
}
