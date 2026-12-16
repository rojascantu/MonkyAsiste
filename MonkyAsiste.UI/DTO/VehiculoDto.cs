using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.DTO
{
    public class VehiculoDto
    {
        public int VehiculoID { get; set; }
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Anio { get; set; }
        public int Capacidad { get; set; }
        public bool AdaptadoSillaRuedas { get; set; }
        public bool TieneRampa { get; set; }
        public bool TieneAnclajes { get; set; }
        public string Estado { get; set; } = "";

        public static VehiculoDto desde(Vehiculo v)
        {
            VehiculoDto d = new VehiculoDto();
            d.VehiculoID = v.VehiculoID;
            d.Placa = v.Placa;
            d.Marca = v.Marca;
            d.Modelo = v.Modelo;
            d.Anio = v.Anio;
            d.Capacidad = v.Capacidad;
            d.AdaptadoSillaRuedas = v.AdaptadoSillaRuedas;
            d.TieneRampa = v.TieneRampa;
            d.TieneAnclajes = v.TieneAnclajes;
            d.Estado = v.Estado;
            return d;
        }
    }
}
