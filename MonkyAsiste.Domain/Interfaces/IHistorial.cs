using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IHistorial
    {
        List<HistorialReserva> listarPorReserva(int reservaID);

        bool confirmarPasajero(int reservaID);
    }
}
