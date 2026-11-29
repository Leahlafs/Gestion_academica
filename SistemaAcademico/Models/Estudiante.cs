namespace SistemaAcademico.Models;

public class Estudiante : Persona
{
    public string Matricula { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;

    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
}