// CONEXION SignalR COMPARTIDA POR TODAS LAS PAGINAS (SE CARGA DESDE _Layout)
(function () {
    if (typeof signalR === "undefined") { return; }   // NO CARGO signalr.min.js

    var conexion = new signalR.HubConnectionBuilder()
        // WEBSOCKETS DIRECTO: SALTA LA NEGOCIACION (UNA IDA Y VUELTA MENOS). EN AZURE, WEB SOCKETS DEBE ESTAR ACTIVADO
        .withUrl("/monkyHub", { skipNegotiation: true, transport: signalR.HttpTransportType.WebSockets })
        .withAutomaticReconnect()
        .build();
    window.monkyConexion = conexion;

    var punto = document.getElementById("indicador-vivo");
    function indicador(conectado, detalle) {
        if (!punto) { return; }
        punto.className = "vivo " + (conectado ? "vivo-si" : "vivo-no");
        punto.title = conectado ? "Conectado en tiempo real" : "Sin conexión en tiempo real" + (detalle ? ": " + detalle : "");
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

    // ---------- NOTIFICACIONES PERSISTENTES: PUNTOS DEL MENU, CAMPANA Y AVISOS DEL NAVEGADOR ----------
    var usuario = document.body.getAttribute("data-usuario") || "";
    var CLAVE = "monky-notif-" + usuario;
    var tituloBase = document.title;
    var lista = [];            // ULTIMAS NOTIFICACIONES (SE GUARDAN EN EL NAVEGADOR, POR USUARIO)
    var totalPendientes = 0;   // SUMA DE LOS PUNTOS DEL MENU

    try { lista = JSON.parse(localStorage.getItem(CLAVE) || "[]"); } catch (e) { lista = []; }
    function guardar() { try { localStorage.setItem(CLAVE, JSON.stringify(lista.slice(0, 30))); } catch (e) { } }
    function sinLeer() { return lista.filter(function (n) { return !n.leida; }).length; }

    function ponerPunto(el, n) {
        el.textContent = n > 99 ? "99+" : String(n);
        el.hidden = n <= 0;
    }
    function actualizarTitulo() {
        var n = totalPendientes || sinLeer();
        document.title = (n > 0 ? "(" + n + ") " : "") + tituloBase;
    }
    function pintarCampana() {
        var n = document.getElementById("campana-n");
        if (n) { ponerPunto(n, sinLeer()); }
        var caja = document.getElementById("campana-lista");
        if (!caja) { return; }
        caja.textContent = "";
        if (lista.length === 0) {
            var vacio = document.createElement("p");
            vacio.className = "detalle";
            vacio.textContent = "Sin notificaciones.";
            caja.appendChild(vacio);
            return;
        }
        lista.forEach(function (it) {
            var a = document.createElement("a");
            a.className = "campana-item" + (it.leida ? "" : " nueva");
            a.href = it.url || "#";
            var t = document.createElement("strong");
            t.textContent = it.titulo;
            var x = document.createElement("span");
            x.textContent = it.texto;
            var h = document.createElement("small");
            h.textContent = it.hora;
            a.appendChild(t); a.appendChild(x); a.appendChild(h);
            caja.appendChild(a);
        });
    }

    // A DONDE LLEVA CADA NOTIFICACION SEGUN EL ROL
    function destino(n) {
        var rol = (document.querySelector(".rol") || {}).textContent || "";
        if (n.tipo === "chat" && n.reservaID === -1) { return "/ChatWeb"; }
        if (n.reservaID > 0) { return "/" + rol.trim() + "/Detalle/" + n.reservaID; }
        return "#";
    }

    function registrar(n) {
        lista.unshift({
            titulo: n.titulo, texto: n.texto, tipo: n.tipo, leida: false, url: destino(n),
            hora: new Date().toLocaleTimeString("es-PE", { timeZone: "America/Lima", hour: "2-digit", minute: "2-digit" })
        });
        lista = lista.slice(0, 30);
        guardar();
        pintarCampana();
        actualizarTitulo();
        // SI NO ESTA MIRANDO LA PESTAÑA, AVISO DEL NAVEGADOR (SOLO SI EL USUARIO LO ACTIVO)
        if (document.hidden && "Notification" in window && Notification.permission === "granted") {
            try { new Notification(n.titulo, { body: n.texto, tag: "monky-" + (n.reservaID || 0) }); } catch (e) { }
        }
    }

    // PUNTOS DEL MENU: PENDIENTES REALES (RESERVAS POR CONFIRMAR, CHATS SIN RESPONDER, SERVICIOS NUEVOS)
    var espera = null;
    function pedirResumen() {
        clearTimeout(espera);
        espera = setTimeout(function () {
            fetch("/Notificaciones/Resumen", { credentials: "same-origin", cache: "no-store" })
                .then(function (r) { return r.ok ? r.json() : null; })
                .then(function (d) {
                    if (!d) { return; }
                    totalPendientes = (d.chatWeb || 0) + (d.pendientes || 0) + (d.asignados || 0) + (d.perfil || 0);
                    document.querySelectorAll("[data-badge]").forEach(function (el) {
                        var k = el.getAttribute("data-badge");
                        ponerPunto(el, k === "total" ? totalPendientes : (d[k] || 0));
                    });
                    actualizarTitulo();
                })
                .catch(function () { });
        }, 300);
    }

    // CAMPANA
    var campana = document.getElementById("campana"), panel = document.getElementById("campana-panel");
    if (campana && panel) {
        var avisos = document.getElementById("campana-avisos");
        if (avisos && "Notification" in window && Notification.permission === "default") {
            avisos.hidden = false;
            avisos.onclick = function () { Notification.requestPermission().then(function () { avisos.hidden = true; }); };
        }
        campana.onclick = function (e) {
            e.stopPropagation();
            panel.hidden = !panel.hidden;
            if (!panel.hidden) {
                pintarCampana();
                lista.forEach(function (n) { n.leida = true; });   // AL ABRIR, SE MARCAN COMO LEIDAS (QUEDAN RESALTADAS HASTA CERRAR)
                guardar();
                setTimeout(function () { ponerPunto(document.getElementById("campana-n"), 0); actualizarTitulo(); }, 0);
            }
        };
        document.getElementById("campana-limpiar").onclick = function () { lista = []; guardar(); pintarCampana(); actualizarTitulo(); };
        document.addEventListener("click", function (e) { if (!panel.contains(e.target)) { panel.hidden = true; } });
    }
    pintarCampana();
    window.addEventListener("storage", function (e) {   // OTRA PESTAÑA DEL MISMO USUARIO
        if (e.key === CLAVE) { try { lista = JSON.parse(e.newValue || "[]"); } catch (x) { lista = []; } pintarCampana(); actualizarTitulo(); }
    });
    window.addEventListener("focus", pedirResumen);
    setInterval(pedirResumen, 30000);
    pedirResumen();

    conexion.on("notificacion", function (n) {
        if (n.tipo === "chat") {
            // SI TIENE ESE CHAT ABIERTO, NO HACE FALTA EL AVISO
            if (window.chatReservaID !== n.reservaID) { mostrarToast(n); registrar(n); }
            pedirResumen();
            return;
        }
        mostrarToast(n);
        registrar(n);
        pedirResumen();
        refrescar(n.reservaID);
    });

    conexion.onreconnecting(function () { indicador(false); });
    conexion.onreconnected(function () { indicador(true); pedirResumen(); });
    conexion.onclose(function (e) { indicador(false, e && e.message); });

    // LAS PAGINAS (EJ. EL CHAT) ESPERAN ESTA PROMESA PARA USAR LA CONEXION
    window.monkyListo = conexion.start().then(function () { indicador(true); });
    window.monkyListo.catch(function (e) {
        console.error("SignalR /monkyHub:", e);   // PARA DIAGNOSTICAR: F12 > Consola
        indicador(false, e && e.message);
    });
})();
