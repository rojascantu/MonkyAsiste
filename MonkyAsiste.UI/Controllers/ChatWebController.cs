using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.UI.Hubs;

namespace MonkyAsiste.UI.Controllers
{
    // BANDEJA DE CHATS DE LA WEB
    [Authorize(Roles = "Asesor,Administrador")]
    public class ChatWebController : Controller
    {
        private readonly ChatWebArchivo archivo;
        public ChatWebController(ChatWebArchivo archivo) { this.archivo = archivo; }

        // UNA SOLA PAGINA: PESTAÑA "EN VIVO" Y PESTAÑA "HISTORIAL" (GUARDADO EN LA BD). id = CHAT DEL HISTORIAL
        public IActionResult Index(string? tab, string? id)
        {
            var vm = new ChatHistorialVM { VerHistorial = tab == "historial" };
            if (!vm.VerHistorial) return View(vm);   // EN VIVO: NO CONSULTA LA BD
            try
            {
                vm.Chats = archivo.listar();
                if (!string.IsNullOrWhiteSpace(id) && id.Length == 32 && vm.Chats.Any(c => c.Id == id))
                {
                    vm.Id = id;
                    vm.Mensajes = archivo.mensajes(id);
                }
            }
            catch { TempData["Error"] = "No se pudo leer el historial. Verifique que se ejecutó Fase8_ChatWeb.sql."; }
            return View(vm);
        }

        // ENLACE ANTIGUO
        public IActionResult Historial() => RedirectToAction("Index", new { tab = "historial" });
    }
}
