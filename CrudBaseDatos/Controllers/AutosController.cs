using CrudBaseDatos.Models;
using CrudBaseDatos.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudBaseDatos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutosController : ControllerBase
    {
        private readonly AutoAppService _service;
        public AutosController(AutoAppService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.Listar());

        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => Ok(await _service.Obtener(id));

        [HttpPost]
        public async Task<IActionResult> Post(Auto auto)
        {
            try { return Ok(await _service.Crear(auto)); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Auto auto)
        {
            if (id != auto.Id) return BadRequest("ID no coincide");
            await _service.Actualizar(auto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.Eliminar(id);
            return success ? Ok() : NotFound();
        }
    }
}
