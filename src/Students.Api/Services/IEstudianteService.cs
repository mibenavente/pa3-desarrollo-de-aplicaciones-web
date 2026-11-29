using Students.Api.DTOs;

namespace Students.Api.Services;

public enum OperationStatus
{
    Success,
    NotFound,
    Conflict
}

public sealed record ServiceResult<T>(
    OperationStatus Status,
    T? Data = default,
    string? ErrorTitle = null,
    string? ErrorDetail = null);

public sealed record ServiceResult(
    OperationStatus Status,
    string? ErrorTitle = null,
    string? ErrorDetail = null);

public interface IEstudianteService
{
    Task<List<EstudianteDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<EstudianteDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<EstudianteDto>> CreateAsync(CreateEstudianteDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(int id, UpdateEstudianteDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
