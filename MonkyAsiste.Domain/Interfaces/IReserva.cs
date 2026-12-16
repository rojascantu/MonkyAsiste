using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IReserva
    {
        // LISTA UNA PAGINA DE RESERVAS (conductorID != null => SOLO LAS DE ESE CONDUCTOR)
        List<Reserva> listar(string? estado, DateTime? fecha, string? buscar, int? conductorID,
                             int pagina, int tamanoPagina, out int totalRegistros);

        // REGISTRA LA RESERVA COMO "Pendiente" Y SU PRIMER HISTORIAL (EL SP USA UNA TRANSACCION)
        // DEVUELVE EL ReservaID NUEVO, O -1 SI LA FECHA ES ANTERIOR A HOY
        int insertar(Reserva reserva, int usuarioID);

        // DEVUELVE NULL SI NO EXISTE
        Reserva? obtenerPorID(int reservaID);

        // LOS 3 METODOS SIGUIENTES DEVUELVEN "" SI TODO SALIO BIEN
        // O EL MENSAJE DE LA REGLA DEL SP (ERRORES 5003x, 5004x, 5005x) SI NO SE PUDO

        // SOLO RESERVAS PENDIENTES
        string actualizar(Reserva reserva);

        // PENDIENTE -> CONFIRMADA / CANCELADA, ETC. (EL SP VALIDA EL CAMBIO Y GUARDA EL HISTORIAL)
        string cambiarEstado(int reservaID, string nuevoEstado, int usuarioID, string? observacion);

        // CONFIRMADA / ASIGNADA -> ASIGNADA (VALIDA ACCESIBILIDAD, CAPACIDAD Y CHOQUE DE HORARIO)
        string asignar(int reservaID, int conductorID, int vehiculoID, int usuarioID);

        // CUANTAS RESERVAS HAY POR ESTADO (conductorID != null => SOLO LAS DE ESE CONDUCTOR)
        Dictionary<string, int> resumen(int? conductorID);
    }
}
