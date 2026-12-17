using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IHistorialService
    {
        List<HistorialReserva> listarPorReserva(int reservaID);
        bool confirmarPasajero(int reservaID);
    }
}
