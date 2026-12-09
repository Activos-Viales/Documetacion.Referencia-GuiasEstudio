// La entrada del bundle (dist/mapa.js): el mapa de la capa publicada, con Leaflet 1.9.4 empaquetado adentro.
// Exporta las mismas cuatro operaciones que el bundle de la costura (EJ-N4.21), con la misma forma, así que la
// capa de interop de la costura (su dist/main.js, sin cambios) lo usa en su lugar: no sabe nada de .NET.
// Lo nuevo: la capa GeoJSON con un filtro por tipo, el estilo, el control de capas y el fondo con su atribución.
import {
  circleMarker,
  control,
  geoJSON,
  map,
  tileLayer,
  type Control,
  type GeoJSON,
  type Map as MapaLeaflet,
  type TileLayer,
} from "leaflet";
import type { OpcionesDeMontaje } from "../../../../../01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/contrato.js";
import { acuseDe, comprobarVista, esDelTipo, estiloDe, type Elemento, type VistaConCapa } from "./capa.js";

interface Instancia {
  opciones: OpcionesDeMontaje;
  mapa: MapaLeaflet;
  fondo: TileLayer | null;
  capas: GeoJSON[];
  control: Control.Layers | null;
  vista: VistaConCapa | null;
}

// Indexadas por contenedor, como en la costura: quien usa el mapa nunca sostiene la instancia.
const instancias = new WeakMap<HTMLElement, Instancia>();

export function montar(contenedor: HTMLElement, opciones: OpcionesDeMontaje = {}): void {
  destruir(contenedor);
  // Sin fondo, el mapa no le pide nada a la red: el fondo llega sólo con la vista (render).
  instancias.set(contenedor, { opciones, mapa: map(contenedor), fondo: null, capas: [], control: null, vista: null });
}

export function render(contenedor: HTMLElement, vista: VistaConCapa): void {
  comprobarVista(vista);
  const i = instancias.get(contenedor);
  if (!i) return;

  // La vista llega entera: se borra lo anterior.
  for (const capa of i.capas) capa.remove();
  i.control?.remove();
  i.fondo?.remove();
  i.fondo = null;

  if (vista.fondo) {
    // La URL y la atribución vienen de afuera. Leaflet muestra la atribución en la esquina inferior derecha.
    i.fondo = tileLayer(vista.fondo.url, { attribution: vista.fondo.atribucion, maxZoom: 19 }).addTo(i.mapa);
  }

  // Una capa por tipo, las dos sobre los mismos datos: ocultar una no vuelve a pedir nada a la API.
  const crear = (tipo: "tramo" | "bacheo") =>
    geoJSON(vista.capa, {
      filter: (f) => esDelTipo(tipo)(f as unknown as Elemento),
      style: (f) => estiloDe(f as unknown as Elemento),
      pointToLayer: (f, latlng) => circleMarker(latlng, { ...estiloDe(f as unknown as Elemento), radius: 7 }),
      onEachFeature: (f, capa) => {
        const e = f as unknown as Elemento;
        if (e.properties.tipo === "tramo") {
          const { id } = e.properties;
          capa.on("click", () => activar(contenedor, id));
        }
      },
    });
  const tramos = crear("tramo").addTo(i.mapa);
  const bacheos = crear("bacheo").addTo(i.mapa);
  i.capas = [tramos, bacheos];
  // El control de capas de serie: una casilla por tipo, siempre a la vista.
  i.control = control.layers(undefined, { Tramos: tramos, Bacheos: bacheos }, { collapsed: false }).addTo(i.mapa);
  i.vista = vista;

  const limites = tramos.getBounds().extend(bacheos.getBounds());
  if (limites.isValid()) i.mapa.fitBounds(limites, { padding: [16, 16] });
}

export function activar(contenedor: HTMLElement, id: string): void {
  const i = instancias.get(contenedor);
  if (!i) return;
  const tramo = i.vista?.capa.features.find((f) => f.properties.tipo === "tramo" && f.properties.id === id);
  const codigo = tramo && tramo.properties.tipo === "tramo" ? tramo.properties.codigo : null;
  i.opciones.alActivar?.(acuseDe(id, codigo));
}

export function destruir(contenedor: HTMLElement): void {
  const i = instancias.get(contenedor);
  if (!i) return;
  i.mapa.remove();
  instancias.delete(contenedor);
}
