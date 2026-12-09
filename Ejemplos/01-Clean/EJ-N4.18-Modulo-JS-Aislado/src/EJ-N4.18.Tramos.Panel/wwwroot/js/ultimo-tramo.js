// Módulo JavaScript aislado: lo importa una sola página (UltimoTramo.razor) y nadie más lo ve.
// Sus funciones no quedan en window: sólo las alcanza quien tenga la referencia que devuelve el import.
// Guarda en el navegador (localStorage) el último tramo que la persona consultó; el dato no viaja al servidor.

export function leer(clave) {
  return localStorage.getItem(clave); // null si todavía no se guardó nada
}

export function guardar(clave, codigo) {
  localStorage.setItem(clave, codigo);
}

export function olvidar(clave) {
  localStorage.removeItem(clave);
}
