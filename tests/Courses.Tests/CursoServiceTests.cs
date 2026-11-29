using Courses.Api.DTOs;
using Courses.Api.Models;
using Courses.Api.Repositories;
using Courses.Api.Services;
using Moq;

namespace Courses.Tests.Unit;

[Trait("Category", "Unit")]
public class CursoServiceTests
{
    private readonly Mock<ICursoRepository> _repoMock = new();
    private readonly CursoService _service;

    public CursoServiceTests()
    {
        _service = new CursoService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_RetornaListaDeDtos()
    {
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new Curso { Id = 1, Codigo = "CS101", Nombre = "Programación I", Creditos = 4, Docente = "Dr. Medina" },
                new Curso { Id = 2, Codigo = "MAT101", Nombre = "Cálculo I", Creditos = 5, Docente = "Prof. Flores" }
            ]);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("CS101", result[0].Codigo);
        Assert.Equal(5, result[1].Creditos);
    }

    [Fact]
    public async Task GetByIdAsync_Existente_RetornaSuccess()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Curso { Id = 1, Codigo = "CS101", Nombre = "Programación I", Creditos = 4, Docente = "Dr. Medina" });

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal("Programación I", result.Data!.Nombre);
    }

    [Fact]
    public async Task GetByIdAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Curso?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Equal(OperationStatus.NotFound, result.Status);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CreateAsync_DatosValidos_RetornaSuccessYGuarda()
    {
        var dto = new CreateCursoDto
        {
            Codigo = "CS201",
            Nombre = "Arquitectura de Software",
            Creditos = 4,
            Docente = "Dra. Torres"
        };

        _repoMock.Setup(r => r.ExistsByCodigoAsync("CS201", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repoMock.Setup(r => r.AddAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Curso c, CancellationToken _) =>
            {
                c.Id = 7;
                return c;
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal(7, result.Data!.Id);
        Assert.Equal("Arquitectura de Software", result.Data.Nombre);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_CodigoDuplicado_RetornaConflict()
    {
        var dto = new CreateCursoDto
        {
            Codigo = "CS101",
            Nombre = "Duplicado",
            Creditos = 3,
            Docente = "Docente"
        };

        _repoMock.Setup(r => r.ExistsByCodigoAsync("CS101", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(OperationStatus.Conflict, result.Status);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistenteYValido_RetornaSuccess()
    {
        var existing = new Curso
        {
            Id = 2,
            Codigo = "MAT101",
            Nombre = "Cálculo I",
            Creditos = 5,
            Docente = "Prof. Flores"
        };

        var dto = new UpdateCursoDto
        {
            Codigo = "MAT101",
            Nombre = "Cálculo Diferencial",
            Creditos = 4,
            Docente = "Prof. Flores"
        };

        _repoMock.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsByCodigoAsync("MAT101", 2, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _service.UpdateAsync(2, dto);

        Assert.Equal(OperationStatus.Success, result.Status);
        Assert.Equal("Cálculo Diferencial", existing.Nombre);
        Assert.Equal(4, existing.Creditos);
        _repoMock.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(404, It.IsAny<CancellationToken>())).ReturnsAsync((Curso?)null);

        var result = await _service.UpdateAsync(404, new UpdateCursoDto());

        Assert.Equal(OperationStatus.NotFound, result.Status);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_CodigoDuplicado_RetornaConflict()
    {
        var existing = new Curso { Id = 2, Codigo = "C1" };
        var dto = new UpdateCursoDto { Codigo = "C2", Nombre = "N", Creditos = 3, Docente = "D" };

        _repoMock.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsByCodigoAsync("C2", 2, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.UpdateAsync(2, dto);

        Assert.Equal(OperationStatus.Conflict, result.Status);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_Existente_RetornaSuccess()
    {
        var existing = new Curso { Id = 4, Codigo = "FIS101" };
        _repoMock.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var result = await _service.DeleteAsync(4);

        Assert.Equal(OperationStatus.Success, result.Status);
        _repoMock.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Inexistente_RetornaNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Curso?)null);

        var result = await _service.DeleteAsync(999);

        Assert.Equal(OperationStatus.NotFound, result.Status);
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Curso>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
