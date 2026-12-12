// Lo único que la consola necesita del navegador: Enter envía y Shift+Enter hace otra línea, sin cortar una
// composición de caracteres en curso; saber si la superficie es la pantalla completa (hasta 560 px); y ponerse
// debajo de la barra del producto, con el alto que tiene de verdad.
export function montarCompositor(campo, enviar) {
    campo.addEventListener('keydown', e => {
        if (e.key === 'Enter' && !e.shiftKey && !e.isComposing) {
            e.preventDefault();
            enviar.click();
        }
    });
}

export function esPantallaCompleta() {
    return window.matchMedia('(max-width: 560px)').matches;
}

// La consola se pone debajo de la barra: --consola-tope es el borde de abajo de la barra, medido, y se vuelve a
// medir cada vez que la barra cambia de tamaño. Un número escrito a mano no sirve: la barra mide distinto según
// la letra, el ancho y el tema.
export function seguirBarra(raiz, selector) {
    const barra = document.querySelector(selector);
    if (!barra) return;
    const poner = () => raiz.style.setProperty('--consola-tope', `${Math.ceil(barra.getBoundingClientRect().bottom)}px`);
    poner();
    new ResizeObserver(poner).observe(barra);
}
