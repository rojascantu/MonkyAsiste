using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class PerfilConductorRepository : IPerfilConductor
    {
        private readonly AppDbContext context;
        public PerfilConductorRepository(AppDbContext context)
        {
            this.context = context;
        }

        // ORDEN: 0 EmpleadoID, 1 Idiomas, 2 Preferencias, 3 EmergenciaNombre, 4 EmergenciaTelefono,
        //        5 LicenciaVence, 6 TieneFoto, 7 Completo, 8 Habilitado
        public PerfilConductor obtener(int empleadoID)
        {
            PerfilConductor perfil = new PerfilConductor();
            perfil.EmpleadoID = empleadoID;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Perfil_Obtener", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        perfil.Idiomas = dr.GetString(1);
                        perfil.Preferencias = dr.GetString(2);
                        perfil.EmergenciaNombre = dr.GetString(3);
                        perfil.EmergenciaTelefono = dr.GetString(4);
                        perfil.LicenciaVence = dr.IsDBNull(5) ? null : dr.GetDateTime(5);
                        perfil.TieneFoto = dr.GetBoolean(6);
                        perfil.Completo = dr.GetBoolean(7);
                        perfil.Habilitado = dr.GetBoolean(8);
                    }
                }
            }
            return perfil;
        }

        public void guardar(PerfilConductor perfil)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Perfil_Guardar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", perfil.EmpleadoID);
                command.Parameters.AddWithValue("@Idiomas", perfil.Idiomas);
                command.Parameters.AddWithValue("@Preferencias", perfil.Preferencias);
                command.Parameters.AddWithValue("@EmergenciaNombre", perfil.EmergenciaNombre);
                command.Parameters.AddWithValue("@EmergenciaTelefono", perfil.EmergenciaTelefono);
                command.Parameters.AddWithValue("@LicenciaVence", (object?)perfil.LicenciaVence ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        public void guardarFoto(int empleadoID, byte[] datos, string tipo)
        {
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Perfil_GuardarFoto", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                command.Parameters.Add("@Foto", SqlDbType.VarBinary, -1).Value = datos;
                command.Parameters.AddWithValue("@FotoTipo", tipo);
                command.ExecuteNonQuery();
            }
        }

        public byte[]? obtenerFoto(int empleadoID, out string tipo)
        {
            tipo = "";
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Perfil_Foto", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    tipo = dr.GetString(1);
                    return (byte[])dr[0];
                }
            }
        }
    }
}
