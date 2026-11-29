using Students.Api.Models;

namespace Students.Api.Repositories;

public interface IEstudianteRepository
{
    Task<List<Estudiante>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Estudiante?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodigoOrCorreoAsync(string codigo, string correo, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<Estudiante> AddAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    Task UpdateAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    Task DeleteAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
}
