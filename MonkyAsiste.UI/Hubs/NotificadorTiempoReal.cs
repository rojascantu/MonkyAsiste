using Microsoft.AspNetCore.SignalR;

namespace MonkyAsiste.UI.Hubs
{
    // LOS CONTROLADORES USAN ESTA CLASE PARA AVISAR A LOS PANELES ABIERTOS (SERVIDOR -> NAVEGADORES)
    public class NotificadorTiempoReal
    {
        private readonly IHubContext<MonkyHub> hub;
        public NotificadorTiempoReal(IHubContext<MonkyHub> hub)
        {
            this.hub = hub;
        }

        // ENVIA EL EVENTO "notificacion" A CADA GRUPO. SI FALLA, NO SE ROMPE LA OPERACION PRINCIPAL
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
                // LA NOTIFICACION ES UN EXTRA: SE IGNORA EL ERROR
            }
        }
    }
}
