using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.DTO;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.Controllers.Api
{
    // API REST DE CONDUCTORES (SOLO LECTURA): /monky/api/conductores
    [ApiController]
    [Route("monky/api/conductores")]
    [Authorize(Roles = "Asesor,Administrador")]
    public class ConductoresApiController : ControllerBase
    {
        private readonly EmpleadoModel empleadoModel;
        private readonly RolModel rolModel;
        public ConductoresApiController(EmpleadoModel empleadoModel, RolModel rolModel)
        {
            this.empleadoModel = empleadoModel;
            this.rolModel = rolModel;
        }

        // GET /monky/api/conductores?buscar=pedro&pagina=1&tamanoPagina=10
        [HttpGet]
        public IActionResult listar(string? buscar, int pagina = 1, int tamanoPagina = 10)
        {
            if (pagina < 1) pagina = 1;
            if (tamanoPagina < 1 || tamanoPagina > 50) tamanoPagina = 10;

            PaginaDto<ConductorDto> resultado = new PaginaDto<ConductorDto>();
            resultado.Pagina = pagina;
            resultado.TamanoPagina = tamanoPagina;

            // SE BUSCA EL ID DEL ROL "Conductor" PARA FILTRAR
            Rol? rol = rolModel.listar().FirstOrDefault(x => x.Nombre == "Conductor");
            if (rol == null)
                return Ok(resultado);

            int total;
            List<Empleado> conductores = empleadoModel.listar(buscar, rol.RolID, pagina, tamanoPagina, out total);
            resultado.Total = total;
            foreach (Empleado e in conductores)
                resultado.Datos.Add(ConductorDto.desde(e));
            return Ok(resultado);   // 200
        }

        // GET /monky/api/conductores/3
        [HttpGet("{id:int}")]
        public IActionResult obtener(int id)
        {
            Empleado? e = empleadoModel.obtenerPorID(id);
            if (e == null || e.RolNombre != "Conductor")   // UN ASESOR NO SE CONSULTA POR AQUI
                return Problem(detail: "El conductor N.º " + id + " no existe.", statusCode: 404);
            return Ok(ConductorDto.desde(e));
        }
    }
}
