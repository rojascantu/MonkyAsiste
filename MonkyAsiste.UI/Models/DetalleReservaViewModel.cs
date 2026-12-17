using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class DetalleReservaViewModel
    {
        public Reserva Reserva { get; set; } = new Reserva();

        public List<Empleado> Conductores { get; set; } = new List<Empleado>();
        public List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();

        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();

        public Empleado? Conductor { get; set; }
        public Vehiculo? Vehiculo { get; set; }

        public int ConductorID { get; set; }
        public int VehiculoID { get; set; }

        public bool PuedeEditar => Reserva.Estado == "Pendiente";
        public bool PuedeConfirmar => Reserva.Estado == "Pendiente";
        public bool PuedeAsignar => Reserva.Estado == "Confirmada" || Reserva.Estado == "Asignada";
        public bool PuedeCancelar => Reserva.Estado == "Pendiente" || Reserva.Estado == "Confirmada" || Reserva.Estado == "Asignada";
    }
}
