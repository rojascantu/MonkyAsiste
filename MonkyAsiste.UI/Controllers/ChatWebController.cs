using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MonkyAsiste.UI.Controllers
{
    // BANDEJA DE CHATS DE LA WEB
    [Authorize(Roles = "Asesor,Administrador")]
    public class ChatWebController : Controller
    {
        public IActionResult Index() => View();
    }
}
