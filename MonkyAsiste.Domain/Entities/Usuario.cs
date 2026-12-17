namespace MonkyAsiste.Domain.Entities
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public int EmpleadoID { get; set; }
        public string Correo { get; set; } = "";
        public string Clave { get; set; } = "";
        public string RolNombre { get; set; } = "";
        public string NombreCompleto { get; set; } = "";
    }
}
