using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Students.Api.Data;
using Students.Api.DTOs;
using Students.Api.Models;

namespace Students.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EstudiantesController(StudentsDbContext db) : ControllerBase
{
    // GET /api/estudiantes
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EstudianteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var estudiantes = await db.Estudiantes
            .AsNoTracking()
            .Select(e => ToDto(e))
            .ToListAsync();
        return Ok(estudiantes);
    }

    // GET /api/estudiantes/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EstudianteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await db.Estudiantes.FindAsync(id);
        if (estudiante is null)
            return Problem(title: "Estudiante no encontrado",
                detail: $"No existe un estudiante con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);
        return Ok(ToDto(estudiante));
    }

    // POST /api/estudiantes
    [HttpPost]
    [ProducesResponseType(typeof(EstudianteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEstudianteDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var existe = await db.Estudiantes.AnyAsync(e =>
            e.Codigo == dto.Codigo || e.Correo == dto.Correo);
        if (existe)
            return Problem(title: "Conflicto de datos",
                detail: "Ya existe un estudiante con el mismo código o correo.",
                statusCode: StatusCodes.Status409Conflict);

        var estudiante = new Estudiante
        {
            Codigo = dto.Codigo,
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            Correo = dto.Correo,
            Carrera = dto.Carrera
        };
        db.Estudiantes.Add(estudiante);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = estudiante.Id }, ToDto(estudiante));
    }

    // PUT /api/estudiantes/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEstudianteDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var estudiante = await db.Estudiantes.FindAsync(id);
        if (estudiante is null)
            return Problem(title: "Estudiante no encontrado",
                detail: $"No existe un estudiante con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);

        var duplicado = await db.Estudiantes.AnyAsync(e =>
            e.Id != id && (e.Codigo == dto.Codigo || e.Correo == dto.Correo));
        if (duplicado)
            return Problem(title: "Conflicto de datos",
                detail: "El código o correo ya está en uso por otro estudiante.",
                statusCode: StatusCodes.Status409Conflict);

        estudiante.Codigo = dto.Codigo;
        estudiante.Nombres = dto.Nombres;
        estudiante.Apellidos = dto.Apellidos;
        estudiante.Correo = dto.Correo;
        estudiante.Carrera = dto.Carrera;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/estudiantes/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var estudiante = await db.Estudiantes.FindAsync(id);
        if (estudiante is null)
            return Problem(title: "Estudiante no encontrado",
                detail: $"No existe un estudiante con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);

        db.Estudiantes.Remove(estudiante);
        await db.SaveChangesAsync();
        return NoContent();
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
