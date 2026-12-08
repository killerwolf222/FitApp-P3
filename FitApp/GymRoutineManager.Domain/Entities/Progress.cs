


public class Progress
{
    public int ProgressId { get; set; }
    public int ExerciseId { get; set; }
    public int RoutineId { get; set; }
    public string Ejercicio { get; set; } // debe coincidir exactamente
    public int Series { get; set; }
    public int Reps { get; set; }
    public float ProgressValue { get; set; } // peso
    public DateTime Fecha { get; set; }


}
