// El núcleo del mapa: guarda una instancia por contenedor, compara la versión de la vista y arma el acuse.
// No dibuja: le pide el dibujo a un Dibujante. En el bundle es Leaflet (dibujo-leaflet.ts); en la batería, un doble.
import {
  VERSION_DEL_CONTRATO,
  type AcuseDeActivacion,
  type OpcionesDeMontaje,
  type TramoEnMapaDto,
  type VistaDto,
} from "./contrato.js";

export interface Lienzo {
  /** Dibuja la vista entera (borra lo anterior) y avisa con `alTocar` cuando tocan un tramo. */
  dibujar(tramos: readonly TramoEnMapaDto[], alTocar: (id: string) => void): void;
  destruir(): void;
}

export interface Dibujante {
  crear(contenedor: HTMLElement): Lienzo;
}

interface Instancia {
  opciones: OpcionesDeMontaje;
  lienzo: Lienzo;
  vista: VistaDto | null;
}

export function crearMapa(dibujante: Dibujante) {
  // Indexadas por contenedor: quien usa el mapa nunca sostiene la instancia.
  const instancias = new WeakMap<HTMLElement, Instancia>();

  function montar(contenedor: HTMLElement, opciones: OpcionesDeMontaje = {}): void {
    destruir(contenedor); // montar dos veces el mismo contenedor deja una sola instancia
    instancias.set(contenedor, { opciones, lienzo: dibujante.crear(contenedor), vista: null });
  }

  function render(contenedor: HTMLElement, vista: VistaDto): void {
    if (vista.version !== VERSION_DEL_CONTRATO) {
      throw new Error(
        `Contrato del mapa: la vista trae la versión ${vista.version} y este bundle entiende la ${VERSION_DEL_CONTRATO}.`,
      );
    }
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    instancia.vista = vista;
    instancia.lienzo.dibujar(vista.tramos, (id) => activar(contenedor, id));
  }

  function activar(contenedor: HTMLElement, id: string): void {
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    const tramo = instancia.vista?.tramos.find((t) => t.id === id);
    const acuse: AcuseDeActivacion = {
      tipo: "tramo-activado",
      version: VERSION_DEL_CONTRATO,
      id,
      codigo: tramo?.codigo ?? null,
      momento: new Date().toISOString(),
    };
    instancia.opciones.alActivar?.(acuse);
  }

  function destruir(contenedor: HTMLElement): void {
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    instancia.lienzo.destruir();
    instancias.delete(contenedor);
  }

  return { montar, render, activar, destruir };
}
