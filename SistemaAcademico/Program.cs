using System.Text;
using SistemaAcademico.Data;
using SistemaAcademico.Services;

Console.OutputEncoding = Encoding.UTF8;

using var db = new AcademiaDbContext();
var servicio = new AcademiaService(db);

bool salir = false;
while (!salir)
{
    Console.WriteLine("\n===== SISTEMA DE GESTIÓN ACADÉMICA =====");
    Console.WriteLine("1. Registrar estudiante");
    Console.WriteLine("2. Registrar profesor");
    Console.WriteLine("3. Registrar asignatura");
    Console.WriteLine("4. Inscribir estudiante en asignatura");
    Console.WriteLine("5. Consultar asignaturas de un estudiante");
    Console.WriteLine("6. Mostrar profesores registrados");
    Console.WriteLine("7. Consultar estudiantes de una asignatura");
    Console.WriteLine("0. Salir");
    Console.Write("Opción: ");

    try
    {
        switch (Console.ReadLine())
        {
            case "1": RegistrarEstudiante(); break;
            case "2": RegistrarProfesor(); break;
            case "3": RegistrarAsignatura(); break;
            case "4": Inscribir(); break;
            case "5": AsignaturasDeEstudiante(); break;
            case "6": MostrarProfesores(); break;
            case "7": EstudiantesDeAsignatura(); break;
            case "0": salir = true; break;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.InnerException?.Message ?? ex.Message}");
    }
}

// ---------- Funciones locales ----------

void RegistrarEstudiante()
{
    var nombre = Leer("Nombre: ");
    var apellido = Leer("Apellido: ");
    var correo = Leer("Correo: ");
    var matricula = Leer("Matrícula: ");
    var carrera = Leer("Carrera: ");
    var e = servicio.RegistrarEstudiante(nombre, apellido, correo, matricula, carrera);
    Console.WriteLine($"Estudiante registrado con Id {e.Id}.");
}

void RegistrarProfesor()
{
    var nombre = Leer("Nombre: ");
    var apellido = Leer("Apellido: ");
    var correo = Leer("Correo: ");
    var especialidad = Leer("Especialidad: ");
    var salario = LeerDecimal("Salario: ");
    var p = servicio.RegistrarProfesor(nombre, apellido, correo, especialidad, salario);
    Console.WriteLine($"Profesor registrado con Id {p.Id}.");
}

void RegistrarAsignatura()
{
    var nombre = Leer("Nombre de la asignatura: ");
    var creditos = LeerEntero("Créditos: ");
    var a = servicio.RegistrarAsignatura(nombre, creditos);
    Console.WriteLine($"Asignatura registrada con Id {a.Id}.");
}

void Inscribir()
{
    Console.WriteLine("\n-- Estudiantes --");
    foreach (var e in servicio.ListarEstudiantes())
        Console.WriteLine($"[{e.Id}] {e.NombreCompleto} ({e.Matricula})");

    Console.WriteLine("\n-- Asignaturas --");
    foreach (var a in servicio.ListarAsignaturas())
        Console.WriteLine($"[{a.Id}] {a.Nombre} ({a.Creditos} créditos)");

    var estudianteId = LeerEntero("\nId del estudiante: ");
    var asignaturaId = LeerEntero("Id de la asignatura: ");
    var (_, mensaje) = servicio.Inscribir(estudianteId, asignaturaId);
    Console.WriteLine(mensaje);
}

void AsignaturasDeEstudiante()
{
    var id = LeerEntero("Id del estudiante: ");
    var estudiante = servicio.BuscarEstudiante(id);
    if (estudiante is null) { Console.WriteLine("Estudiante no encontrado."); return; }

    var inscripciones = servicio.ObtenerAsignaturasDeEstudiante(id);
    Console.WriteLine($"\nAsignaturas de {estudiante.NombreCompleto}:");
    if (inscripciones.Count == 0) Console.WriteLine("  (sin inscripciones)");
    foreach (var i in inscripciones)
        Console.WriteLine($"  - {i.Asignatura.Nombre} | {i.Asignatura.Creditos} créditos | Inscrito el {i.FechaInscripcion.ToLocalTime():dd/MM/yyyy}");
}

void MostrarProfesores()
{
    var profesores = servicio.ListarProfesores();
    Console.WriteLine("\nProfesores registrados:");
    if (profesores.Count == 0) Console.WriteLine("  (ninguno)");
    foreach (var p in profesores)
        Console.WriteLine($"  [{p.Id}] {p.NombreCompleto} | {p.Correo} | {p.Especialidad} | Salario: {p.Salario:N2}");
}

void EstudiantesDeAsignatura()
{
    var id = LeerEntero("Id de la asignatura: ");
    var asignatura = servicio.BuscarAsignatura(id);
    if (asignatura is null) { Console.WriteLine("Asignatura no encontrada."); return; }

    var inscripciones = servicio.ObtenerEstudiantesDeAsignatura(id);
    Console.WriteLine($"\nEstudiantes inscritos en {asignatura.Nombre}:");
    if (inscripciones.Count == 0) Console.WriteLine("  (sin estudiantes)");
    foreach (var i in inscripciones)
        Console.WriteLine($"  - {i.Estudiante.NombreCompleto} | {i.Estudiante.Matricula} | {i.Estudiante.Carrera}");
}

// ---------- Utilidades de entrada ----------

string Leer(string etiqueta)
{
    string? valor;
    do
    {
        Console.Write(etiqueta);
        valor = Console.ReadLine()?.Trim();
    } while (string.IsNullOrWhiteSpace(valor));
    return valor;
}

int LeerEntero(string etiqueta)
{
    int n;
    Console.Write(etiqueta);
    while (!int.TryParse(Console.ReadLine(), out n))
        Console.Write("Número no válido, intenta de nuevo: ");
    return n;
}

decimal LeerDecimal(string etiqueta)
{
    decimal n;
    Console.Write(etiqueta);
    while (!decimal.TryParse(Console.ReadLine(), out n))
        Console.Write("Número no válido, intenta de nuevo: ");
    return n;
}
