// El guion del anfitrión HTML: invoca a main.js igual que el componente Razor, y nada más.
import { montar, render } from "../dist/main.js";

const recibido = document.getElementById("recibido");

// Doble de la referencia .NET: en lugar de llamar a C#, escribe en la página el método y el acuse.
const referenciaDoble = {
  async invokeMethodAsync(metodo, ...args) {
    recibido.textContent += `${metodo} ${JSON.stringify(args)}\n`;
  },
};

const { vista } = await (await fetch("../fixture/viaje.json")).json();
const contenedor = document.getElementById("mapa");
montar(contenedor, referenciaDoble);
render(contenedor, vista);
