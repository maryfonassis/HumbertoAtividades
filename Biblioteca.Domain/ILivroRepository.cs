namespace Biblioteca.Domain;

public interface ILivroRepository
{
    IReadOnlyList<Livro> Listar();

    Livro? ObterPorId(int id);

    RepositoryWriteResult Adicionar(Livro livro);

    RepositoryWriteResult Atualizar(Livro livro);

    bool Remover(int id);
}
