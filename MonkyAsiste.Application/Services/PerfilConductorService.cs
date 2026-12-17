using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class PerfilConductorService : IPerfilConductorService
    {
        private const int MaxFotoBytes = 1500 * 1024;   // 1.5 MB (LA PAGINA REDUCE LA FOTO ANTES DE ENVIARLA)
        private readonly IPerfilConductor perfilRepo;
        public PerfilConductorService(IPerfilConductor perfilRepo)
        {
            this.perfilRepo = perfilRepo;
        }

        public PerfilConductor obtener(int empleadoID)
        {
            return perfilRepo.obtener(empleadoID);
        }

        public string guardar(PerfilConductor p)
        {
            p.Idiomas = (p.Idiomas ?? "").Trim();
            p.Preferencias = (p.Preferencias ?? "").Trim();
            p.EmergenciaNombre = (p.EmergenciaNombre ?? "").Trim();
            // SOLO DIGITOS (SE ACEPTAN ESPACIOS, GUIONES Y +)
            p.EmergenciaTelefono = new string((p.EmergenciaTelefono ?? "").Where(char.IsDigit).ToArray());

            if (p.Idiomas.Length < 2) return "Indique al menos un idioma.";
            if (p.Idiomas.Length > 200) return "La lista de idiomas es demasiado larga.";
            if (p.Preferencias.Length < 2) return "Indique al menos una preferencia de viaje.";
            if (p.Preferencias.Length > 300) return "La lista de preferencias es demasiado larga.";
            if (p.EmergenciaNombre.Length < 3 || p.EmergenciaNombre.Length > 100) return "Indique el nombre del contacto de emergencia.";
            if (p.EmergenciaTelefono.Length < 7 || p.EmergenciaTelefono.Length > 15) return "El teléfono de emergencia debe tener entre 7 y 15 dígitos.";
            if (p.LicenciaVence == null) return "Indique la fecha de vencimiento de su licencia.";
            DateTime hoy = DateTime.UtcNow.AddHours(-5).Date;   // HORA DE LIMA
            if (p.LicenciaVence.Value.Date < hoy) return "La licencia está vencida. Renuévela para poder recibir servicios.";
            if (p.LicenciaVence.Value.Date > hoy.AddYears(15)) return "La fecha de vencimiento de la licencia no es válida.";

            perfilRepo.guardar(p);
            return "";
        }

        public string guardarFoto(int empleadoID, byte[] datos)
        {
            if (datos == null || datos.Length == 0) return "Seleccione una foto.";
            if (datos.Length > MaxFotoBytes) return "La foto pesa demasiado (máximo 1.5 MB).";

            // SE VALIDA EL CONTENIDO REAL, NO SOLO LA EXTENSION
            string? tipo = null;
            if (datos.Length > 3 && datos[0] == 0xFF && datos[1] == 0xD8 && datos[2] == 0xFF) tipo = "image/jpeg";
            else if (datos.Length > 8 && datos[0] == 0x89 && datos[1] == 0x50 && datos[2] == 0x4E && datos[3] == 0x47) tipo = "image/png";
            else if (datos.Length > 12 && datos[0] == 0x52 && datos[1] == 0x49 && datos[2] == 0x46 && datos[3] == 0x46
                     && datos[8] == 0x57 && datos[9] == 0x45 && datos[10] == 0x42 && datos[11] == 0x50) tipo = "image/webp";
            if (tipo == null) return "La foto debe ser JPG, PNG o WEBP.";

            perfilRepo.guardarFoto(empleadoID, datos, tipo);
            return "";
        }

        public byte[]? obtenerFoto(int empleadoID, out string tipo)
        {
            return perfilRepo.obtenerFoto(empleadoID, out tipo);
        }
    }
}
