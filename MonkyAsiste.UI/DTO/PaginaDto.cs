namespace MonkyAsiste.UI.DTO
{
    public class PaginaDto<T>
    {
        public int Total { get; set; }
        public int Pagina { get; set; }
        public int TamanoPagina { get; set; }
        public int TotalPaginas => Total == 0 ? 1 : (int)Math.Ceiling(Total / (double)TamanoPagina);
        public List<T> Datos { get; set; } = new List<T>();
    }
}
