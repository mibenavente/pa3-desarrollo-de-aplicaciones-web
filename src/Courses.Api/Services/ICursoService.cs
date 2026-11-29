using Courses.Api.DTOs;

namespace Courses.Api.Services;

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

public interface ICursoService
{
    Task<List<CursoDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<CursoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<CursoDto>> CreateAsync(CreateCursoDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(int id, UpdateCursoDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
