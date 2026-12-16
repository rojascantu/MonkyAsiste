using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.DTO
{
    // RESPUESTA DE GET /reservas/{id} Y DE POST / PUT (TODOS LOS DATOS)
    public class ReservaDto
    {
        public int ReservaID { get; set; }
        public string PasajeroNombre { get; set; } = "";
        public string PasajeroTelefono { get; set; } = "";
        public string CanalSolicitud { get; set; } = "";
        public string TipoServicio { get; set; } = "";
        public string Fecha { get; set; } = "";            // aaaa-mm-dd
        public string Hora { get; set; } = "";             // HH:mm
        public int DuracionEstimadaMin { get; set; }
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public string TipoApoyo { get; set; } = "";
        public bool UsaSillaRuedas { get; set; }
        public bool UsaMuletas { get; set; }
        public bool UsaAndador { get; set; }
        public bool RequiereRampa { get; set; }
        public bool RequiereAyudaAbordaje { get; set; }
        public int CantAcompanantes { get; set; }
        public string Observaciones { get; set; } = "";
        public string Asesor { get; set; } = "";
        public int? ConductorID { get; set; }              // null = SIN ASIGNAR
        public string Conductor { get; set; } = "";
        public int? VehiculoID { get; set; }
        public string VehiculoPlaca { get; set; } = "";
        public string Estado { get; set; } = "";

        // CONVIERTE LA ENTIDAD EN DTO (LA API NUNCA DEVUELVE LA ENTIDAD DIRECTAMENTE)
        public static ReservaDto desde(Reserva r)
        {
            ReservaDto d = new ReservaDto();
            d.ReservaID = r.ReservaID;
            d.PasajeroNombre = r.PasajeroNombre;
            d.PasajeroTelefono = r.PasajeroTelefono;
            d.CanalSolicitud = r.CanalSolicitud;
            d.TipoServicio = r.TipoServicio;
            d.Fecha = r.FechaServicio.ToString("yyyy-MM-dd");
            d.Hora = r.HoraServicio.ToString(@"hh\:mm");
            d.DuracionEstimadaMin = r.DuracionEstimadaMin;
            d.Origen = r.Origen;
            d.Destino = r.Destino;
            d.TipoApoyo = r.TipoApoyo;
            d.UsaSillaRuedas = r.UsaSillaRuedas;
            d.UsaMuletas = r.UsaMuletas;
            d.UsaAndador = r.UsaAndador;
            d.RequiereRampa = r.RequiereRampa;
            d.RequiereAyudaAbordaje = r.RequiereAyudaAbordaje;
            d.CantAcompanantes = r.CantAcompanantes;
            d.Observaciones = r.Observaciones;
            d.Asesor = r.AsesorNombre;
            d.ConductorID = r.ConductorID == 0 ? null : r.ConductorID;
            d.Conductor = r.ConductorNombre;
            d.VehiculoID = r.VehiculoID == 0 ? null : r.VehiculoID;
            d.VehiculoPlaca = r.VehiculoPlaca;
            d.Estado = r.Estado;
            return d;
        }
    }

    // RESPUESTA DE GET /reservas (LISTADO: SOLO LO NECESARIO)
    public class ReservaResumenDto
    {
        public int ReservaID { get; set; }
        public string PasajeroNombre { get; set; } = "";
        public string PasajeroTelefono { get; set; } = "";
        public string CanalSolicitud { get; set; } = "";
        public string TipoServicio { get; set; } = "";
        public string Fecha { get; set; } = "";
        public string Hora { get; set; } = "";
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Conductor { get; set; } = "";
        public string VehiculoPlaca { get; set; } = "";

        public static ReservaResumenDto desde(Reserva r)
        {
            ReservaResumenDto d = new ReservaResumenDto();
            d.ReservaID = r.ReservaID;
            d.PasajeroNombre = r.PasajeroNombre;
            d.PasajeroTelefono = r.PasajeroTelefono;
            d.CanalSolicitud = r.CanalSolicitud;
            d.TipoServicio = r.TipoServicio;
            d.Fecha = r.FechaServicio.ToString("yyyy-MM-dd");
            d.Hora = r.HoraServicio.ToString(@"hh\:mm");
            d.Origen = r.Origen;
            d.Destino = r.Destino;
            d.Estado = r.Estado;
            d.Conductor = r.ConductorNombre;
            d.VehiculoPlaca = r.VehiculoPlaca;
            return d;
        }
    }
}
