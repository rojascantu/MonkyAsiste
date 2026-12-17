// Cierra la sesión si nadie usa la app por un tiempo (así otra persona no puede usar la cuenta)
(function () {
    var MINUTOS = 10;                       // cambiar aquí el tiempo de espera
    var CLAVE = "monky-actividad";          // se comparte entre pestañas
    var memoria = Date.now();
    var ultimoAviso = 0;
    var saliendo = false;

    function leer() {
        try { return Number(localStorage.getItem(CLAVE)) || memoria; } catch (e) { return memoria; }
    }
    function guardar() {
        memoria = Date.now();
        try { localStorage.setItem(CLAVE, memoria); } catch (e) { }
    }

    // Si pasó el tiempo, se envía el formulario de "Cerrar sesión"
    function revisar() {
        if (saliendo || Date.now() - leer() < MINUTOS * 60000) { return false; }
        var form = document.getElementById("form-salir");
        if (!form) { return false; }
        saliendo = true;
        var motivo = document.createElement("input");
        motivo.type = "hidden";
        motivo.name = "motivo";
        motivo.value = "inactividad";
        form.appendChild(motivo);
        form.submit();
        return true;
    }

    // Cada vez que la persona mueve el mouse, escribe o toca la pantalla
    function actividad() {
        if (saliendo || revisar()) { return; }
        guardar();
        // Como máximo una vez por minuto se le avisa al servidor que seguimos aquí
        if (Date.now() - ultimoAviso > 60000) {
            ultimoAviso = Date.now();
            fetch("/Notificaciones/Activo", { credentials: "same-origin", cache: "no-store" }).catch(function () { });
        }
    }

    ["mousedown", "mousemove", "keydown", "scroll", "touchstart"].forEach(function (evento) {
        document.addEventListener(evento, actividad, { passive: true, capture: true });
    });
    document.addEventListener("visibilitychange", revisar);
    setInterval(revisar, 10000);

    // Al abrir la página: primero se revisa si la sesión quedó abandonada
    var hayRegistro = false;
    try { hayRegistro = localStorage.getItem(CLAVE) !== null; } catch (e) { }
    if (!hayRegistro || !revisar()) { actividad(); }
})();
