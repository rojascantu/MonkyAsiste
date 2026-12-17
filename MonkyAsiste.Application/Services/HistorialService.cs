using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class HistorialService : IHistorialService
    {
        private readonly IHistorial historialRepo;
        public HistorialService(IHistorial historialRepo)
        {
            this.historialRepo = historialRepo;
        }

        public List<HistorialReserva> listarPorReserva(int reservaID)
        {
            return historialRepo.listarPorReserva(reservaID);
        }

        public bool confirmarPasajero(int reservaID)
        {
            return historialRepo.confirmarPasajero(reservaID);
        }
    }
}
