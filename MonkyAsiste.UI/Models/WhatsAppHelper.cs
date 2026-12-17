using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    // ARMA LOS ENLACES wa.me PARA ESCRIBIRLE AL PASAJERO (EL ASESOR SOLO PRESIONA ENVIAR)
    public static class WhatsAppHelper
    {
        // DEJA SOLO NUMEROS Y AGREGA 51 (PERU). SI NO ES VALIDO DEVUELVE ""
        public static string telefonoPeru(string telefono)
        {
            string digitos = new string((telefono ?? "").Where(char.IsDigit).ToArray());
            if (digitos.Length == 9 && digitos.StartsWith("9")) return "51" + digitos;
            if (digitos.Length == 11 && digitos.StartsWith("519")) return digitos;
            return "";
        }

        // MENSAJE DE RESERVA CONFIRMADA (SIN DATOS DE CONDUCTOR TODAVIA)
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

        // MENSAJE DE RESERVA PROGRAMADA CON CONDUCTOR, VEHICULO Y LINK PARA VER/CONFIRMAR EN LA WEB
        // urlBase EJEMPLO: https://miapp.azurewebsites.net
        public static string enlaceAsignacion(Reserva r, Empleado conductor, Vehiculo vehiculo, string urlBase)
        {
            string tel = telefonoPeru(r.PasajeroTelefono);
            if (tel == "") return "";

            // LINK PUBLICO (SE CREA EN LA ETAPA 3): RESERVA + TELEFONO DE 9 DIGITOS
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
