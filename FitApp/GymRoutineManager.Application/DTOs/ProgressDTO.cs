public class ProgressDto
{
    public int ExerciseId { get; set; }
    public int RoutineId { get; set; }
    public string Ejercicio { get; set; } = string.Empty;
    public int Series { get; set; }
    public int Reps { get; set; }
    public float ProgressValue { get; set; }
    public DateTime Fecha { get; set; }
}

