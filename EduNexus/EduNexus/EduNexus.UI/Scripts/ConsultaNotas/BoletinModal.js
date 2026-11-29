(function () {
    const modalEl = document.getElementById('modalBoletin');
    if (!modalEl) { return; }

    const formEl = document.getElementById('formBoletin');
    const seccionEl = document.getElementById('seccionBoletin');
    const estudianteEl = document.getElementById('estudianteBoletin');
    const ayuda = document.getElementById('ayudaBoletin');
    const calendarioEl = document.getElementById('calendarioBoletin');

    const form = formEl instanceof HTMLFormElement ? formEl : null;
    const seccion = seccionEl instanceof HTMLSelectElement ? seccionEl : null;
    const estudiante = estudianteEl instanceof HTMLSelectElement ? estudianteEl : null;
    const calendario = calendarioEl instanceof HTMLInputElement ? calendarioEl : null;

    const urlEstudiantes = modalEl.getAttribute('data-url-estudiantes') || '';
    let totalEstudiantes = 0;

    /**
     * @param {HTMLSelectElement} select
     * @param {string} valor
     * @param {string} texto
     */
    function agregarOpcion(select, valor, texto) {
        const opcion = document.createElement('option');
        opcion.value = valor;
        opcion.textContent = texto;
        select.appendChild(opcion);
    }

    /**
     * @param {string} texto
     * @param {boolean} [esError]
     */
    function mostrarAyuda(texto, esError) {
        if (!ayuda) { return; }
        ayuda.textContent = texto;
        ayuda.classList.toggle('text-danger', !!esError);
    }

    // Texto según lo elegido: toda la sección o un estudiante
    function actualizarAyuda() {
        if (!seccion || !estudiante) { return; }

        if (!seccion.value) {
            mostrarAyuda('Seleccione una sección para ver sus estudiantes.');
        } else if (estudiante.value === '') {
            mostrarAyuda('Se generarán los boletines de todos los estudiantes de la sección (' + totalEstudiantes + '). Para uno solo, elija un estudiante.');
        } else {
            mostrarAyuda('Se generará el boletín del estudiante seleccionado.');
        }
    }

    // Al elegir una sección se cargan sus estudiantes
    function cargarEstudiantes() {
        if (!seccion || !estudiante) { return; }

        estudiante.innerHTML = '';
        agregarOpcion(estudiante, '', 'Toda la sección');
        totalEstudiantes = 0;
        estudiante.disabled = true;

        if (!seccion.value) {
            actualizarAyuda();
            return;
        }

        mostrarAyuda('Cargando estudiantes...');

        fetch(urlEstudiantes + '?seccion=' + encodeURIComponent(seccion.value), {
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        })
            .then(function (respuesta) {
                if (!respuesta.ok) { throw new Error('Respuesta ' + respuesta.status); }
                return respuesta.json();
            })
            .then(function (lista) {
                /** @type {{ id: string, nombre: string }[]} */
                const datos = lista;

                datos.forEach(function (e) { agregarOpcion(estudiante, e.id, e.nombre); });
                totalEstudiantes = datos.length;
                estudiante.disabled = false;
                actualizarAyuda();
            })
            .catch(function () {
                estudiante.disabled = false;
                mostrarAyuda('No se pudieron cargar los estudiantes. Cierre la ventana e intente de nuevo.', true);
            });
    }

    modalEl.addEventListener('show.bs.modal', function () {
        // El año lectivo elegido en los filtros de la página
        const filtroAnio = document.getElementById('id_calendario');
        if (calendario) {
            calendario.value = filtroAnio instanceof HTMLSelectElement ? filtroAnio.value : '';
        }
    });

    if (seccion && estudiante) {
        seccion.addEventListener('change', cargarEstudiantes);
        estudiante.addEventListener('change', actualizarAyuda);
    }

    // El archivo se descarga sin salir de la página; la ventana se cierra sola
    if (form) {
        form.addEventListener('submit', function () {
            setTimeout(function () {
                const cerrar = modalEl.querySelector('[data-bs-dismiss="modal"]');
                if (cerrar instanceof HTMLElement) { cerrar.click(); }
            }, 400);
        });
    }
})();