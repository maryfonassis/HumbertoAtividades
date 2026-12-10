namespace Biblioteca.Domain;

public sealed class Livro
{
    public Livro(int id, DadosLivro dados)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        Id = id;
        Dados = dados ?? throw new ArgumentNullException(nameof(dados));
    }

    public int Id { get; }
    public string Titulo => Dados.Titulo;
    public string Autor => Dados.Autor;
    public int AnoPublicacao => Dados.AnoPublicacao;
    public bool Disponivel => Dados.Disponivel;
    public DadosLivro Dados { get; }
}
