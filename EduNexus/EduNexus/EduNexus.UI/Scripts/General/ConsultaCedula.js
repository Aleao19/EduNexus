// Al digitar la cédula, completa nombre y apellidos
(function () {
    var cedula = document.getElementById('cedula') || document.getElementById('identificacion');
    var nombre = document.getElementById('nombre');
    var apellido1 = document.getElementById('apellido1');
    var apellido2 = document.getElementById('apellido2');

    if (!cedula || !nombre || !apellido1 || !apellido2) { return; }

    var ayuda = document.createElement('div');
    ayuda.className = 'form-hint';
    cedula.insertAdjacentElement('afterend', ayuda);

    var consultada = '';
    var autocompletado = false;

    function capitalizar(texto) {
        return (texto || '').trim().toLocaleLowerCase('es-CR')
            .replace(/(^|\s|-)(\S)/g, function (t, antes, letra) {
                return antes + letra.toLocaleUpperCase('es-CR');
            });
    }

    function llenar(n, a1, a2) {
        nombre.value = capitalizar(n);
        apellido1.value = capitalizar(a1);
        apellido2.value = capitalizar(a2);
    }

    // Separa los datos; si solo viene el nombre completo, toma las dos últimas palabras como apellidos
    function separar(datos) {
        var p = (datos.results && datos.results[0]) || {};

        if (p.firstname && p.lastname1) {
            return [p.firstname, p.lastname1, p.lastname2];
        }

        var partes = (datos.nombre || p.fullname || '').trim().split(/\s+/);
        if (partes.length < 3) { return [partes[0], partes[1], '']; }

        var ultimo = partes.pop();
        var penultimo = partes.pop();
        return [partes.join(' '), penultimo, ultimo];
    }

    cedula.addEventListener('input', function () {
        var numero = cedula.value.replace(/\D/g, '');

        if (numero.length !== 9) {
            consultada = '';
            ayuda.textContent = '';
            if (autocompletado) {
                llenar('', '', '');
                autocompletado = false;
            }
            return;
        }

        if (numero === consultada) { return; }
        consultada = numero;
        ayuda.textContent = 'Consultando cédula...';

        fetch('https://apis.gometa.org/cedulas/' + numero)
            .then(function (respuesta) {
                if (!respuesta.ok) { throw new Error('HTTP ' + respuesta.status); }
                return respuesta.json();
            })
            .then(function (datos) {
                if (numero !== consultada) { return; } // la cédula cambió mientras se consultaba

                if (!(datos.resultcount >= 1)) {
                    ayuda.textContent = 'No se encontró la cédula. Digite los datos manualmente.';
                    return;
                }

                var d = separar(datos);
                llenar(d[0], d[1], d[2]);
                autocompletado = true;
                ayuda.textContent = '';
            })
            .catch(function () {
                if (numero !== consultada) { return; }
                consultada = '';
                ayuda.textContent = 'No se pudo consultar la cédula. Digite los datos manualmente.';
            });
    });
})();
