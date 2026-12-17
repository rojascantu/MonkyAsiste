using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class HistorialViewModel
    {
        public int? ReservaID { get; set; }
        public Reserva? Reserva { get; set; }
        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();
    }
}
