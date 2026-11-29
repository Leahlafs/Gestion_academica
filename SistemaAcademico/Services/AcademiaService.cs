using Microsoft.EntityFrameworkCore;
using SistemaAcademico.Data;
using SistemaAcademico.Models;

namespace SistemaAcademico.Services;

public class AcademiaService
{
    private readonly AcademiaDbContext _db;

    public AcademiaService(AcademiaDbContext db) => _db = db;

    // 1. Registrar estudiantes
    public Estudiante RegistrarEstudiante(string nombre, string apellido, string correo,
                                          string matricula, string carrera)
    {
        var estudiante = new Estudiante
        {
            Nombre = nombre,
            Apellido = apellido,
            Correo = correo,
            Matricula = matricula,
            Carrera = carrera
        };
        _db.Estudiantes.Add(estudiante);
        _db.SaveChanges();
        return estudiante;
    }

    // 2. Registrar profesores
    public Profesor RegistrarProfesor(string nombre, string apellido, string correo,
                                      string especialidad, decimal salario)
    {
        var profesor = new Profesor
        {
            Nombre = nombre,
            Apellido = apellido,
            Correo = correo,
            Especialidad = especialidad,
            Salario = salario
        };
        _db.Profesores.Add(profesor);
        _db.SaveChanges();
        return profesor;
    }

    // 3. Registrar asignaturas
    public Asignatura RegistrarAsignatura(string nombre, int creditos)
    {
        var asignatura = new Asignatura { Nombre = nombre, Creditos = creditos };
        _db.Asignaturas.Add(asignatura);
        _db.SaveChanges();
        return asignatura;
    }

    // 4. Inscribir estudiantes en asignaturas
    public (bool ok, string mensaje) Inscribir(int estudianteId, int asignaturaId)
    {
        if (!_db.Estudiantes.Any(e => e.Id == estudianteId))
            return (false, "El estudiante no existe.");

        if (!_db.Asignaturas.Any(a => a.Id == asignaturaId))
            return (false, "La asignatura no existe.");

        if (_db.Inscripciones.Any(i => i.EstudianteId == estudianteId && i.AsignaturaId == asignaturaId))
            return (false, "El estudiante ya está inscrito en esa asignatura.");

        _db.Inscripciones.Add(new Inscripcion
        {
            EstudianteId = estudianteId,
            AsignaturaId = asignaturaId,
            FechaInscripcion = DateTime.UtcNow
        });
        _db.SaveChanges();
        return (true, "Inscripción realizada correctamente.");
    }

    // 5. Asignaturas de un estudiante
    public List<Inscripcion> ObtenerAsignaturasDeEstudiante(int estudianteId) =>
        _db.Inscripciones
           .Include(i => i.Asignatura)
           .Where(i => i.EstudianteId == estudianteId)
           .OrderBy(i => i.Asignatura.Nombre)
           .ToList();

    // 6. Profesores registrados
    public List<Profesor> ListarProfesores() =>
        _db.Profesores.OrderBy(p => p.Apellido).ToList();

    // 7. Estudiantes inscritos en una asignatura
    public List<Inscripcion> ObtenerEstudiantesDeAsignatura(int asignaturaId) =>
        _db.Inscripciones
           .Include(i => i.Estudiante)
           .Where(i => i.AsignaturaId == asignaturaId)
           .OrderBy(i => i.Estudiante.Apellido)
           .ToList();

    // Auxiliares para mostrar listados
    public List<Estudiante> ListarEstudiantes() =>
        _db.Estudiantes.OrderBy(e => e.Apellido).ToList();

    public List<Asignatura> ListarAsignaturas() =>
        _db.Asignaturas.OrderBy(a => a.Nombre).ToList();

    public Asignatura? BuscarAsignatura(int id) => _db.Asignaturas.Find(id);
    public Estudiante? BuscarEstudiante(int id) => _db.Estudiantes.Find(id);
}