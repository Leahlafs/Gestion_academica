namespace SistemaAcademico.Models;

public class Inscripcion
{
    public int Id { get; set; }

    public int EstudianteId { get; set; }          // FK
    public Estudiante Estudiante { get; set; } = null!;

    public int AsignaturaId { get; set; }          // FK
    public Asignatura Asignatura { get; set; } = null!;

    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;
}