using System.ComponentModel.DataAnnotations;

namespace MonkyAsiste.UI.Models
{
    public class ReservaWebViewModel
    {
        [Required(ErrorMessage = "Escriba el nombre del pasajero."), StringLength(120)]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "Escriba un teléfono."), RegularExpression(@"^[0-9+ ]{7,15}$", ErrorMessage = "Teléfono no válido.")]
        public string Telefono { get; set; } = "";

        [Required(ErrorMessage = "Seleccione el tipo de servicio.")]
        public string TipoServicio { get; set; } = "";

        [Required(ErrorMessage = "Indique la fecha.")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Indique la hora.")]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "Indique el origen."), StringLength(200)]
        public string Origen { get; set; } = "";

        [Required(ErrorMessage = "Indique el destino."), StringLength(200)]
        public string Destino { get; set; } = "";

        [StringLength(300)]
        public string? Indicaciones { get; set; }

        public string? SitioWeb { get; set; }
    }
}
