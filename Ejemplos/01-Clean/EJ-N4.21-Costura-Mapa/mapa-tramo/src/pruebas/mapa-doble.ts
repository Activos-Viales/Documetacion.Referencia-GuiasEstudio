// El "./mapa.js" que ve main.js en la batería: el núcleo real con el dibujo doble, sin Leaflet.
import { crearMapa } from "../tramos.js";
import { crearDibujanteDoble } from "./dibujo-doble.js";

export const dibujante = crearDibujanteDoble();
export const { montar, render, activar, destruir } = crearMapa(dibujante);
