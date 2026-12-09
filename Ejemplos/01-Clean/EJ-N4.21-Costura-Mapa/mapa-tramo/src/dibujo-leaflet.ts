// El dibujo con Leaflet: cada tramo es una línea, y tocarla avisa al núcleo.
// Sin capa de teselas: el mapa no le pide nada a la red. El fondo y la atribución se suman en otro capítulo.
import { latLngBounds, map, polyline, type LatLngTuple, type Polyline } from "leaflet";
import type { Dibujante } from "./tramos.js";

export const dibujanteLeaflet: Dibujante = {
  crear(contenedor) {
    const mapa = map(contenedor);
    let lineas: Polyline[] = [];

    return {
      dibujar(tramos, alTocar) {
        for (const linea of lineas) linea.remove(); // la vista llega entera: se borra lo anterior
        lineas = tramos.map((tramo) => {
          const linea = polyline(
            tramo.puntos.map((p): LatLngTuple => [p.latitud, p.longitud]),
            { weight: 6 },
          );
          linea.on("click", () => alTocar(tramo.id));
          return linea.addTo(mapa);
        });
        const todos = tramos.flatMap((t) => t.puntos.map((p): LatLngTuple => [p.latitud, p.longitud]));
        if (todos.length > 0) mapa.fitBounds(latLngBounds(todos), { padding: [16, 16] });
      },
      destruir() {
        mapa.remove();
      },
    };
  },
};
