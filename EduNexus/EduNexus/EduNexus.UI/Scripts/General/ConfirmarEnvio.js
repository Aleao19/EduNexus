(function () {
    document.addEventListener('submit', function (evento) {
        const formulario = evento.target;
        if (!(formulario instanceof HTMLFormElement)) { return; }
        if (!formulario.hasAttribute('data-confirmar')) { return; }

        const mensaje = formulario.getAttribute('data-confirmar') || '¿Desea continuar?';
        if (!window.confirm(mensaje)) {
            evento.preventDefault();
        }
    });
})();