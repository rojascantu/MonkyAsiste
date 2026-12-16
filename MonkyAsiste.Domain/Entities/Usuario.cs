namespace MonkyAsiste.Domain.Entities
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public int EmpleadoID { get; set; }
        public string Correo { get; set; } = "";
        public string Clave { get; set; } = "";          // HASH BCRYPT
        public string RolNombre { get; set; } = "";      // VIENE DEL EMPLEADO
        public string NombreCompleto { get; set; } = ""; // VIENE DEL EMPLEADO
    }
}
