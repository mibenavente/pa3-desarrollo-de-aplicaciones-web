using Microsoft.EntityFrameworkCore;
using Students.Api.Data;
using Students.Api.Models;

namespace Students.Api.Repositories;

public class EstudianteRepository(StudentsDbContext db) : IEstudianteRepository
{
    public Task<List<Estudiante>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Estudiantes.AsNoTracking().OrderBy(e => e.Id).ToListAsync(cancellationToken);

    public Task<Estudiante?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Estudiantes.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<bool> ExistsByCodigoOrCorreoAsync(
        string codigo,
        string correo,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return db.Estudiantes.AnyAsync(
            e => (!excludeId.HasValue || e.Id != excludeId.Value)
                 && (e.Codigo == codigo || e.Correo == correo),
            cancellationToken);
    }

    public async Task<Estudiante> AddAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        db.Estudiantes.Add(estudiante);
        await db.SaveChangesAsync(cancellationToken);
        return estudiante;
    }

    public async Task UpdateAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        db.Estudiantes.Update(estudiante);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        db.Estudiantes.Remove(estudiante);
        await db.SaveChangesAsync(cancellationToken);
    }
}
