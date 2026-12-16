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
            // AZURE SQL PUEDE ESTAR PAUSADA: LA PRIMERA CONEXION TARDA EN DESPERTARLA. SE DA MAS TIEMPO Y SE REINTENTA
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
