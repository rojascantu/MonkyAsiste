using Microsoft.AspNetCore.SignalR;

namespace MonkyAsiste.UI.Hubs
{
    public class NotificadorTiempoReal
    {
        private readonly IHubContext<MonkyHub> hub;
        public NotificadorTiempoReal(IHubContext<MonkyHub> hub)
        {
            this.hub = hub;
        }

        public void avisar(int reservaID, string titulo, string texto, params string[] grupos)
        {
            try
            {
                foreach (string grupo in grupos)
                {
                    hub.Clients.Group(grupo).SendAsync("notificacion", new
                    {
                        tipo = "reserva",
                        titulo = titulo,
                        texto = texto,
                        reservaID = reservaID
                    }).GetAwaiter().GetResult();
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
