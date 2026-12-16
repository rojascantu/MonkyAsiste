using System.ComponentModel.DataAnnotations;

namespace MonkyAsiste.UI.Models
{
    // DATOS DEL FORMULARIO "NUEVA RESERVA"
    public class ReservaFormViewModel
    {
        // OPCIONES PERMITIDAS (CANAL COINCIDE CON EL CHECK DE LA BD)
        public static readonly string[] Canales = { "WhatsApp", "Chat con asesor", "Web" };
        public static readonly string[] TiposServicio =
        {
            "Cita médica", "Terapia o rehabilitación", "Visita a hospital o centro médico",
            "Traslado a centro especializado", "Actividad recreativa",
            "Compras y actividades cotidianas", "Otro"
        };

        // 0 = RESERVA NUEVA; > 0 = SE ESTA EDITANDO
        public int ReservaID { get; set; }
        public bool EsNuevo => ReservaID == 0;

        // PASAJERO
        [Required(ErrorMessage = "El nombre del pasajero es obligatorio.")]
        [StringLength(120)]
        public string PasajeroNombre { get; set; } = "";

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^[0-9+ ]{7,15}$", ErrorMessage = "Teléfono no válido (7 a 15 dígitos).")]
        public string PasajeroTelefono { get; set; } = "";

        // SOLICITUD
        [Required(ErrorMessage = "Seleccione el canal de recepción.")]
        public string CanalSolicitud { get; set; } = "";

        [Required(ErrorMessage = "Seleccione el tipo de servicio.")]
        public string TipoServicio { get; set; } = "";

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        public DateTime? FechaServicio { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria.")]
        public TimeSpan? HoraServicio { get; set; }

        [Range(15, 720, ErrorMessage = "La duración debe estar entre 15 y 720 minutos.")]
        public int DuracionEstimadaMin { get; set; } = 120;

        [Required(ErrorMessage = "El origen es obligatorio.")]
        [StringLength(200)]
        public string Origen { get; set; } = "";

        [Required(ErrorMessage = "El destino es obligatorio.")]
        [StringLength(200)]
        public string Destino { get; set; } = "";

        // ASISTENCIA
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
