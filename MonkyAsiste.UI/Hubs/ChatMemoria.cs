namespace MonkyAsiste.UI.Hubs
{
    // UN MENSAJE DEL CHAT INTERNO (ASESOR <-> CONDUCTOR) DE UNA RESERVA
    public class MensajeChat
    {
        public int ReservaID { get; set; }
        public int EmpleadoID { get; set; }
        public string Autor { get; set; } = "";
        public string Rol { get; set; } = "";
        public string Texto { get; set; } = "";
        public string Hora { get; set; } = "";
    }

    // HISTORIAL EN MEMORIA (SIN BASE DE DATOS): SE PIERDE AL REINICIAR LA APLICACION.
    // ES SUFICIENTE PARA DEMOSTRAR SignalR; SOLO SE GUARDAN LOS ULTIMOS 50 MENSAJES POR RESERVA
    public static class ChatMemoria
    {
        private static readonly Dictionary<int, List<MensajeChat>> chats = new Dictionary<int, List<MensajeChat>>();
        private static readonly object candado = new object();

        public static void agregar(MensajeChat m)
        {
            lock (candado)
            {
                if (!chats.ContainsKey(m.ReservaID))
                    chats[m.ReservaID] = new List<MensajeChat>();
                chats[m.ReservaID].Add(m);
                if (chats[m.ReservaID].Count > 50)
                    chats[m.ReservaID].RemoveAt(0);
            }
        }

        public static List<MensajeChat> listar(int reservaID)
        {
            lock (candado)
            {
                if (!chats.ContainsKey(reservaID))
                    return new List<MensajeChat>();
                return new List<MensajeChat>(chats[reservaID]);   // COPIA
            }
        }
    }
}
