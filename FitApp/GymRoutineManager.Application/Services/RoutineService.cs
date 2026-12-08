using GymRoutineManager.Domain.Entities;
using GymRoutineManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GymRoutineManager.Application.Services
{
    public class RoutineService
    {
        private readonly GymContext _context;

        public RoutineService(GymContext context)
        {
            _context = context;
        }

        public async Task<List<Routine>> GetAllAsync()
        {
            return await _context.Routines.Include(r => r.Exercises).ToListAsync();
        }

        public async Task AddRoutineAsync(Routine routine)
        {
            _context.Routines.Add(routine);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteRoutineAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Console.WriteLine($"Iniciando eliminación de rutina {id}");

                // 1. Obtener la rutina con sus ejercicios
                var routine = await _context.Routines
                    .Include(r => r.Exercises)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (routine == null)
                {
                    Console.WriteLine("Rutina no encontrada");
                    await transaction.RollbackAsync();
                    return false;
                }

                Console.WriteLine($"Rutina encontrada: {routine.Name} con {routine.Exercises.Count} ejercicios");

                // 2. Obtener IDs de los ejercicios
                var exerciseIds = routine.Exercises.Select(e => e.Id).ToList();
                Console.WriteLine($"IDs de ejercicios: [{string.Join(", ", exerciseIds)}]");

                // 3. PASO 1: Eliminar progreso asociado (por RoutineId Y ExerciseId)
                var progresses = await _context.Progresses
                    .Where(p => p.RoutineId == id || exerciseIds.Contains(p.ExerciseId))
                    .ToListAsync();

                Console.WriteLine($"Progreso a eliminar: {progresses.Count} registros");

                if (progresses.Any())
                {
                    _context.Progresses.RemoveRange(progresses);
                    await _context.SaveChangesAsync(); // ✅ GUARDAR PASO 1
                    Console.WriteLine("Progreso eliminado correctamente");
                }

                // 4. PASO 2: Eliminar ejercicios
                if (routine.Exercises.Any())
                {
                    Console.WriteLine("Eliminando ejercicios...");
                    _context.Exercises.RemoveRange(routine.Exercises);
                    await _context.SaveChangesAsync(); // ✅ GUARDAR PASO 2
                    Console.WriteLine("Ejercicios eliminados correctamente");
                }

                // 5. PASO 3: Eliminar la rutina
                Console.WriteLine("Eliminando rutina...");
                _context.Routines.Remove(routine);
                await _context.SaveChangesAsync(); // ✅ GUARDAR PASO 3

                await transaction.CommitAsync();
                Console.WriteLine("✅ Rutina eliminada exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"❌ ERROR eliminando rutina {id}: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }
    }
}