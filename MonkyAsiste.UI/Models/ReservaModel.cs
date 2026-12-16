using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class ReservaModel
    {
        private readonly IReservaService reservaService;
        public ReservaModel(IReservaService reservaService)
        {
            this.reservaService = reservaService;
        }

        public List<Reserva> listar(string? estado, DateTime? fecha, string? buscar, int? conductorID,
                                    int pagina, int tamanoPagina, out int totalRegistros)
        {
            return reservaService.listar(estado, fecha, buscar, conductorID, pagina, tamanoPagina, out totalRegistros);
        }

        public int insertar(Reserva reserva, int usuarioID)
        {
            return reservaService.insertar(reserva, usuarioID);
        }

        public Reserva? obtenerPorID(int reservaID)
        {
            return reservaService.obtenerPorID(reservaID);
        }

        public string actualizar(Reserva reserva)
        {
            return reservaService.actualizar(reserva);
        }

        public string cambiarEstado(int reservaID, string nuevoEstado, int usuarioID, string? observacion)
        {
            return reservaService.cambiarEstado(reservaID, nuevoEstado, usuarioID, observacion);
        }

        public string asignar(int reservaID, int conductorID, int vehiculoID, int usuarioID)
        {
            return reservaService.asignar(reservaID, conductorID, vehiculoID, usuarioID);
        }

        public Dictionary<string, int> resumen(int? conductorID)
        {
            return reservaService.resumen(conductorID);
        }
    }
}
