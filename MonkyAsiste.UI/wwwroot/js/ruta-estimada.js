// SUGIERE LA DURACION ESTIMADA DEL SERVICIO A PARTIR DE LAS DIRECCIONES (OpenStreetMap, SIN CLAVE NI COSTO)
//  - Nominatim: convierte la direccion escrita en coordenadas (el asesor elige entre las coincidencias)
//  - OSRM: calcula la ruta en auto entre A y B
(function () {
    var $ = function (id) { return document.getElementById(id); };
    var duracion = $('DuracionEstimadaMin'), origen = $('Origen'), destino = $('Destino');
    if (!duracion || !origen || !destino || !$('rutaCalcular')) { return; }

    var btn = $('rutaCalcular'), resumen = $('rutaResumen'), opciones = $('rutaOpciones');
    var selO = $('rutaSelOrigen'), selD = $('rutaSelDestino');
    var manual = $('rutaManual'), manualCaja = $('rutaManualCaja');

    // AJUSTES DE LA ESTIMACION (LIMA): TRAFICO Y TIEMPO PARA AYUDAR A SUBIR Y BAJAR AL PASAJERO
    var FACTOR_TRAFICO = 1.5, MIN_AYUDA = 20, MIN_TOTAL = 30, MAX_TOTAL = 720;
    var ultimaBusqueda = 0;

    function esperar(ms) { return new Promise(function (r) { setTimeout(r, ms); }); }

    // NOMINATIM PIDE MAXIMO 1 CONSULTA POR SEGUNDO
    async function buscar(texto) {
        var espera = 1100 - (Date.now() - ultimaBusqueda);
        if (espera > 0) { await esperar(espera); }
        ultimaBusqueda = Date.now();
        if (!/lima|callao/i.test(texto)) { texto += ', Lima'; }
        var url = 'https://nominatim.openstreetmap.org/search?format=jsonv2&limit=5&countrycodes=pe&accept-language=es' +
                  '&viewbox=-77.20,-11.70,-76.70,-12.40&q=' + encodeURIComponent(texto);
        var r = await fetch(url);
        if (!r.ok) { throw new Error('geocodificador'); }
        return r.json();
    }

    function llenar(sel, resultados) {
        sel.textContent = '';
        resultados.forEach(function (x) {
            var o = document.createElement('option');
            o.value = x.lat + ',' + x.lon;
            o.textContent = x.display_name.length > 90 ? x.display_name.slice(0, 90) + '…' : x.display_name;
            sel.appendChild(o);
        });
    }

    function permitirManual(mensaje) {
        duracion.readOnly = false;
        manualCaja.hidden = true;
        resumen.textContent = mensaje;
    }

    async function calcularRuta() {
        var a = selO.value.split(','), b = selD.value.split(',');
        var url = 'https://router.project-osrm.org/route/v1/driving/' + a[1] + ',' + a[0] + ';' + b[1] + ',' + b[0] + '?overview=false';
        var r = await fetch(url);
        var j = await r.json();
        if (j.code !== 'Ok' || !j.routes.length) { throw new Error('ruta'); }
        var min = j.routes[0].duration / 60, km = j.routes[0].distance / 1000;
        var conTrafico = min * FACTOR_TRAFICO;
        var total = Math.ceil((conTrafico + MIN_AYUDA) / 5) * 5;
        total = Math.min(MAX_TOTAL, Math.max(MIN_TOTAL, total));

        duracion.value = total;
        duracion.readOnly = true;          // SUGERIDA: SE PUEDE CAMBIAR MARCANDO LA CASILLA
        manual.checked = false;
        manualCaja.hidden = false;
        resumen.textContent = 'Ruta de ' + km.toFixed(1) + ' km: viaje ≈ ' + Math.round(min) + ' min sin tráfico (≈ ' +
            Math.round(conTrafico) + ' min con tráfico) + ' + MIN_AYUDA + ' min de ayuda para subir y bajar = ' + total + ' min sugeridos.';
    }

    async function calcular() {
        var tO = origen.value.trim(), tD = destino.value.trim();
        if (tO.length < 3 || tD.length < 3) {
            resumen.textContent = 'Escriba primero la dirección de origen y la de destino.';
            return;
        }
        btn.disabled = true;
        resumen.textContent = 'Buscando direcciones en el mapa…';
        try {
            var rO = await buscar(tO), rD = await buscar(tD);
            if (!rO.length || !rD.length) {
                opciones.hidden = true;
                permitirManual('No se encontró ' + (!rO.length ? 'el origen' : 'el destino') +
                    '. Agregue el distrito o una referencia (ej. "Av. Arequipa 1200, Lince") o ingrese la duración a mano.');
                return;
            }
            llenar(selO, rO); llenar(selD, rD);
            opciones.hidden = false;
            await calcularRuta();
        } catch (e) {
            opciones.hidden = true;
            permitirManual('No se pudo consultar el mapa en este momento. Ingrese la duración a mano.');
        } finally {
            btn.disabled = false;
        }
    }

    btn.onclick = calcular;
    // SI EL ASESOR ELIGE OTRA COINCIDENCIA, SE RECALCULA
    [selO, selD].forEach(function (s) {
        s.onchange = async function () {
            try { await calcularRuta(); } catch (e) { permitirManual('No se pudo calcular la ruta. Ingrese la duración a mano.'); }
        };
    });
    manual.onchange = function () { duracion.readOnly = !manual.checked; if (manual.checked) { duracion.focus(); } };
    // SI CAMBIA LA DIRECCION, LA SUGERENCIA YA NO APLICA
    [origen, destino].forEach(function (i) {
        i.addEventListener('input', function () {
            if (!opciones.hidden) { resumen.textContent = 'Cambió una dirección: pulse «Calcular con el mapa» para actualizar la duración.'; }
        });
    });
})();
