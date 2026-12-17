namespace MonkyAsiste.Domain.Entities
{
    public class Empleado
    {
        public int EmpleadoID { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string DNI { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Foto { get; set; } = "";
        public int RolID { get; set; }
        public string RolNombre { get; set; } = "";
        public string Licencia { get; set; } = "";
        public string Estado { get; set; } = "";

        public string NombreCompleto => Apellidos + ", " + Nombres;
    }
}
