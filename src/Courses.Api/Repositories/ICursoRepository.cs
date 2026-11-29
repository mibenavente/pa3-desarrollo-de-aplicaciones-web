using Courses.Api.Models;

namespace Courses.Api.Repositories;

public interface ICursoRepository
{
    Task<List<Curso>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Curso?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodigoAsync(string codigo, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<Curso> AddAsync(Curso curso, CancellationToken cancellationToken = default);
    Task UpdateAsync(Curso curso, CancellationToken cancellationToken = default);
    Task DeleteAsync(Curso curso, CancellationToken cancellationToken = default);
}
