using Microsoft.AspNetCore.SignalR;

namespace MonkyAsiste.UI.Hubs
{
    // REVISA CADA 10 SEGUNDOS Y CIERRA LOS CHATS SIN ACTIVIDAD
    public class ChatWebCierre : BackgroundService
    {
        private readonly IHubContext<ChatWebHub> hub;
        private readonly ChatWebArchivo archivo;
        public ChatWebCierre(IHubContext<ChatWebHub> hub, ChatWebArchivo archivo) { this.hub = hub; this.archivo = archivo; }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var reloj = new PeriodicTimer(TimeSpan.FromSeconds(10));
            while (await reloj.WaitForNextTickAsync(stoppingToken))
            {
                foreach (var id in ChatWebMemoria.vencidos())
                {
                    if (!ChatWebMemoria.cerrar(id)) continue;
                    archivo.cerrar(id);
                    await hub.Clients.Group(id).SendAsync("cerrado", id, stoppingToken);
                    await hub.Clients.Group(ChatWebHub.Asesores).SendAsync("cerrado", id, stoppingToken);
                    await hub.Clients.Group(ChatWebHub.Asesores).SendAsync("lista", ChatWebMemoria.listar(), stoppingToken);
                }
            }
        }
    }
}
