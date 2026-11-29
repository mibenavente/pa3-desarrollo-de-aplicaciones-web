using System.ComponentModel.DataAnnotations;

namespace Courses.Api.DTOs;

public class CreateCursoDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(20, ErrorMessage = "El código no puede superar 20 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, 30, ErrorMessage = "Los créditos deben estar entre 1 y 30.")]
    public int Creditos { get; set; }

    [Required(ErrorMessage = "El docente es obligatorio.")]
    [MaxLength(150)]
    public string Docente { get; set; } = string.Empty;
}

public class UpdateCursoDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, 30, ErrorMessage = "Los créditos deben estar entre 1 y 30.")]
    public int Creditos { get; set; }

    [Required(ErrorMessage = "El docente es obligatorio.")]
    [MaxLength(150)]
    public string Docente { get; set; } = string.Empty;
}

public class CursoDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Creditos { get; set; }
    public string Docente { get; set; } = string.Empty;
}
