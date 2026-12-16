// CHAT INTERNO ASESOR <-> CONDUCTOR (USA LA CONEXION DE tiempo-real.js)
document.addEventListener("DOMContentLoaded", function () {
    var caja = document.getElementById("chat");
    if (!caja || !window.monkyListo) { return; }

    var reservaID = parseInt(caja.getAttribute("data-reserva"));
    var yo = caja.getAttribute("data-yo");
    var lista = document.getElementById("chat-mensajes");
    var texto = document.getElementById("chat-texto");
    var boton = document.getElementById("chat-enviar");
    var aviso = document.getElementById("chat-aviso");
    var c = window.monkyConexion;
    window.chatReservaID = reservaID;

    function pintar(m) {
        var d = document.createElement("div");
        d.className = "msg" + (String(m.empleadoID) === yo ? " msg-propio" : "");
        var a = document.createElement("small");
        a.textContent = m.autor + " (" + m.rol + ") · " + m.hora;   // textContent: EVITA INYECTAR HTML
        var t = document.createElement("span");
        t.textContent = m.texto;
        d.appendChild(a);
        d.appendChild(t);
        lista.appendChild(d);
        lista.scrollTop = lista.scrollHeight;
    }

    function error(e) {
        aviso.textContent = (e && e.message) ? e.message.replace(/^.*HubException: /, "") : "Error en el chat.";
    }

    function unirse() {
        c.invoke("unirseChat", reservaID).catch(error);
    }

    c.on("historialChat", function (mensajes) {
        lista.innerHTML = "";
        mensajes.forEach(pintar);
    });
    c.on("mensajeChat", function (m) {
        if (m.reservaID === reservaID) { pintar(m); }
    });
    c.onreconnected(unirse);

    function enviar() {
        var t = texto.value.trim();
        if (t === "") { return; }
        aviso.textContent = "";
        c.invoke("enviarMensaje", reservaID, t).then(function () { texto.value = ""; }).catch(error);
    }
    boton.addEventListener("click", enviar);
    texto.addEventListener("keydown", function (e) {
        if (e.key === "Enter") { e.preventDefault(); enviar(); }
    });

    window.monkyListo.then(unirse).catch(function () { aviso.textContent = "Sin conexión en tiempo real."; });
});
