using Microsoft.Data.SqlClient;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using System.Data;

namespace MonkyAsiste.Infrastructure.Repositories
{
    public class RolRepository : IRol
    {
        private readonly AppDbContext context;
        public RolRepository(AppDbContext context)
        {
            this.context = context;
        }

        public List<Rol> listar()
        {
            List<Rol> roles = new List<Rol>();
            using (SqlConnection con = context.getConexion())
            using (SqlCommand command = new SqlCommand("SP_Rol_Listar", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader dr = command.ExecuteReader())
                {
                    while (dr.Read()) // LEE FILA POR FILA Y CONVIERTE A C#
                    {
                        Rol rol = new Rol();
                        rol.RolID = dr.GetInt32(0);
                        rol.Nombre = dr.GetString(1);
                        rol.Descripcion = dr.GetString(2);
                        roles.Add(rol);
                    }
                }
            }
            return roles;
        }
    }
}
