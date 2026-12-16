using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AdministradorController : Controller
    {
        private readonly EmpleadoModel empleadoModel;
        private readonly RolModel rolModel;
        private readonly ReservaModel reservaModel;
        private readonly HistorialModel historialModel;
        public AdministradorController(EmpleadoModel empleadoModel, RolModel rolModel,
                                       ReservaModel reservaModel, HistorialModel historialModel)
        {
            this.reservaModel = reservaModel;
            this.historialModel = historialModel;
            this.empleadoModel = empleadoModel;
            this.rolModel = rolModel;
        }

        // ---------- INICIO: TOTAL DE RESERVAS POR ESTADO ----------
        public IActionResult Index()
        {
            ViewBag.Totales = reservaModel.resumen(null);   // null = TODOS LOS CONDUCTORES
            return View();
        }

        // ---------- RESERVAS (SOLO CONSULTA) ----------
        // GET: /Administrador/Reservas?estado=...&fecha=...&buscar=...&pagina=...
        public IActionResult Reservas(string? estado, DateTime? fecha, string? buscar, int pagina = 1)
        {
            if (estado != null && !ReservasViewModel.Estados.Contains(estado))
                estado = null;

            ReservasViewModel vm = new ReservasViewModel();
            vm.Estado = estado;
            vm.Fecha = fecha;
            vm.Buscar = buscar;
            vm.Pagina = pagina < 1 ? 1 : pagina;

            int total;
            vm.Reservas = reservaModel.listar(estado, fecha, buscar, null, vm.Pagina, vm.TamanoPagina, out total);
            vm.TotalRegistros = total;
            return View(vm);
        }

        // GET: /Administrador/Detalle/5  (DATOS + HISTORIAL, SIN BOTONES DE GESTION)
        [HttpGet]
        public IActionResult Detalle(int id)
        {
            Reserva? r = reservaModel.obtenerPorID(id);
            if (r == null)
            {
                TempData["Error"] = "La reserva no existe.";
                return RedirectToAction("Reservas");
            }
            DetalleReservaViewModel vm = new DetalleReservaViewModel();
            vm.Reserva = r;
            vm.Historial = historialModel.listarPorReserva(id);
            return View(vm);
        }

        // ---------- HISTORIAL (BUSCA POR N.º DE RESERVA) ----------
        // GET: /Administrador/Historial?reservaID=5
        [HttpGet]
        public IActionResult Historial(int? reservaID)
        {
            HistorialViewModel vm = new HistorialViewModel();
            vm.ReservaID = reservaID;
            if (reservaID.HasValue)
            {
                vm.Reserva = reservaModel.obtenerPorID(reservaID.Value);
                if (vm.Reserva != null)
                    vm.Historial = historialModel.listarPorReserva(reservaID.Value);
            }
            return View(vm);
        }

        // GET: /Administrador/Personal?buscar=...&rolID=...&pagina=...
        public IActionResult Personal(string? buscar, int? rolID, int pagina = 1)
        {
            PersonalViewModel vm = new PersonalViewModel();
            vm.Buscar = buscar;
            vm.RolID = rolID;
            vm.Pagina = pagina < 1 ? 1 : pagina;
            vm.Roles = rolModel.listar();

            int total;
            vm.Empleados = empleadoModel.listar(buscar, rolID, vm.Pagina, vm.TamanoPagina, out total);
            vm.TotalRegistros = total;
            return View(vm);
        }

        // ---------- NUEVO EMPLEADO ----------
        [HttpGet]
        public IActionResult Nuevo()
        {
            EmpleadoFormViewModel vm = new EmpleadoFormViewModel();
            vm.Roles = rolModel.listar();
            return View("Formulario", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Nuevo(EmpleadoFormViewModel vm)
        {
            vm.Roles = rolModel.listar();
            validarReglas(vm, true);
            if (!ModelState.IsValid)
                return View("Formulario", vm);

            // REGISTRA EMPLEADO + USUARIO (TRANSACCION EN EL REPOSITORIO)
            int id = empleadoModel.insertar(aEntidad(vm), vm.Clave!);
            if (id == 0)
            {
                ModelState.AddModelError("", "El DNI o el correo ya están registrados.");
                return View("Formulario", vm);
            }

            TempData["Mensaje"] = "Empleado registrado. Ya puede iniciar sesión con su correo.";
            return RedirectToAction("Personal");
        }

        // ---------- EDITAR EMPLEADO ----------
        [HttpGet]
        public IActionResult Editar(int id)
        {
            Empleado? e = empleadoModel.obtenerPorID(id);
            if (e == null)
            {
                TempData["Error"] = "El empleado no existe.";
                return RedirectToAction("Personal");
            }

            EmpleadoFormViewModel vm = new EmpleadoFormViewModel();
            vm.EmpleadoID = e.EmpleadoID;
            vm.Nombres = e.Nombres;
            vm.Apellidos = e.Apellidos;
            vm.DNI = e.DNI;
            vm.Correo = e.Correo;
            vm.Telefono = e.Telefono;
            vm.RolID = e.RolID;
            vm.Licencia = e.Licencia;
            vm.Roles = rolModel.listar();
            return View("Formulario", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(EmpleadoFormViewModel vm)
        {
            Empleado? actual = empleadoModel.obtenerPorID(vm.EmpleadoID);
            if (actual == null)
            {
                TempData["Error"] = "El empleado no existe.";
                return RedirectToAction("Personal");
            }

            // EL CORREO ES EL USUARIO DE LOGIN: NO SE PUEDE CAMBIAR AQUI
            ModelState.Remove(nameof(vm.Correo));
            vm.Correo = actual.Correo;

            vm.Roles = rolModel.listar();
            validarReglas(vm, false);

            // EL ADMINISTRADOR NO PUEDE QUITARSE SU PROPIO ROL (SE QUEDARIA SIN ACCESO)
            if (vm.EmpleadoID.ToString() == miEmpleadoID() && !esRol(vm.RolID, vm.Roles, "Administrador"))
                ModelState.AddModelError("RolID", "No puede quitarse su propio rol de Administrador.");

            if (!ModelState.IsValid)
                return View("Formulario", vm);

            int resultado = empleadoModel.actualizar(aEntidad(vm));
            if (resultado == -1)
            {
                ModelState.AddModelError("", "El DNI ya pertenece a otro empleado.");
                return View("Formulario", vm);
            }
            if (resultado == 0)
            {
                TempData["Error"] = "El empleado no existe.";
                return RedirectToAction("Personal");
            }

            TempData["Mensaje"] = "Empleado actualizado. Si cambió su rol, se aplicará en su próximo inicio de sesión.";
            return RedirectToAction("Personal");
        }

        // ---------- ACTIVAR / DESACTIVAR ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            if (id.ToString() == miEmpleadoID())
            {
                TempData["Error"] = "No puede desactivar su propia cuenta.";
                return RedirectToAction("Personal");
            }

            if (empleadoModel.cambiarEstado(id, estado))
                TempData["Mensaje"] = estado == "Activo" ? "Empleado activado." : "Empleado desactivado. Ya no podrá iniciar sesión.";
            else
                TempData["Error"] = "No se pudo cambiar el estado.";
            return RedirectToAction("Personal");
        }

        // ---------- METODOS AUXILIARES ----------
        private string miEmpleadoID()
        {
            return User.FindFirst("EmpleadoID")?.Value ?? "";
        }

        private bool esRol(int rolID, List<Rol> roles, string nombre)
        {
            return roles.Any(r => r.RolID == rolID && r.Nombre == nombre);
        }

        // REGLAS QUE NO SE PUEDEN PONER CON ATRIBUTOS
        private void validarReglas(EmpleadoFormViewModel vm, bool esNuevo)
        {
            if (esRol(vm.RolID, vm.Roles, "Conductor"))
            {
                if (string.IsNullOrWhiteSpace(vm.Licencia))
                    ModelState.AddModelError("Licencia", "El conductor debe tener número de licencia.");
            }
            else
            {
                vm.Licencia = null; // SOLO LOS CONDUCTORES TIENEN LICENCIA
            }

            if (esNuevo && (string.IsNullOrWhiteSpace(vm.Clave) || vm.Clave.Length < 6))
                ModelState.AddModelError("Clave", "La clave debe tener al menos 6 caracteres.");
        }

        private Empleado aEntidad(EmpleadoFormViewModel vm)
        {
            Empleado e = new Empleado();
            e.EmpleadoID = vm.EmpleadoID;
            e.Nombres = vm.Nombres;
            e.Apellidos = vm.Apellidos;
            e.DNI = vm.DNI;
            e.Correo = vm.Correo;
            e.Telefono = vm.Telefono;
            e.RolID = vm.RolID;
            e.Licencia = vm.Licencia ?? "";
            return e;
        }
    }
}
