namespace Biblioteca.Application;

public sealed class LivroInputDto
{
    public string? Titulo { get; set; }
    public string? Autor { get; set; }
    public int? AnoPublicacao { get; set; }
    public bool? Disponivel { get; set; }
}
