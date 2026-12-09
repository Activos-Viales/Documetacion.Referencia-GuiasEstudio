// La capa de interop (dist/main.js): el único archivo que conoce invokeMethodAsync.
// Se transpila sin empaquetar: conserva el import de ./mapa.js, que el navegador resuelve
// en la misma carpeta que este archivo (_content/Tramos.Mapa/js/).
import { activar, destruir, montar as montarMapa, render } from "./mapa.js";

/** La referencia .NET, tipada por su forma: no importa nada de Blazor, y el anfitrión HTML le pasa un doble. */
export interface ReferenciaDotNet {
  invokeMethodAsync(metodo: string, ...args: unknown[]): Promise<unknown>;
}

// "TramoActivado" es el mismo literal que [JSInvokable] en la biblioteca Razor (Contrato.AlActivar).
// Ningún compilador lo compara: si difieren, el acuse deja de llegar a la página.
export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "TramoActivado"): void {
  montarMapa(contenedor, {
    alActivar: (acuse) => {
      referencia.invokeMethodAsync(metodo, acuse).catch((error: unknown) => {
        // Si .NET rechaza la llamada (circuito cerrado, método inexistente), queda en la consola.
        console.warn("El acuse no llegó a .NET:", error);
      });
    },
  });
}

export { activar, destruir, render };
