using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class ReservaRepository : IReserva
    {
        private readonly AppDbContext context;
        public ReservaRepository(AppDbContext context)
        {
            this.context = context;
        }

        public List<Reserva> listar(string? estado, DateTime? fecha, string? buscar, int? conductorID,
                                    int pagina, int tamanoPagina, out int totalRegistros)
        {
            List<Reserva> reservas = new List<Reserva>();
            totalRegistros = 0;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_Listar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Estado", (object?)estado ?? DBNull.Value);
                // LA FECHA SE ENVIA COMO DATE (SIN HORA)
                SqlParameter pFecha = command.Parameters.Add("@Fecha", SqlDbType.Date);
                pFecha.Value = fecha.HasValue ? fecha.Value.Date : DBNull.Value;
                command.Parameters.AddWithValue("@Buscar", (object?)buscar ?? DBNull.Value);
                command.Parameters.AddWithValue("@ConductorID", (object?)conductorID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Pagina", pagina);
                command.Parameters.AddWithValue("@TamanoPagina", tamanoPagina);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                    {   // ORDEN: 0 ReservaID, 1 PasajeroNombre, 2 PasajeroTelefono, 3 CanalSolicitud, 4 TipoServicio,
                        //        5 FechaServicio, 6 HoraServicio, 7 Origen, 8 Destino, 9 Estado,
                        //        10 ConductorID, 11 ConductorNombre, 12 VehiculoID, 13 VehiculoPlaca,
                        //        14 AsesorNombre, 15 TotalRegistros
                        Reserva r = new Reserva();
                        r.ReservaID = dr.GetInt32(0);
                        r.PasajeroNombre = dr.GetString(1);
                        r.PasajeroTelefono = dr.GetString(2);
                        r.CanalSolicitud = dr.GetString(3);
                        r.TipoServicio = dr.GetString(4);
                        r.FechaServicio = dr.GetDateTime(5);   // DATE
                        r.HoraServicio = dr.GetTimeSpan(6);    // TIME
                        r.Origen = dr.GetString(7);
                        r.Destino = dr.GetString(8);
                        r.Estado = dr.GetString(9);
                        r.ConductorID = dr.GetInt32(10);
                        r.ConductorNombre = dr.GetString(11);
                        r.VehiculoID = dr.GetInt32(12);
                        r.VehiculoPlaca = dr.GetString(13);
                        r.AsesorNombre = dr.GetString(14);
                        totalRegistros = dr.GetInt32(15);
                        reservas.Add(r);
                    }
                }
            }
            return reservas;
        }

        // AGREGA LOS PARAMETROS QUE COMPARTEN SP_Reserva_Insertar Y SP_Reserva_Actualizar
        private void cargarParametros(SqlCommand command, Reserva reserva)
        {
            command.Parameters.AddWithValue("@PasajeroNombre", reserva.PasajeroNombre);
            command.Parameters.AddWithValue("@PasajeroTelefono", reserva.PasajeroTelefono);
            command.Parameters.AddWithValue("@CanalSolicitud", reserva.CanalSolicitud);
            command.Parameters.AddWithValue("@TipoServicio", reserva.TipoServicio);
            command.Parameters.Add("@FechaServicio", SqlDbType.Date).Value = reserva.FechaServicio.Date;
            command.Parameters.Add("@HoraServicio", SqlDbType.Time).Value = reserva.HoraServicio;
            command.Parameters.AddWithValue("@DuracionEstimadaMin", (short)reserva.DuracionEstimadaMin);
            command.Parameters.AddWithValue("@Origen", reserva.Origen);
            command.Parameters.AddWithValue("@Destino", reserva.Destino);
            command.Parameters.AddWithValue("@TipoApoyo",
                string.IsNullOrEmpty(reserva.TipoApoyo) ? DBNull.Value : reserva.TipoApoyo);
            command.Parameters.AddWithValue("@UsaSillaRuedas", reserva.UsaSillaRuedas);
            command.Parameters.AddWithValue("@UsaMuletas", reserva.UsaMuletas);
            command.Parameters.AddWithValue("@UsaAndador", reserva.UsaAndador);
            command.Parameters.AddWithValue("@RequiereRampa", reserva.RequiereRampa);
            command.Parameters.AddWithValue("@RequiereAyudaAbordaje", reserva.RequiereAyudaAbordaje);
            command.Parameters.AddWithValue("@CantAcompanantes", (byte)reserva.CantAcompanantes);
            command.Parameters.AddWithValue("@Observaciones",
                string.IsNullOrEmpty(reserva.Observaciones) ? DBNull.Value : reserva.Observaciones);
        }

        // LOS SP LANZAN ERRORES PROPIOS (THROW 5xxxx). ESOS SE MUESTRAN AL USUARIO; LOS DEMAS SE DEJAN SUBIR
        private bool esReglaDeNegocio(SqlException ex)
        {
            return ex.Number >= 50000 && ex.Number <= 50999;
        }

        public int insertar(Reserva reserva, int usuarioID)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_Insertar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                cargarParametros(command, reserva);
                command.Parameters.AddWithValue("@UsuarioID", usuarioID);
                SqlParameter pId = new SqlParameter("@ReservaID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                command.Parameters.Add(pId);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 50031) // EL SP LANZA 50031 SI LA FECHA YA PASO
                {
                    return -1;
                }
                return (int)pId.Value;
            }
        }

        public Reserva? obtenerPorID(int reservaID)
        {
            Reserva? r = null;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_ObtenerPorID", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reservaID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (dr.Read())
                    {   // ORDEN: 0 ReservaID, 1 PasajeroNombre, 2 PasajeroTelefono, 3 CanalSolicitud, 4 TipoServicio,
                        //        5 FechaServicio, 6 HoraServicio, 7 DuracionEstimadaMin (smallint), 8 Origen, 9 Destino,
                        //        10 TipoApoyo, 11 UsaSillaRuedas, 12 UsaMuletas, 13 UsaAndador, 14 RequiereRampa,
                        //        15 RequiereAyudaAbordaje, 16 CantAcompanantes (tinyint), 17 Observaciones, 18 AsesorID,
                        //        19 AsesorNombre, 20 ConductorID, 21 ConductorNombre, 22 VehiculoID, 23 VehiculoPlaca,
                        //        24 Estado, 25 FechaRegistro
                        r = new Reserva();
                        r.ReservaID = dr.GetInt32(0);
                        r.PasajeroNombre = dr.GetString(1);
                        r.PasajeroTelefono = dr.GetString(2);
                        r.CanalSolicitud = dr.GetString(3);
                        r.TipoServicio = dr.GetString(4);
                        r.FechaServicio = dr.GetDateTime(5);
                        r.HoraServicio = dr.GetTimeSpan(6);
                        r.DuracionEstimadaMin = dr.GetInt16(7);
                        r.Origen = dr.GetString(8);
                        r.Destino = dr.GetString(9);
                        r.TipoApoyo = dr.GetString(10);
                        r.UsaSillaRuedas = dr.GetBoolean(11);
                        r.UsaMuletas = dr.GetBoolean(12);
                        r.UsaAndador = dr.GetBoolean(13);
                        r.RequiereRampa = dr.GetBoolean(14);
                        r.RequiereAyudaAbordaje = dr.GetBoolean(15);
                        r.CantAcompanantes = dr.GetByte(16);
                        r.Observaciones = dr.GetString(17);
                        r.AsesorNombre = dr.GetString(19);
                        r.ConductorID = dr.GetInt32(20);
                        r.ConductorNombre = dr.GetString(21);
                        r.VehiculoID = dr.GetInt32(22);
                        r.VehiculoPlaca = dr.GetString(23);
                        r.Estado = dr.GetString(24);
                        r.FechaRegistro = dr.GetDateTime(25);
                    }
                }
            }
            return r;
        }

        public string actualizar(Reserva reserva)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_Actualizar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reserva.ReservaID);
                cargarParametros(command, reserva);
                SqlParameter pAct = new SqlParameter("@Actualizado", SqlDbType.Bit);
                pAct.Direction = ParameterDirection.Output;
                command.Parameters.Add(pAct);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (esReglaDeNegocio(ex))   // 50031 FECHA PASADA, 50032 NO ESTA PENDIENTE
                {
                    return ex.Message;
                }
                return (bool)pAct.Value ? "" : "La reserva no existe.";
            }
        }

        public string cambiarEstado(int reservaID, string nuevoEstado, int usuarioID, string? observacion)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_CambiarEstado", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reservaID);
                command.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);
                command.Parameters.AddWithValue("@UsuarioID", usuarioID);
                command.Parameters.AddWithValue("@Observacion", (object?)observacion ?? DBNull.Value);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (esReglaDeNegocio(ex))   // 50050 NO EXISTE, 50051 CAMBIO NO PERMITIDO
                {
                    return ex.Message;
                }
                return "";
            }
        }

        public string asignar(int reservaID, int conductorID, int vehiculoID, int usuarioID)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Reserva_Asignar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReservaID", reservaID);
                command.Parameters.AddWithValue("@ConductorID", conductorID);
                command.Parameters.AddWithValue("@VehiculoID", vehiculoID);
                command.Parameters.AddWithValue("@UsuarioID", usuarioID);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (esReglaDeNegocio(ex))   // 50040 A 50048: ESTADO, ACCESIBILIDAD, CAPACIDAD, HORARIO
                {
                    return ex.Message;
                }
                return "";
            }
        }

        public Dictionary<string, int> resumen(int? conductorID)
        {
            Dictionary<string, int> totales = new Dictionary<string, int>();
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Panel_Resumen", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ConductorID", (object?)conductorID ?? DBNull.Value);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                        totales[dr.GetString(0)] = dr.GetInt32(1);   // 0 Estado, 1 Total
                }
            }
            return totales;
        }
    }
}
