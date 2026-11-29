using Microsoft.EntityFrameworkCore;
using Students.Api.Models;

namespace Students.Api.Data;

public class StudentsDbContext(DbContextOptions<StudentsDbContext> options) : DbContext(options)
{
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>(e =>
        {
            e.ToTable("estudiantes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityByDefaultColumn();
            e.HasIndex(x => x.Codigo).IsUnique();
            e.HasIndex(x => x.Correo).IsUnique();
            e.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
            e.Property(x => x.Nombres).HasMaxLength(100).IsRequired();
            e.Property(x => x.Apellidos).HasMaxLength(100).IsRequired();
            e.Property(x => x.Correo).HasMaxLength(150).IsRequired();
            e.Property(x => x.Carrera).HasMaxLength(100).IsRequired();
        });
    }
}
