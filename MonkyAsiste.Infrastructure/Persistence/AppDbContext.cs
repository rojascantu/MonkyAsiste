using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MonkyAsiste.Infrastructure.Persistence
{
    // Abre la conexión con la base de datos (reintenta si Azure está "dormido")
    public class AppDbContext
    {
        private readonly IConfiguration config;
        public AppDbContext(IConfiguration config)
        {
            this.config = config;
        }
        public SqlConnection getConexion()
        {
            var cadena = new SqlConnectionStringBuilder(config.GetConnectionString("MiConexion"));
            if (cadena.ConnectTimeout < 60) cadena.ConnectTimeout = 60;
            if (cadena.ConnectRetryCount < 3) cadena.ConnectRetryCount = 3;
            if (cadena.ConnectRetryInterval < 10) cadena.ConnectRetryInterval = 10;
            SqlConnection conexion = new SqlConnection(cadena.ConnectionString);
            conexion.Open();
            return conexion;
        }
    }
}
