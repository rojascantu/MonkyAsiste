using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MonkyAsiste.Infrastructure.Persistence
{
    public class AppDbContext
    {
        private readonly IConfiguration config;
        public AppDbContext(IConfiguration config)
        {   // PERMITE LEER EL APPSETTINGS.JSON
            this.config = config;
        }
        // OBTENER UNA CONEXION ABIERTA A LA BD
        public SqlConnection getConexion()
        {
            SqlConnection conexion = new SqlConnection(config.GetConnectionString("MiConexion"));
            conexion.Open();
            return conexion;
        }
    }
}
