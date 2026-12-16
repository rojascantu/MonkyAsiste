using System.ComponentModel.DataAnnotations;

namespace MonkyAsiste.UI.DTO
{
    // DATOS QUE ENVIA EL CLIENTE EN POST (CREAR) Y PUT (ACTUALIZAR)
    public class ReservaGuardarDto
    {
        [Required(ErrorMessage = "El nombre del pasajero es obligatorio.")]
        [StringLength(120)]
        public string PasajeroNombre { get; set; } = "";

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^[0-9+ ]{7,15}$", ErrorMessage = "Teléfono no válido (7 a 15 dígitos).")]
        public string PasajeroTelefono { get; set; } = "";

        [Required(ErrorMessage = "El canal es obligatorio (WhatsApp o Chat con asesor).")]
        public string CanalSolicitud { get; set; } = "";

        [Required(ErrorMessage = "El tipo de servicio es obligatorio.")]
        public string TipoServicio { get; set; } = "";

        [Required(ErrorMessage = "La fecha es obligatoria (aaaa-mm-dd).")]
        public DateTime? FechaServicio { get; set; }

        // FORMATO "HH:mm", POR EJEMPLO "09:30"
        [Required(ErrorMessage = "La hora es obligatoria (HH:mm).")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Hora no válida. Use el formato HH:mm.")]
        public string? HoraServicio { get; set; }

        [Range(15, 720, ErrorMessage = "La duración debe estar entre 15 y 720 minutos.")]
        public int DuracionEstimadaMin { get; set; } = 120;

        [Required(ErrorMessage = "El origen es obligatorio.")]
        [StringLength(200)]
        public string Origen { get; set; } = "";

        [Required(ErrorMessage = "El destino es obligatorio.")]
        [StringLength(200)]
        public string Destino { get; set; } = "";

        [StringLength(60)]
        public string? TipoApoyo { get; set; }

        public bool UsaSillaRuedas { get; set; }
        public bool UsaMuletas { get; set; }
        public bool UsaAndador { get; set; }
        public bool RequiereRampa { get; set; }
        public bool RequiereAyudaAbordaje { get; set; }

        [Range(0, 10, ErrorMessage = "Los acompañantes deben ser entre 0 y 10.")]
        public int CantAcompanantes { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string? Observaciones { get; set; }
    }
}
