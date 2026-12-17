using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.DTO;
using MonkyAsiste.UI.Models;
using System.Security.Claims;

namespace MonkyAsiste.UI.Controllers.Api
{
    // API de reservas: permite listar, crear, editar y cancelar
    [ApiController]
    [Route("monky/api/reservas")]
    [Authorize(Roles = "Asesor,Administrador")]
    public class ReservasApiController : ControllerBase
    {
        private readonly ReservaModel reservaModel;
        public ReservasApiController(ReservaModel reservaModel)
        {
            this.reservaModel = reservaModel;
        }

        [HttpGet]
        public IActionResult listar(string? estado, DateTime? fecha, string? buscar, int pagina = 1, int tamanoPagina = 10)
        {
            if (estado != null && !ReservasViewModel.Estados.Contains(estado))
                return error(400, "Estado no válido. Use: " + string.Join(", ", ReservasViewModel.Estados));
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1 || tamanoPagina > 50) tamanoPagina = 10;

            int total;
            List<Reserva> reservas = reservaModel.listar(estado, fecha, buscar, null, pagina, tamanoPagina, out total);

            PaginaDto<ReservaResumenDto> resultado = new PaginaDto<ReservaResumenDto>();
            resultado.Total = total;
            resultado.Pagina = pagina;
            resultado.TamanoPagina = tamanoPagina;
            foreach (Reserva r in reservas)
                resultado.Datos.Add(ReservaResumenDto.desde(r));
            return Ok(resultado);
        }

        [HttpGet("{id:int}")]
        public IActionResult obtener(int id)
        {
            Reserva? r = reservaModel.obtenerPorID(id);
            if (r == null)
                return error(404, "La reserva N.º " + id + " no existe.");
            return Ok(ReservaDto.desde(r));
        }

        [HttpPost]
        [Authorize(Roles = "Asesor")]
        public IActionResult crear(ReservaGuardarDto dto)
        {
            validarReglas(dto);
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            int id = reservaModel.insertar(aEntidad(dto), usuarioActual());
            if (id <= 0)
                return error(400, "No se pudo registrar la reserva. Revise la fecha del servicio.");

            Reserva creada = reservaModel.obtenerPorID(id)!;
            return CreatedAtAction(nameof(obtener), new { id = id }, ReservaDto.desde(creada));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Asesor")]
        public IActionResult actualizar(int id, ReservaGuardarDto dto)
        {
            validarReglas(dto);
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            Reserva? actual = reservaModel.obtenerPorID(id);
            if (actual == null)
                return error(404, "La reserva N.º " + id + " no existe.");
            if (actual.Estado != "Pendiente")
                return error(409, "Solo se pueden modificar reservas en estado Pendiente (esta está " + actual.Estado + ").");

            Reserva r = aEntidad(dto);
            r.ReservaID = id;
            string mensaje = reservaModel.actualizar(r);
            if (mensaje != "")
                return error(400, mensaje);

            return Ok(ReservaDto.desde(reservaModel.obtenerPorID(id)!));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Asesor")]
        public IActionResult cancelar(int id, string? motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                return error(400, "Indique el motivo de la cancelación con el parámetro ?motivo=");
            if (motivo.Trim().Length > 250)
                return error(400, "El motivo no puede pasar de 250 caracteres.");

            if (reservaModel.obtenerPorID(id) == null)
                return error(404, "La reserva N.º " + id + " no existe.");

            string mensaje = reservaModel.cambiarEstado(id, "Cancelada", usuarioActual(), motivo);
            if (mensaje != "")
                return error(409, mensaje);

            return NoContent();
        }

        private IActionResult error(int codigo, string detalle)
        {
            return Problem(detail: detalle, statusCode: codigo);
        }

        private int usuarioActual()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        private void validarReglas(ReservaGuardarDto dto)
        {
            if (!string.IsNullOrEmpty(dto.CanalSolicitud) && !ReservaFormViewModel.Canales.Contains(dto.CanalSolicitud))
                ModelState.AddModelError("CanalSolicitud", "Canal no válido. Use: " + string.Join(", ", ReservaFormViewModel.Canales));
            if (!string.IsNullOrEmpty(dto.TipoServicio) && !ReservaFormViewModel.TiposServicio.Contains(dto.TipoServicio))
                ModelState.AddModelError("TipoServicio", "Tipo de servicio no válido.");
            if (dto.FechaServicio.HasValue && dto.FechaServicio.Value.Date < HoraLima.Hoy)
                ModelState.AddModelError("FechaServicio", "La fecha no puede ser anterior a hoy.");
        }

        private Reserva aEntidad(ReservaGuardarDto dto)
        {
            Reserva r = new Reserva();
            r.PasajeroNombre = dto.PasajeroNombre;
            r.PasajeroTelefono = dto.PasajeroTelefono;
            r.CanalSolicitud = dto.CanalSolicitud;
            r.TipoServicio = dto.TipoServicio;
            r.FechaServicio = dto.FechaServicio!.Value;
            r.HoraServicio = TimeSpan.ParseExact(dto.HoraServicio!, @"hh\:mm", null);
            r.DuracionEstimadaMin = dto.DuracionEstimadaMin;
            r.Origen = dto.Origen;
            r.Destino = dto.Destino;
            r.TipoApoyo = dto.TipoApoyo ?? "";
            r.UsaSillaRuedas = dto.UsaSillaRuedas;
            r.UsaMuletas = dto.UsaMuletas;
            r.UsaAndador = dto.UsaAndador;
            r.RequiereRampa = dto.RequiereRampa;
            r.RequiereAyudaAbordaje = dto.RequiereAyudaAbordaje;
            r.CantAcompanantes = dto.CantAcompanantes;
            r.Observaciones = dto.Observaciones ?? "";
            return r;
        }
    }
}
