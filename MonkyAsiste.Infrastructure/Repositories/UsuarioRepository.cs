using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuario
    {
        private readonly AppDbContext context;
        public UsuarioRepository(AppDbContext context)
        {
            this.context = context;
        }

        public Usuario? obtenerPorCorreo(string correo)
        {
            Usuario? usuario = null;
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Usuario_ObtenerPorCorreo", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Correo", correo);
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    if (dr.Read())
                    {   // ORDEN: 0 UsuarioID, 1 Correo, 2 Clave, 3 EmpleadoID, 4 RolNombre, 5 NombreCompleto
                        usuario = new Usuario();
                        usuario.UsuarioID = dr.GetInt32(0);
                        usuario.Correo = dr.GetString(1);
                        usuario.Clave = dr.GetString(2);
                        usuario.EmpleadoID = dr.GetInt32(3);
                        usuario.RolNombre = dr.GetString(4);
                        usuario.NombreCompleto = dr.GetString(5);
                    }
                }
            }
            return usuario;
        }
    }
}
