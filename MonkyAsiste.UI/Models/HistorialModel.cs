using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class HistorialModel
    {
        private readonly IHistorialService historialService;
        public HistorialModel(IHistorialService historialService)
        {
            this.historialService = historialService;
        }

        public List<HistorialReserva> listarPorReserva(int reservaID)
        {
            return historialService.listarPorReserva(reservaID);
        }

        public bool confirmarPasajero(int reservaID)
        {
            return historialService.confirmarPasajero(reservaID);
        }
    }
}
