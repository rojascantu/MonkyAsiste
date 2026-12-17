using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class EmpleadoRepository : IEmpleado
    {
        private readonly AppDbContext context;
        public EmpleadoRepository(AppDbContext context)
        {
            this.context = context;
        }

        private Empleado leerEmpleado(SqlDataReader dr)
        {
            Empleado e = new Empleado();
            e.EmpleadoID = dr.GetInt32(0);
            e.Nombres = dr.GetString(1);
            e.Apellidos = dr.GetString(2);
            e.DNI = dr.GetString(3);
            e.Correo = dr.GetString(4);
            e.Telefono = dr.GetString(5);
            e.Foto = dr.GetString(6);
            e.RolID = dr.GetInt32(7);
            e.RolNombre = dr.GetString(8);
            e.Licencia = dr.GetString(9);
            e.Estado = dr.GetString(10);
            return e;
        }

        public List<Empleado> conductoresDisponibles(DateTime fecha, TimeSpan hora, int duracionMin, int? excluirReservaID)
        {
            List<Empleado> conductores = new List<Empleado>();
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Conductor_Disponibles", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.Date;
                command.Parameters.Add("@Hora", SqlDbType.Time).Value = hora;
                command.Parameters.AddWithValue("@DuracionMin", (short)duracionMin);
                command.Parameters.AddWithValue("@ExcluirReservaID", (object?)excluirReservaID ?? DBNull.Value);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                        conductores.Add(leerEmpleado(dr));
                }
            }
            return conductores;
        }

        public List<Empleado> listar(string? buscar, int? rolID, int pagina, int tamanoPagina, out int totalRegistros)
        {
            List<Empleado> empleados = new List<Empleado>();
            totalRegistros = 0;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Empleado_Listar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Buscar", (object?)buscar ?? DBNull.Value);
                command.Parameters.AddWithValue("@RolID", (object?)rolID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Pagina", pagina);
                command.Parameters.AddWithValue("@TamanoPagina", tamanoPagina);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        empleados.Add(leerEmpleado(dr));
                        totalRegistros = dr.GetInt32(11);
                    }
                }
            }
            return empleados;
        }

        public Empleado? obtenerPorID(int empleadoID)
        {
            Empleado? empleado = null;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Empleado_ObtenerPorID", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (dr.Read())
                        empleado = leerEmpleado(dr);
                }
            }
            return empleado;
        }

        public int insertarConUsuario(Empleado empleado, string claveHash)
        {
            using (SqlConnection con = context.getConexion())
            // Se guarda el empleado y su usuario juntos: si uno falla, no se guarda ninguno
            using (SqlTransaction tran = con.BeginTransaction())
            {
                try
                {
                    int empleadoID;
                    using (SqlCommand cmdEmp = new SqlCommand("SP_Empleado_Insertar", con, tran))
                    {
                        cmdEmp.CommandType = CommandType.StoredProcedure;
                        cmdEmp.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                        cmdEmp.Parameters.AddWithValue("@Apellidos", empleado.Apellidos);
                        cmdEmp.Parameters.AddWithValue("@DNI", empleado.DNI);
                        cmdEmp.Parameters.AddWithValue("@Correo", empleado.Correo);
                        cmdEmp.Parameters.AddWithValue("@Telefono", empleado.Telefono);
                        cmdEmp.Parameters.AddWithValue("@Foto", DBNull.Value);
                        cmdEmp.Parameters.AddWithValue("@RolID", empleado.RolID);
                        cmdEmp.Parameters.AddWithValue("@Licencia",
                            string.IsNullOrEmpty(empleado.Licencia) ? DBNull.Value : empleado.Licencia);
                        SqlParameter pEmp = new SqlParameter("@EmpleadoID", SqlDbType.Int);
                        pEmp.Direction = ParameterDirection.Output;
                        cmdEmp.Parameters.Add(pEmp);
                        cmdEmp.ExecuteNonQuery();
                        empleadoID = (int)pEmp.Value;
                    }
                    if (empleadoID == 0)
                    {
                        tran.Rollback();
                        return 0;
                    }

                    int usuarioID;
                    using (SqlCommand cmdUsu = new SqlCommand("SP_Usuario_Insertar", con, tran))
                    {
                        cmdUsu.CommandType = CommandType.StoredProcedure;
                        cmdUsu.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                        cmdUsu.Parameters.AddWithValue("@Correo", empleado.Correo);
                        cmdUsu.Parameters.AddWithValue("@Clave", claveHash);
                        SqlParameter pUsu = new SqlParameter("@UsuarioID", SqlDbType.Int);
                        pUsu.Direction = ParameterDirection.Output;
                        cmdUsu.Parameters.Add(pUsu);
                        cmdUsu.ExecuteNonQuery();
                        usuarioID = (int)pUsu.Value;
                    }
                    if (usuarioID == 0)
                    {
                        tran.Rollback();
                        return 0;
                    }

                    tran.Commit();
                    return empleadoID;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public int actualizar(Empleado empleado)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Empleado_Actualizar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleado.EmpleadoID);
                command.Parameters.AddWithValue("@Nombres", empleado.Nombres);
                command.Parameters.AddWithValue("@Apellidos", empleado.Apellidos);
                command.Parameters.AddWithValue("@DNI", empleado.DNI);
                command.Parameters.AddWithValue("@Correo", empleado.Correo);
                command.Parameters.AddWithValue("@Telefono", empleado.Telefono);
                command.Parameters.AddWithValue("@Foto", DBNull.Value);
                command.Parameters.AddWithValue("@RolID", empleado.RolID);
                command.Parameters.AddWithValue("@Licencia",
                    string.IsNullOrEmpty(empleado.Licencia) ? DBNull.Value : empleado.Licencia);
                SqlParameter pAct = new SqlParameter("@Actualizado", SqlDbType.Bit);
                pAct.Direction = ParameterDirection.Output;
                command.Parameters.Add(pAct);
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 50011)
                {
                    return -1;
                }
                return (bool)pAct.Value ? 1 : 0;
            }
        }

        public bool cambiarEstado(int empleadoID, string estado)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Empleado_CambiarEstado", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleadoID);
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
