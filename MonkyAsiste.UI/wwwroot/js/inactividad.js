(function () {
    // Si nadie usa la app durante estos minutos, se cierra la sesión
    var MINUTOS = 10;
    var CLAVE = "monky-actividad";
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

    function actividad() {
        if (saliendo || revisar()) { return; }
        guardar();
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

    var hayRegistro = false;
    try { hayRegistro = localStorage.getItem(CLAVE) !== null; } catch (e) { }
    if (!hayRegistro || !revisar()) { actividad(); }
})();
