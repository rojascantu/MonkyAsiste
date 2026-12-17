using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class HistorialRepository : IHistorial
    {
        private readonly AppDbContext context;
        public HistorialRepository(AppDbContext context)
        {
            this.context = context;
        }

        public List<HistorialReserva> listarPorReserva(int reservaID)
        {
            List<HistorialReserva> lista = new List<HistorialReserva>();
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Historial_ListarPorReserva", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reservaID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                    {   // ORDEN: 0 HistorialID, 1 ReservaID, 2 EstadoAnterior, 3 EstadoNuevo,
                        //        4 UsuarioNombre, 5 FechaCambio, 6 Observacion
                        HistorialReserva h = new HistorialReserva();
                        h.HistorialID = dr.GetInt32(0);
                        h.ReservaID = dr.GetInt32(1);
                        h.EstadoAnterior = dr.GetString(2);
                        h.EstadoNuevo = dr.GetString(3);
                        h.UsuarioNombre = dr.GetString(4);
                        h.FechaCambio = dr.GetDateTime(5);
                        h.Observacion = dr.GetString(6);
                        lista.Add(h);
                    }
                }
            }
            return lista;
        }

        public bool confirmarPasajero(int reservaID)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_ConfirmarPasajero", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reservaID);
                return Convert.ToInt32(command.ExecuteScalar()) == 1;
            }
        }
    }
}
