using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.UI.DTO;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers.Api
{
    // CONSULTA DE DISPONIBILIDAD: /monky/api/disponibilidad
    [ApiController]
    [Route("monky/api/disponibilidad")]
    [Authorize(Roles = "Asesor,Administrador")]
    public class DisponibilidadApiController : ControllerBase
    {
        private readonly EmpleadoModel empleadoModel;
        private readonly VehiculoModel vehiculoModel;
        public DisponibilidadApiController(EmpleadoModel empleadoModel, VehiculoModel vehiculoModel)
        {
            this.empleadoModel = empleadoModel;
            this.vehiculoModel = vehiculoModel;
        }

        // GET /monky/api/disponibilidad?fecha=2026-12-20&hora=09:00&duracionMin=120&silla=true&rampa=true&pasajeros=2
        [HttpGet]
        public IActionResult consultar(DateTime? fecha, string? hora, int duracionMin = 120,
                                       bool silla = false, bool rampa = false, int pasajeros = 1)
        {
            if (!fecha.HasValue)
                return Problem(detail: "Indique la fecha (aaaa-mm-dd).", statusCode: 400);

            TimeSpan horaServicio;
            if (string.IsNullOrEmpty(hora) || !TimeSpan.TryParseExact(hora, @"hh\:mm", null, out horaServicio))
                return Problem(detail: "Indique la hora con el formato HH:mm.", statusCode: 400);

            if (duracionMin < 15 || duracionMin > 720)
                return Problem(detail: "La duración debe estar entre 15 y 720 minutos.", statusCode: 400);
            if (pasajeros < 1 || pasajeros > 11)
                return Problem(detail: "Los pasajeros deben ser entre 1 y 11.", statusCode: 400);

            DisponibilidadDto d = new DisponibilidadDto();
            d.Fecha = fecha.Value.ToString("yyyy-MM-dd");
            d.Hora = hora;
            d.DuracionMin = duracionMin;
            foreach (var c in empleadoModel.conductoresDisponibles(fecha.Value, horaServicio, duracionMin, null))
                d.Conductores.Add(ConductorDto.desde(c));
            foreach (var v in vehiculoModel.vehiculosDisponibles(fecha.Value, horaServicio, duracionMin, silla, rampa, pasajeros, null))
                d.Vehiculos.Add(VehiculoDto.desde(v));
            return Ok(d);
        }
    }
}
