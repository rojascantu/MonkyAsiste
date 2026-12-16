using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class VehiculoController : Controller
    {
        private readonly VehiculoModel vehiculoModel;
        public VehiculoController(VehiculoModel vehiculoModel)
        {
            this.vehiculoModel = vehiculoModel;
        }

        // GET: /Vehiculo?estado=...&buscar=...&pagina=...
        public IActionResult Index(string? estado, string? buscar, int pagina = 1)
        {
            // SI EL ESTADO NO ES UNO CONOCIDO, NO SE FILTRA
            if (estado != null && !VehiculosViewModel.Estados.Contains(estado))
                estado = null;

            VehiculosViewModel vm = new VehiculosViewModel();
            vm.Estado = estado;
            vm.Buscar = buscar;
            vm.Pagina = pagina < 1 ? 1 : pagina;

            int total;
            vm.Vehiculos = vehiculoModel.listar(estado, buscar, vm.Pagina, vm.TamanoPagina, out total);
            vm.TotalRegistros = total;
            return View(vm);
        }

        // ---------- NUEVO VEHICULO ----------
        [HttpGet]
        public IActionResult Nuevo()
        {
            VehiculoFormViewModel vm = new VehiculoFormViewModel();
            vm.Anio = HoraLima.Ahora.Year;
            vm.Capacidad = 4;
            return View("Formulario", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Nuevo(VehiculoFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("Formulario", vm);

            int id = vehiculoModel.insertar(aEntidad(vm));
            if (id == 0)
            {
                ModelState.AddModelError("Placa", "Ya existe un vehículo con esa placa.");
                return View("Formulario", vm);
            }

            TempData["Mensaje"] = "Vehículo registrado correctamente.";
            return RedirectToAction("Index");
        }

        // ---------- EDITAR VEHICULO ----------
        [HttpGet]
        public IActionResult Editar(int id)
        {
            Vehiculo? v = vehiculoModel.obtenerPorID(id);
            if (v == null)
            {
                TempData["Error"] = "El vehículo no existe.";
                return RedirectToAction("Index");
            }

            VehiculoFormViewModel vm = new VehiculoFormViewModel();
            vm.VehiculoID = v.VehiculoID;
            vm.Placa = v.Placa;
            vm.Marca = v.Marca;
            vm.Modelo = v.Modelo;
            vm.Anio = v.Anio;
            vm.Capacidad = v.Capacidad;
            vm.AdaptadoSillaRuedas = v.AdaptadoSillaRuedas;
            vm.TieneRampa = v.TieneRampa;
            vm.TieneAnclajes = v.TieneAnclajes;
            return View("Formulario", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(VehiculoFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("Formulario", vm);

            int resultado = vehiculoModel.actualizar(aEntidad(vm));
            if (resultado == -1)
            {
                ModelState.AddModelError("Placa", "Esa placa ya pertenece a otro vehículo.");
                return View("Formulario", vm);
            }
            if (resultado == 0)
            {
                TempData["Error"] = "El vehículo no existe.";
                return RedirectToAction("Index");
            }

            TempData["Mensaje"] = "Vehículo actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // ---------- CAMBIAR ESTADO ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            // A MANO SOLO SE ELIGEN ESTOS TRES; "En servicio" LO PONDRA EL SISTEMA AL ASIGNAR RESERVAS
            if (estado != "Disponible" && estado != "En mantenimiento" && estado != "Inactivo")
            {
                TempData["Error"] = "Estado no permitido.";
                return RedirectToAction("Index");
            }

            Vehiculo? actual = vehiculoModel.obtenerPorID(id);
            if (actual == null)
            {
                TempData["Error"] = "El vehículo no existe.";
                return RedirectToAction("Index");
            }
            if (actual.Estado == "En servicio")
            {
                TempData["Error"] = "Un vehículo en servicio no se puede cambiar manualmente.";
                return RedirectToAction("Index");
            }

            if (vehiculoModel.cambiarEstado(id, estado))
                TempData["Mensaje"] = "Estado actualizado: " + actual.Placa + " ahora está " + estado.ToLower() + ".";
            else
                TempData["Error"] = "No se pudo cambiar el estado.";
            return RedirectToAction("Index");
        }

        private Vehiculo aEntidad(VehiculoFormViewModel vm)
        {
            Vehiculo v = new Vehiculo();
            v.VehiculoID = vm.VehiculoID;
            v.Placa = vm.Placa;
            v.Marca = vm.Marca;
            v.Modelo = vm.Modelo;
            v.Anio = vm.Anio;
            v.Capacidad = vm.Capacidad;
            v.AdaptadoSillaRuedas = vm.AdaptadoSillaRuedas;
            v.TieneRampa = vm.TieneRampa;
            v.TieneAnclajes = vm.TieneAnclajes;
            return v;
        }
    }
}
