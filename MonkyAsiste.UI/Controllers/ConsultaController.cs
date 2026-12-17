using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers
{
    // Página pública: el pasajero ve su reserva con el número y su teléfono
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ConsultaController : Controller
    {
        private readonly IConfiguration configuration;
        private readonly ReservaModel reservaModel;
        private readonly VehiculoModel vehiculoModel;
        private readonly HistorialModel historialModel;
        private readonly NotificadorTiempoReal notificador;
        public ConsultaController(IConfiguration configuration, ReservaModel reservaModel,
                                  VehiculoModel vehiculoModel, HistorialModel historialModel,
                                  NotificadorTiempoReal notificador)
        {
            this.notificador = notificador;
            this.configuration = configuration;
            this.reservaModel = reservaModel;
            this.vehiculoModel = vehiculoModel;
            this.historialModel = historialModel;
        }

        [HttpGet]
        [EnableRateLimiting("consultaWeb")]
        public IActionResult Index(int? reserva, string? tel)
        {
            ViewBag.WhatsApp = configuration["Contacto:WhatsApp"] ?? "";
            ConsultaViewModel vm = new ConsultaViewModel { ReservaID = reserva, Telefono = tel ?? "" };

            if (reserva == null && string.IsNullOrWhiteSpace(tel))
                return View(vm);

            vm.Buscado = true;
            string tel9 = ultimos9(tel);
            if (reserva == null || reserva <= 0 || tel9 == "")
            {
                vm.Error = "Escriba el N.º de reserva y su teléfono de 9 dígitos.";
                return View(vm);
            }

            Reserva? r = reservaModel.obtenerPorID(reserva.Value);
            if (r == null || ultimos9(r.PasajeroTelefono) != tel9)
            {
                vm.Error = "No encontramos una reserva con esos datos. Revise el número y el teléfono.";
                return View(vm);
            }

            vm.Encontrada = r;
            if (r.VehiculoID > 0 && (r.Estado == "Asignada" || r.Estado == "En curso" || r.Estado == "Finalizada"))
                vm.Vehiculo = vehiculoModel.obtenerPorID(r.VehiculoID);
            vm.Historial = historialModel.listarPorReserva(r.ReservaID);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("consultaWeb")]
        public IActionResult Confirmar(int reserva, string? tel)
        {
            Reserva? r = reservaModel.obtenerPorID(reserva);
            string tel9 = ultimos9(tel);
            if (r != null && tel9 != "" && ultimos9(r.PasajeroTelefono) == tel9
                && historialModel.confirmarPasajero(reserva))
            {
                notificador.avisar(reserva, "Pasajero confirmó",
                    "Reserva N.º " + reserva + " de " + r.PasajeroNombre + ".", MonkyHub.Operadores);
            }
            return RedirectToAction("Index", new { reserva, tel });
        }

        private static string ultimos9(string? telefono)
        {
            string digitos = new string((telefono ?? "").Where(char.IsDigit).ToArray());
            return digitos.Length >= 9 ? digitos.Substring(digitos.Length - 9) : "";
        }
    }
}
