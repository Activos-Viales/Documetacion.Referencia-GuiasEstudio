// Qué capa cruza hacia el mapa: la capa GeoJSON, el fondo y su atribución. Es lo que suma este ejemplo.
// Cómo cruza (la capa de interop main.js, el acuse, el callback y la cadena de construcción) es de la costura,
// EJ-N4.21, y no se rehace: el acuse se toma de su contrato, por ruta relativa y sin copiarlo.
// Su hermano del lado .NET es CapaGeoJson.cs (src/EJ-N9.6.Capa): los dos se comparan, al correr, con fixture/capa.geojson.
import {
  VERSION_DEL_CONTRATO,
  type AcuseDeActivacion,
} from "../../../../../01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/src/contrato.js";

export { VERSION_DEL_CONTRATO, type AcuseDeActivacion };

/** La versión de la vista con capa. Es otra que la del contrato de la costura: la vista cambió de forma. */
export const VERSION_DE_LA_CAPA = 1;

/** Los dos tipos de elemento que el control deja mostrar u ocultar. */
export type Tipo = "tramo" | "bacheo";

export interface PropiedadesDeTramo {
  tipo: "tramo";
  id: string;
  codigo: string | null; // null si el tramo vino incompleto
  superficie: string | null; // «pavimentada» o «no pavimentada», como la da la capa publicada
  incompleto: boolean;
  largoDelDibujoM: number;
}

export interface PropiedadesDeBacheo {
  tipo: "bacheo";
  id: string;
  tramo: string | null; // el código del tramo donde está
}

/** Un elemento de la capa, como lo define GeoJSON: posiciones en [longitud, latitud]. */
export type Elemento =
  | { type: "Feature"; geometry: { type: "LineString"; coordinates: [number, number][] }; properties: PropiedadesDeTramo }
  | { type: "Feature"; geometry: { type: "Point"; coordinates: [number, number] }; properties: PropiedadesDeBacheo };

export interface CapaDeTramos {
  type: "FeatureCollection";
  features: Elemento[];
}

/** El fondo de calles: la URL de las teselas y la atribución que hay que mostrar. No hay ninguna escrita en el bundle. */
export interface Fondo {
  url: string;
  atribucion: string;
}

/** Lo que manda el anfitrión para dibujar: la capa entera y, si hay, el fondo. */
export interface VistaConCapa {
  version: number;
  capa: CapaDeTramos;
  fondo: Fondo | null;
}

/** Rechaza la vista que el mapa no sabe dibujar o que no se puede mostrar. */
export function comprobarVista(vista: VistaConCapa): void {
  if (vista.version !== VERSION_DE_LA_CAPA) {
    throw new Error(
      `Mapa con capa: la vista trae la versión ${vista.version} y este bundle entiende la ${VERSION_DE_LA_CAPA}.`,
    );
  }
  if (vista.fondo && vista.fondo.atribucion.trim() === "") {
    throw new Error("Mapa con capa: un fondo sin atribución no se dibuja (las condiciones de uso piden mostrarla).");
  }
}

/** El filtro de Leaflet: deja pasar sólo los elementos de un tipo. */
export function esDelTipo(tipo: Tipo): (elemento: Elemento) => boolean {
  return (elemento) => elemento.properties.tipo === tipo;
}

export interface Estilo {
  color: string;
  weight: number;
  dashArray?: string;
  className: string;
}

/** El estilo de Leaflet: el tramo se pinta por su superficie, y punteado si está incompleto; el bacheo, en rojo. */
export function estiloDe(elemento: Elemento): Estilo {
  const p = elemento.properties;
  if (p.tipo === "bacheo") return { color: "#c62828", weight: 2, className: "capa-bacheo" };
  const color = p.superficie === "pavimentada" ? "#37474f" : "#8d6e63";
  return p.incompleto
    ? { color, weight: 5, dashArray: "6 6", className: "capa-tramo" }
    : { color, weight: 5, className: "capa-tramo" };
}

/** El acuse que vuelve a .NET al tocar un tramo: el mismo de la costura, con su versión. */
export function acuseDe(id: string, codigo: string | null): AcuseDeActivacion {
  return { tipo: "tramo-activado", version: VERSION_DEL_CONTRATO, id, codigo, momento: new Date().toISOString() };
}
