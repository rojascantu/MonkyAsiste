namespace MonkyAsiste.UI.Models
{
    // HORA DE LIMA (UTC-5, SIN HORARIO DE VERANO), SIN IMPORTAR DONDE ESTE EL SERVIDOR (AZURE USA UTC)
    public static class HoraLima
    {
        public static DateTime Ahora => DateTime.UtcNow.AddHours(-5);
        public static DateTime Hoy => Ahora.Date;
    }
}
