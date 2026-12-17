using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.UI.Hubs;

namespace MonkyAsiste.UI.Controllers
{
    [Authorize(Roles = "Asesor,Administrador")]
    public class ChatWebController : Controller
    {
        private readonly ChatWebArchivo archivo;
        public ChatWebController(ChatWebArchivo archivo) { this.archivo = archivo; }

        public IActionResult Index(string? tab, string? id)
        {
            var vm = new ChatHistorialVM { VerHistorial = tab == "historial" };
            if (!vm.VerHistorial) return View(vm);
            try
            {
                vm.Chats = archivo.listar();
                if (!string.IsNullOrWhiteSpace(id) && id.Length == 32 && vm.Chats.Any(c => c.Id == id))
                {
                    vm.Id = id;
                    vm.Mensajes = archivo.mensajes(id);
                }
            }
            catch { TempData["Error"] = "No se pudo leer el historial. Intente nuevamente en unos momentos."; }
            return View(vm);
        }

        public IActionResult Historial() => RedirectToAction("Index", new { tab = "historial" });
    }
}
