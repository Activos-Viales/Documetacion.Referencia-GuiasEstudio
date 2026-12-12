// Módulo JavaScript aislado: lo importa la página UltimoTramo.razor.
// Sus funciones no quedan en window: las usa quien importa el módulo, con la referencia que devuelve el import.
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
