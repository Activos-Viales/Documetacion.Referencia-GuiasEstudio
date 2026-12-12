// La entrada del bundle (dist/mapa.js). Dibuja con Leaflet, que va empaquetado adentro,
// y no sabe nada de Blazor ni de .NET: exporta sólo las cuatro operaciones del contrato.
import { dibujanteLeaflet } from "./dibujo-leaflet.js";
import { crearMapa } from "./tramos.js";

export const { montar, render, activar, destruir } = crearMapa(dibujanteLeaflet);
