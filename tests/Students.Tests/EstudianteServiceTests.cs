using Moq;
using Students.Api.DTOs;
using Students.Api.Models;
using Students.Api.Repositories;
using Students.Api.Services;

namespace Students.Tests.Unit;

[Trait("Category", "Unit")]
public class EstudianteServiceTests
{
    private readonly Mock<IEstudianteRepository> _repoMock = new();
    private readonly EstudianteService _service;

    public EstudianteServiceTests()
    {
        _service = new EstudianteService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_RetornaListaDeDtos()
    {
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new Estudiante { Id = 1, Codigo = "20240001", Nombres = "Ana", Apellidos = "Pérez", Correo = "ana@uni.edu", Carrera = "Sistemas" },
                new Estudiante { Id = 2, Codigo = "20240002", Nombres = "Luis", Apellidos = "Gómez", Correo = "luis@uni.edu", Carrera = "Industrial" }
            ]);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("20240001", result[0].Codigo);
        Assert.Equal("Luis", result[1].Nombres);
    }

    [Fact]
    public async Task GetByIdAsync_Existente_RetornaSuccess()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Estudiante
            {
                Id = 1,
                Codigo = "20240001",
                Nombres = "Ana",
                Apellidos = "Pérez",
                Correo = "ana@uni.edu",
                Carrera = "Sistemas"
            });

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal("ana@uni.edu", result.Data!.Correo);
    }

    [Fact]
    public async Task GetByIdAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Estudiante?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Equal(OperationStatus.NotFound, result.Status);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CreateAsync_DatosValidos_RetornaSuccessYGuarda()
    {
        var dto = new CreateEstudianteDto
        {
            Codigo = "20240010",
            Nombres = "Sofía",
            Apellidos = "Mendoza",
            Correo = "sofia@uni.edu",
            Carrera = "Civil"
        };

        _repoMock.Setup(r => r.ExistsByCodigoOrCorreoAsync("20240010", "sofia@uni.edu", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repoMock.Setup(r => r.AddAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Estudiante e, CancellationToken _) =>
            {
                e.Id = 10;
                return e;
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal(10, result.Data!.Id);
        Assert.Equal("Sofía", result.Data.Nombres);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_CodigoOCorreoDuplicado_RetornaConflict()
    {
        var dto = new CreateEstudianteDto
        {
            Codigo = "20240001",
            Nombres = "Ana",
            Apellidos = "Pérez",
            Correo = "ana@uni.edu",
            Carrera = "Sistemas"
        };

        _repoMock.Setup(r => r.ExistsByCodigoOrCorreoAsync("20240001", "ana@uni.edu", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(OperationStatus.Conflict, result.Status);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistenteYValido_RetornaSuccess()
    {
        var existing = new Estudiante
        {
            Id = 5,
            Codigo = "20240005",
            Nombres = "Mario",
            Apellidos = "Díaz",
            Correo = "mario@uni.edu",
            Carrera = "Sistemas"
        };

        var dto = new UpdateEstudianteDto
        {
            Codigo = "20240005",
            Nombres = "Mario Andrés",
            Apellidos = "Díaz López",
            Correo = "mario@uni.edu",
            Carrera = "Software"
        };

        _repoMock.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsByCodigoOrCorreoAsync("20240005", "mario@uni.edu", 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.UpdateAsync(5, dto);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.Equal("Software", existing.Carrera);
        _repoMock.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(404, It.IsAny<CancellationToken>())).ReturnsAsync((Estudiante?)null);

        var result = await _service.UpdateAsync(404, new UpdateEstudianteDto());

        Assert.Equal(OperationStatus.NotFound, result.Status);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DuplicadoEnOtroRegistro_RetornaConflict()
    {
        var existing = new Estudiante { Id = 5, Codigo = "C1", Correo = "a@uni.edu" };
        var dto = new UpdateEstudianteDto { Codigo = "C2", Nombres = "X", Apellidos = "Y", Correo = "b@uni.edu", Carrera = "Z" };

        _repoMock.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsByCodigoOrCorreoAsync("C2", "b@uni.edu", 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.UpdateAsync(5, dto);

        Assert.Equal(OperationStatus.Conflict, result.Status);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_Existente_RetornaSuccess()
    {
        var existing = new Estudiante { Id = 3, Codigo = "20240003" };
        _repoMock.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var result = await _service.DeleteAsync(3);

        Assert.Equal(OperationStatus.Success, result.Status);
        _repoMock.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Estudiante?)null);

        var result = await _service.DeleteAsync(999);

        Assert.Equal(OperationStatus.NotFound, result.Status);
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Estudiante>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
