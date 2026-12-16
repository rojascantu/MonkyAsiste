using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IEmpleadoService
    {
        List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros);
        Empleado? obtenerPorID(int empleadoID);
        int insertar(Empleado empleado, string clave);   // clave en texto plano; aqui se convierte a hash
        int actualizar(Empleado empleado);
        bool cambiarEstado(int empleadoID, string estado);
        List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID);
    }
}
