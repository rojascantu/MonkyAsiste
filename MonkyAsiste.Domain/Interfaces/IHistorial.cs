using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IHistorial
    {
        // CAMBIOS DE ESTADO DE UNA RESERVA, DEL MAS ANTIGUO AL MAS NUEVO
        List<HistorialReserva> listarPorReserva(int reservaID);

        // true SI SE REGISTRO LA CONFIRMACION DEL PASAJERO
        bool confirmarPasajero(int reservaID);
    }
}
