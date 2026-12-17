using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // Arma el mensaje de WhatsApp para el pasajero
    public static class WhatsAppHelper
    {
        public static string telefonoPeru(string telefono)
        {
            string digitos = new string((telefono ?? "").Where(char.IsDigit).ToArray());
            if (digitos.Length == 9 && digitos.StartsWith("9")) return "51" + digitos;
            if (digitos.Length == 11 && digitos.StartsWith("519")) return digitos;
            return "";
        }

        public static string enlaceConfirmacion(Reserva r)
        {
            string tel = telefonoPeru(r.PasajeroTelefono);
            if (tel == "") return "";

            string texto =
                "Hola " + r.PasajeroNombre + ", le saludamos de Monky Asiste.\n" +
                "Su reserva N.º " + r.ReservaID + " está *CONFIRMADA*.\n\n" +
                "Servicio: " + r.TipoServicio + "\n" +
                "Fecha: " + r.FechaServicio.ToString("dd/MM/yyyy") + "\n" +
                "Hora: " + r.HoraServicio.ToString(@"hh\:mm") + "\n" +
                "Origen: " + r.Origen + "\n" +
                "Destino: " + r.Destino + "\n\n" +
                "En breve le enviaremos los datos de su conductor y vehículo.";

            return "https://wa.me/" + tel + "?text=" + Uri.EscapeDataString(texto);
        }

        public static string enlaceAsignacion(Reserva r, Empleado conductor, Vehiculo vehiculo, string urlBase)
        {
            string tel = telefonoPeru(r.PasajeroTelefono);
            if (tel == "") return "";

            string linkWeb = urlBase + "/Consulta?reserva=" + r.ReservaID + "&tel=" + tel.Substring(2);

            string texto =
                "Hola " + r.PasajeroNombre + ", le saludamos de Monky Asiste.\n" +
                "Su reserva N.º " + r.ReservaID + " está *CONFIRMADA y PROGRAMADA*.\n\n" +
                "Servicio: " + r.TipoServicio + "\n" +
                "Fecha: " + r.FechaServicio.ToString("dd/MM/yyyy") + "\n" +
                "Hora: " + r.HoraServicio.ToString(@"hh\:mm") + "\n" +
                "Origen: " + r.Origen + "\n" +
                "Destino: " + r.Destino + "\n\n" +
                "*Su conductor*\n" +
                "Nombre: " + conductor.Nombres + " " + conductor.Apellidos + "\n" +
                "Teléfono: " + conductor.Telefono + "\n" +
                "Vehículo: " + vehiculo.Marca + " " + vehiculo.Modelo + "\n" +
                "Placa: " + vehiculo.Placa + "\n\n" +
                "Revise y confirme su reserva aquí:\n" + linkWeb;

            return "https://wa.me/" + tel + "?text=" + Uri.EscapeDataString(texto);
        }
    }
}
