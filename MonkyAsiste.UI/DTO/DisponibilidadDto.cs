namespace MonkyAsiste.UI.DTO
{
    // RESPUESTA DE GET /disponibilidad: LO QUE ESTA LIBRE EN ESE HORARIO
    public class DisponibilidadDto
    {
        public string Fecha { get; set; } = "";
        public string Hora { get; set; } = "";
        public int DuracionMin { get; set; }
        public List<ConductorDto> Conductores { get; set; } = new List<ConductorDto>();
        public List<VehiculoDto> Vehiculos { get; set; } = new List<VehiculoDto>();
    }
}
