using Courses.Api.Data;
using Courses.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Courses.Api.Repositories;

public class CursoRepository(CoursesDbContext db) : ICursoRepository
{
    public Task<List<Curso>> GetAllAsync(CancellationToken cancellationToken = default) =>
        db.Cursos.AsNoTracking().OrderBy(c => c.Id).ToListAsync(cancellationToken);

    public Task<Curso?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Cursos.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> ExistsByCodigoAsync(
        string codigo,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return db.Cursos.AnyAsync(
            c => (!excludeId.HasValue || c.Id != excludeId.Value) && c.Codigo == codigo,
            cancellationToken);
    }

    public async Task<Curso> AddAsync(Curso curso, CancellationToken cancellationToken = default)
    {
        db.Cursos.Add(curso);
        await db.SaveChangesAsync(cancellationToken);
        return curso;
    }

    public async Task UpdateAsync(Curso curso, CancellationToken cancellationToken = default)
    {
        db.Cursos.Update(curso);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Curso curso, CancellationToken cancellationToken = default)
    {
        db.Cursos.Remove(curso);
        await db.SaveChangesAsync(cancellationToken);
    }
}
