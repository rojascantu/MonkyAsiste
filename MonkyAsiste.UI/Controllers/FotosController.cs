using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers
{
    // ENTREGA LA FOTO DEL CONDUCTOR: ADMINISTRADOR Y ASESOR VEN CUALQUIERA, UN CONDUCTOR SOLO LA SUYA
    [Authorize]
    public class FotosController : Controller
    {
        private readonly PerfilConductorModel perfilModel;
        public FotosController(PerfilConductorModel perfilModel) { this.perfilModel = perfilModel; }

        [HttpGet]
        public IActionResult Conductor(int id)
        {
            string rol = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            int propio = int.TryParse(User.FindFirst("EmpleadoID")?.Value, out int e) ? e : 0;
            if (rol == "Conductor" && propio != id) return Forbid();

            byte[]? datos = perfilModel.obtenerFoto(id, out string tipo);
            if (datos == null) return NotFound();
            Response.Headers["Cache-Control"] = "private, max-age=300";   // LA PAGINA AGREGA ?v= AL CAMBIAR LA FOTO
            return File(datos, tipo);
        }
    }
}
