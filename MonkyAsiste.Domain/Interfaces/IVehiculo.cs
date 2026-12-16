using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IVehiculo
    {
        // LISTA UNA PAGINA DE VEHICULOS; totalRegistros = TOTAL QUE CUMPLE EL FILTRO
        List<Vehiculo> listar(string? estado, string? buscar, int pagina, int tamanoPagina, out int totalRegistros);

        // DEVUELVE NULL SI NO EXISTE
        Vehiculo? obtenerPorID(int vehiculoID);

        // DEVUELVE EL VehiculoID NUEVO, O 0 SI LA PLACA YA EXISTE
        int insertar(Vehiculo vehiculo);

        // DEVUELVE 1 = ACTUALIZADO, 0 = NO EXISTE, -1 = PLACA DE OTRO VEHICULO
        int actualizar(Vehiculo vehiculo);

        // DEVUELVE false SI NO EXISTE
        bool cambiarEstado(int vehiculoID, string estado);

        // VEHICULOS LIBRES EN ESE HORARIO QUE CUMPLEN SILLA / RAMPA / CAPACIDAD
        List<Vehiculo> vehiculosDisponibles(DateTime fecha, TimeSpan hora, int duracionMin,
                                            bool requiereSilla, bool requiereRampa, int pasajeros, int? excluirReservaID);
    }
}
