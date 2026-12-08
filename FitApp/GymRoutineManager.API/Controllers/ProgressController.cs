using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Application.Services;
using Microsoft.AspNetCore.Mvc;
using GymRoutineManager.Application.Contracts;


namespace GymRoutineManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _service;

        public ProgressController(IProgressService service)
        {
            _service = service;
        }

        // GET: api/progress
[HttpGet]
public async Task<IActionResult> GetAll()
{
    try
    {
        var progressList = await _service.GetAllProgressAsync();

        // Convertir a DTO
        var dtoList = progressList.Select(p => new ProgressDto
        {
            ExerciseId = p.ExerciseId,
            Ejercicio = p.Ejercicio,
            Series = p.Series,
            Reps = p.Reps,
            ProgressValue = p.ProgressValue,
            Fecha = p.Fecha
        }).ToList();

        return Ok(dtoList);
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Error al obtener el progreso: {ex.Message}");
    }
}

        // GET: api/progress/exercise/5
        [HttpGet("exercise/{exerciseId:int}")]
        public async Task<IActionResult> GetByExercise(int exerciseId)
        {
            if (exerciseId <= 0)
                return BadRequest("ID de ejercicio no válido.");

            var progress = await _service.GetByExerciseIdAsync(exerciseId);

            if (progress == null || !progress.Any())
                return NotFound("No se encontró progreso para este ejercicio.");

            return Ok(progress);
        }

        // POST: api/progress
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Progress progress)
        {
            if (progress == null)
                return BadRequest("Datos de progreso vacíos.");

            if (progress.ExerciseId <= 0)
                return BadRequest("ID de ejercicio no válido.");

            try
            {
                await _service.AddProgressAsync(progress);
                return CreatedAtAction(
                    nameof(GetByExercise),
                    new { exerciseId = progress.ExerciseId },
                    progress
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al registrar progreso: {ex.Message}");
            }
        }
    }
}
