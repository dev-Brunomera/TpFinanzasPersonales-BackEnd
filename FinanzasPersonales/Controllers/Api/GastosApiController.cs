using FinanzasPersonales.DTOs;
using FinanzasPersonales.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasPersonales.Controllers.Api
{
    // API REST (extra): expone los gastos en formato JSON.
    // Reutiliza EXACTAMENTE el mismo Service que el controller MVC.
    // Esto demuestra la ventaja de separar en capas: la lógica no se repite.
    [ApiController]
    [Route("api/gastos")]
    public class GastosApiController : ControllerBase
    {
        private readonly IGastoService _gastoService;

        public GastosApiController(IGastoService gastoService)
        {
            _gastoService = gastoService;
        }

        // GET: api/gastos   o   api/gastos?categoriaId=1
        [HttpGet]
        public async Task<ActionResult<List<GastoDto>>> ObtenerTodos(int? categoriaId)
        {
            var gastos = await _gastoService.ObtenerTodosAsync(categoriaId);
            return Ok(gastos); // 200 OK
        }

        // GET: api/gastos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GastoDto>> ObtenerPorId(int id)
        {
            var gasto = await _gastoService.ObtenerPorIdAsync(id);
            if (gasto == null)
            {
                return NotFound(); // 404
            }
            return Ok(gasto);
        }

        // POST: api/gastos
        [HttpPost]
        public async Task<IActionResult> Crear(GastoDto dto)
        {
            // [ApiController] valida el DTO automáticamente y devuelve 400 si hay errores
            var resultado = await _gastoService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje); // 400
            }
            return Ok(resultado.Mensaje);
        }

        // DELETE: api/gastos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _gastoService.EliminarAsync(id);
            if (!resultado.Exito)
            {
                return NotFound(resultado.Mensaje);
            }
            return NoContent(); // 204
        }
    }
}
