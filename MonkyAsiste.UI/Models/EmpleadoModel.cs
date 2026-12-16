using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class EmpleadoModel
    {
        private readonly IEmpleadoService empleadoService;
        public EmpleadoModel(IEmpleadoService empleadoService)
        {
            this.empleadoService = empleadoService;
        }

        public List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros)
        {
            return empleadoService.listar(buscar, rolID, pagina, tamanoPagina, out totalRegistros);
        }

        public List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID)
        {
            return empleadoService.conductoresDisponibles(fecha, hora, duracionMin, excluirReservaID);
        }

        public Empleado? obtenerPorID(int empleadoID)
        {
            return empleadoService.obtenerPorID(empleadoID);
        }

        public int insertar(Empleado empleado, string clave)
        {
            return empleadoService.insertar(empleado, clave);
        }

        public int actualizar(Empleado empleado)
        {
            return empleadoService.actualizar(empleado);
        }

        public bool cambiarEstado(int empleadoID, string estado)
        {
            return empleadoService.cambiarEstado(empleadoID, estado);
        }
    }
}
