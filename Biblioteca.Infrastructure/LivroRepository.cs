using Biblioteca.Domain;

namespace Biblioteca.Infrastructure;

public sealed class LivroRepository : ILivroRepository
{
    private readonly List<Livro> _livros = [];
    private readonly object _sync = new();
    private int _proximoId = 1;

    public IReadOnlyList<Livro> Listar()
    {
        lock (_sync)
        {
            return _livros.ToArray();
        }
    }

    public Livro? ObterPorId(int id)
    {
        lock (_sync)
        {
            return _livros.FirstOrDefault(livro => livro.Id == id);
        }
    }

    public RepositoryWriteResult Adicionar(Livro livro)
    {
        lock (_sync)
        {
            if (ExisteChave(livro.Titulo, livro.Autor, ignorarId: null))
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.Conflito);
            }

            var criado = new Livro(
                _proximoId++,
                livro.Titulo,
                livro.Autor,
                livro.AnoPublicacao,
                livro.Disponivel);

            _livros.Add(criado);
            return new RepositoryWriteResult(RepositoryWriteStatus.Sucesso, criado);
        }
    }

    public RepositoryWriteResult Atualizar(Livro livro)
    {
        lock (_sync)
        {
            var indice = _livros.FindIndex(item => item.Id == livro.Id);
            if (indice < 0)
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.NaoEncontrado);
            }

            if (ExisteChave(livro.Titulo, livro.Autor, livro.Id))
            {
                return new RepositoryWriteResult(RepositoryWriteStatus.Conflito);
            }

            _livros[indice] = livro;
            return new RepositoryWriteResult(RepositoryWriteStatus.Sucesso, livro);
        }
    }

    public bool Remover(int id)
    {
        lock (_sync)
        {
            var indice = _livros.FindIndex(livro => livro.Id == id);
            if (indice < 0)
            {
                return false;
            }

            _livros.RemoveAt(indice);
            return true;
        }
    }

    private bool ExisteChave(string titulo, string autor, int? ignorarId)
    {
        return _livros.Any(livro =>
            (!ignorarId.HasValue || livro.Id != ignorarId.Value) &&
            string.Equals(livro.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(livro.Autor, autor, StringComparison.OrdinalIgnoreCase));
    }
}
