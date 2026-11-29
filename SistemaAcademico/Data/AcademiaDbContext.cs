using Microsoft.EntityFrameworkCore;
using SistemaAcademico.Models;

namespace SistemaAcademico.Data;

public class AcademiaDbContext : DbContext
{
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Asignatura> Asignaturas => Set<Asignatura>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
       
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=academia_db;Username=postgres;Password=control1212");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Herencia TPH: una sola tabla "Personas" con columna TipoPersona ----
        modelBuilder.Entity<Persona>(e =>
        {
            e.ToTable("Personas");
            e.HasKey(p => p.Id);
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            e.Property(p => p.Apellido).IsRequired().HasMaxLength(100);
            e.Property(p => p.Correo).IsRequired().HasMaxLength(150);
            e.HasIndex(p => p.Correo).IsUnique();

            e.HasDiscriminator<string>("TipoPersona")
             .HasValue<Estudiante>("Estudiante")
             .HasValue<Profesor>("Profesor");
        });

        modelBuilder.Entity<Estudiante>(e =>
        {
            e.Property(x => x.Matricula).HasMaxLength(30);
            e.Property(x => x.Carrera).HasMaxLength(100);
            e.HasIndex(x => x.Matricula).IsUnique();
        });

        modelBuilder.Entity<Profesor>(e =>
        {
            e.Property(x => x.Especialidad).HasMaxLength(100);
            e.Property(x => x.Salario).HasColumnType("numeric(12,2)");
        });

        modelBuilder.Entity<Asignatura>(e =>
        {
            e.ToTable("Asignaturas");
            e.HasKey(a => a.Id);
            e.Property(a => a.Nombre).IsRequired().HasMaxLength(120);
        });

        // ---- Inscripciones: FK a Estudiante y Asignatura ----
        modelBuilder.Entity<Inscripcion>(e =>
        {
            e.ToTable("Inscripciones");
            e.HasKey(i => i.Id);

            e.HasOne(i => i.Estudiante)
             .WithMany(s => s.Inscripciones)
             .HasForeignKey(i => i.EstudianteId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(i => i.Asignatura)
             .WithMany(a => a.Inscripciones)
             .HasForeignKey(i => i.AsignaturaId)
             .OnDelete(DeleteBehavior.Cascade);

            // Un estudiante no puede inscribirse dos veces en la misma asignatura
            e.HasIndex(i => new { i.EstudianteId, i.AsignaturaId }).IsUnique();
        });
    }
}
