using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculo vehiculoRepo;
        public VehiculoService(IVehiculo vehiculoRepo)
        {
            this.vehiculoRepo = vehiculoRepo;
        }

        public List<Vehiculo> listar(string? estado, string? buscar, int pagina, int tamanoPagina, out int totalRegistros)
        {
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1) tamanoPagina = 10;
            if (string.IsNullOrWhiteSpace(estado)) estado = null;
            if (string.IsNullOrWhiteSpace(buscar)) buscar = null; else buscar = buscar.Trim();

            return vehiculoRepo.listar(estado, buscar, pagina, tamanoPagina, out totalRegistros);
        }

        public List<Vehiculo> vehiculosDisponibles(DateTime fecha, TimeSpan hora, int duracionMin,
                                                   bool requiereSilla, bool requiereRampa, int pasajeros, int? excluirReservaID)
        {
            if (duracionMin < 15) duracionMin = 120;
            if (pasajeros < 1) pasajeros = 1;
            return vehiculoRepo.vehiculosDisponibles(fecha, hora, duracionMin, requiereSilla, requiereRampa, pasajeros, excluirReservaID);
        }

        public Vehiculo? obtenerPorID(int vehiculoID)
        {
            return vehiculoRepo.obtenerPorID(vehiculoID);
        }

        public int insertar(Vehiculo vehiculo)
        {
            limpiar(vehiculo);
            return vehiculoRepo.insertar(vehiculo);
        }

        public int actualizar(Vehiculo vehiculo)
        {
            limpiar(vehiculo);
            return vehiculoRepo.actualizar(vehiculo);
        }

        public bool cambiarEstado(int vehiculoID, string estado)
        {
            // SOLO SE ACEPTAN LOS ESTADOS QUE EXISTEN EN LA BD
            if (estado != "Disponible" && estado != "En servicio" &&
                estado != "En mantenimiento" && estado != "Inactivo")
                return false;
            return vehiculoRepo.cambiarEstado(vehiculoID, estado);
        }

        // PLACA SIEMPRE EN MAYUSCULAS Y SIN ESPACIOS SOBRANTES
        private void limpiar(Vehiculo v)
        {
            v.Placa = v.Placa.Trim().ToUpper();
            v.Marca = v.Marca.Trim();
            v.Modelo = v.Modelo.Trim();
        }
    }
}
