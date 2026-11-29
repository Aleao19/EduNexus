// Vista previa del archivo de instrucciones antes de crear la asignación
(function () {
    const campo = document.getElementById('instrucciones');
    if (!(campo instanceof HTMLInputElement)) { return; }

    const zona = document.getElementById('zonaArchivo');
    const pdf = document.getElementById('previaPdf');
    const imagen = document.getElementById('previaImagen');
    const otro = document.getElementById('previaOtro');
    const nombre = document.getElementById('nombreArchivo');
    const quitar = document.getElementById('quitarArchivo');
    const error = document.getElementById('errorArchivo');
    let url = '';

    function mostrar() {
        const archivo = campo.files && campo.files[0];
        const maximo = Number(campo.getAttribute('data-max-mb'));

        error.textContent = '';
        if (url) { URL.revokeObjectURL(url); url = ''; }

        [pdf, imagen, otro, quitar].forEach(function (e) { e.classList.add('d-none'); });
        pdf.removeAttribute('src');
        imagen.removeAttribute('src');
        nombre.textContent = '';
        zona.classList.remove('d-none');
        zona.classList.add('d-flex');

        if (!archivo) { return; }

        const extension = archivo.name.split('.').pop().toLowerCase();

        if (campo.accept.split(',').indexOf('.' + extension) === -1) {
            error.textContent = 'Formato no permitido.';
            campo.value = '';
            return;
        }

        if (archivo.size > maximo * 1024 * 1024) {
            error.textContent = 'El archivo supera el tamaño máximo de ' + maximo + ' MB.';
            campo.value = '';
            return;
        }

        zona.classList.remove('d-flex');
        zona.classList.add('d-none');
        quitar.classList.remove('d-none');
        nombre.textContent = archivo.name;

        if (extension === 'pdf') {
            url = URL.createObjectURL(archivo);
            pdf.src = url + '#toolbar=0&navpanes=0&view=FitH';
            pdf.classList.remove('d-none');
        } else if (extension === 'png' || extension === 'jpg' || extension === 'jpeg') {
            url = URL.createObjectURL(archivo);
            imagen.src = url;
            imagen.classList.remove('d-none');
        } else {
            otro.classList.remove('d-none');
        }
    }

    campo.addEventListener('change', mostrar);
    quitar.addEventListener('click', function () {
        campo.value = '';
        mostrar();
    });
})();
