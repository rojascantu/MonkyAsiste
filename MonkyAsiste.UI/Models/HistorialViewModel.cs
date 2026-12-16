using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS DE LA PAGINA "HISTORIAL" DEL ADMINISTRADOR (BUSQUEDA POR N.º DE RESERVA)
    public class HistorialViewModel
    {
        public int? ReservaID { get; set; }
        public Reserva? Reserva { get; set; }                       // NULL = NO EXISTE O AUN NO SE BUSCO
        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();
    }
}
