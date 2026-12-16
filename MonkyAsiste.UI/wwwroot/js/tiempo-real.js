// CONEXION SignalR COMPARTIDA POR TODAS LAS PAGINAS (SE CARGA DESDE _Layout)
(function () {
    if (typeof signalR === "undefined") { return; }   // NO CARGO signalr.min.js

    var conexion = new signalR.HubConnectionBuilder()
        .withUrl("/monkyHub")
        .withAutomaticReconnect()
        .build();
    window.monkyConexion = conexion;

    var punto = document.getElementById("indicador-vivo");
    function indicador(conectado) {
        if (!punto) { return; }
        punto.className = "vivo " + (conectado ? "vivo-si" : "vivo-no");
        punto.title = conectado ? "Conectado en tiempo real" : "Sin conexión en tiempo real";
    }

    // TARJETA EMERGENTE (TOAST)
    function mostrarToast(n) {
        var caja = document.getElementById("toast-caja");
        if (!caja) { return; }
        var t = document.createElement("div");
        t.className = "toast";
        var h = document.createElement("strong");
        h.textContent = n.titulo;
        var p = document.createElement("span");
        p.textContent = n.texto;
        t.appendChild(h);
        t.appendChild(p);
        caja.appendChild(t);
        setTimeout(function () { t.remove(); }, 6000);
    }

    // VUELVE A PEDIR LA PAGINA ACTUAL Y CAMBIA SOLO LA ZONA data-tiempo-real (SIN RECARGAR TODO)
    function refrescar(reservaID) {
        var zona = document.querySelector("[data-tiempo-real]");
        if (!zona) { return; }
        var propia = zona.getAttribute("data-reserva");   // EN UN DETALLE SOLO SE REFRESCA SU RESERVA
        if (propia && parseInt(propia) !== reservaID) { return; }
        fetch(location.href, { credentials: "same-origin" })
            .then(function (r) { return r.text(); })
            .then(function (html) {
                var doc = new DOMParser().parseFromString(html, "text/html");
                var nueva = doc.querySelector("[data-tiempo-real]");
                if (nueva) { zona.innerHTML = nueva.innerHTML; }
            })
            .catch(function () { });
    }

    conexion.on("notificacion", function (n) {
        if (n.tipo === "chat") {
            // SI TIENE ESE CHAT ABIERTO, NO HACE FALTA EL AVISO
            if (window.chatReservaID !== n.reservaID) { mostrarToast(n); }
            return;
        }
        mostrarToast(n);
        refrescar(n.reservaID);
    });

    conexion.onreconnecting(function () { indicador(false); });
    conexion.onreconnected(function () { indicador(true); });
    conexion.onclose(function () { indicador(false); });

    // LAS PAGINAS (EJ. EL CHAT) ESPERAN ESTA PROMESA PARA USAR LA CONEXION
    window.monkyListo = conexion.start().then(function () { indicador(true); });
    window.monkyListo.catch(function () { indicador(false); });
})();
