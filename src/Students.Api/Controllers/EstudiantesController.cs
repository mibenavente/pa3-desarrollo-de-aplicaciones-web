using Microsoft.AspNetCore.Mvc;
using Students.Api.DTOs;
using Students.Api.Services;

namespace Students.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EstudiantesController(IEstudianteService service) : ControllerBase
{
    // GET /api/estudiantes
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EstudianteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var estudiantes = await service.GetAllAsync(cancellationToken);
        return Ok(estudiantes);
    }

    // GET /api/estudiantes/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EstudianteDto), StatusCodes.Status200OK)]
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

    // POST /api/estudiantes
    [HttpPost]
    [ProducesResponseType(typeof(EstudianteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEstudianteDto dto, CancellationToken cancellationToken)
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

    // PUT /api/estudiantes/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEstudianteDto dto, CancellationToken cancellationToken)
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

    // DELETE /api/estudiantes/{id}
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
