using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS DE LA PAGINA PUBLICA "CONSULTAR MI RESERVA"
    public class ConsultaViewModel
    {
        public int? ReservaID { get; set; }
        public string Telefono { get; set; } = "";
        public bool Buscado { get; set; }                 // true = YA SE PRESIONO "CONSULTAR"
        public string Error { get; set; } = "";
        public Reserva? Encontrada { get; set; }
        public Vehiculo? Vehiculo { get; set; }           // SOLO SI YA TIENE CONDUCTOR ASIGNADO
        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();
    }
}
