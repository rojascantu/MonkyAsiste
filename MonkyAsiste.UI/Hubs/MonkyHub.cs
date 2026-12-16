using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Hubs
{
    // HUB DE SignalR: UNA SOLA CONEXION POR PAGINA. USA LA MISMA COOKIE DE SESION (SOLO USUARIOS LOGUEADOS)
    [Authorize]
    public class MonkyHub : Hub
    {
        public const string Operadores = "operadores";                 // ASESORES Y ADMINISTRADORES
        public static string grupoConductor(int empleadoID) { return "conductor-" + empleadoID; }
        private static string grupoChat(int reservaID) { return "chat-" + reservaID; }

        private readonly ReservaModel reservaModel;
        public MonkyHub(ReservaModel reservaModel)
        {
            this.reservaModel = reservaModel;
        }

        // AL CONECTARSE, CADA USUARIO ENTRA AL GRUPO QUE LE CORRESPONDE SEGUN SU ROL
        public override async Task OnConnectedAsync()
        {
            string rol = rolActual();
            if (rol == "Asesor" || rol == "Administrador")
                await Groups.AddToGroupAsync(Context.ConnectionId, Operadores);
            else if (rol == "Conductor")
                await Groups.AddToGroupAsync(Context.ConnectionId, grupoConductor(empleadoActual()));
            await base.OnConnectedAsync();
        }

        // ---------- CHAT INTERNO ----------
        // EL CLIENTE LLAMA A ESTE METODO AL ABRIR EL DETALLE DE UNA RESERVA
        public async Task unirseChat(int reservaID)
        {
            validarChat(reservaID);
            await Groups.AddToGroupAsync(Context.ConnectionId, grupoChat(reservaID));
            await Clients.Caller.SendAsync("historialChat", ChatMemoria.listar(reservaID));
        }

        public async Task enviarMensaje(int reservaID, string texto)
        {
            Reserva r = validarChat(reservaID);

            texto = (texto ?? "").Trim();
            if (texto == "")
                throw new HubException("Escriba un mensaje.");
            if (texto.Length > 300)
                throw new HubException("El mensaje no puede pasar de 300 caracteres.");

            MensajeChat m = new MensajeChat();
            m.ReservaID = reservaID;
            m.EmpleadoID = empleadoActual();
            m.Autor = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "";
            m.Rol = rolActual();
            m.Texto = texto;
            m.Hora = HoraLima.Ahora.ToString("HH:mm");
            ChatMemoria.agregar(m);

            // LO RECIBEN TODOS LOS QUE TIENEN ABIERTO EL CHAT DE ESA RESERVA
            await Clients.Group(grupoChat(reservaID)).SendAsync("mensajeChat", m);

            // AVISO A LA OTRA PARTE POR SI NO TIENE EL CHAT ABIERTO
            string destino = m.Rol == "Conductor" ? Operadores : grupoConductor(r.ConductorID);
            await Clients.Group(destino).SendAsync("notificacion", new
            {
                tipo = "chat",
                titulo = "Mensaje de " + m.Autor + " (reserva N.º " + reservaID + ")",
                texto = texto,
                reservaID = reservaID
            });
        }

        // ---------- METODOS AUXILIARES ----------
        // EL CHAT SOLO EXISTE MIENTRAS EL SERVICIO ESTA Asignada O En curso, Y SOLO PARA EL ASESOR Y EL CONDUCTOR ASIGNADO
        private Reserva validarChat(int reservaID)
        {
            Reserva? r = reservaModel.obtenerPorID(reservaID);
            if (r == null)
                throw new HubException("La reserva no existe.");
            if (r.ConductorID <= 0 || (r.Estado != "Asignada" && r.Estado != "En curso"))
                throw new HubException("El chat solo está disponible con el servicio asignado o en curso.");

            string rol = rolActual();
            if (rol != "Asesor" && rol != "Conductor")
                throw new HubException("Su perfil no puede usar el chat.");
            if (rol == "Conductor" && r.ConductorID != empleadoActual())
                throw new HubException("Este servicio no está asignado a usted.");
            return r;
        }

        private string rolActual()
        {
            return Context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        private int empleadoActual()
        {
            return int.Parse(Context.User!.FindFirst("EmpleadoID")!.Value);
        }
    }
}
