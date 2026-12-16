using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class VehiculoModel
    {
        private readonly IVehiculoService vehiculoService;
        public VehiculoModel(IVehiculoService vehiculoService)
        {
            this.vehiculoService = vehiculoService;
        }

        public List<Vehiculo> listar(string? estado, string? buscar, int pagina, int tamanoPagina, out int totalRegistros)
        {
            return vehiculoService.listar(estado, buscar, pagina, tamanoPagina, out totalRegistros);
        }

        public List<Vehiculo> vehiculosDisponibles(DateTime fecha, TimeSpan hora, int duracionMin,
                                                   bool requiereSilla, bool requiereRampa, int pasajeros, int? excluirReservaID)
        {
            return vehiculoService.vehiculosDisponibles(fecha, hora, duracionMin, requiereSilla, requiereRampa, pasajeros, excluirReservaID);
        }

        public Vehiculo? obtenerPorID(int vehiculoID)
        {
            return vehiculoService.obtenerPorID(vehiculoID);
        }

        public int insertar(Vehiculo vehiculo)
        {
            return vehiculoService.insertar(vehiculo);
        }

        public int actualizar(Vehiculo vehiculo)
        {
            return vehiculoService.actualizar(vehiculo);
        }

        public bool cambiarEstado(int vehiculoID, string estado)
        {
            return vehiculoService.cambiarEstado(vehiculoID, estado);
        }
    }
}
