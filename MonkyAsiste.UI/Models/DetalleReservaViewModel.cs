using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS QUE LA VISTA "DETALLE" NECESITA: LA RESERVA + LOS COMBOS PARA ASIGNAR
    public class DetalleReservaViewModel
    {
        public Reserva Reserva { get; set; } = new Reserva();

        // SOLO SE LLENAN CUANDO LA RESERVA ESTA Confirmada O Asignada
        public List<Empleado> Conductores { get; set; } = new List<Empleado>();
        public List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();

        // CAMBIOS DE ESTADO DE LA RESERVA (SE MUESTRAN AL FINAL DEL DETALLE)
        public List<HistorialReserva> Historial { get; set; } = new List<HistorialReserva>();

        // CONDUCTOR Y VEHICULO YA ASIGNADOS (PARA EL MENSAJE DE WHATSAPP AL PASAJERO)
        public Empleado? Conductor { get; set; }
        public Vehiculo? Vehiculo { get; set; }

        // SELECCION ACTUAL DE LOS COMBOS (EN UNA REASIGNACION SON LOS YA ASIGNADOS)
        public int ConductorID { get; set; }
        public int VehiculoID { get; set; }

        // BOTONES SEGUN EL ESTADO
        public bool PuedeEditar => Reserva.Estado == "Pendiente";
        public bool PuedeConfirmar => Reserva.Estado == "Pendiente";
        public bool PuedeAsignar => Reserva.Estado == "Confirmada" || Reserva.Estado == "Asignada";
        public bool PuedeCancelar => Reserva.Estado == "Pendiente" || Reserva.Estado == "Confirmada" || Reserva.Estado == "Asignada";
    }
}
