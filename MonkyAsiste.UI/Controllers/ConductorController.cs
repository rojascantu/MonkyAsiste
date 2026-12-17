using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers
{
    // El conductor solo ve sus propios servicios; aquí los inicia y finaliza
    [Authorize(Roles = "Conductor")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ConductorController : Controller
    {
        private readonly ReservaModel reservaModel;
        private readonly NotificadorTiempoReal notificador;
        private readonly PerfilConductorModel perfilModel;
        public ConductorController(ReservaModel reservaModel, NotificadorTiempoReal notificador, PerfilConductorModel perfilModel)
        {
            this.perfilModel = perfilModel;
            this.notificador = notificador;
            this.reservaModel = reservaModel;
        }

        public IActionResult Index()
        {
            Dictionary<string, int> totales = reservaModel.resumen(empleadoActual());
            ViewBag.PorRealizar = totales.GetValueOrDefault("Asignada");
            ViewBag.EnCurso = totales.GetValueOrDefault("En curso");
            ViewBag.Finalizados = totales.GetValueOrDefault("Finalizada");
            ViewBag.Perfil = perfilModel.obtener(empleadoActual());
            return View();
        }

        [HttpGet]
        public IActionResult Perfil()
        {
            return View(PerfilConductorFormViewModel.desdePerfil(perfilModel.obtener(empleadoActual())));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(PerfilConductorFormViewModel vm, IFormFile? foto)
        {
            int id = empleadoActual();
            string error = perfilModel.guardar(vm.aPerfil(id));
            if (error == "" && foto != null && foto.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await foto.CopyToAsync(ms);
                    error = perfilModel.guardarFoto(id, ms.ToArray());
                }
            }

            var actual = perfilModel.obtener(id);
            if (error != "")
            {
                vm.EmpleadoID = id;
                vm.TieneFoto = actual.TieneFoto; vm.Completo = actual.Completo; vm.Habilitado = actual.Habilitado;
                ModelState.AddModelError("", error);
                return View(vm);
            }

            if (actual.Habilitado)
                TempData["Mensaje"] = "Perfil guardado. ¡Ya puede recibir servicios!";
            else if (!actual.TieneFoto)
                TempData["Mensaje"] = "Perfil guardado. Aún falta subir su foto para poder recibir servicios.";
            else
                TempData["Mensaje"] = "Perfil guardado.";
            return RedirectToAction("Perfil");
        }

        public IActionResult Servicios(string? estado, DateTime? fecha, int pagina = 1)
        {
            if (estado != null && !ReservasViewModel.Estados.Contains(estado))
                estado = null;

            ReservasViewModel vm = new ReservasViewModel();
            vm.Estado = estado;
            vm.Fecha = fecha;
            vm.Pagina = pagina < 1 ? 1 : pagina;

            int total;
            vm.Reservas = reservaModel.listar(estado, fecha, null, empleadoActual(), vm.Pagina, vm.TamanoPagina, out total);
            vm.TotalRegistros = total;
            return View(vm);
        }

        [HttpGet]
        public IActionResult Detalle(int id)
        {
            Reserva? r = obtenerPropia(id);
            if (r == null)
            {
                TempData["Error"] = "El servicio no existe o no está asignado a usted.";
                return RedirectToAction("Servicios");
            }
            return View(r);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Iniciar(int id)
        {
            return cambiar(id, "En curso", "Servicio iniciado por el conductor", "Servicio iniciado. ¡Buen viaje!");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Finalizar(int id)
        {
            return cambiar(id, "Finalizada", "Servicio finalizado por el conductor", "Servicio finalizado. ¡Gracias!");
        }

        private IActionResult cambiar(int id, string nuevoEstado, string observacion, string textoOk)
        {
            if (obtenerPropia(id) == null)
            {
                TempData["Error"] = "El servicio no existe o no está asignado a usted.";
                return RedirectToAction("Servicios");
            }

            string mensaje = reservaModel.cambiarEstado(id, nuevoEstado, usuarioActual(), observacion);
            if (mensaje == "")
            {
                TempData["Mensaje"] = textoOk;
                notificador.avisar(id, "Servicio " + nuevoEstado.ToLower(), "El servicio N.º " + id + " pasó a «" + nuevoEstado + "».", MonkyHub.Operadores);
            }
            else
                TempData["Error"] = mensaje;
            return RedirectToAction("Detalle", new { id = id });
        }

        private Reserva? obtenerPropia(int id)
        {
            Reserva? r = reservaModel.obtenerPorID(id);
            if (r == null || r.ConductorID != empleadoActual())
                return null;
            return r;
        }

        private int empleadoActual()
        {
            return int.Parse(User.FindFirst("EmpleadoID")!.Value);
        }

        private int usuarioActual()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
    }
}
