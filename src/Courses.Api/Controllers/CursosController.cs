using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Courses.Api.Data;
using Courses.Api.DTOs;
using Courses.Api.Models;

namespace Courses.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CursosController(CoursesDbContext db) : ControllerBase
{
    // GET /api/cursos
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CursoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var cursos = await db.Cursos
            .AsNoTracking()
            .Select(c => ToDto(c))
            .ToListAsync();
        return Ok(cursos);
    }

    // GET /api/cursos/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CursoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var curso = await db.Cursos.FindAsync(id);
        if (curso is null)
            return Problem(title: "Curso no encontrado",
                detail: $"No existe un curso con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);
        return Ok(ToDto(curso));
    }

    // POST /api/cursos
    [HttpPost]
    [ProducesResponseType(typeof(CursoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateCursoDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var existe = await db.Cursos.AnyAsync(c => c.Codigo == dto.Codigo);
        if (existe)
            return Problem(title: "Conflicto de datos",
                detail: "Ya existe un curso con el mismo código.",
                statusCode: StatusCodes.Status409Conflict);

        var curso = new Curso
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Creditos = dto.Creditos,
            Docente = dto.Docente
        };
        db.Cursos.Add(curso);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = curso.Id }, ToDto(curso));
    }

    // PUT /api/cursos/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCursoDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var curso = await db.Cursos.FindAsync(id);
        if (curso is null)
            return Problem(title: "Curso no encontrado",
                detail: $"No existe un curso con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);

        var duplicado = await db.Cursos.AnyAsync(c =>
            c.Id != id && c.Codigo == dto.Codigo);
        if (duplicado)
            return Problem(title: "Conflicto de datos",
                detail: "El código ya está en uso por otro curso.",
                statusCode: StatusCodes.Status409Conflict);

        curso.Codigo = dto.Codigo;
        curso.Nombre = dto.Nombre;
        curso.Creditos = dto.Creditos;
        curso.Docente = dto.Docente;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/cursos/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var curso = await db.Cursos.FindAsync(id);
        if (curso is null)
            return Problem(title: "Curso no encontrado",
                detail: $"No existe un curso con Id {id}.",
                statusCode: StatusCodes.Status404NotFound);

        db.Cursos.Remove(curso);
        await db.SaveChangesAsync();
        return NoContent();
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
