using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers
{
    // CONTROLADOR TEMPORAL: solo sirve para probar la conexion (se borra luego)
    public class PruebaController : Controller
    {
        private readonly RolModel rolModel;
        public PruebaController(RolModel rolModel)
        {
            this.rolModel = rolModel;
        }

        public IActionResult Roles()
        {
            try
            {
                var roles = rolModel.listar();
                return View(roles);
            }
            catch (Exception ex)
            {   // SI FALLA LA CONEXION, MOSTRAMOS EL MENSAJE EN LA PAGINA
                ViewBag.Error = ex.Message;
                return View(new List<Rol>());
            }
        }
    }
}
