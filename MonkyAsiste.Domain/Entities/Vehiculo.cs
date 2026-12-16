namespace MonkyAsiste.Domain.Entities
{
    public class Vehiculo
    {
        public int VehiculoID { get; set; }
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Anio { get; set; }
        public int Capacidad { get; set; }              // PASAJEROS
        public bool AdaptadoSillaRuedas { get; set; }
        public bool TieneRampa { get; set; }
        public bool TieneAnclajes { get; set; }
        public string Estado { get; set; } = "";        // Disponible / En servicio / En mantenimiento / Inactivo
    }
}
