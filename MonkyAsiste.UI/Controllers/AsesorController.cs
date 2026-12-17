using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.GrpcServicios;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers
{
    [Authorize(Roles = "Asesor")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AsesorController : Controller
    {
        private readonly ReservaModel reservaModel;
        private readonly EmpleadoModel empleadoModel;
        private readonly VehiculoModel vehiculoModel;
        private readonly HistorialModel historialModel;
        private readonly DisponibilidadGrpcCliente disponibilidadGrpc;
        private readonly NotificadorTiempoReal notificador;
        public AsesorController(ReservaModel reservaModel, EmpleadoModel empleadoModel, VehiculoModel vehiculoModel,
                                HistorialModel historialModel, DisponibilidadGrpcCliente disponibilidadGrpc,
                                NotificadorTiempoReal notificador)
        {
            this.notificador = notificador;
            this.disponibilidadGrpc = disponibilidadGrpc;
            this.historialModel = historialModel;
            this.reservaModel = reservaModel;
            this.empleadoModel = empleadoModel;
            this.vehiculoModel = vehiculoModel;
        }

        // ---------- INICIO: RESUMEN, POR CONFIRMAR Y SERVICIOS DE HOY ----------
        public IActionResult Index()
        {
            ViewBag.Totales = reservaModel.resumen(null);   // null = TODOS LOS CONDUCTORES
            int total;
            // LAS MAS PROXIMAS PRIMERO (LA BD LAS ENTREGA DE MAS NUEVA A MAS ANTIGUA)
            ViewBag.Pendientes = reservaModel.listar("Pendiente", null, null, null, 1, 50, out total)
                                    .OrderBy(r => r.FechaServicio).ThenBy(r => r.HoraServicio).Take(5).ToList();
            ViewBag.Hoy = reservaModel.listar(null, HoraLima.Hoy, null, null, 1, 50, out total)
                                    .OrderBy(r => r.HoraServicio).ToList();
            ViewBag.ChatsSinResponder = MonkyAsiste.UI.Hubs.ChatWebMemoria.sinResponder();
            return View();
        }

        // ---------- NUEVA RESERVA ----------
        [HttpGet]
        public IActionResult Nueva()
        {
            ReservaFormViewModel vm = new ReservaFormViewModel();
            vm.FechaServicio = HoraLima.Hoy;
            return View("Formulario", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Nueva(ReservaFormViewModel vm)
        {
            validarFormulario(vm);
            if (!ModelState.IsValid)
                return View("Formulario", vm);

            int id = reservaModel.insertar(aEntidad(vm), usuarioActual());
            if (id <= 0)
            {
                ModelState.AddModelError("", "No se pudo registrar la reserva. Revise la fecha del servicio.");
                return View("Formulario", vm);
            }

            // SignalR: AVISA A LOS DEMAS PANELES DE ASESORES Y ADMINISTRADORES
            notificador.avisar(id, "Nueva reserva", "Reserva N.º " + id + " de " + vm.PasajeroNombre + " (Pendiente).", MonkyHub.Operadores);

            // SE VA AL DETALLE PARA PODER CONFIRMARLA DE INMEDIATO
            TempData["Mensaje"] = "Reserva N.º " + id + " registrada como Pendiente.";
            return RedirectToAction("Detalle", new { id = id });
        }

        // ---------- LISTADO DE RESERVAS ----------
        // GET: /Asesor/Reservas?estado=...&fecha=...&buscar=...&pagina=...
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

        // ---------- DETALLE ----------
        // GET: /Asesor/Detalle/5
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
            vm.Historial = historialModel.listarPorReserva(r.ReservaID);
            if (r.Estado == "Asignada" && r.ConductorID > 0 && r.VehiculoID > 0)
            {
                // DATOS COMPLETOS PARA EL WHATSAPP AL PASAJERO
                vm.Conductor = empleadoModel.obtenerPorID(r.ConductorID);
                vm.Vehiculo = vehiculoModel.obtenerPorID(r.VehiculoID);
            }
            if (vm.PuedeAsignar)
            {
                // COMBOS: SE PIDEN AL SERVICIO gRPC (LIBRES PARA ESE HORARIO Y QUE CUMPLEN LA ACCESIBILIDAD)
                // (r.ReservaID SE EXCLUYE PARA QUE UNA REASIGNACION VEA SU CONDUCTOR/VEHICULO ACTUAL)
                DisponibilidadResultado disp = disponibilidadGrpc.consultar(r.FechaServicio, r.HoraServicio,
                                    r.DuracionEstimadaMin, r.UsaSillaRuedas, r.RequiereRampa,
                                    1 + r.CantAcompanantes, r.ReservaID);
                vm.Conductores = disp.Conductores;
                vm.Vehiculos = disp.Vehiculos;
                if (disp.Error != "")
                    ViewBag.ErrorGrpc = disp.Error;
                vm.ConductorID = r.ConductorID;
                vm.VehiculoID = r.VehiculoID;
            }
            return View(vm);
        }

        // ---------- EDITAR (SOLO PENDIENTES; REUTILIZA EL FORMULARIO) ----------
        [HttpGet]
        public IActionResult Editar(int id)
        {
            Reserva? r = reservaModel.obtenerPorID(id);
            if (r == null)
            {
                TempData["Error"] = "La reserva no existe.";
                return RedirectToAction("Reservas");
            }
            if (r.Estado != "Pendiente")
            {
                TempData["Error"] = "Solo se pueden modificar reservas en estado Pendiente.";
                return RedirectToAction("Detalle", new { id = id });
            }
            return View("Formulario", aViewModel(r));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(ReservaFormViewModel vm)
        {
            validarFormulario(vm);
            if (!ModelState.IsValid)
                return View("Formulario", vm);

            Reserva r = aEntidad(vm);
            r.ReservaID = vm.ReservaID;
            string mensaje = reservaModel.actualizar(r);   // "" = OK; SI NO, MENSAJE DEL SP (50031, 50032...)
            if (mensaje != "")
            {
                ModelState.AddModelError("", mensaje);
                return View("Formulario", vm);
            }

            TempData["Mensaje"] = "Reserva N.º " + vm.ReservaID + " actualizada.";
            return RedirectToAction("Detalle", new { id = vm.ReservaID });
        }

        // ---------- CONFIRMAR ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirmar(int id)
        {
            string mensaje = reservaModel.cambiarEstado(id, "Confirmada", usuarioActual(), "Reserva confirmada");
            if (mensaje == "")
                notificador.avisar(id, "Reserva confirmada", "La reserva N.º " + id + " fue confirmada.", MonkyHub.Operadores);
            return responder(id, mensaje, "Reserva confirmada. Ya puede asignar conductor y vehículo.");
        }

        // ---------- CANCELAR (EXIGE OBSERVACION) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancelar(int id, string? observacion)
        {
            if (string.IsNullOrWhiteSpace(observacion))
                return responder(id, "Escriba el motivo de la cancelación.", "");
            if (observacion.Trim().Length > 250)
                return responder(id, "El motivo no puede pasar de 250 caracteres.", "");

            Reserva? antes = reservaModel.obtenerPorID(id);   // PARA AVISAR AL CONDUCTOR QUE TENIA ASIGNADO
            string mensaje = reservaModel.cambiarEstado(id, "Cancelada", usuarioActual(), observacion);
            if (mensaje == "")
            {
                notificador.avisar(id, "Reserva cancelada", "La reserva N.º " + id + " fue cancelada.", MonkyHub.Operadores);
                if (antes != null && antes.ConductorID > 0)
                    notificador.avisar(id, "Servicio cancelado", "El servicio N.º " + id + " fue cancelado.", MonkyHub.grupoConductor(antes.ConductorID));
            }
            return responder(id, mensaje, "Reserva cancelada.");
        }

        // ---------- ASIGNAR / REASIGNAR ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Asignar(int id, int conductorID, int vehiculoID)
        {
            Reserva? antes = reservaModel.obtenerPorID(id);   // SI ES REASIGNACION, SE AVISA AL CONDUCTOR ANTERIOR
            string mensaje = reservaModel.asignar(id, conductorID, vehiculoID, usuarioActual());
            if (mensaje == "")
            {
                notificador.avisar(id, "Servicio asignado", "La reserva N.º " + id + " fue asignada.", MonkyHub.Operadores);
                notificador.avisar(id, "Nuevo servicio asignado", "Tiene un nuevo servicio: reserva N.º " + id + ".", MonkyHub.grupoConductor(conductorID));
                if (antes != null && antes.ConductorID > 0 && antes.ConductorID != conductorID)
                    notificador.avisar(id, "Servicio reasignado", "El servicio N.º " + id + " ya no es suyo.", MonkyHub.grupoConductor(antes.ConductorID));
            }
            return responder(id, mensaje, "Conductor y vehículo asignados correctamente.");
        }

        // ---------- METODOS AUXILIARES ----------
        // EL USUARIO QUE HACE EL CAMBIO SALE DE LA SESION (CLAIM NameIdentifier = UsuarioID)
        private int usuarioActual()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        // MENSAJE "" = TODO BIEN (VERDE); SI NO, SE MUESTRA EL ERROR (ROJO). SIEMPRE VUELVE AL DETALLE
        private IActionResult responder(int id, string mensaje, string textoOk)
        {
            if (mensaje == "")
                TempData["Mensaje"] = textoOk;
            else
                TempData["Error"] = mensaje;
            return RedirectToAction("Detalle", new { id = id });
        }

        // REGLAS QUE NO SE PUEDEN PONER CON ATRIBUTOS (NUEVA Y EDITAR USAN LAS MISMAS)
        private void validarFormulario(ReservaFormViewModel vm)
        {
            if (!string.IsNullOrEmpty(vm.CanalSolicitud) && !ReservaFormViewModel.Canales.Contains(vm.CanalSolicitud))
                ModelState.AddModelError("CanalSolicitud", "Canal no válido.");
            if (!string.IsNullOrEmpty(vm.TipoServicio) && !ReservaFormViewModel.TiposServicio.Contains(vm.TipoServicio))
                ModelState.AddModelError("TipoServicio", "Tipo de servicio no válido.");

            if (vm.FechaServicio.HasValue && vm.FechaServicio.Value.Date < HoraLima.Hoy)
                ModelState.AddModelError("FechaServicio", "La fecha no puede ser anterior a hoy.");
            else if (vm.FechaServicio.HasValue && vm.HoraServicio.HasValue
                     && vm.FechaServicio.Value.Date == HoraLima.Hoy
                     && vm.HoraServicio.Value <= HoraLima.Ahora.TimeOfDay)
                ModelState.AddModelError("HoraServicio", "La hora ya pasó. Elija una hora posterior a la actual.");
        }

        private Reserva aEntidad(ReservaFormViewModel vm)
        {
            Reserva r = new Reserva();
            r.PasajeroNombre = vm.PasajeroNombre;
            r.PasajeroTelefono = vm.PasajeroTelefono;
            r.CanalSolicitud = vm.CanalSolicitud;
            r.TipoServicio = vm.TipoServicio;
            r.FechaServicio = vm.FechaServicio!.Value;
            r.HoraServicio = vm.HoraServicio!.Value;
            r.DuracionEstimadaMin = vm.DuracionEstimadaMin;
            r.Origen = vm.Origen;
            r.Destino = vm.Destino;
            r.TipoApoyo = vm.TipoApoyo ?? "";
            r.UsaSillaRuedas = vm.UsaSillaRuedas;
            r.UsaMuletas = vm.UsaMuletas;
            r.UsaAndador = vm.UsaAndador;
            r.RequiereRampa = vm.RequiereRampa;
            r.RequiereAyudaAbordaje = vm.RequiereAyudaAbordaje;
            r.CantAcompanantes = vm.CantAcompanantes;
            r.Observaciones = vm.Observaciones ?? "";
            return r;
        }

        // LO CONTRARIO: DE LA RESERVA GUARDADA AL FORMULARIO (PARA EDITAR)
        private ReservaFormViewModel aViewModel(Reserva r)
        {
            ReservaFormViewModel vm = new ReservaFormViewModel();
            vm.ReservaID = r.ReservaID;
            vm.PasajeroNombre = r.PasajeroNombre;
            vm.PasajeroTelefono = r.PasajeroTelefono;
            vm.CanalSolicitud = r.CanalSolicitud;
            vm.TipoServicio = r.TipoServicio;
            vm.FechaServicio = r.FechaServicio;
            vm.HoraServicio = r.HoraServicio;
            vm.DuracionEstimadaMin = r.DuracionEstimadaMin;
            vm.Origen = r.Origen;
            vm.Destino = r.Destino;
            vm.TipoApoyo = r.TipoApoyo;
            vm.UsaSillaRuedas = r.UsaSillaRuedas;
            vm.UsaMuletas = r.UsaMuletas;
            vm.UsaAndador = r.UsaAndador;
            vm.RequiereRampa = r.RequiereRampa;
            vm.RequiereAyudaAbordaje = r.RequiereAyudaAbordaje;
            vm.CantAcompanantes = r.CantAcompanantes;
            vm.Observaciones = r.Observaciones;
            return vm;
        }
    }
}
