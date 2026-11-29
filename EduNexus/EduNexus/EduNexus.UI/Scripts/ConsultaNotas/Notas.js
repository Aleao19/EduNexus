(function () {
    function iniciar() {
        const formularioEl = document.getElementById('formConsultaNotas');
        const estudiante = document.getElementById('id_estudiante');
        const grado = document.getElementById('id_grado');
        const seccion = document.getElementById('id_seccion');
        const materia = document.getElementById('id_materia');
        const calendario = document.getElementById('id_calendario');
        const fechaDesdeEl = document.getElementById('fecha_desde');
        const fechaHastaEl = document.getElementById('fecha_hasta');

        const formulario = formularioEl instanceof HTMLFormElement ? formularioEl : null;
        const fechaDesde = fechaDesdeEl instanceof HTMLInputElement ? fechaDesdeEl : null;
        const fechaHasta = fechaHastaEl instanceof HTMLInputElement ? fechaHastaEl : null;

        /** @param {Element | null} campo */
        function limpiar(campo) {
            if (campo instanceof HTMLSelectElement) {
                campo.value = '';
            }
        }

        // =====================================
        // VALIDAR RANGO DE FECHAS
        // =====================================

        function validarFechas() {
            if (fechaDesde && fechaHasta &&
                fechaDesde.value && fechaHasta.value &&
                fechaDesde.value > fechaHasta.value) {

                fechaHasta.setCustomValidity('La fecha final no puede ser anterior a la fecha inicial.');
                fechaHasta.reportValidity();
                return false;
            }

            if (fechaHasta) {
                fechaHasta.setCustomValidity('');
            }
            return true;
        }

        if (fechaDesde) { fechaDesde.addEventListener('change', validarFechas); }
        if (fechaHasta) { fechaHasta.addEventListener('change', validarFechas); }

        if (formulario) {
            formulario.addEventListener('submit', function (evento) {
                if (!validarFechas()) {
                    evento.preventDefault();
                }
            });
        }

        function enviarFiltros() {
            if (formulario && validarFechas() && formulario.checkValidity()) {
                formulario.submit();
            }
        }

        // =====================================
        // FILTROS DEPENDIENTES
        // =====================================

        if (estudiante) {
            estudiante.addEventListener('change', function () {
                limpiar(grado);
                limpiar(seccion);
                limpiar(materia);
                limpiar(calendario);
                enviarFiltros();
            });
        }

        if (grado) {
            grado.addEventListener('change', function () {
                limpiar(seccion);
                limpiar(materia);
                enviarFiltros();
            });
        }

        if (seccion) {
            seccion.addEventListener('change', function () {
                limpiar(materia);
                enviarFiltros();
            });
        }

        // =====================================
        // BUSCADOR DEL LISTADO
        // =====================================

        const buscador = document.getElementById('buscarNota');
        const tabla = document.getElementById('tablaCalificaciones');
        const contador = document.getElementById('contadorResultados');
        const mensajeVacio = document.getElementById('sinResultadosBusqueda');

        /** @param {string} texto */
        function normalizarTexto(texto) {
            return texto
                .toLowerCase()
                .normalize('NFD')
                .replace(/[\u0300-\u036f]/g, '');
        }

        if (buscador instanceof HTMLInputElement && tabla) {
            buscador.addEventListener('input', function () {
                const texto = normalizarTexto(buscador.value.trim());
                const filas = tabla.querySelectorAll('tbody tr');
                let visibles = 0;

                filas.forEach(function (fila) {
                    const contenido = normalizarTexto(fila.textContent || '');
                    const coincide = contenido.indexOf(texto) !== -1;

                    fila.classList.toggle('d-none', !coincide);
                    if (coincide) { visibles++; }
                });

                if (contador) {
                    contador.textContent = 'Mostrando ' + visibles + ' de ' + filas.length + ' calificaciones.';
                }

                if (mensajeVacio) {
                    mensajeVacio.classList.toggle('d-none', visibles !== 0);
                }
            });
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', iniciar);
    } else {
        iniciar();
    }
})();