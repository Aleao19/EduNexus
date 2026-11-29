(function () {
    function iniciar() {
        const combo = document.getElementById('idUsuario');
        const aviso = document.getElementById('seccionSugerida');
        if (!(combo instanceof HTMLSelectElement) || !aviso) { return; }

        function actualizar() {
            const op = combo.options[combo.selectedIndex];
            aviso.textContent = '';

            if (!op || !op.value) {
                aviso.classList.add('d-none');
                return;
            }

            const sugerida = op.getAttribute('data-sugerida');
            const motivo = op.getAttribute('data-motivo') || '';

            if (!sugerida) {
                aviso.textContent = 'Sin sección sugerida: no hay secciones del grado con cupo.';
            } else {
                aviso.appendChild(document.createTextNode('Sección sugerida: '));

                const fuerte = document.createElement('strong');
                fuerte.textContent = sugerida;
                aviso.appendChild(fuerte);

                aviso.appendChild(document.createTextNode(' (' + motivo + ').'));

                if (op.getAttribute('data-actual') === '1') {
                    aviso.appendChild(document.createTextNode(' Es esta sección.'));
                } else {
                    aviso.appendChild(document.createTextNode(' Puede asignarlo aquí de todos modos o '));

                    const enlace = document.createElement('a');
                    enlace.href = op.getAttribute('data-url') || '#';
                    enlace.textContent = 'ir a la sección sugerida';
                    aviso.appendChild(enlace);

                    aviso.appendChild(document.createTextNode('.'));
                }
            }

            aviso.classList.remove('d-none');
        }

        combo.addEventListener('change', actualizar);
        actualizar();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', iniciar);
    } else {
        iniciar();
    }
})();