using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class VehiculoRepository : IVehiculo
    {
        private readonly AppDbContext context;
        public VehiculoRepository(AppDbContext context)
        {
            this.context = context;
        }

        // CONVIERTE LA FILA ACTUAL DEL READER EN UN VEHICULO
        // ORDEN: 0 VehiculoID, 1 Placa, 2 Marca, 3 Modelo, 4 Anio (smallint), 5 Capacidad (tinyint),
        //        6 AdaptadoSillaRuedas, 7 TieneRampa, 8 TieneAnclajes, 9 Estado
        private Vehiculo leerVehiculo(SqlDataReader dr)
        {
            Vehiculo v = new Vehiculo();
            v.VehiculoID = dr.GetInt32(0);
            v.Placa = dr.GetString(1);
            v.Marca = dr.GetString(2);
            v.Modelo = dr.GetString(3);
            v.Anio = dr.GetInt16(4);
            v.Capacidad = dr.GetByte(5);
            v.AdaptadoSillaRuedas = dr.GetBoolean(6);
            v.TieneRampa = dr.GetBoolean(7);
            v.TieneAnclajes = dr.GetBoolean(8);
            v.Estado = dr.GetString(9);
            return v;
        }

        public List<Vehiculo> listar(string? estado, string? buscar, int pagina, int tamanoPagina, out int totalRegistros)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();
            totalRegistros = 0;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_Listar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Estado", (object?)estado ?? DBNull.Value);
                command.Parameters.AddWithValue("@Buscar", (object?)buscar ?? DBNull.Value);
                command.Parameters.AddWithValue("@Pagina", pagina);
                command.Parameters.AddWithValue("@TamanoPagina", tamanoPagina);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        vehiculos.Add(leerVehiculo(dr));
                        totalRegistros = dr.GetInt32(10); // 10 TotalRegistros
                    }
                }
            }
            return vehiculos;
        }

        public List<Vehiculo> vehiculosDisponibles(DateTime fecha, TimeSpan hora, int duracionMin,
                                                   bool requiereSilla, bool requiereRampa, int pasajeros, int? excluirReservaID)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_Disponibles", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.Date;
                command.Parameters.Add("@Hora", SqlDbType.Time).Value = hora;
                command.Parameters.AddWithValue("@DuracionMin", (short)duracionMin);
                command.Parameters.AddWithValue("@RequiereSilla", requiereSilla);
                command.Parameters.AddWithValue("@RequiereRampa", requiereRampa);
                command.Parameters.AddWithValue("@Pasajeros", (byte)pasajeros);
                command.Parameters.AddWithValue("@ExcluirReservaID", (object?)excluirReservaID ?? DBNull.Value);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                        vehiculos.Add(leerVehiculo(dr));   // MISMAS COLUMNAS QUE SP_Vehiculo_Listar (0 A 9)
                }
            }
            return vehiculos;
        }

        public Vehiculo? obtenerPorID(int vehiculoID)
        {
            Vehiculo? vehiculo = null;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_ObtenerPorID", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@VehiculoID", vehiculoID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (dr.Read())
                        vehiculo = leerVehiculo(dr);
                }
            }
            return vehiculo;
        }

        public int insertar(Vehiculo vehiculo)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_Insertar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                command.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                command.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                command.Parameters.AddWithValue("@Anio", (short)vehiculo.Anio);
                command.Parameters.AddWithValue("@Capacidad", (byte)vehiculo.Capacidad);
                command.Parameters.AddWithValue("@AdaptadoSillaRuedas", vehiculo.AdaptadoSillaRuedas);
                command.Parameters.AddWithValue("@TieneRampa", vehiculo.TieneRampa);
                command.Parameters.AddWithValue("@TieneAnclajes", vehiculo.TieneAnclajes);
                SqlParameter pId = new SqlParameter("@VehiculoID", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;
                command.Parameters.Add(pId);
                command.ExecuteNonQuery();
                return (int)pId.Value; // 0 = PLACA REPETIDA
            }
        }

        public int actualizar(Vehiculo vehiculo)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_Actualizar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@VehiculoID", vehiculo.VehiculoID);
                command.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                command.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                command.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                command.Parameters.AddWithValue("@Anio", (short)vehiculo.Anio);
                command.Parameters.AddWithValue("@Capacidad", (byte)vehiculo.Capacidad);
                command.Parameters.AddWithValue("@AdaptadoSillaRuedas", vehiculo.AdaptadoSillaRuedas);
                command.Parameters.AddWithValue("@TieneRampa", vehiculo.TieneRampa);
                command.Parameters.AddWithValue("@TieneAnclajes", vehiculo.TieneAnclajes);
                SqlParameter pAct = new SqlParameter("@Actualizado", SqlDbType.Bit);
                pAct.Direction = ParameterDirection.Output;
                command.Parameters.Add(pAct);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 50020) // EL SP LANZA 50020 SI LA PLACA ES DE OTRO
                {
                    return -1;
                }
                return (bool)pAct.Value ? 1 : 0;
            }
        }

        public bool cambiarEstado(int vehiculoID, string estado)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Vehiculo_CambiarEstado", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@VehiculoID", vehiculoID);
                command.Parameters.AddWithValue("@Estado", estado);
                SqlParameter pCam = new SqlParameter("@Cambiado", SqlDbType.Bit);
                pCam.Direction = ParameterDirection.Output;
                command.Parameters.Add(pCam);
                command.ExecuteNonQuery();
                return (bool)pCam.Value;
            }
        }
    }
}
