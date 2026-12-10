namespace Biblioteca.Domain;

public interface ILivroRepository
{
    IReadOnlyList<Livro> Listar();

    Livro? ObterPorId(int id);

    RepositoryWriteResult Adicionar(DadosLivro dados);

    RepositoryWriteResult Atualizar(int id, DadosLivro dados);

    bool Remover(int id);
}
