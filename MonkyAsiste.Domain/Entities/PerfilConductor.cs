namespace MonkyAsiste.Domain.Entities
{
    public class PerfilConductor
    {
        public int EmpleadoID { get; set; }
        public string Idiomas { get; set; } = "";
        public string Preferencias { get; set; } = "";
        public string EmergenciaNombre { get; set; } = "";
        public string EmergenciaTelefono { get; set; } = "";
        public DateTime? LicenciaVence { get; set; }
        public bool TieneFoto { get; set; }
        public bool Completo { get; set; }      // TIENE TODOS LOS DATOS
        public bool Habilitado { get; set; }    // COMPLETO Y LICENCIA VIGENTE (PUEDE RECIBIR SERVICIOS)
    }
}
