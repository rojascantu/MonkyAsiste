using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.DTO
{
    // NO SE EXPONEN DNI NI CORREO: LA API SOLO DEVUELVE LO NECESARIO PARA OPERAR
    public class ConductorDto
    {
        public int EmpleadoID { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Licencia { get; set; } = "";
        public string Estado { get; set; } = "";

        public static ConductorDto desde(Empleado e)
        {
            ConductorDto d = new ConductorDto();
            d.EmpleadoID = e.EmpleadoID;
            d.NombreCompleto = e.NombreCompleto;
            d.Telefono = e.Telefono;
            d.Licencia = e.Licencia;
            d.Estado = e.Estado;
            return d;
        }
    }
}
