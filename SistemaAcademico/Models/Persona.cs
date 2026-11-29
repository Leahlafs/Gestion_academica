namespace SistemaAcademico.Models;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    // Propiedad calculada: EF no la mapea porque no tiene setter
    public string NombreCompleto => $"{Nombre} {Apellido}";
}