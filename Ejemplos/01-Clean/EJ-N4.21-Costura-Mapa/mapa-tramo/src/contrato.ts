// El contrato del lado de TypeScript. Su hermano es Contrato.cs, en la biblioteca Razor (Tramos.Mapa).
// Ninguno importa al otro ni se genera del otro: si uno cambia, el otro cambia en el mismo commit.
// Ningún compilador compara los dos lados: los comparan, al correr, la batería (npm test) y la prueba del viaje (dotnet test).

/** La versión del contrato. Viaja en la vista y en el acuse, y cada lado la compara con la suya. */
export const VERSION_DEL_CONTRATO = 1;

export interface PuntoDto {
  latitud: number;
  longitud: number;
}

/** Un tramo, dibujado como una línea y sin fondo. `codigo` llega null si el tramo vino incompleto. */
export interface TramoEnMapaDto {
  id: string;
  codigo: string | null;
  puntos: PuntoDto[];
}

/** Lo que .NET manda para dibujar: la vista entera, cada vez. */
export interface VistaDto {
  version: number;
  tramos: TramoEnMapaDto[];
}

/** Lo que vuelve a .NET cuando la persona toca un tramo. */
export interface AcuseDeActivacion {
  tipo: "tramo-activado";
  version: number;
  id: string;
  codigo: string | null; // null también si la vista no traía ese tramo
  momento: string; // ISO 8601, con la hora del navegador
}

export interface OpcionesDeMontaje {
  alActivar?: (acuse: AcuseDeActivacion) => void;
}
