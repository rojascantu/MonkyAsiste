namespace MonkyAsiste.UI.Hubs
{
    public record MensajeWeb(string Autor, bool EsAsesor, string Texto, string Hora);

    public class ConversacionWeb
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public bool Cerrada { get; set; }
        public DateTime Actividad { get; set; } = DateTime.UtcNow;
        public List<MensajeWeb> Mensajes { get; set; } = new();
    }

    // CHATS DE LA WEB EN MEMORIA: SE PIERDEN AL REINICIAR LA APP
    public static class ChatWebMemoria
    {
        // MINUTOS SIN MENSAJES PARA CERRAR EL CHAT AUTOMATICAMENTE
        public static readonly TimeSpan Limite = TimeSpan.FromMinutes(10);

        private static readonly object candado = new();
        private static readonly Dictionary<string, ConversacionWeb> chats = new();

        public static string crear(string nombre)
        {
            lock (candado)
            {
                // SE BORRAN LOS INACTIVOS (2 HORAS) Y, SI HAY 100, EL MAS ANTIGUO
                foreach (var c in chats.Values.Where(c => c.Actividad < DateTime.UtcNow.AddHours(-2)).ToList())
                    chats.Remove(c.Id);
                if (chats.Count >= 100)
                    chats.Remove(chats.Values.OrderByDescending(c => c.Cerrada).ThenBy(c => c.Actividad).First().Id);

                string id = Guid.NewGuid().ToString("N");
                chats[id] = new ConversacionWeb { Id = id, Nombre = nombre };
                return id;
            }
        }

        // DEVUELVE UNA COPIA (O null SI NO EXISTE)
        public static ConversacionWeb? obtener(string id)
        {
            lock (candado)
            {
                if (!chats.TryGetValue(id ?? "", out var c)) return null;
                return new ConversacionWeb { Id = c.Id, Nombre = c.Nombre, Actividad = c.Actividad, Cerrada = c.Cerrada, Mensajes = c.Mensajes.ToList() };
            }
        }

        public static void agregar(string id, MensajeWeb m)
        {
            lock (candado)
            {
                if (!chats.TryGetValue(id, out var c) || c.Cerrada) return;
                c.Mensajes.Add(m);
                if (c.Mensajes.Count > 100) c.Mensajes.RemoveAt(0);
                c.Actividad = DateTime.UtcNow;
            }
        }

        // DEVUELVE true SOLO SI EL CHAT ESTABA ABIERTO
        public static bool cerrar(string id)
        {
            lock (candado)
            {
                if (!chats.TryGetValue(id ?? "", out var c) || c.Cerrada) return false;
                c.Cerrada = true;
                return true;
            }
        }

        public static void eliminar(string id)
        {
            lock (candado)
            {
                if (chats.TryGetValue(id ?? "", out var c) && c.Cerrada) chats.Remove(c.Id);
            }
        }

        public static List<string> vencidos()
        {
            lock (candado)
            {
                return chats.Values.Where(c => !c.Cerrada && DateTime.UtcNow - c.Actividad >= Limite)
                    .Select(c => c.Id).ToList();
            }
        }

        // CHATS ABIERTOS CUYO ULTIMO MENSAJE ES DEL VISITANTE (ESPERAN RESPUESTA DEL ASESOR)
        public static int sinResponder()
        {
            lock (candado)
            {
                return chats.Values.Count(c => !c.Cerrada && c.Mensajes.Count > 0 && !c.Mensajes[^1].EsAsesor);
            }
        }

        public static int segundosRestantes(ConversacionWeb c) =>
            Math.Max(0, (int)(c.Actividad + Limite - DateTime.UtcNow).TotalSeconds);

        public static object listar()
        {
            lock (candado)
            {
                return chats.Values.OrderByDescending(c => c.Actividad)
                    .Select(c => new { id = c.Id, nombre = c.Nombre, ultimo = c.Mensajes.Count > 0 ? c.Mensajes[^1].Texto : "Sin mensajes", cerrada = c.Cerrada }).ToList();
            }
        }
    }
}
