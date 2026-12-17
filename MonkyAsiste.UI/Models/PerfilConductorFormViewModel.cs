using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class PerfilConductorFormViewModel
    {
        public static readonly string[] Idiomas = { "Español", "Inglés", "Quechua", "Portugués" };
        public static readonly string[] Preferencias =
        {
            "Adultos mayores", "Silla de ruedas", "Muletas o andador", "Citas médicas",
            "Terapias", "Paseos", "Aeropuerto", "Viajes largos"
        };

        public int EmpleadoID { get; set; }
        public List<string> IdiomasSel { get; set; } = new();
        public string? IdiomasOtros { get; set; }
        public List<string> PreferenciasSel { get; set; } = new();
        public string? PreferenciasOtras { get; set; }
        public string EmergenciaNombre { get; set; } = "";
        public string EmergenciaTelefono { get; set; } = "";
        public DateTime? LicenciaVence { get; set; }

        // SOLO LECTURA (VIENEN DE LA BD)
        public bool TieneFoto { get; set; }
        public bool Completo { get; set; }
        public bool Habilitado { get; set; }

        // DE LA BD AL FORMULARIO: LO QUE COINCIDE CON UNA OPCION SE MARCA, EL RESTO VA A "OTROS"
        public static PerfilConductorFormViewModel desdePerfil(PerfilConductor p)
        {
            var vm = new PerfilConductorFormViewModel();
            vm.EmpleadoID = p.EmpleadoID;
            vm.EmergenciaNombre = p.EmergenciaNombre;
            vm.EmergenciaTelefono = p.EmergenciaTelefono;
            vm.LicenciaVence = p.LicenciaVence;
            vm.TieneFoto = p.TieneFoto;
            vm.Completo = p.Completo;
            vm.Habilitado = p.Habilitado;
            separar(p.Idiomas, Idiomas, vm.IdiomasSel, out string otros1);
            vm.IdiomasOtros = otros1;
            separar(p.Preferencias, Preferencias, vm.PreferenciasSel, out string otros2);
            vm.PreferenciasOtras = otros2;
            return vm;
        }

        // DEL FORMULARIO A LA ENTIDAD (EL EmpleadoID SIEMPRE SALE DE LA SESION)
        public PerfilConductor aPerfil(int empleadoID)
        {
            var p = new PerfilConductor();
            p.EmpleadoID = empleadoID;
            p.Idiomas = unir(IdiomasSel, Idiomas, IdiomasOtros);
            p.Preferencias = unir(PreferenciasSel, Preferencias, PreferenciasOtras);
            p.EmergenciaNombre = EmergenciaNombre ?? "";
            p.EmergenciaTelefono = EmergenciaTelefono ?? "";
            p.LicenciaVence = LicenciaVence;
            return p;
        }

        private static void separar(string texto, string[] opciones, List<string> marcadas, out string otros)
        {
            var resto = new List<string>();
            foreach (string parte in texto.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string? conocida = opciones.FirstOrDefault(o => o.Equals(parte, StringComparison.OrdinalIgnoreCase));
                if (conocida != null) marcadas.Add(conocida); else resto.Add(parte);
            }
            otros = string.Join(", ", resto);
        }

        private static string unir(List<string>? marcadas, string[] opciones, string? otros)
        {
            var lista = (marcadas ?? new List<string>()).Where(m => opciones.Contains(m)).ToList();
            if (!string.IsNullOrWhiteSpace(otros))
                lista.AddRange(otros.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            return string.Join(", ", lista);
        }
    }
}
