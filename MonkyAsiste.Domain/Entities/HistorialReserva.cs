namespace MonkyAsiste.Domain.Entities
{
    public class HistorialReserva
    {
        public int HistorialID { get; set; }
        public int ReservaID { get; set; }
        public string EstadoAnterior { get; set; } = "";   // VACIO EN EL PRIMER REGISTRO
        public string EstadoNuevo { get; set; } = "";
        public string UsuarioNombre { get; set; } = "";    // QUIEN HIZO EL CAMBIO
        public DateTime FechaCambio { get; set; }
        public string Observacion { get; set; } = "";
    }
}
