using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Application;

public sealed class LivroInputDto
{
    [Required]
    public string? Titulo { get; set; }
    [Required]
    public string? Autor { get; set; }
    [Required]
    public int? AnoPublicacao { get; set; }
    [Required]
    public bool? Disponivel { get; set; }
}
