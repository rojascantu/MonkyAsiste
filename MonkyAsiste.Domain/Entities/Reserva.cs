namespace MonkyAsiste.Domain.Entities
{
    public class Reserva
    {
        public int ReservaID { get; set; }
        // PASAJERO
        public string PasajeroNombre { get; set; } = "";
        public string PasajeroTelefono { get; set; } = "";
        // SOLICITUD
        public string CanalSolicitud { get; set; } = "";     // WhatsApp / Chat con asesor
        public string TipoServicio { get; set; } = "";
        public DateTime FechaServicio { get; set; }
        public TimeSpan HoraServicio { get; set; }
        public int DuracionEstimadaMin { get; set; } = 120;
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        // ASISTENCIA
        public string TipoApoyo { get; set; } = "";
        public bool UsaSillaRuedas { get; set; }
        public bool UsaMuletas { get; set; }
        public bool UsaAndador { get; set; }
        public bool RequiereRampa { get; set; }
        public bool RequiereAyudaAbordaje { get; set; }
        public int CantAcompanantes { get; set; }
        public string Observaciones { get; set; } = "";
        // OPERACION (SOLO LECTURA EN EL LISTADO)
        public int ConductorID { get; set; }                 // 0 = SIN ASIGNAR
        public string ConductorNombre { get; set; } = "";
        public int VehiculoID { get; set; }                  // 0 = SIN ASIGNAR
        public string VehiculoPlaca { get; set; } = "";
        public string AsesorNombre { get; set; } = "";
        public string Estado { get; set; } = "";
        public DateTime FechaRegistro { get; set; }          // SOLO LECTURA (DETALLE)
    }
}
