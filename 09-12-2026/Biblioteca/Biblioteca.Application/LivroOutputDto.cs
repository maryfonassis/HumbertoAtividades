using Biblioteca.Domain;

namespace Biblioteca.Application;

public sealed record LivroOutputDto(
    int Id,
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel)
{
    public static LivroOutputDto FromDomain(Livro livro) => new(
        livro.Id,
        livro.Titulo,
        livro.Autor,
        livro.AnoPublicacao,
        livro.Disponivel);
}
