using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IVehiculoService
    {
        List<Vehiculo> listar(string? estado, string? buscar, int pagina, int tamanoPagina, out int totalRegistros);
        Vehiculo? obtenerPorID(int vehiculoID);
        int insertar(Vehiculo vehiculo);
        int actualizar(Vehiculo vehiculo);
        bool cambiarEstado(int vehiculoID, string estado);
        List<Vehiculo> vehiculosDisponibles(DateTime fecha, TimeSpan hora, int duracionMin,
                                            bool requiereSilla, bool requiereRampa, int pasajeros, int? excluirReservaID);
    }
}
