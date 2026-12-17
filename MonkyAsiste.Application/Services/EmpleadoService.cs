using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleado empleadoRepo;
        public EmpleadoService(IEmpleado empleadoRepo)
        {
            this.empleadoRepo = empleadoRepo;
        }

        public List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros)
        {
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1) tamanoPagina = 10;
            if (string.IsNullOrWhiteSpace(buscar)) buscar = null; else buscar = buscar.Trim();

            return empleadoRepo.listar(buscar, rolID, pagina, tamanoPagina, out totalRegistros);
        }

        public List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID)
        {
            if (duracionMin < 15) duracionMin = 120;
            return empleadoRepo.conductoresDisponibles(fecha, hora, duracionMin, excluirReservaID);
        }

        public Empleado? obtenerPorID(int empleadoID)
        {
            return empleadoRepo.obtenerPorID(empleadoID);
        }

        public int insertar(Empleado empleado, string clave)
        {
            limpiar(empleado);
            // La contraseña nunca se guarda tal cual, se guarda encriptada
            string claveHash = BCrypt.Net.BCrypt.HashPassword(clave);
            return empleadoRepo.insertarConUsuario(empleado, claveHash);
        }

        public int actualizar(Empleado empleado)
        {
            limpiar(empleado);
            return empleadoRepo.actualizar(empleado);
        }

        public bool cambiarEstado(int empleadoID, string estado)
        {
            if (estado != "Activo" && estado != "Inactivo")
                return false;
            return empleadoRepo.cambiarEstado(empleadoID, estado);
        }

        private void limpiar(Empleado e)
        {
            e.Nombres = e.Nombres.Trim();
            e.Apellidos = e.Apellidos.Trim();
            e.DNI = e.DNI.Trim();
            e.Correo = e.Correo.Trim().ToLower();
            e.Telefono = e.Telefono.Trim();
            e.Licencia = e.Licencia.Trim();
        }
    }
}
