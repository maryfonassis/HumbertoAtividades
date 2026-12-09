namespace Biblioteca.Domain;

public sealed record Livro
{
    public Livro(int id, string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Id = id;
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public int Id { get; }
    public string Titulo { get; }
    public string Autor { get; }
    public int AnoPublicacao { get; }
    public bool Disponivel { get; }
}
