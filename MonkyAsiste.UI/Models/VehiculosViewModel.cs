using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS QUE LA VISTA "VEHICULOS" NECESITA (LISTA + FILTROS + PAGINACION)
    public class VehiculosViewModel
    {
        // ESTADOS QUE EXISTEN EN LA BD (PARA EL FILTRO)
        public static readonly string[] Estados = { "Disponible", "En servicio", "En mantenimiento", "Inactivo" };

        public List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
        public string? Buscar { get; set; }
        public string? Estado { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 10;
        public int TotalRegistros { get; set; }

        public int TotalPaginas => TotalRegistros == 0 ? 1 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
    }
}
