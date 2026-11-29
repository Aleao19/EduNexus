(function () {
    function iniciar() {
        const formularios = document.querySelectorAll('form.needs-validation');

        formularios.forEach(function (formulario) {
            if (!(formulario instanceof HTMLFormElement)) { return; }

            formulario.addEventListener('submit', function (evento) {
                if (!formulario.checkValidity()) {
                    evento.preventDefault();
                    evento.stopPropagation();
                }
                formulario.classList.add('was-validated');
            }, false);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', iniciar);
    } else {
        iniciar();
    }
})();