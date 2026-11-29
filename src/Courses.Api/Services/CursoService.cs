using Courses.Api.DTOs;
using Courses.Api.Models;
using Courses.Api.Repositories;

namespace Courses.Api.Services;

public class CursoService(ICursoRepository repository) : ICursoService
{
    public async Task<List<CursoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cursos = await repository.GetAllAsync(cancellationToken);
        return cursos.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<CursoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var curso = await repository.GetByIdAsync(id, cancellationToken);
        if (curso is null)
        {
            return new ServiceResult<CursoDto>(
                OperationStatus.NotFound,
                ErrorTitle: "Curso no encontrado",
                ErrorDetail: $"No existe un curso con Id {id}.");
        }

        return new ServiceResult<CursoDto>(OperationStatus.Success, ToDto(curso));
    }

    public async Task<ServiceResult<CursoDto>> CreateAsync(CreateCursoDto dto, CancellationToken cancellationToken = default)
    {
        var exists = await repository.ExistsByCodigoAsync(dto.Codigo.Trim(), cancellationToken: cancellationToken);
        if (exists)
        {
            return new ServiceResult<CursoDto>(
                OperationStatus.Conflict,
                ErrorTitle: "Conflicto de datos",
                ErrorDetail: "Ya existe un curso con el mismo código.");
        }

        var curso = new Curso
        {
            Codigo = dto.Codigo.Trim(),
            Nombre = dto.Nombre.Trim(),
            Creditos = dto.Creditos,
            Docente = dto.Docente.Trim()
        };

        var created = await repository.AddAsync(curso, cancellationToken);
        return new ServiceResult<CursoDto>(OperationStatus.Success, ToDto(created));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateCursoDto dto, CancellationToken cancellationToken = default)
    {
        var curso = await repository.GetByIdAsync(id, cancellationToken);
        if (curso is null)
        {
            return new ServiceResult(
                OperationStatus.NotFound,
                ErrorTitle: "Curso no encontrado",
                ErrorDetail: $"No existe un curso con Id {id}.");
        }

        var duplicado = await repository.ExistsByCodigoAsync(
            dto.Codigo.Trim(),
            excludeId: id,
            cancellationToken: cancellationToken);

        if (duplicado)
        {
            return new ServiceResult(
                OperationStatus.Conflict,
                ErrorTitle: "Conflicto de datos",
                ErrorDetail: "El código ya está en uso por otro curso.");
        }

        curso.Codigo = dto.Codigo.Trim();
        curso.Nombre = dto.Nombre.Trim();
        curso.Creditos = dto.Creditos;
        curso.Docente = dto.Docente.Trim();

        await repository.UpdateAsync(curso, cancellationToken);
        return new ServiceResult(OperationStatus.Success);
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var curso = await repository.GetByIdAsync(id, cancellationToken);
        if (curso is null)
        {
            return new ServiceResult(
                OperationStatus.NotFound,
                ErrorTitle: "Curso no encontrado",
                ErrorDetail: $"No existe un curso con Id {id}.");
        }

        await repository.DeleteAsync(curso, cancellationToken);
        return new ServiceResult(OperationStatus.Success);
    }

    private static CursoDto ToDto(Curso c) => new()
    {
        Id = c.Id,
        Codigo = c.Codigo,
        Nombre = c.Nombre,
        Creditos = c.Creditos,
        Docente = c.Docente
    };
}
