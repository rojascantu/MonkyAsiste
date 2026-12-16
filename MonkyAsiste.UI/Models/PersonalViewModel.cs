using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS QUE LA VISTA "PERSONAL" NECESITA (LISTA + FILTROS + PAGINACION)
    public class PersonalViewModel
    {
        public List<Empleado> Empleados { get; set; } = new List<Empleado>();
        public List<Rol> Roles { get; set; } = new List<Rol>();   // PARA EL COMBO DE FILTRO
        public string? Buscar { get; set; }
        public int? RolID { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 10;
        public int TotalRegistros { get; set; }

        public int TotalPaginas => TotalRegistros == 0 ? 1 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
    }
}
