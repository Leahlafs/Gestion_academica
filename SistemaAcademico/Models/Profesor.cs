namespace SistemaAcademico.Models;

public class Profesor : Persona
{
    public string Especialidad { get; set; } = string.Empty;
    public decimal Salario { get; set; }
}
