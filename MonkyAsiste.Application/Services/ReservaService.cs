using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReserva reservaRepo;
        public ReservaService(IReserva reservaRepo)
        {
            this.reservaRepo = reservaRepo;
        }

        public List<Reserva> listar(string? estado, DateTime? fecha, string? buscar, int? conductorID,
                                    int pagina, int tamanoPagina, out int totalRegistros)
        {
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1) tamanoPagina = 10;
            if (string.IsNullOrWhiteSpace(estado)) estado = null;
            if (string.IsNullOrWhiteSpace(buscar)) buscar = null; else buscar = buscar.Trim();

            return reservaRepo.listar(estado, fecha, buscar, conductorID, pagina, tamanoPagina, out totalRegistros);
        }

        public int insertar(Reserva reserva, int usuarioID)
        {
            limpiar(reserva);
            return reservaRepo.insertar(reserva, usuarioID);
        }

        public Reserva? obtenerPorID(int reservaID)
        {
            return reservaRepo.obtenerPorID(reservaID);
        }

        public string actualizar(Reserva reserva)
        {
            limpiar(reserva);
            return reservaRepo.actualizar(reserva);
        }

        public string cambiarEstado(int reservaID, string nuevoEstado, int usuarioID, string? observacion)
        {
            // SOLO SE ACEPTAN LOS ESTADOS QUE EXISTEN EN LA BD (EL SP VALIDA SI EL CAMBIO ES PERMITIDO)
            string[] estados = { "Pendiente", "Confirmada", "Asignada", "En curso", "Finalizada", "Cancelada" };
            if (!estados.Contains(nuevoEstado))
                return "Estado no válido.";

            // LA OBSERVACION VACIA SE GUARDA COMO NULL
            if (string.IsNullOrWhiteSpace(observacion)) observacion = null; else observacion = observacion.Trim();
            return reservaRepo.cambiarEstado(reservaID, nuevoEstado, usuarioID, observacion);
        }

        public string asignar(int reservaID, int conductorID, int vehiculoID, int usuarioID)
        {
            if (conductorID <= 0 || vehiculoID <= 0)
                return "Seleccione un conductor y un vehículo.";
            return reservaRepo.asignar(reservaID, conductorID, vehiculoID, usuarioID);
        }

        public Dictionary<string, int> resumen(int? conductorID)
        {
            return reservaRepo.resumen(conductorID);
        }

        // QUITA ESPACIOS SOBRANTES
        private void limpiar(Reserva reserva)
        {
            reserva.PasajeroNombre = reserva.PasajeroNombre.Trim();
            reserva.PasajeroTelefono = reserva.PasajeroTelefono.Trim();
            reserva.Origen = reserva.Origen.Trim();
            reserva.Destino = reserva.Destino.Trim();
            reserva.TipoApoyo = reserva.TipoApoyo.Trim();
            reserva.Observaciones = reserva.Observaciones.Trim();
        }
    }
}
