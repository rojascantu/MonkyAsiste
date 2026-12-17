using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IEmpleado
    {
        List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros);

        Empleado? obtenerPorID(int empleadoID);

        int insertarConUsuario(Empleado empleado, string claveHash);

        int actualizar(Empleado empleado);

        bool cambiarEstado(int empleadoID, string estado);

        List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID);
    }
}
