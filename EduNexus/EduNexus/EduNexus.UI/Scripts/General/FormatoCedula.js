(function () {
    function iniciar() {
        const campos = document.querySelectorAll('input[data-formato-cedula]');

        campos.forEach(function (campo) {
            if (!(campo instanceof HTMLInputElement)) { return; }

            campo.addEventListener('input', function () {
                const d = campo.value.replace(/\D/g, '').substring(0, 9);
                let f = d.substring(0, 1);
                if (d.length > 1) { f += '-' + d.substring(1, 5); }
                if (d.length > 5) { f += '-' + d.substring(5, 9); }
                campo.value = f;
            });
        });
        document.querySelectorAll('input[data-formato-telefono]').forEach(function (campo) {
            if (!(campo instanceof HTMLInputElement)) { return; }

            campo.addEventListener('input', function () {
                const d = campo.value.replace(/\D/g, '').substring(0, 8);
                campo.value = d.length > 4 ? d.substring(0, 4) + '-' + d.substring(4) : d;
            });
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', iniciar);
    } else {
        iniciar();
    }
})();