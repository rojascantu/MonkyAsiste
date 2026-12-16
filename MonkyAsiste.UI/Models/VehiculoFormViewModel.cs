using System.ComponentModel.DataAnnotations;

namespace MonkyAsiste.UI.Models
{
    // DATOS DEL FORMULARIO NUEVO / EDITAR VEHICULO
    public class VehiculoFormViewModel
    {
        public int VehiculoID { get; set; }   // 0 = NUEVO

        [Required(ErrorMessage = "La placa es obligatoria.")]
        [RegularExpression(@"^[A-Za-z0-9-]{6,10}$", ErrorMessage = "Placa no válida (6 a 10 letras, números o guion).")]
        public string Placa { get; set; } = "";

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(40)]
        public string Marca { get; set; } = "";

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(40)]
        public string Modelo { get; set; } = "";

        [Range(1990, 2100, ErrorMessage = "El año debe estar entre 1990 y 2100.")]
        public int Anio { get; set; }

        [Range(1, 50, ErrorMessage = "La capacidad debe estar entre 1 y 50 pasajeros.")]
        public int Capacidad { get; set; }

        public bool AdaptadoSillaRuedas { get; set; }
        public bool TieneRampa { get; set; }
        public bool TieneAnclajes { get; set; }

        public bool EsNuevo => VehiculoID == 0;
    }
}
