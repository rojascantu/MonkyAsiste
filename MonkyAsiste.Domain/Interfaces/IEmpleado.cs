using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IEmpleado
    {
        // LISTA UNA PAGINA DE EMPLEADOS; totalRegistros = TOTAL QUE CUMPLE EL FILTRO (PARA PAGINAR)
        List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros);

        // DEVUELVE NULL SI NO EXISTE
        Empleado? obtenerPorID(int empleadoID);

        // REGISTRA EMPLEADO + USUARIO EN UNA SOLA TRANSACCION
        // DEVUELVE EL EmpleadoID NUEVO, O 0 SI EL DNI/CORREO YA EXISTEN
        int insertarConUsuario(Empleado empleado, string claveHash);

        // DEVUELVE 1 = ACTUALIZADO, 0 = NO EXISTE, -1 = DNI O CORREO REPETIDO
        int actualizar(Empleado empleado);

        // ACTIVA / DESACTIVA (BORRADO LOGICO). DEVUELVE false SI NO EXISTE
        bool cambiarEstado(int empleadoID, string estado);

        // CONDUCTORES ACTIVOS SIN OTRO SERVICIO (Asignada / En curso) QUE SE CRUCE CON EL HORARIO
        // excluirReservaID = LA RESERVA QUE SE ESTA ASIGNANDO (PARA PODER REASIGNARLA)
        List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID);
    }
}
