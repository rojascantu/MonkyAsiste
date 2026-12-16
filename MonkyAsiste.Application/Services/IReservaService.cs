using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IReservaService
    {
        List<Reserva> listar(string? estado, DateTime? fecha, string? buscar, int? conductorID,
                             int pagina, int tamanoPagina, out int totalRegistros);
        int insertar(Reserva reserva, int usuarioID);
        Reserva? obtenerPorID(int reservaID);
        string actualizar(Reserva reserva);                                              // "" = OK, SI NO: MENSAJE
        string cambiarEstado(int reservaID, string nuevoEstado, int usuarioID, string? observacion);
        string asignar(int reservaID, int conductorID, int vehiculoID, int usuarioID);
        Dictionary<string, int> resumen(int? conductorID);
    }
}
