using Courses.Api.DTOs;
using Courses.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CursosController(ICursoService service) : ControllerBase
{
    // GET /api/cursos
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CursoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var cursos = await service.GetAllAsync(cancellationToken);
        return Ok(cursos);
    }

    // GET /api/cursos/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CursoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return Problem(
                title: result.ErrorTitle,
                detail: result.ErrorDetail,
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(result.Data);
    }

    // POST /api/cursos
    [HttpPost]
    [ProducesResponseType(typeof(CursoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateCursoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await service.CreateAsync(dto, cancellationToken);
        if (result.Status == OperationStatus.Conflict)
        {
            return Problem(
                title: result.ErrorTitle,
                detail: result.ErrorDetail,
                statusCode: StatusCodes.Status409Conflict);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    // PUT /api/cursos/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCursoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await service.UpdateAsync(id, dto, cancellationToken);
        return result.Status switch
        {
            OperationStatus.NotFound => Problem(
                title: result.ErrorTitle,
                detail: result.ErrorDetail,
                statusCode: StatusCodes.Status404NotFound),
            OperationStatus.Conflict => Problem(
                title: result.ErrorTitle,
                detail: result.ErrorDetail,
                statusCode: StatusCodes.Status409Conflict),
            _ => NoContent()
        };
    }

    // DELETE /api/cursos/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return Problem(
                title: result.ErrorTitle,
                detail: result.ErrorDetail,
                statusCode: StatusCodes.Status404NotFound);
        }

        return NoContent();
    }
}
