using Students.Api.DTOs;
using Students.Api.Models;
using Students.Api.Repositories;

namespace Students.Api.Services;

public class EstudianteService(IEstudianteRepository repository) : IEstudianteService
{
    public async Task<List<EstudianteDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var estudiantes = await repository.GetAllAsync(cancellationToken);
        return estudiantes.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<EstudianteDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudiante = await repository.GetByIdAsync(id, cancellationToken);
        if (estudiante is null)
        {
            return new ServiceResult<EstudianteDto>(
                OperationStatus.NotFound,
                ErrorTitle: "Estudiante no encontrado",
                ErrorDetail: $"No existe un estudiante con Id {id}.");
        }

        return new ServiceResult<EstudianteDto>(OperationStatus.Success, ToDto(estudiante));
    }

    public async Task<ServiceResult<EstudianteDto>> CreateAsync(CreateEstudianteDto dto, CancellationToken cancellationToken = default)
    {
        var exists = await repository.ExistsByCodigoOrCorreoAsync(
            dto.Codigo.Trim(),
            dto.Correo.Trim(),
            cancellationToken: cancellationToken);

        if (exists)
        {
            return new ServiceResult<EstudianteDto>(
                OperationStatus.Conflict,
                ErrorTitle: "Conflicto de datos",
                ErrorDetail: "Ya existe un estudiante con el mismo código o correo.");
        }

        var estudiante = new Estudiante
        {
            Codigo = dto.Codigo.Trim(),
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Correo = dto.Correo.Trim(),
            Carrera = dto.Carrera.Trim()
        };

        var created = await repository.AddAsync(estudiante, cancellationToken);
        return new ServiceResult<EstudianteDto>(OperationStatus.Success, ToDto(created));
    }

    public async Task<ServiceResult> UpdateAsync(int id, UpdateEstudianteDto dto, CancellationToken cancellationToken = default)
    {
        var estudiante = await repository.GetByIdAsync(id, cancellationToken);
        if (estudiante is null)
        {
            return new ServiceResult(
                OperationStatus.NotFound,
                ErrorTitle: "Estudiante no encontrado",
                ErrorDetail: $"No existe un estudiante con Id {id}.");
        }

        var duplicado = await repository.ExistsByCodigoOrCorreoAsync(
            dto.Codigo.Trim(),
            dto.Correo.Trim(),
            excludeId: id,
            cancellationToken: cancellationToken);

        if (duplicado)
        {
            return new ServiceResult(
                OperationStatus.Conflict,
                ErrorTitle: "Conflicto de datos",
                ErrorDetail: "El código o correo ya está en uso por otro estudiante.");
        }

        estudiante.Codigo = dto.Codigo.Trim();
        estudiante.Nombres = dto.Nombres.Trim();
        estudiante.Apellidos = dto.Apellidos.Trim();
        estudiante.Correo = dto.Correo.Trim();
        estudiante.Carrera = dto.Carrera.Trim();

        await repository.UpdateAsync(estudiante, cancellationToken);
        return new ServiceResult(OperationStatus.Success);
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var estudiante = await repository.GetByIdAsync(id, cancellationToken);
        if (estudiante is null)
        {
            return new ServiceResult(
                OperationStatus.NotFound,
                ErrorTitle: "Estudiante no encontrado",
                ErrorDetail: $"No existe un estudiante con Id {id}.");
        }

        await repository.DeleteAsync(estudiante, cancellationToken);
        return new ServiceResult(OperationStatus.Success);
    }

    private static EstudianteDto ToDto(Estudiante e) => new()
    {
        Id = e.Id,
        Codigo = e.Codigo,
        Nombres = e.Nombres,
        Apellidos = e.Apellidos,
        Correo = e.Correo,
        Carrera = e.Carrera
    };
}
