using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // DATOS QUE LA VISTA "RESERVAS" NECESITA (LISTA + FILTROS + PAGINACION)
    public class ReservasViewModel
    {
        // ESTADOS QUE EXISTEN EN LA BD (PARA EL FILTRO)
        public static readonly string[] Estados = { "Pendiente", "Confirmada", "Asignada", "En curso", "Finalizada", "Cancelada" };

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
        public string? Buscar { get; set; }
        public string? Estado { get; set; }
        public DateTime? Fecha { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 10;
        public int TotalRegistros { get; set; }

        public int TotalPaginas => TotalRegistros == 0 ? 1 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);

        // CLASE CSS DE LA ETIQUETA SEGUN EL ESTADO (SE REUTILIZA EN OTRAS VISTAS)
        public static string claseEstado(string estado)
        {
            switch (estado)
            {
                case "Pendiente": return "etiqueta-ama";
                case "Confirmada": return "etiqueta-azul";
                case "Asignada": return "etiqueta-mor";
                case "En curso": return "etiqueta-cur";
                case "Finalizada": return "etiqueta-ok";
                case "Cancelada": return "etiqueta-roj";
                default: return "etiqueta-off";
            }
        }
    }
}
