using GymRoutineManager.Application.Services;
using GymRoutineManager.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GymRoutineManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutineController : ControllerBase
    {
        private readonly RoutineService _service;

        public RoutineController(RoutineService service)
        {
            _service = service;
        }

        // GET: api/routine
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var routines = await _service.GetAllAsync();
            var dtoList = routines.Select(r => new RoutineDto
            {
                Id = r.Id,
                Name = r.Name
            }).ToList();

            return Ok(dtoList);
        }

        // POST: api/routine
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Routine routine)
        {
            if (routine == null || string.IsNullOrWhiteSpace(routine.Name))
                return BadRequest(new { message = "La rutina es inválida" });

            await _service.AddRoutineAsync(routine);

            return Ok(new { message = "Rutina creada", routine = new { id = routine.Id, name = routine.Name } });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.DeleteRoutineAsync(id);

                if (!eliminado)
                    return NotFound(new { message = "Rutina no encontrada" });

                return Ok(new { message = "Rutina eliminada correctamente" });
            }
            catch (Exception ex)
            {
                // Log para debugging
                Console.WriteLine($"Error eliminando rutina {id}: {ex.Message}");

                return StatusCode(500, new {
                    message = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }

        public class RoutineDto
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }
    }

}
