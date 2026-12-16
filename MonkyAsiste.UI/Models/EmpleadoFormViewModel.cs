using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using MonkyAsiste.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace MonkyAsiste.UI.Models
{
    // DATOS DEL FORMULARIO NUEVO / EDITAR EMPLEADO (CON SUS VALIDACIONES)
    public class EmpleadoFormViewModel
    {
        public int EmpleadoID { get; set; }   // 0 = NUEVO

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(80)]
        public string Nombres { get; set; } = "";

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(80)]
        public string Apellidos { get; set; } = "";

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")]
        public string DNI { get; set; } = "";

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(120)]
        public string Correo { get; set; } = "";

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^[0-9+ ]{7,15}$", ErrorMessage = "Teléfono no válido (7 a 15 dígitos).")]
        public string Telefono { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un rol.")]
        public int RolID { get; set; }

        public string? Licencia { get; set; }   // SOLO CONDUCTORES
        public string? Clave { get; set; }      // SOLO AL REGISTRAR

        [ValidateNever]
        public List<Rol> Roles { get; set; } = new List<Rol>();   // PARA EL COMBO

        public bool EsNuevo => EmpleadoID == 0;
    }
}
