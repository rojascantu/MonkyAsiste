using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers
{
    // PENDIENTES DEL USUARIO (PARA LOS PUNTOS DEL MENU). SE CALCULAN CON EL ESTADO ACTUAL, ASI QUE
    // TAMBIEN SIRVEN SI EL USUARIO ESTUVO FUERA DE LA PAGINA CUANDO OCURRIO EL EVENTO
    [Authorize]
    public class NotificacionesController : Controller
    {
        private readonly ReservaModel reservaModel;
        private readonly PerfilConductorModel perfilModel;
        public NotificacionesController(ReservaModel reservaModel, PerfilConductorModel perfilModel)
        {
            this.reservaModel = reservaModel;
            this.perfilModel = perfilModel;
        }

        // La página llama aquí mientras la persona usa la app, para que su sesión siga activa
        [HttpGet]
        public IActionResult Activo() => NoContent();

        [HttpGet]
        public IActionResult Resumen()
        {
            string rol = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            int empleadoID = int.TryParse(User.FindFirst("EmpleadoID")?.Value, out int e) ? e : 0;
            int chatWeb = 0, pendientes = 0, asignados = 0, perfil = 0;
            try
            {
                if (rol == "Asesor" || rol == "Administrador")
                {
                    chatWeb = ChatWebMemoria.sinResponder();                         // CHATS WEB ESPERANDO RESPUESTA
                    reservaModel.listar("Pendiente", null, null, null, 1, 1, out pendientes);   // RESERVAS POR CONFIRMAR
                }
                else if (rol == "Conductor")
                {
                    reservaModel.listar("Asignada", null, null, empleadoID, 1, 1, out asignados); // SERVICIOS NUEVOS
                    perfil = perfilModel.obtener(empleadoID).Habilitado ? 0 : 1;                    // PERFIL POR COMPLETAR
                }
            }
            catch { /* SI LA BD FALLA, LOS PUNTOS SE MUESTRAN EN CERO */ }

            Response.Headers["Cache-Control"] = "no-store";
            return Json(new { chatWeb, pendientes, asignados, perfil });
        }
    }
}
