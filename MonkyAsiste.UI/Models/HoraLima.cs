namespace MonkyAsiste.UI.Models
{
    // Usamos la hora de Lima aunque el servidor esté en otro país
    public static class HoraLima
    {
        public static DateTime Ahora => DateTime.UtcNow.AddHours(-5);
        public static DateTime Hoy => Ahora.Date;
    }
}
