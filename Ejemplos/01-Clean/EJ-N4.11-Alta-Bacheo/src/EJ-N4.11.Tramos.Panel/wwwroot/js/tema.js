// El tema del panel. Claro: <html> sin atributo. Oscuro: <html data-theme="dark">.
// La elección se guarda en el navegador (localStorage) y se aplica antes de pintar:
// por eso este archivo se carga en el <head>, antes de las hojas de estilo, y no es un módulo.
window.tema = (function () {
    var CLAVE = 'tema';

    function aplicar() {
        var guardado = null;
        try { guardado = localStorage.getItem(CLAVE); } catch (e) { /* sin almacenamiento: queda el claro */ }
        if (guardado === 'oscuro') {
            document.documentElement.setAttribute('data-theme', 'dark');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }
    }

    function actual() {
        return document.documentElement.getAttribute('data-theme') === 'dark' ? 'oscuro' : 'claro';
    }

    function alternar() {
        var nuevo = actual() === 'oscuro' ? 'claro' : 'oscuro';
        try { localStorage.setItem(CLAVE, nuevo); } catch (e) { /* se aplica igual, sin recordarlo */ }
        if (nuevo === 'oscuro') {
            document.documentElement.setAttribute('data-theme', 'dark');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }
        return nuevo;
    }

    return { aplicar: aplicar, actual: actual, alternar: alternar };
})();

window.tema.aplicar();

// La navegación mejorada de Blazor actualiza el documento sin recargarlo y puede dejar <html> como lo
// mandó el servidor, sin el atributo. Se vuelve a aplicar después de cada navegación.
document.addEventListener('DOMContentLoaded', function () {
    if (window.Blazor && window.Blazor.addEventListener) {
        window.Blazor.addEventListener('enhancedload', window.tema.aplicar);
    }
});
