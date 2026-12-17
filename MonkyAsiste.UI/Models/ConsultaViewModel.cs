using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class ConsultaViewModel
    {
        public int? ReservaID { get; set; }
        public string Telefono { get; set; } = "";
        public bool Buscado { get; set; }
        public string Error { get; set; } = "";
        public Reserva? Encontrada { get; set; }
        public Vehiculo? Vehiculo { get; set; }
        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();
    }
}
