using Microsoft.Data.SqlClient;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.UI.Hubs
{
    public record ChatArchivado(string Id, string Nombre, DateTime Inicio, DateTime? Cierre, bool Cerrado, int Mensajes);
    public record MensajeArchivado(string Autor, bool EsAsesor, string Texto, DateTime Fecha);
    public class ChatHistorialVM
    {
        public List<ChatArchivado> Chats { get; set; } = new();
        public bool VerHistorial { get; set; }   // PESTAÑA SELECCIONADA
        public string? Id { get; set; }
        public List<MensajeArchivado> Mensajes { get; set; } = new();
    }

    // GUARDA EL HISTORIAL DEL CHAT WEB EN LA BD (ADEMAS DE LA MEMORIA). SI LA BD FALLA, EL CHAT SIGUE FUNCIONANDO
    public class ChatWebArchivo
    {
        private readonly IConfiguration config;
        private readonly ILogger<ChatWebArchivo> log;
        public ChatWebArchivo(IConfiguration config, ILogger<ChatWebArchivo> log) { this.config = config; this.log = log; }

        // ---------- ESCRITURA (EN SEGUNDO PLANO, NO RETRASA EL CHAT) ----------
        public void crear(string id, string nombre) =>
            guardar("SP_ChatWeb_Crear", c => { c.Parameters.AddWithValue("@ChatID", id); c.Parameters.AddWithValue("@Nombre", nombre); });

        public void mensaje(string id, string autor, bool esAsesor, string texto) =>
            guardar("SP_ChatWeb_Mensaje", c =>
            {
                c.Parameters.AddWithValue("@ChatID", id);
                c.Parameters.AddWithValue("@Autor", autor);
                c.Parameters.AddWithValue("@EsAsesor", esAsesor);
                c.Parameters.AddWithValue("@Texto", texto);
            });

        public void cerrar(string id) =>
            guardar("SP_ChatWeb_Cerrar", c => c.Parameters.AddWithValue("@ChatID", id));

        private void guardar(string procedimiento, Action<SqlCommand> parametros)
        {
            _ = Task.Run(() =>
            {
                try
                {
                    using var cn = new AppDbContext(config).getConexion();
                    using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
                    parametros(cmd);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { log.LogWarning(ex, "No se pudo guardar el chat web en la BD ({Sp})", procedimiento); }
            });
        }

        // ---------- LECTURA (PARA LA PAGINA DE HISTORIAL) ----------
        public List<ChatArchivado> listar()
        {
            var lista = new List<ChatArchivado>();
            using var cn = new AppDbContext(config).getConexion();
            using var cmd = new SqlCommand("SP_ChatWeb_Listar", cn) { CommandType = CommandType.StoredProcedure };
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new ChatArchivado(dr.GetString(0).Trim(), dr.GetString(1), dr.GetDateTime(2),
                    dr.IsDBNull(3) ? null : dr.GetDateTime(3), dr.GetBoolean(4), dr.GetInt32(5)));
            return lista;
        }

        public List<MensajeArchivado> mensajes(string id)
        {
            var lista = new List<MensajeArchivado>();
            using var cn = new AppDbContext(config).getConexion();
            using var cmd = new SqlCommand("SP_ChatWeb_Mensajes", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@ChatID", id);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new MensajeArchivado(dr.GetString(0), dr.GetBoolean(1), dr.GetString(2), dr.GetDateTime(3)));
            return lista;
        }
    }
}
