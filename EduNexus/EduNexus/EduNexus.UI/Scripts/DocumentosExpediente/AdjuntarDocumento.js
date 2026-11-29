// Evita enviar archivos más grandes que el límite del servidor
// (de lo contrario el servidor rechaza la solicitud completa).
(function () {
    document.addEventListener('DOMContentLoaded', function () {
        const formulario = document.getElementById('formDocumento');
        const archivo = document.getElementById('archivo');

        if (!(formulario instanceof HTMLFormElement) || !(archivo instanceof HTMLInputElement)) {
            return;
        }

        const maximo = parseInt(archivo.getAttribute('data-tamano-maximo') || '0', 10);
        const mensaje = archivo.getAttribute('data-msg-tamano') || 'El documento supera el tamaño máximo permitido.';

        formulario.addEventListener('submit', function (evento) {
            const seleccionados = archivo.files;

            if (maximo > 0 && seleccionados && seleccionados.length > 0 && seleccionados[0].size > maximo) {
                evento.preventDefault();

                const error = document.getElementById('errorArchivo');
                if (error) {
                    error.textContent = mensaje;
                } else {
                    alert(mensaje);
                }
            }
        });
    });
})();