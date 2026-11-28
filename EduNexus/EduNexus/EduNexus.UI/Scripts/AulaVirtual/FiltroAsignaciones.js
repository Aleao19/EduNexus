(function () {
    var grupo = document.getElementById('filtrosAsignaciones');
    var buscador = document.getElementById('buscarAsignacion');
    var sinResultados = document.getElementById('sinResultadosAsignaciones');
    var tarjetas = document.querySelectorAll('.tarjeta-asignacion');

    if (!tarjetas.length) { return; }

    var filtroEstado = 'todas';

    function aplicarFiltros() {
        var texto = buscador ? (buscador.value || '').trim().toLowerCase() : '';
        var visibles = 0;

        tarjetas.forEach(function (tarjeta) {
            var estado = (tarjeta.getAttribute('data-estado') || '').toLowerCase();
            var nombre = (tarjeta.getAttribute('data-nombre') || '').toLowerCase();
            var descripcion = (tarjeta.getAttribute('data-descripcion') || '').toLowerCase();

            var coincideEstado = filtroEstado === 'todas' || estado.indexOf(filtroEstado) === 0;
            var coincideTexto = texto === '' || nombre.indexOf(texto) !== -1 || descripcion.indexOf(texto) !== -1;

            var mostrar = coincideEstado && coincideTexto;
            tarjeta.classList.toggle('d-none', !mostrar);
            if (mostrar) { visibles++; }
        });

        if (sinResultados) {
            sinResultados.classList.toggle('d-none', visibles > 0);
        }
    }

    if (grupo) {
        grupo.querySelectorAll('button[data-filtro]').forEach(function (boton) {
            boton.addEventListener('click', function () {
                filtroEstado = boton.getAttribute('data-filtro') || 'todas';

                grupo.querySelectorAll('button').forEach(function (b) {
                    b.classList.remove('active');
                });
                boton.classList.add('active');

                aplicarFiltros();
            });
        });
    }

    if (buscador) {
        buscador.addEventListener('input', aplicarFiltros);
        buscador.addEventListener('search', aplicarFiltros);
    }
})();