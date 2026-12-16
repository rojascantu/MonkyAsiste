using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Hubs
{
    // HUB PUBLICO: EL VISITANTE ENTRA SIN SESION. LOS METODOS DEL ASESOR EXIGEN ROL
    public class ChatWebHub : Hub
    {
        public const string Asesores = "asesores-web";
        private const string Roles = "Asesor,Administrador";
        private readonly IHubContext<MonkyHub> interno;
        private readonly ChatWebArchivo archivo;   // HISTORIAL EN LA BD
        public ChatWebHub(IHubContext<MonkyHub> interno, ChatWebArchivo archivo) { this.interno = interno; this.archivo = archivo; }

        // ---------- VISITANTE ----------
        public async Task<string> Iniciar(string nombre)
        {
            nombre = limpiar(nombre, 60);
            if (nombre.Count(char.IsLetter) < 2)
                throw new HubException("Escriba su nombre.");
            // UNA CONEXION NO PUEDE TENER DOS CHATS ABIERTOS NI CAMBIAR DE NOMBRE
            var anterior = ChatWebMemoria.obtener(Context.Items["chat"] as string ?? "");
            if (anterior != null && !anterior.Cerrada)
                throw new HubException("Ya tiene un chat abierto.");
            if (anterior != null)
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, anterior.Id);

            string id = ChatWebMemoria.crear(nombre);
            archivo.crear(id, nombre);
            await Groups.AddToGroupAsync(Context.ConnectionId, id);
            Context.Items["chat"] = id;
            await Clients.Group(Asesores).SendAsync("lista", ChatWebMemoria.listar());
            return id;
        }

        public async Task<object?> Reanudar(string id)
        {
            var c = ChatWebMemoria.obtener(id);
            if (c == null) return null;
            await Groups.AddToGroupAsync(Context.ConnectionId, c.Id);
            Context.Items["chat"] = c.Id;
            return new { nombre = c.Nombre, cerrada = c.Cerrada, restante = ChatWebMemoria.segundosRestantes(c), mensajes = c.Mensajes };
        }

        public Task Cerrar() => cerrarChat(Context.Items["chat"] as string ?? "");

        public async Task Enviar(string texto)
        {
            var c = ChatWebMemoria.obtener(Context.Items["chat"] as string ?? "")
                    ?? throw new HubException("El chat expiró. Recargue la página.");
            if (c.Cerrada) throw new HubException("El chat está cerrado.");
            if (Context.Items["ultimo"] is DateTime t && DateTime.UtcNow - t < TimeSpan.FromSeconds(1))
                throw new HubException("Espere un momento antes de enviar otro mensaje.");
            Context.Items["ultimo"] = DateTime.UtcNow;

            var m = await publicar(c.Id, c.Nombre, false, texto);
            await interno.Clients.Group(MonkyHub.Operadores).SendAsync("notificacion",
                new { tipo = "chat", titulo = "Chat web: " + c.Nombre, texto = m.Texto, reservaID = -1 });
        }

        // ---------- ASESOR ----------
        [Authorize(Roles = Roles)]
        public async Task<object> Entrar()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, Asesores);
            return ChatWebMemoria.listar();
        }

        [Authorize(Roles = Roles)]
        public List<MensajeWeb> Abrir(string id) => ChatWebMemoria.obtener(id)?.Mensajes ?? new();

        [Authorize(Roles = Roles)]
        public Task CerrarComoAsesor(string id) => cerrarChat(id);

        [Authorize(Roles = Roles)]
        public async Task Eliminar(string id)
        {
            ChatWebMemoria.eliminar(id);
            await Clients.Group(Asesores).SendAsync("lista", ChatWebMemoria.listar());
        }

        [Authorize(Roles = Roles)]
        public async Task Responder(string id, string texto)
        {
            if (ChatWebMemoria.obtener(id) is not { Cerrada: false }) throw new HubException("El chat está cerrado.");
            await publicar(id, Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Asesor", true, texto);
        }

        // ---------- AUXILIARES ----------
        private async Task cerrarChat(string id)
        {
            if (!ChatWebMemoria.cerrar(id)) return;
            archivo.cerrar(id);
            await Clients.Group(id).SendAsync("cerrado", id);
            await Clients.Group(Asesores).SendAsync("cerrado", id);
            await Clients.Group(Asesores).SendAsync("lista", ChatWebMemoria.listar());
        }

        private async Task<MensajeWeb> publicar(string id, string autor, bool esAsesor, string texto)
        {
            var m = new MensajeWeb(autor, esAsesor, limpiar(texto, 300), HoraLima.Ahora.ToString("HH:mm"));
            ChatWebMemoria.agregar(id, m);
            archivo.mensaje(id, m.Autor, m.EsAsesor, m.Texto);
            await Clients.Group(id).SendAsync("mensaje", id, m);
            await Clients.Group(Asesores).SendAsync("mensaje", id, m);
            await Clients.Group(Asesores).SendAsync("lista", ChatWebMemoria.listar());
            return m;
        }

        private static string limpiar(string? texto, int maximo)
        {
            texto = (texto ?? "").Trim();
            if (texto == "") throw new HubException("Complete el campo.");
            return texto.Length > maximo ? texto[..maximo] : texto;
        }
    }
}
