using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers
{
    // PAGINA PUBLICA (LANDING): NO REQUIERE INICIAR SESION
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IConfiguration configuration;
        private readonly ReservaModel reservaModel;
        private readonly IUsuario usuarioRepo;
        private readonly NotificadorTiempoReal notificador;
        public HomeController(IConfiguration configuration, ReservaModel reservaModel,
                              IUsuario usuarioRepo, NotificadorTiempoReal notificador)
        {
            this.reservaModel = reservaModel;
            this.usuarioRepo = usuarioRepo;
            this.notificador = notificador;
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            // EL NUMERO SE CAMBIA EN appsettings.json O EN LAS VARIABLES DE ENTORNO DE AZURE
            ViewBag.WhatsApp = configuration["Contacto:WhatsApp"] ?? "";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("reservaWeb")]
        public IActionResult Reservar(ReservaWebViewModel vm)
        {
            if (!ModelState.IsValid)
                return fallo(ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage);
            if (!string.IsNullOrEmpty(vm.SitioWeb))
                return fallo("No se pudo registrar la solicitud.");
            if (!ReservaFormViewModel.TiposServicio.Contains(vm.TipoServicio))
                return fallo("Tipo de servicio no válido.");

            // HORA DE LIMA (UTC-5, SIN HORARIO DE VERANO), SIN IMPORTAR DONDE ESTE EL SERVIDOR
            DateTime ahora = DateTime.UtcNow.AddHours(-5);
            if (vm.Fecha!.Value.Date + vm.Hora!.Value <= ahora)
                return fallo("La fecha y hora deben ser posteriores a este momento.");

            var usuarioWeb = usuarioRepo.obtenerPorCorreo("web@monkyasiste.pe");
            if (usuarioWeb == null)
                return fallo("Las reservas en línea no están disponibles. Escríbanos por WhatsApp.");

            Reserva r = new Reserva
            {
                PasajeroNombre = vm.Nombre.Trim(),
                PasajeroTelefono = vm.Telefono.Trim(),
                CanalSolicitud = "Web",
                TipoServicio = vm.TipoServicio,
                FechaServicio = vm.Fecha.Value.Date,
                HoraServicio = vm.Hora.Value,
                Origen = vm.Origen.Trim(),
                Destino = vm.Destino.Trim(),
                TipoApoyo = vm.Apoyo?.Trim() ?? ""
            };

            int id = reservaModel.insertar(r, usuarioWeb.UsuarioID);
            if (id <= 0)
                return fallo("No se pudo registrar la reserva. Revise la fecha.");

            notificador.avisar(id, "Nueva reserva web", "Reserva N.º " + id + " de " + r.PasajeroNombre + " (Pendiente).", MonkyHub.Operadores);
            return Json(new { ok = true, id });
        }

        private IActionResult fallo(string? mensaje) => Json(new { ok = false, mensaje });
    }
}
