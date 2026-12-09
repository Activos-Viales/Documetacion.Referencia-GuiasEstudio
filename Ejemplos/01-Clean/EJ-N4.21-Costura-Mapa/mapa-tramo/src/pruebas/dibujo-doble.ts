// Un doble del dibujo: anota lo que le piden dibujar y deja "tocar" un tramo, como haría un clic sobre la línea.
// Reemplaza a Leaflet, que necesita un navegador.
import type { TramoEnMapaDto } from "../contrato.js";
import type { Dibujante, Lienzo } from "../tramos.js";

export interface LienzoDoble extends Lienzo {
  tramos: readonly TramoEnMapaDto[];
  tocar(id: string): void;
}

export function crearDibujanteDoble() {
  const vivos = new Set<LienzoDoble>();
  const dibujante: Dibujante & { vivos: Set<LienzoDoble> } = {
    vivos,
    crear() {
      let alTocar: ((id: string) => void) | null = null;
      const lienzo: LienzoDoble = {
        tramos: [],
        dibujar(tramos, avisar) {
          lienzo.tramos = tramos;
          alTocar = avisar;
        },
        tocar(id) {
          alTocar?.(id);
        },
        destruir() {
          alTocar = null;
          vivos.delete(lienzo);
        },
      };
      vivos.add(lienzo);
      return lienzo;
    },
  };
  return dibujante;
}

/** Un contenedor cualquiera: el núcleo sólo lo usa como clave. */
export function contenedor(): HTMLElement {
  return {} as HTMLElement;
}
