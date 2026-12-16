using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.DTO;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers.Api
{
    // API REST DE VEHICULOS (SOLO LECTURA): /monky/api/vehiculos
    [ApiController]
    [Route("monky/api/vehiculos")]
    [Authorize(Roles = "Asesor,Administrador")]
    public class VehiculosApiController : ControllerBase
    {
        private readonly VehiculoModel vehiculoModel;
        public VehiculosApiController(VehiculoModel vehiculoModel)
        {
            this.vehiculoModel = vehiculoModel;
        }

        // GET /monky/api/vehiculos?estado=Disponible&buscar=abc&pagina=1&tamanoPagina=10
        [HttpGet]
        public IActionResult listar(string? estado, string? buscar, int pagina = 1, int tamanoPagina = 10)
        {
            if (estado != null && !VehiculosViewModel.Estados.Contains(estado))
                return Problem(detail: "Estado no válido. Use: " + string.Join(", ", VehiculosViewModel.Estados), statusCode: 400);
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1 || tamanoPagina > 50) tamanoPagina = 10;

            int total;
            List<Vehiculo> vehiculos = vehiculoModel.listar(estado, buscar, pagina, tamanoPagina, out total);

            PaginaDto<VehiculoDto> resultado = new PaginaDto<VehiculoDto>();
            resultado.Total = total;
            resultado.Pagina = pagina;
            resultado.TamanoPagina = tamanoPagina;
            foreach (Vehiculo v in vehiculos)
                resultado.Datos.Add(VehiculoDto.desde(v));
            return Ok(resultado);
        }

        // GET /monky/api/vehiculos/2
        [HttpGet("{id:int}")]
        public IActionResult obtener(int id)
        {
            Vehiculo? v = vehiculoModel.obtenerPorID(id);
            if (v == null)
                return Problem(detail: "El vehículo N.º " + id + " no existe.", statusCode: 404);
            return Ok(VehiculoDto.desde(v));
        }
    }
}
