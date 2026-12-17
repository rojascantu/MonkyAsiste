using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers
{
    public class SeguridadController : Controller
    {
        private readonly UsuarioModel usuarioModel;
        public SeguridadController(UsuarioModel usuarioModel)
        {
            this.usuarioModel = usuarioModel;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Login()
        {   // SI YA INICIO SESION, LO MANDAMOS A SU PANEL
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return redirigirSegunRol(User.FindFirst(ClaimTypes.Role)?.Value);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> IniciarSesion(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave))
            {
                TempData["Error"] = "Ingrese su correo y su clave";
                return RedirectToAction("Login");
            }

            var usuario = usuarioModel.validarLogin(correo.Trim(), clave);
            if (usuario == null)
            {   // MENSAJE GENERICO: no revela si el correo existe
                TempData["Error"] = "Correo o clave incorrectos";
                return RedirectToAction("Login");
            }

            // DATOS QUE VIAJAN EN LA COOKIE (CLAIMS)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioID.ToString()),
                new Claim("EmpleadoID", usuario.EmpleadoID.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.RolNombre)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false });

            return redirigirSegunRol(usuario.RolNombre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion(string? motivo)
        {
            if (motivo == "inactividad")
                TempData["Error"] = "Su sesión se cerró por inactividad. Ingrese nuevamente.";
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }

        // CADA ROL TIENE SU PROPIO PANEL
        private IActionResult redirigirSegunRol(string? rol)
        {
            switch (rol)
            {
                case "Administrador": return RedirectToAction("Index", "Administrador");
                case "Asesor": return RedirectToAction("Index", "Asesor");
                case "Conductor": return RedirectToAction("Index", "Conductor");
                default: return RedirectToAction("Login");
            }
        }
    }
}
